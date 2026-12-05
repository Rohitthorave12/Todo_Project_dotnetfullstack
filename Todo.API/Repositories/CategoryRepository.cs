using Microsoft.EntityFrameworkCore;
using Todo.API.Data;
using Todo.API.Models;
using Todo.API.Repositories.Interfaces;

namespace Todo.API.Repositories;

public sealed class CategoryRepository(AppDbContext context) : ICategoryRepository
{
    public async Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken) =>
        await context.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync(cancellationToken);

    public Task<Category?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        context.Categories.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public Task<bool> HasTodoItemsAsync(int id, CancellationToken cancellationToken) =>
        context.TodoItems.AnyAsync(t => t.CategoryId == id, cancellationToken);

    public Task AddAsync(Category category, CancellationToken cancellationToken) =>
        context.Categories.AddAsync(category, cancellationToken).AsTask();

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        context.SaveChangesAsync(cancellationToken);

    public void Remove(Category category) => context.Categories.Remove(category);
}
