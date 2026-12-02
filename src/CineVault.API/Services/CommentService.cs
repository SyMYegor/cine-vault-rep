using CineVault.API.Controllers.Requests;
using CineVault.API.Data.Entities;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace CineVault.API.Services;

// ЛР12, завдання 4. Збереження та читання коментарів до відгуків. Єгор Садковий.
public sealed class CommentService(CineVaultDbContext context, IMapper mapper, ILogger<CommentService> logger,
    CineVaultWriteGate writeGate)
{
    public Task<List<Comment>> GetAllAsync(CancellationToken cancellationToken)
        => Query().OrderBy(comment => comment.Id).ToListAsync(cancellationToken);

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

    private IQueryable<Comment> Query() => context.Comments;
}
