using CineVault.API.BackgroundServices;
using CineVault.API.Configurations;
using Microsoft.AspNetCore.Authentication;
using CineVault.API.Extensions;
using CineVault.API.Services;
using CineVault.API.Middleware;
using Microsoft.AspNetCore.Mvc;
using Polly;
using CineVault.API.Services.Omdb;

[assembly: ApiController]

var builder = WebApplication.CreateBuilder(args);

// ЛР9, завдання 4 і 5. Підключення провайдера Serilog. Єгор Садковий.
builder.AddLogging();

// Завдання 4. Виведення середовища. Єгор Садковий.
var environment = builder.Environment.EnvironmentName;
Console.WriteLine($"=== Запуск у середовищі: {environment} ===");

builder.Services.AddCineVaultDbContext(builder.Configuration, builder.Environment);
builder.Services.AddControllers();
// ЛР16, завдання 3. Іменований HttpClient та одна повторна спроба через Polly. Єгор Садковий.
builder.Services.AddHttpClient("Omdb", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Omdb:BaseUrl"]!);
    client.Timeout = TimeSpan.FromSeconds(12);
})
.RemoveAllLoggers()
.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler { AllowAutoRedirect = false })
.AddTransientHttpErrorPolicy(policy => policy.WaitAndRetryAsync(1,
    _ => TimeSpan.FromMilliseconds(300), (outcome, _) => outcome.Result?.Dispose()))
.AddTypedClient<IOmdbService, OmdbService>();
// ЛР15, завдання 1. Реєстрація служби статистики фільмів. Єгор Садковий.
builder.Services.AddHostedService<MovieStatsUpdaterService>();
// ЛР15, завдання 2. Реєстрація служби очищення фільмів. Єгор Садковий.
builder.Services.AddHostedService<OldMoviesCleanerService>();
// ЛР14, завдання 1. Реєстрація кешу пошуку в пам'яті процесу. Єгор Садковий.
builder.Services.AddMemoryCache();
builder.Services.AddSingleton<MovieSearchCache>();

// ЛР14, завдання 2. Розподілений кеш у таблиці dbo.CacheTable на SQL Server. Єгор Садковий.
builder.Services.AddDistributedSqlServerCache(options =>
{
    options.ConnectionString = builder.Configuration.GetCineVaultConnection();
    options.SchemaName = "dbo";
    options.TableName = "CacheTable";
});
builder.Services.AddSingleton<MovieReviewsCache>();
// ЛР12, завдання 5. Схема входу для маршруту лайків. Єгор Садковий.
builder.Services.AddAuthentication().AddScheme<AuthenticationSchemeOptions, RegisteredUserAuthenticationHandler>(
    RegisteredUserAuthenticationHandler.SchemeName, _ => { });
builder.Services.AddScoped<MovieService>();
builder.Services.AddScoped<ActorService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddSingleton<CineVaultWriteGate>();
builder.Services.AddScoped<CommentService>();
builder.Services.AddScoped<ReviewService>();
builder.Services.AddRepositories();
// ЛР11, завдання 3. Підключення Mapster із пошуком профілів у збірці API. Єгор Садковий.
builder.Services.AddMapster(typeof(Program));
// Основа ЛР10. Підключення версійності зі Swagger. Єгор Садковий.
builder.Services.AddApiVersioningWithApiExplorer();
builder.Services.AddSwaggerWithOptions();

var app = builder.Build();
await app.EnsureDemoDatabaseAsync();

// ЛР9, завдання 6. Вимірювання HTTP-запитів і відповідей. Єгор Садковий.
app.UseMiddleware<PerformanceLoggingMiddleware>();

// Завдання 8, 9. Детальна помилка тільки в Local. Єгор Садковий.
if (app.Environment.IsLocal())
{
    app.UseDeveloperExceptionPage();
}
else
{
    // Завдання 9. Звичайна помилка в інших середовищах. Єгор Садковий.
    app.UseExceptionHandler(errorApp =>
    {
        errorApp.Run(async context =>
        {
            context.Response.StatusCode =
                StatusCodes.Status500InternalServerError;

            context.Response.ContentType =
                "text/plain; charset=utf-8";

            await context.Response.WriteAsync(
                "Внутрішня помилка сервера.");
        });
    });
}

// Завдання 6. Swagger тільки в Development. Єгор Садковий.
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerWithOptions();
}

app.UseHttpsRedirection();
app.MapControllers();

await app.RunAsync();