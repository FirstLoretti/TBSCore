using MediatR;

using TBSCore.Domain.Common;

namespace TBSCore.Application.Authentication.Refresh;

public sealed record RefreshTokensCommand(string AccessToken, string RefreshToken) : IRequest<Result<AuthResponse>>
{
    public override string ToString() => "RefreshTokensCommand { Tokens = [REDACTED] }";
}