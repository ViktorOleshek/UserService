using FluentResults;
using MediatR;
using UserService.Domain.Abstraction.Repositories;
using UserService.Domain.Abstraction.Services;
using UserService.Domain.Constants.Errors;

namespace UserService.Application.Commands.DeleteUser;

public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, Result>
{
    private readonly IUnitOfWork _uow;
    private readonly IAuthServiceClient _authServiceClient;

    public DeleteUserCommandHandler(IUnitOfWork uow, IAuthServiceClient authServiceClient)
    {
        _uow = uow;
        _authServiceClient = authServiceClient;
    }

    public async Task<Result> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _uow.Users.GetByIdAsync(request.Id, cancellationToken);
        if (user is null)
            return Result.Fail(UserError.NotFound(request.Id));

        _uow.Users.Remove(user);
        await _uow.SaveChangesAsync(cancellationToken);

        // Sync with AuthService
        await _authServiceClient.DeleteUserAsync(user.Id, cancellationToken);

        return Result.Ok();
    }
}
