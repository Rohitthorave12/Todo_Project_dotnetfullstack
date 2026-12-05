using System.ComponentModel.DataAnnotations;
using Todo.API.Models;

namespace Todo.API.DTOs;

/// <summary>Payload for creating a todo item.</summary>
public sealed record CreateTodoItemRequest
{
    [Required, MaxLength(200)]
    public required string Title { get; init; }

    [MaxLength(2000)]
    public string? Description { get; init; }

    public Priority Priority { get; init; } = Priority.Medium;
    public DateTimeOffset? DueDate { get; init; }
    public required int CategoryId { get; init; }
}

/// <summary>Payload for updating a todo item.</summary>
public sealed record UpdateTodoItemRequest
{
    [Required, MaxLength(200)]
    public required string Title { get; init; }

    [MaxLength(2000)]
    public string? Description { get; init; }

    public bool IsCompleted { get; init; }
    public Priority Priority { get; init; } = Priority.Medium;
    public DateTimeOffset? DueDate { get; init; }
    public required int CategoryId { get; init; }
}

/// <summary>Represents a todo item returned by the API.</summary>
public sealed record TodoItemResponse(
    int Id,
    string Title,
    string? Description,
    bool IsCompleted,
    Priority Priority,
    DateTimeOffset? DueDate,
    DateTimeOffset CreatedAt,
    int UserId,
    string UserName,
    int CategoryId,
    string CategoryName);
