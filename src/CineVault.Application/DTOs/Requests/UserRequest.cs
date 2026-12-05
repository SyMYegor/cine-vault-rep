using System.ComponentModel.DataAnnotations;

using CineVault.Domain.Entities;

namespace CineVault.Application.DTOs.Requests;

public sealed class UserRequest
{
    [StringLength(100)]
    public required string Username { get; init; }
    [StringLength(254)]
    public required string Email { get; init; }
    [StringLength(256)]
    public required string Password { get; init; }

    public User ToEntity()
    {
        return new User
        {
            Username = Username,
            Email = Email,
            Password = Password
        };
    }

    public void ApplyTo(User user)
    {
        user.Username = Username;
        user.Email = Email;
        if (!string.IsNullOrWhiteSpace(Password))
        {
            user.Password = Password;
        }
    }
}