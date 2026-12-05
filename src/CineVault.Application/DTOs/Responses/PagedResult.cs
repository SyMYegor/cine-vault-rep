namespace CineVault.Application.DTOs.Responses;

// ЛР17, завдання 3. Модель сторінки результатів для прикладного шару. Єгор Садковий.
public sealed record PagedResult<T>(List<T> Items, int Total, int Page, int PageSize);
