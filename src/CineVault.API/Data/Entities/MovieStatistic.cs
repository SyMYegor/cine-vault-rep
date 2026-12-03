namespace CineVault.API.Data.Entities;

// ЛР15, завдання 1. Збережений підсумок по фільму. Єгор Садковий.
public sealed class MovieStatistic
{
    public int Id { get; set; }
    public int MovieId { get; set; }
    public double AverageRating { get; set; }
    public int ReviewsCount { get; set; }
    public int CommentsCount { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime LastUpdated { get; set; }
}
