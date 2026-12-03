namespace CineVault.API.Data.Entities;

public sealed class Movie : ISoftDeletable
{
    public bool IsDeleted { get; set; }
    // ЛР15, завдання 2. Час м'якого видалення фоновою службою. Єгор Садковий.
    public DateTime? DeletedAt { get; set; }
    public int Id { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public DateOnly? ReleaseDate { get; set; }
    public string? Genre { get; set; }
    public string? Director { get; set; }
    // ЛР13, завдання 4. Оригінальна назва і тривалість фільму. Єгор Садковий.
    public string? OriginalTitle { get; set; }
    public int? DurationMinutes { get; set; }
    public ICollection<MovieActor> MovieActors { get; set; } = [];
    public ICollection<Review> Reviews { get; set; } = [];
}