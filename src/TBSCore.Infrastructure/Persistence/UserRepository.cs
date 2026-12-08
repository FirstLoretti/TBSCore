using Microsoft.EntityFrameworkCore;

using TBSCore.Application.Repositories;
using TBSCore.Domain.Entities.Users;
using TBSCore.Infrastructure.Common;

namespace TBSCore.Infrastructure.Persistence;

public sealed class UserRepository(AppDbContext context) : IUserRepository
{
    public void Add(User user) => context.Users.Add(user);

    public async Task<bool> ExistAsync(string name, CancellationToken ct) =>
        await context.Users.AnyAsync(u => u.Name == name, ct);

    public async Task<User?> GetAsync(string name, CancellationToken ct, bool isTracking = true) =>
        await context.Users
            .WithTracking(isTracking)
            .FirstOrDefaultAsync(u => u.Name == name, ct);

    public async Task<User?> GetAsync(UserId id, CancellationToken ct, bool isTracking = true) =>
        await context.Users
            .WithTracking(isTracking)
            .FirstOrDefaultAsync(u => u.Id == id);
}