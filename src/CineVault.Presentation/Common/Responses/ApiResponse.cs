namespace CineVault.Presentation.Common.Responses;

// ЛР10, завдання 1. Спільні поля та статус відповіді. Єгор Садковий.
public class ApiResponse
{
    public required bool Success { get; set; }
    public required string Message { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public required string RequestId { get; set; }
    public Dictionary<string, object>? Metadata { get; set; }
    public required int StatusCode { get; set; }
}

public sealed class ApiResponse<T> : ApiResponse
{
    public T? Data { get; set; }
}
