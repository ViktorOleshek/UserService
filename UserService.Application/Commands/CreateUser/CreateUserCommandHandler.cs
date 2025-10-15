using FluentResults;
using MediatR;
using UserService.Domain.Abstraction.Repositories;
using UserService.Domain.Constants.Errors;
using UserService.Domain.Contracts;
using UserService.Domain.Entities;

namespace UserService.Application.Commands.CreateUser;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result<UserDto>>
{
    private readonly IUnitOfWork _uow;

    public CreateUserCommandHandler(IUnitOfWork uow)
    {
        _uow = uow;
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
            Role = request.Role,
            ParentUserId = request.ParentUserId,
        };

        await _uow.Users.AddAsync(user, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        return Result.Ok(Map(user));
    }

    private static UserDto Map(User u) => new(u.Id, u.FullName, u.Email, u.Phone, u.Role, u.ParentUserId);
}
