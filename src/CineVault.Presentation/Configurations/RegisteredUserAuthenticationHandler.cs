using CineVault.Application.Interfaces;
using System.Globalization;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace CineVault.Presentation.Configurations;

// ЛР12, завдання 5. Перевірка облікових даних для лайків через HTTPS. Єгор Садковий.
public sealed class RegisteredUserAuthenticationHandler(IOptionsMonitor<AuthenticationSchemeOptions> options,
    ILoggerFactory logger, UrlEncoder encoder, IUserService service)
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
        var userId = await service.AuthenticateAsync(username, password, Context.RequestAborted);
        if (userId is null)
            return AuthenticateResult.Fail("Invalid credentials");

        var identity = new ClaimsIdentity(
            [new Claim(ClaimTypes.NameIdentifier, userId.Value.ToString(CultureInfo.InvariantCulture))], SchemeName);
        return AuthenticateResult.Success(new AuthenticationTicket(new ClaimsPrincipal(identity), SchemeName));
    }
}
