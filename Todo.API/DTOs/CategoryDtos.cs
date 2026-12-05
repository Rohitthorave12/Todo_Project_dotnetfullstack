using System.ComponentModel.DataAnnotations;

namespace Todo.API.DTOs;

/// <summary>Payload for creating a category.</summary>
public sealed record CreateCategoryRequest
{
    [Required, MaxLength(100)]
    public required string Name { get; init; }
}

/// <summary>Payload for updating a category.</summary>
public sealed record UpdateCategoryRequest
{
    [Required, MaxLength(100)]
    public required string Name { get; init; }
}

/// <summary>Represents a category returned by the API.</summary>
public sealed record CategoryResponse(int Id, string Name);
