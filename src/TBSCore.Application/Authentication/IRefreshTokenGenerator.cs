namespace TBSCore.Application.Authentication;

public interface IRefreshTokenGenerator
{
    string Generate();
}