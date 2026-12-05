namespace CineVault.API.Services.Omdb;

public sealed class OmdbUnavailableException(string message) : Exception(message);
