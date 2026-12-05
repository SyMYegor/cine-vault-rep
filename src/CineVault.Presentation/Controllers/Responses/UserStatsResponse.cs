namespace CineVault.API.Controllers.Responses;

public sealed record UserStatsResponse(int UserId, int ReviewCount, double AverageRating,
    List<UserGenreStats> Genres, DateTime? LastActivity);

public sealed record UserGenreStats(string Genre, int ReviewCount);
