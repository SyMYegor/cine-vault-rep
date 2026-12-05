using CineVault.API.Controllers.Requests;
using CineVault.API.Controllers.Responses;
using CineVault.API.Controllers.V3;
using CineVault.API.Data.Entities;
using Mapster;

namespace CineVault.API.Common.Mappings;

// ЛР11, завдання 2. Конфігурація мапінгів запитів і відповідей v3. Єгор Садковий.
public sealed class MappingConfig : IRegister
{
    public void Register(TypeAdapterConfig config)
    {
        config.NewConfig<ActorRequest, Actor>()
            .Ignore(dest => dest.Id, dest => dest.MovieActors);

        config.NewConfig<MovieRequest, Movie>()
            .Ignore(dest => dest.Id, dest => dest.Reviews);

        config.NewConfig<Movie, MovieResponse>()
            .Map(dest => dest.AverageRating, src => src.Reviews.Count == 0
                ? 0 : src.Reviews.Average(review => review.Rating))
            .Map(dest => dest.ReviewCount, src => src.Reviews.Count);

        config.NewConfig<UserRequest, User>()
            .Ignore(dest => dest.Id, dest => dest.Reviews, dest => dest.CreatedAt)
            .IgnoreIf((src, dest) => dest.Password != null && string.IsNullOrWhiteSpace(src.Password),
                dest => dest.Password);

        config.NewConfig<User, UserResponse>();

        config.NewConfig<ReviewRequest, Review>()
            .Ignore(dest => dest.Id, dest => dest.CreatedAt, dest => dest.Movie, dest => dest.User);

        config.NewConfig<Review, ReviewResponse>()
            .Map(dest => dest.MovieTitle, src => src.Movie!.Title)
            .Map(dest => dest.Username, src => src.User!.Username);

        // ЛР12, завдання 1. Мапінг елементів масового створення. Єгор Садковий.
        config.NewConfig<CreateMovieRequest, Movie>()
            .Ignore(dest => dest.Id, dest => dest.Reviews);
        config.NewConfig<Movie, MovieCreatedResponse>();

        // ЛР12, завдання 2. Мапінг користувача у результат пошуку. Єгор Садковий.
        config.NewConfig<User, UserSearchResponse>();

        // ЛР12, завдання 4. Мапінг створення, редагування та читання коментарів. Єгор Садковий.
        config.NewConfig<CreateCommentRequest, Comment>()
            .Ignore(dest => dest.Id, dest => dest.CreatedAt, dest => dest.User, dest => dest.Review);
        config.NewConfig<UpdateCommentRequest, Comment>()
            .Ignore(dest => dest.Id, dest => dest.CreatedAt, dest => dest.UserId, dest => dest.ReviewId,
                dest => dest.User, dest => dest.Review);
        config.NewConfig<Comment, CommentResponse>()
            .Map(dest => dest.LikeCount, src => src.Likes.Count);

        config.NewConfig<IWebHostEnvironment, EnvironmentV3Response>()
            .MapToConstructor(true)
            .Map(dest => dest.Environment, src => src.EnvironmentName)
            .Map(dest => dest.ApiVersion, _ => "3.0");
    }
}
