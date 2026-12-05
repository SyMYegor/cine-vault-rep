using Serilog;
using Serilog.Extensions.Logging;
using Serilog.Formatting.Json;

namespace CineVault.Presentation.Extensions;

public static class LoggingExtensions
{
    // ЛР9, завдання 4. Serilog у консолі та файлі журналу. Єгор Садковий.
    public static WebApplicationBuilder AddLogging(this WebApplicationBuilder builder)
    {
        var logPath = Path.Combine(builder.Environment.ContentRootPath, "Logs",
            "cinevault-sadkovyi-yehor-logs-.txt");

        var logger = new LoggerConfiguration()
            .MinimumLevel.Information()
            .Enrich.FromLogContext()
            .Enrich.WithMachineName()
            .Enrich.WithThreadId()
            .Enrich.WithProperty("Profile", builder.Environment.EnvironmentName)
            .WriteTo.Console(outputTemplate:
                "[{Timestamp:HH:mm:ss} {Level:u3}] [{Profile}] {Message:lj}{NewLine}{Exception}")
            .WriteTo.File(new JsonFormatter(renderMessage: true), logPath,
                rollingInterval: RollingInterval.Day)
            .CreateLogger();

        // ЛР9, завдання 5. Заміна провайдерів логування. Єгор Садковий.
        builder.Logging.ClearProviders();
        builder.Logging.AddSerilog(logger, dispose: true);

        var levels = builder.Configuration.GetSection("Logging:LogLevel");
        builder.Logging.AddFilter<SerilogLoggerProvider>(null,
            levels.GetValue("Default", LogLevel.Information));
        builder.Logging.AddFilter<SerilogLoggerProvider>("Microsoft.AspNetCore",
            levels.GetValue("Microsoft.AspNetCore", LogLevel.Warning));
        return builder;
    }
}
