using CineVault.Infrastructure;
using CineVault.Infrastructure.Persistence;
using CineVault.API.Configurations;
using Microsoft.AspNetCore.Authentication;
using CineVault.API.Extensions;
using CineVault.API.Services;
using CineVault.API.Middleware;
using Microsoft.AspNetCore.Mvc;

[assembly: ApiController]

var builder = WebApplication.CreateBuilder(args);

// ЛР9, завдання 4 і 5. Підключення провайдера Serilog. Єгор Садковий.
builder.AddLogging();

// Завдання 4. Виведення середовища. Єгор Садковий.
var environment = builder.Environment.EnvironmentName;
Console.WriteLine($"=== Запуск у середовищі: {environment} ===");

// ЛР17, завдання 4. Підключення SQL Server, OMDb, кешів і фонових служб. Єгор Садковий.
builder.Services.AddInfrastructure(builder.Configuration, builder.Environment);
builder.Services.AddControllers();
// ЛР12, завдання 5. Схема входу для маршруту лайків. Єгор Садковий.
builder.Services.AddAuthentication().AddScheme<AuthenticationSchemeOptions, RegisteredUserAuthenticationHandler>(
    RegisteredUserAuthenticationHandler.SchemeName, _ => { });
builder.Services.AddScoped<MovieService>();
builder.Services.AddScoped<ActorService>();
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<CommentService>();
builder.Services.AddScoped<ReviewService>();
// ЛР11, завдання 3. Підключення Mapster із пошуком профілів у збірці API. Єгор Садковий.
builder.Services.AddMapster(typeof(CineVault.Application.Mappings.MappingConfig), typeof(Program));
// Основа ЛР10. Підключення версійності зі Swagger. Єгор Садковий.
builder.Services.AddApiVersioningWithApiExplorer();
builder.Services.AddSwaggerWithOptions();

var app = builder.Build();
await app.Services.EnsureDemoDatabaseAsync(app.Configuration, app.Logger);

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