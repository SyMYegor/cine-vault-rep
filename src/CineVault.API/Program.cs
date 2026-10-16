using System.Text;
using CineVault.API.Extensions;
using Microsoft.AspNetCore.Mvc;

[assembly: ApiController]

Console.OutputEncoding = Encoding.UTF8;
var builder = WebApplication.CreateBuilder(args);

// ЛР7 завдання 4. Назва активного середовища при запуску
var environment = builder.Environment.EnvironmentName;
Console.WriteLine($"=== Запуск у середовищі: {environment} ===");

builder.Services.AddCineVaultDbContext(builder.Configuration);
builder.Services.AddControllers();
builder.Services.AddRepositories();

// ЛР7 завдання 6. Сервіси Swagger тільки у Development
if (builder.Environment.IsDevelopment())
{
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();
}

var app = builder.Build();

// ЛР7 завдання 8 і 9. Детальна сторінка помилок тільки у Local
if (app.Environment.IsLocal())
{
    app.UseDeveloperExceptionPage();
}
else
{
    // Обробляємо помилки також у Development де ASP.NET Core може автоматично додати Developer Exception Page
    app.UseExceptionHandler(errorApp =>
    {
        errorApp.Run(async context =>
        {
            context.Response.StatusCode =
                StatusCodes.Status500InternalServerError;

            await context.Response.WriteAsJsonAsync(new
            {
                error = "Помилка під час обробки запиту.",
                environment = app.Environment.EnvironmentName
            });
        });
    });
}

// ЛР7 завдання 6. Swagger UI доступний тільки у Development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ЛР7 завдання 10. Контрольні повідомлення для перевірки логування
app.Logger.LogDebug("LR7 START DEBUG: {Environment}", environment);
app.Logger.LogInformation("LR7 START INFORMATION: {Environment}", environment);
app.Logger.LogWarning("LR7 START WARNING: {Environment}", environment);

app.MapControllers();
await app.RunAsync();