using MediatR;

using TBSCore.Domain.Common;

namespace TBSCore.Application.Authentication.Register;

public sealed record RegisterUserCommand(string Name, string Password) : IRequest<Result<AuthResponse>>
{
    public override string ToString() => $"RegisterUserCommand {{ Name = {Name}, Password = [REDACTED] }}";
}