using CineVault.API.Extensions;
using Microsoft.AspNetCore.Mvc;

[assembly: ApiController]

var builder = WebApplication.CreateBuilder(args);


var environment = builder.Environment.EnvironmentName;
Console.WriteLine($"=== Запуск у середовищі: {environment} ===");

builder.Services.AddCineVaultDbContext(builder.Configuration);
builder.Services.AddControllers();
builder.Services.AddRepositories();
// ЛР8 завдання 5. Підключення версійності та Swagger
builder.Services.AddApiVersioningWithApiExplorer();
builder.Services.AddSwaggerWithOptions();

var app = builder.Build();


if (app.Environment.IsLocal())
{
    app.UseDeveloperExceptionPage();
}
else
{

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

// ЛР7 завдання 6. ЛР8, завдання 5. Swagger у Development
if (app.Environment.IsDevelopment())
{
    app.UseSwaggerWithOptions();
}

app.UseHttpsRedirection();
app.MapControllers();

await app.RunAsync();