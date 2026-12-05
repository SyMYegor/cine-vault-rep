using System.ComponentModel.DataAnnotations;

namespace CineVault.Presentation.Common.Requests;

// ЛР10, завдання 2. Ідентифікатор запиту та ім'я клієнта. Єгор Садковий.
public class ApiRequest
{
    [Required]
    public required string RequestId { get; set; }
    public DateTime RequestTime { get; set; } = DateTime.UtcNow;
    public string? ClientVersion { get; set; }
    public Dictionary<string, object>? Metadata { get; set; }

    [Required]
    public required string ClientName { get; set; }
}

public sealed class ApiRequest<T> : ApiRequest where T : class
{
    [Required]
    public T? Data { get; set; }
}
