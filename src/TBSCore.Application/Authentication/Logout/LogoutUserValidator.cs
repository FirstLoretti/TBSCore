using FluentValidation;

namespace TBSCore.Application.Authentication.Logout;

public sealed class LogoutUserValidator : AbstractValidator<LogoutUserCommand>
{
    public LogoutUserValidator()
    {
        RuleFor(c => c.UserId).NotEmpty();
    }
}