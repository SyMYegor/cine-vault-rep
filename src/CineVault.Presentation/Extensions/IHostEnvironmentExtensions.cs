using Microsoft.Extensions.Hosting;

namespace CineVault.Presentation.Extensions;

// Завдання 8. Перевірка середовища Local. Єгор Садковий.
public static class IHostEnvironmentExtensions
{
    public static bool IsLocal(this IHostEnvironment env)
        => env.EnvironmentName.Equals(
            "Local",
            StringComparison.OrdinalIgnoreCase);
}