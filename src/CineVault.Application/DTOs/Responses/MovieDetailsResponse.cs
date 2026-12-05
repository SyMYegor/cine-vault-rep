namespace CineVault.Application.DTOs.Responses;

public sealed record MovieDetailsResponse(int Id, string Title, string? Description, DateOnly? ReleaseDate,
    string? Genre, string? Director, string? OriginalTitle, int? DurationMinutes,
    double AverageRating, int ReviewCount, List<RecentMovieReview> RecentReviews);

public sealed record RecentMovieReview(int Id, int Rating, string? Comment, DateTime CreatedAt,
    int UserId, string Username);
