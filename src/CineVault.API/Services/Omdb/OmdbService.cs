using System.Globalization;
using System.Text.Json;
using Microsoft.AspNetCore.WebUtilities;

namespace CineVault.API.Services.Omdb;

// ЛР16, завдання 4. Запити By ID or Title та By Search через HttpClient. Єгор Садковий.
public sealed class OmdbService(HttpClient client, IConfiguration configuration) : IOmdbService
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
            throw new OmdbUnavailableException("OMDb API key is not configured");

        var query = new Dictionary<string, string?>
        {
            ["apikey"] = apiKey, [queryName] = value, ["type"] = "movie", ["plot"] = "short", ["r"] = "json"
        };
        if (year is int releaseYear)
            query["y"] = releaseYear.ToString(CultureInfo.InvariantCulture);

        try
        {
            using var response = await send(QueryHelpers.AddQueryString(string.Empty, query), cancellationToken);
            var json = await response.Content.ReadAsStringAsync(cancellationToken);
            if (!response.IsSuccessStatusCode)
                throw new OmdbUnavailableException("OMDb returned an unsuccessful HTTP status");

            var result = JsonSerializer.Deserialize<T>(json, JsonOptions);
            if (string.Equals(result?.Response, "True", StringComparison.OrdinalIgnoreCase))
                return result;

            if (string.Equals(result?.Error, "Movie not found!", StringComparison.OrdinalIgnoreCase))
                return null;

            throw new OmdbUnavailableException("OMDb rejected the request");
        }
        catch (Exception error) when (error is HttpRequestException or JsonException
            || error is OperationCanceledException && !cancellationToken.IsCancellationRequested)
        {
            throw new OmdbUnavailableException("OMDb did not return a usable response");
        }
    }
}
