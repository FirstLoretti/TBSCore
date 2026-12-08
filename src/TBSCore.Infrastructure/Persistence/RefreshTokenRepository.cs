using Microsoft.EntityFrameworkCore;

using TBSCore.Application.Repositories;
using TBSCore.Domain.Entities.Users;
using TBSCore.Infrastructure.Common;

namespace TBSCore.Infrastructure.Persistence;

public sealed class RefreshTokenRepository(AppDbContext context) : IRefreshTokenRepository
{
    public void Add(RefreshToken token) => context.RefreshTokens.Add(token);

    public async Task RemoveTokensAsync(UserId userId, CancellationToken ct) =>
        await context.RefreshTokens
            .Where(t => t.UserId == userId)
            .ExecuteDeleteAsync(ct);

    public async Task<RefreshToken?> GetAsync(string token, CancellationToken ct, bool isTracking = true) =>
        await context.RefreshTokens
            .WithTracking(isTracking)
            .FirstOrDefaultAsync(t => t.Token == token, ct);
}