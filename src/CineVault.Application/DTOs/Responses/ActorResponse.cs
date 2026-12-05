namespace CineVault.Application.DTOs.Responses;

public sealed record ActorResponse(int Id, string FullName, DateOnly? BirthDate, string? Biography, List<int> MovieIds);

public sealed record ActorCreatedResponse(int Id, string FullName);
