using MediatR;

using TBSCore.Application.Common;
using TBSCore.Application.Repositories;
using TBSCore.Domain.Common;
using TBSCore.Domain.Entities.Users;
using TBSCore.Domain.Errors;

namespace TBSCore.Application.Authentication.Login;

public sealed class LoginUserCommandHandler(
    IUnitOfWork unitOfWork,
    IJwtTokenProvider jwtTokenGenerator,
    IRefreshTokenGenerator refreshTokenGenerator,
    IPasswordHasher passwordHasher
) : IRequestHandler<LoginUserCommand, Result<AuthResponse>>
{
    public async Task<Result<AuthResponse>> Handle(LoginUserCommand request, CancellationToken ct)
    {
        var user = await unitOfWork.UserRepository.GetAsync(request.Name, ct);
        if (user == null || !passwordHasher.Verify(request.Password, user.PasswordHash))
            return AuthErrors.InvalidCredentials;

        var refreshToken = refreshTokenGenerator.Generate();
        var accessToken = jwtTokenGenerator.GenerateToken(user);

        var refreshTokenEntity = new RefreshToken(user.Id, refreshToken, DateTime.UtcNow.AddDays(30));

        await unitOfWork.RefreshTokenRepository.RemoveTokensAsync(user.Id, ct);

        unitOfWork.RefreshTokenRepository.Add(refreshTokenEntity);
        await unitOfWork.SaveChangesAsync(ct);

        return new AuthResponse(accessToken, refreshToken);
    }
}