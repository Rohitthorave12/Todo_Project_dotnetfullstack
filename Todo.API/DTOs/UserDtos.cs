using System.ComponentModel.DataAnnotations;

namespace Todo.API.DTOs;

/// <summary>Payload for creating a user.</summary>
public sealed record CreateUserRequest
{
    [Required, MaxLength(100)]
    public required string Name { get; init; }

    [Required, EmailAddress, MaxLength(200)]
    public required string Email { get; init; }

    [Required, MinLength(12), MaxLength(128)]
    public required string Password { get; init; }
}

public sealed record LoginRequest
{
    [Required, EmailAddress, MaxLength(200)]
    public required string Email { get; init; }

    [Required, MaxLength(128)]
    public required string Password { get; init; }
}

public sealed record AuthResponse(string Token, UserResponse User);

/// <summary>Payload for updating a user.</summary>
public sealed record UpdateUserRequest
{
    [Required, MaxLength(100)]
    public required string Name { get; init; }

    [Required, EmailAddress, MaxLength(200)]
    public required string Email { get; init; }
}

/// <summary>Represents a user returned by the API.</summary>
public sealed record UserResponse(
    int Id,
    string Name,
    string Email,
    DateTimeOffset CreatedAt);
