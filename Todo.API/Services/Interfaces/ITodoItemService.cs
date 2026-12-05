using Todo.API.DTOs;

namespace Todo.API.Services.Interfaces;

public interface ITodoItemService
{
    Task<IReadOnlyList<TodoItemResponse>> GetAllAsync(int? userId, int? categoryId, CancellationToken cancellationToken);
    Task<TodoItemResponse?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<TodoItemResponse?> CreateAsync(CreateTodoItemRequest request, int userId, CancellationToken cancellationToken);
    Task<TodoItemResponse?> UpdateAsync(int id, UpdateTodoItemRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
