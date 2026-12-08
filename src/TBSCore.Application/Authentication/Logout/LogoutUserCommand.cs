using MediatR;

using TBSCore.Domain.Entities.Users;

namespace TBSCore.Application.Authentication.Logout;

public sealed record LogoutUserCommand(UserId UserId) : IRequest;