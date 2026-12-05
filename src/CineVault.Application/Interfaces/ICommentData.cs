using CineVault.Application.DTOs.Requests;
using CineVault.Application.DTOs.Responses;
using CineVault.Domain.Entities;

namespace CineVault.Application.Interfaces;

// ЛР17, завдання 3. Контракт залежності прикладного сервісу. Єгор Садковий.
public interface ICommentData : IChanges
{
    Task<List<Comment>> ListCommentsAsync(CancellationToken cancellationToken);
    Task<Comment?> FindCommentAsync(int id, CancellationToken cancellationToken);
    Task<bool> UserExistsAsync(int id, CancellationToken cancellationToken);
    Task<bool> ReviewExistsAsync(int id, CancellationToken cancellationToken);
    Task<bool> CommentExistsAsync(int id, CancellationToken cancellationToken);
    Task<CommentLike?> FindCommentLikeAsync(int commentId, int userId, CancellationToken cancellationToken);
    void AddComment(Comment comment);
    void RemoveComment(Comment comment);
    void AddCommentLike(CommentLike like);
}
