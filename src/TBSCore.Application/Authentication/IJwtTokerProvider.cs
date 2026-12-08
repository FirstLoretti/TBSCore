using TBSCore.Domain.Common;
using TBSCore.Domain.Entities.Users;

namespace TBSCore.Application.Authentication;

public interface IJwtTokenProvider
{
    string GenerateToken(User user);

    Result<UserId> ValidateExpiredToken(string token);
}