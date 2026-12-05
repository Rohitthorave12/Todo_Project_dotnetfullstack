using Microsoft.EntityFrameworkCore;
using Todo.API.Data;
using Todo.API.Models;
using Todo.API.Repositories.Interfaces;

namespace Todo.API.Repositories;

public sealed class TodoItemRepository(AppDbContext context) : ITodoItemRepository
{
    private IQueryable<TodoItem> ItemsWithRelations => context.TodoItems
        .Include(t => t.User)
        .Include(t => t.Category);

    public async Task<IReadOnlyList<TodoItem>> GetAllAsync(CancellationToken cancellationToken) =>
        await ItemsWithRelations.AsNoTracking().OrderByDescending(t => t.CreatedAt).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<TodoItem>> GetByUserIdAsync(int userId, CancellationToken cancellationToken) =>
        await ItemsWithRelations.AsNoTracking().Where(t => t.UserId == userId)
            .OrderByDescending(t => t.CreatedAt).ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<TodoItem>> GetByCategoryIdAsync(int categoryId, CancellationToken cancellationToken) =>
        await ItemsWithRelations.AsNoTracking().Where(t => t.CategoryId == categoryId)
            .OrderByDescending(t => t.CreatedAt).ToListAsync(cancellationToken);

    public Task<TodoItem?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        ItemsWithRelations.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public Task AddAsync(TodoItem item, CancellationToken cancellationToken) =>
        context.TodoItems.AddAsync(item, cancellationToken).AsTask();

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        context.SaveChangesAsync(cancellationToken);

    public void Remove(TodoItem item) => context.TodoItems.Remove(item);
}
