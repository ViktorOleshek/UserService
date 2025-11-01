using FluentResults;
using MediatR;
using UserService.Domain.Abstraction.Repositories;
using UserService.Domain.Abstraction.Services;
using UserService.Domain.Constants.Errors;
using UserService.Domain.Contracts;
using UserService.Domain.Entities;

namespace UserService.Application.Commands.CreateUser;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result<UserDto>>
{
    private readonly IUnitOfWork _uow;
    private readonly IAuthGrpcClient _authGrpcClient;

    public CreateUserCommandHandler(IUnitOfWork uow, IAuthGrpcClient authGrpcClient)
    {
        _uow = uow;
        _authGrpcClient = authGrpcClient;
    }

    public async Task<Result<UserDto>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        if (await _uow.Users.EmailExistsAsync(request.Email, cancellationToken))
            return Result.Fail(UserError.EmailAlreadyExists(request.Email));

        var user = new User
        {
            FullName = request.FullName,
            Email = request.Email,
            Phone = request.Phone,
            ParentUserId = request.ParentUserId,
        };

        await _uow.Users.AddAsync(user, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        // Sync with AuthService via gRPC
        await _authGrpcClient.CreateUserAsync(user.Id, request.Login, request.Password, request.Role, cancellationToken);

        return Result.Ok(Map(user));
    }

    private static UserDto Map(User u) => new(u.Id, u.FullName, u.Email, u.Phone, u.ParentUserId);
}
