using Todo.API.Models;

namespace Todo.API.Repositories.Interfaces;

public interface ITodoItemRepository
{
    Task<IReadOnlyList<TodoItem>> GetAllAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<TodoItem>> GetByUserIdAsync(int userId, CancellationToken cancellationToken);
    Task<IReadOnlyList<TodoItem>> GetByCategoryIdAsync(int categoryId, CancellationToken cancellationToken);
    Task<TodoItem?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task AddAsync(TodoItem item, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
    void Remove(TodoItem item);
}
