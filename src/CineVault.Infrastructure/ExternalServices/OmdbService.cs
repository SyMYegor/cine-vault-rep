using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using System.Globalization;
using System.Text.Json;
using Microsoft.AspNetCore.WebUtilities;

using CineVault.Application.Omdb;

namespace CineVault.Infrastructure.ExternalServices;

// ЛР16, завдання 4. Запити By ID or Title та By Search через HttpClient. Єгор Садковий.
public sealed class OmdbService(HttpClient client, IConfiguration configuration,
    ILogger<OmdbService> logger) : IOmdbService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public Task<OmdbMovieResponse?> GetByIdOrTitleAsync(string idOrTitle,
        CancellationToken cancellationToken = default)
    {
        var byId = idOrTitle.StartsWith("tt", StringComparison.Ordinal)
            && idOrTitle.Length > 2 && idOrTitle.Skip(2).All(char.IsAsciiDigit);
        return ReadAsync<OmdbMovieResponse>(byId ? "By ID" : "By Title", byId ? "i" : "t", idOrTitle,
            null, (uri, token) => client.GetAsync(uri, token), cancellationToken);
    }

    public Task<OmdbSearchResponse?> SearchAsync(string search, int? year = null,
        CancellationToken cancellationToken = default)
        => ReadAsync<OmdbSearchResponse>("By Search", "s", search, year, SendSearchAsync, cancellationToken);

    private async Task<HttpResponseMessage> SendSearchAsync(string uri, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, uri);
        return await client.SendAsync(request, cancellationToken);
    }

    private async Task<T?> ReadAsync<T>(string operation, string queryName, string value, int? year,
        Func<string, CancellationToken, Task<HttpResponseMessage>> send, CancellationToken cancellationToken)
        where T : OmdbResponse
    {
        var apiKey = configuration["Omdb:ApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey))
        {
            logger.LogWarning("OMDb {Operation} skipped because the API key is missing", operation);
            throw new OmdbUnavailableException("OMDb API key is not configured");
        }

        var query = new Dictionary<string, string?>
        {
            ["apikey"] = apiKey, [queryName] = value, ["type"] = "movie", ["plot"] = "short", ["r"] = "json"
        };
        if (year is int releaseYear)
            query["y"] = releaseYear.ToString(CultureInfo.InvariantCulture);

        // ЛР16, завдання 5. Запити й JSON у Serilog без API-ключа. Єгор Садковий.
        logger.LogInformation("OMDb {Operation} requested for {Value}, year {Year}",
            operation, Redact(value, apiKey), year);
        try
        {
            using var response = await send(QueryHelpers.AddQueryString(string.Empty, query), cancellationToken);
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            var safeJson = Redact(json, apiKey);
            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("OMDb {Operation} HTTP {StatusCode}: {ResponseJson}",
                    operation, (int)response.StatusCode, safeJson);
                throw new OmdbUnavailableException("OMDb returned an unsuccessful HTTP status");
            }

            logger.LogInformation("OMDb {Operation} HTTP {StatusCode}: {ResponseJson}",
                operation, (int)response.StatusCode, safeJson);
            var result = JsonSerializer.Deserialize<T>(json, JsonOptions);
            if (string.Equals(result?.Response, "True", StringComparison.OrdinalIgnoreCase))
                return result;

            logger.LogWarning("OMDb {Operation} returned an error: {Error}",
                operation, Redact(result?.Error ?? "Missing Response flag", apiKey));
            if (string.Equals(result?.Error, "Movie not found!", StringComparison.OrdinalIgnoreCase))
                return null;

            throw new OmdbUnavailableException("OMDb rejected the request");
        }
        catch (Exception error) when (error is HttpRequestException or JsonException
            || error is OperationCanceledException && !cancellationToken.IsCancellationRequested)
        {
            logger.LogWarning("OMDb {Operation} failed: {ErrorType}", operation, error.GetType().Name);
            throw new OmdbUnavailableException("OMDb did not return a usable response");
        }
    }

    private static string Redact(string value, string key)
        => value.Replace(key, "***", StringComparison.OrdinalIgnoreCase)
            .Replace(Uri.EscapeDataString(key), "***", StringComparison.OrdinalIgnoreCase);
}
