using Microsoft.Extensions.Hosting;

namespace CineVault.API.Extensions;

// ЛР7 завдання 8. Перевірка кастомного середовища Local
public static class IHostEnvironmentExtensions
{
    public static bool IsLocal(this IHostEnvironment env)
        => env.EnvironmentName.Equals(
            "Local", StringComparison.OrdinalIgnoreCase);
}