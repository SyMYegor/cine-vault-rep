using System.Globalization;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using CineVault.Infrastructure.Persistence;
using CineVault.Domain.Entities;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace CineVault.API.Configurations;

// ЛР12, завдання 5. Перевірка облікових даних для лайків через HTTPS. Єгор Садковий.
public sealed class RegisteredUserAuthenticationHandler(IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger, UrlEncoder encoder, CineVaultDbContext context)
    : AuthenticationHandler<AuthenticationSchemeOptions>(options, logger, encoder)
{
    public const string SchemeName = "CineVaultBasic";

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        if (!Request.IsHttps
            || !AuthenticationHeaderValue.TryParse(Request.Headers.Authorization.ToString(), out var header)
            || !header.Scheme.Equals("Basic", StringComparison.OrdinalIgnoreCase)
            || string.IsNullOrEmpty(header.Parameter))
        {
            return AuthenticateResult.NoResult();
        }

        string credentials;
        try
        {
            credentials = Encoding.UTF8.GetString(Convert.FromBase64String(header.Parameter));
        }
        catch (FormatException)
        {
            return AuthenticateResult.Fail("Invalid credentials");
        }

        var separator = credentials.IndexOf(':');
        if (separator <= 0 || separator == credentials.Length - 1)
            return AuthenticateResult.Fail("Invalid credentials");

        var username = credentials[..separator];
        var password = Encoding.UTF8.GetBytes(credentials[(separator + 1)..]);
        var candidates = await context.Users.AsNoTracking().Where(user => user.Username == username)
            .Select(user => new { user.Id, user.Password }).ToListAsync(Context.RequestAborted);

        var matches = candidates.Where(user =>
            CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(user.Password), password)).Take(2).ToList();
        if (matches.Count != 1)
            return AuthenticateResult.Fail("Invalid credentials");

        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, matches[0].Id.ToString(CultureInfo.InvariantCulture))], SchemeName);
        return AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName));
    }
}
