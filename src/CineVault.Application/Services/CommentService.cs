using CineVault.Application.DTOs.Requests;
using CineVault.Application.DTOs.Responses;
using CineVault.Application.Interfaces;
using CineVault.Domain.Entities;
using CineVault.Domain.Interfaces;
using MapsterMapper;
using Microsoft.Extensions.Logging;

namespace CineVault.Application.Services;

// ЛР17, завдання 3. Прикладні операції через контракти доступу до даних. Єгор Садковий.
public sealed class CommentService(ICommentData data, IMapper mapper, ILogger<CommentService> logger,
    ICineVaultWriteGate writeGate) : ICommentService
{
    public Task<List<Comment>> GetAllAsync(CancellationToken cancellationToken)
        => data.ListCommentsAsync(cancellationToken);

    public Task<Comment?> GetByIdAsync(int id, CancellationToken cancellationToken)
        => data.FindCommentAsync(id, cancellationToken);

    public Task<Comment?> CreateAsync(CreateCommentRequest request, CancellationToken cancellationToken)
        => writeGate.RunAsync<Comment?>(async () =>
        {
            if (!await data.UserExistsAsync(request.UserId, cancellationToken)
                || !await data.ReviewExistsAsync(request.ReviewId, cancellationToken))
            {
                return null;
            }

            var comment = mapper.Map<Comment>(request);
            data.AddComment(comment);
            await data.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Created comment {CommentId} for review {ReviewId}", comment.Id, comment.ReviewId);
            return comment;
        }, cancellationToken);

    public Task<Comment?> UpdateAsync(int id, UpdateCommentRequest request, CancellationToken cancellationToken)
        => writeGate.RunAsync<Comment?>(async () =>
        {
            var comment = await GetByIdAsync(id, cancellationToken);
            if (comment is null)
                return null;

            mapper.Map(request, comment);
            await data.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Updated comment {CommentId}", id);
            return comment;
        }, cancellationToken);

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
        => writeGate.RunAsync(async () =>
        {
            var comment = await GetByIdAsync(id, cancellationToken);
            if (comment is null)
                return false;

            data.RemoveComment(comment);
            await data.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Deleted comment {CommentId}", id);
            return true;
        }, cancellationToken);

    // ЛР12, завдання 5. Повторний лайк повертає збережений ID. Єгор Садковий.
    public Task<(int? Id, bool Created)> LikeAsync(int commentId, int userId, CancellationToken cancellationToken)
        => writeGate.RunAsync<(int? Id, bool Created)>(async () =>
        {
            if (!await data.CommentExistsAsync(commentId, cancellationToken)
                || !await data.UserExistsAsync(userId, cancellationToken))
            {
                return (null, false);
            }

            var existing = await data.FindCommentLikeAsync(commentId, userId, cancellationToken);
            if (existing is not null)
                return (existing.Id, false);

            var like = new CommentLike { CommentId = commentId, UserId = userId };
            data.AddCommentLike(like);
            await data.SaveChangesAsync(cancellationToken);
            logger.LogInformation("User {UserId} liked comment {CommentId}", userId, commentId);
            return (like.Id, true);
        }, cancellationToken);

}
