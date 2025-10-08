using FluentResults;

namespace UserService.Domain.Constants.Errors;

public static class UserError
{
    public static Error NotFound(int id) => new Error(ResponseMessages.UserNotFound).WithMetadata("userId", id);
    public static Error EmailAlreadyExists(string email) => new Error(ResponseMessages.EmailAlreadyExists).WithMetadata("email", email);
}


