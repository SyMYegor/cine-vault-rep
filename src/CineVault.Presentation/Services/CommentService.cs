using CineVault.Infrastructure.Caching;
using CineVault.Application.DTOs.Requests;
using CineVault.Infrastructure.Persistence;
using CineVault.Domain.Entities;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace CineVault.API.Services;

// ЛР12, завдання 4. Збереження та читання коментарів до відгуків. Єгор Садковий.
public sealed class CommentService(CineVaultDbContext context, IMapper mapper, ILogger<CommentService> logger,
    CineVaultWriteGate writeGate)
{
    public Task<List<Comment>> GetAllAsync(CancellationToken cancellationToken)
        => Query().AsNoTracking().OrderBy(comment => comment.Id).ToListAsync(cancellationToken);

    public Task<Comment?> GetByIdAsync(int id, CancellationToken cancellationToken)
        => Query().FirstOrDefaultAsync(comment => comment.Id == id, cancellationToken);

    public Task<Comment?> CreateAsync(CreateCommentRequest request, CancellationToken cancellationToken)
        => writeGate.RunAsync<Comment?>(async () =>
        {
            if (!await context.Users.AnyAsync(user => user.Id == request.UserId, cancellationToken)
                || !await context.Reviews.AnyAsync(review => review.Id == request.ReviewId, cancellationToken))
            {
                return null;
            }

            var comment = mapper.Map<Comment>(request);
            context.Comments.Add(comment);
            await context.SaveChangesAsync(cancellationToken);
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
            await context.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Updated comment {CommentId}", id);
            return comment;
        }, cancellationToken);

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
        => writeGate.RunAsync(async () =>
        {
            var comment = await GetByIdAsync(id, cancellationToken);
            if (comment is null)
                return false;

            context.Comments.Remove(comment);
            await context.SaveChangesAsync(cancellationToken);
            logger.LogInformation("Deleted comment {CommentId}", id);
            return true;
        }, cancellationToken);

    // ЛР12, завдання 5. Повторний лайк повертає збережений ID. Єгор Садковий.
    public Task<(int? Id, bool Created)> LikeAsync(int commentId, int userId, CancellationToken cancellationToken)
        => writeGate.RunAsync<(int? Id, bool Created)>(async () =>
        {
            if (!await context.Comments.AnyAsync(comment => comment.Id == commentId, cancellationToken)
                || !await context.Users.AnyAsync(user => user.Id == userId, cancellationToken))
            {
                return (null, false);
            }

            var existing = await context.CommentLikes.FirstOrDefaultAsync(
                like => like.CommentId == commentId && like.UserId == userId, cancellationToken);
            if (existing is not null)
                return (existing.Id, false);

            var like = new CommentLike { CommentId = commentId, UserId = userId };
            context.CommentLikes.Add(like);
            await context.SaveChangesAsync(cancellationToken);
            logger.LogInformation("User {UserId} liked comment {CommentId}", userId, commentId);
            return (like.Id, true);
        }, cancellationToken);

    private IQueryable<Comment> Query() => context.Comments.Include(comment => comment.Likes);
}
