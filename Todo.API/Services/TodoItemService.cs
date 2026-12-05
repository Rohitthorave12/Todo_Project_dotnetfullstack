using Todo.API.DTOs;
using Todo.API.Models;
using Todo.API.Repositories.Interfaces;
using Todo.API.Services.Interfaces;

namespace Todo.API.Services;

public sealed class TodoItemService(
    ITodoItemRepository todoRepository,
    IUserRepository userRepository,
    ICategoryRepository categoryRepository) : ITodoItemService
{
    public async Task<IReadOnlyList<TodoItemResponse>> GetAllAsync(
        int? userId, int? categoryId, CancellationToken cancellationToken)
    {
        IReadOnlyList<TodoItem> items;
        if (userId.HasValue)
            items = await todoRepository.GetByUserIdAsync(userId.Value, cancellationToken);
        else if (categoryId.HasValue)
            items = await todoRepository.GetByCategoryIdAsync(categoryId.Value, cancellationToken);
        else
            items = await todoRepository.GetAllAsync(cancellationToken);

        return items.Select(Map).ToList();
    }

    public async Task<TodoItemResponse?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        (await todoRepository.GetByIdAsync(id, cancellationToken)) is { } item ? Map(item) : null;

    public async Task<TodoItemResponse?> CreateAsync(
        CreateTodoItemRequest request, int userId, CancellationToken cancellationToken)
    {
        if (!await RelationshipsExistAsync(userId, request.CategoryId, cancellationToken))
            return null;

        var item = new TodoItem
        {
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            Priority = request.Priority,
            DueDate = request.DueDate?.UtcDateTime,
            UserId = userId,
            CategoryId = request.CategoryId
        };
        await todoRepository.AddAsync(item, cancellationToken);
        await todoRepository.SaveChangesAsync(cancellationToken);
        return await GetByIdAsync(item.Id, cancellationToken);
    }

    public async Task<TodoItemResponse?> UpdateAsync(int id, UpdateTodoItemRequest request, CancellationToken cancellationToken)
    {
        var item = await todoRepository.GetByIdAsync(id, cancellationToken);
        if (item is null) return null;
        if (!await RelationshipsExistAsync(item.UserId, request.CategoryId, cancellationToken))
            return null;

        item.Title = request.Title.Trim();
        item.Description = request.Description?.Trim();
        item.IsCompleted = request.IsCompleted;
        item.Priority = request.Priority;
        item.DueDate = request.DueDate?.UtcDateTime;
        item.CategoryId = request.CategoryId;
        await todoRepository.SaveChangesAsync(cancellationToken);
        return await GetByIdAsync(id, cancellationToken);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var item = await todoRepository.GetByIdAsync(id, cancellationToken);
        if (item is null) return false;
        todoRepository.Remove(item);
        await todoRepository.SaveChangesAsync(cancellationToken);
        return true;
    }

    private async Task<bool> RelationshipsExistAsync(int userId, int categoryId, CancellationToken cancellationToken) =>
        await userRepository.GetByIdAsync(userId, cancellationToken) is not null &&
        await categoryRepository.GetByIdAsync(categoryId, cancellationToken) is not null;

    private static TodoItemResponse Map(TodoItem item) =>
        new(item.Id, item.Title, item.Description, item.IsCompleted, item.Priority,
            item.DueDate is { } dueDate ? new DateTimeOffset(dueDate, TimeSpan.Zero) : null,
            new DateTimeOffset(item.CreatedAt, TimeSpan.Zero),
            item.UserId, item.User.Name, item.CategoryId, item.Category.Name);
}
