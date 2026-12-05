using Todo.API.DTOs;
using Todo.API.Models;
using Todo.API.Repositories.Interfaces;
using Todo.API.Services.Interfaces;

namespace Todo.API.Services;

public sealed class UserService(IUserRepository repository) : IUserService
{
    public async Task<UserResponse?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        (await repository.GetByIdAsync(id, cancellationToken)) is { } user ? Map(user) : null;

    public async Task<UserResponse?> UpdateAsync(int id, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        var user = await repository.GetByIdAsync(id, cancellationToken);
        if (user is null) return null;

        var email = request.Email.Trim();
        var existing = await repository.GetByEmailAsync(email, cancellationToken);
        if (existing is not null && existing.Id != id) return null;

        user.Name = request.Name.Trim();
        user.Email = email;
        await repository.SaveChangesAsync(cancellationToken);
        return Map(user);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var user = await repository.GetByIdAsync(id, cancellationToken);
        if (user is null) return false;
        repository.Remove(user);
        await repository.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static UserResponse Map(User user) =>
        new(user.Id, user.Name, user.Email, new DateTimeOffset(user.CreatedAt, TimeSpan.Zero));
}
