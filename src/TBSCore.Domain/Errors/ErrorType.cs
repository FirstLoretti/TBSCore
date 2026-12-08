namespace TBSCore.Domain.Errors;

public enum ErrorType
{
    Unauthorized = 401,
    NotFound = 404,
    Conflict = 409,
    BusinessRule = 422
}