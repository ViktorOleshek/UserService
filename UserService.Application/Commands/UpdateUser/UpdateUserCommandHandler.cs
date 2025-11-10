using FluentResults;
using MediatR;
using UserService.Domain.Abstraction.Repositories;
using UserService.Domain.Abstraction.Services;
using UserService.Domain.Constants.Errors;
using UserService.Domain.Contracts;
using UserService.Domain.Entities;

namespace UserService.Application.Commands.UpdateUser;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Result<UserDto>>
{
    private readonly IUnitOfWork _uow;
    private readonly IAuthGrpcClient _authGrpcClient;

    public UpdateUserCommandHandler(IUnitOfWork uow, IAuthGrpcClient authGrpcClient)
    {
        _uow = uow;
        _authGrpcClient = authGrpcClient;
    }

    public async Task<Result<UserDto>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _uow.Users.GetByIdAsync(request.Id, cancellationToken);
        if (user is null)
            return Result.Fail(UserError.NotFound(request.Id));

        user.FullName = request.FullName;
        user.Phone = request.Phone;
        user.ParentUserId = request.ParentUserId;

        _uow.Users.Update(user);
        await _uow.SaveChangesAsync(cancellationToken);

        // Sync with AuthService via gRPC
        await _authGrpcClient.UpdateUserAsync(user.Id, request.Login, request.Password, request.Role, cancellationToken);

        // Get updated info from AuthService
        var (login, role) = await _authGrpcClient.GetUserInfoAsync(user.Id, cancellationToken);

        return Result.Ok(new UserDto(
            user.Id,
            user.FullName,
            user.Email,
            user.Phone,
            user.ParentUserId,
            role,
            login));
    }
}
