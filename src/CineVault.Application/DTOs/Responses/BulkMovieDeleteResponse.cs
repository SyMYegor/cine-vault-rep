namespace CineVault.Application.DTOs.Responses;

// ЛР12, завдання 7. Списки видалених фільмів і попереджень. Єгор Садковий.
public sealed record BulkMovieDeleteResponse(List<int> DeletedIds, List<MovieDeleteWarning> Warnings);

public sealed record MovieDeleteWarning(int Id, string Message);
