namespace CineVault.Application.Omdb;

public sealed class OmdbUnavailableException(string message) : Exception(message);
