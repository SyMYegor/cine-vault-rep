using CineVault.Application.DTOs.Requests;
using CineVault.Application.DTOs.Responses;
using CineVault.Domain.Entities;

namespace CineVault.Application.Interfaces;

// ЛР17, завдання 3. Контракт залежності прикладного сервісу. Єгор Садковий.
public interface IReviewData : IChanges
{
    Task<ReviewResponse[]?> LoadByMovieAsync(int movieId, CancellationToken cancellationToken);
    Task<Review?> FindReviewAsync(int id, CancellationToken cancellationToken);
    Task<Movie?> FindMovieAsync(int id, CancellationToken cancellationToken);
    Task<User?> FindUserAsync(int id, CancellationToken cancellationToken);
    Task<Review?> FindReviewForUserAsync(int movieId, int userId, CancellationToken cancellationToken);
    void AddReview(Review review);
}
