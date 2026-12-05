using Todo.API.DTOs;
using Todo.API.Models;
using Todo.API.Repositories.Interfaces;
using Todo.API.Services.Interfaces;

namespace Todo.API.Services;

public sealed class CategoryService(ICategoryRepository repository) : ICategoryService
{
    public async Task<IReadOnlyList<CategoryResponse>> GetAllAsync(CancellationToken cancellationToken) =>
        (await repository.GetAllAsync(cancellationToken)).Select(Map).ToList();

    public async Task<CategoryResponse?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        (await repository.GetByIdAsync(id, cancellationToken)) is { } category ? Map(category) : null;

    public async Task<CategoryResponse> CreateAsync(CreateCategoryRequest request, CancellationToken cancellationToken)
    {
        var category = new Category { Name = request.Name.Trim() };
        await repository.AddAsync(category, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);
        return Map(category);
    }

    public async Task<CategoryResponse?> UpdateAsync(int id, UpdateCategoryRequest request, CancellationToken cancellationToken)
    {
        var category = await repository.GetByIdAsync(id, cancellationToken);
        if (category is null) return null;
        category.Name = request.Name.Trim();
        await repository.SaveChangesAsync(cancellationToken);
        return Map(category);
    }

    public async Task<bool?> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var category = await repository.GetByIdAsync(id, cancellationToken);
        if (category is null) return false;
        if (await repository.HasTodoItemsAsync(id, cancellationToken)) return null;
        repository.Remove(category);
        await repository.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static CategoryResponse Map(Category category) => new(category.Id, category.Name);
}
