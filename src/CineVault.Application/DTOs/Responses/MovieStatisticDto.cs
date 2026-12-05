namespace CineVault.Application.DTOs.Responses;

public sealed record MovieStatisticDto(int Id, int MovieId, double AverageRating, int ReviewsCount,
    int CommentsCount, bool IsDeleted, DateTime LastUpdated);
