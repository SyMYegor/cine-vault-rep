using CineVault.Application.DTOs.Requests;
using CineVault.Application.DTOs.Responses;
using CineVault.Application.Interfaces;
using CineVault.Domain.Entities;
using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace CineVault.Infrastructure.Persistence;

internal sealed partial class CineVaultStore
{
    public Task<List<Comment>> ListCommentsAsync(CancellationToken cancellationToken)
        => Query().AsNoTracking().OrderBy(comment => comment.Id).ToListAsync(cancellationToken);

    public Task<Comment?> FindCommentAsync(int id, CancellationToken cancellationToken)
        => Query().FirstOrDefaultAsync(comment => comment.Id == id, cancellationToken);

    public Task<bool> UserExistsAsync(int id, CancellationToken cancellationToken)
        => context.Users.AnyAsync(user => user.Id == id, cancellationToken);

    public Task<bool> ReviewExistsAsync(int id, CancellationToken cancellationToken)
        => context.Reviews.AnyAsync(review => review.Id == id, cancellationToken);

    public Task<bool> CommentExistsAsync(int id, CancellationToken cancellationToken)
        => context.Comments.AnyAsync(comment => comment.Id == id, cancellationToken);

    public Task<CommentLike?> FindCommentLikeAsync(int commentId, int userId, CancellationToken cancellationToken)
        => context.CommentLikes.FirstOrDefaultAsync(like => like.CommentId == commentId && like.UserId == userId,
            cancellationToken);

    public void AddComment(Comment comment) => context.Comments.Add(comment);

    public void RemoveComment(Comment comment) => context.Comments.Remove(comment);

    public void AddCommentLike(CommentLike like) => context.CommentLikes.Add(like);

    private IQueryable<Comment> Query() => context.Comments.Include(comment => comment.Likes);
}
