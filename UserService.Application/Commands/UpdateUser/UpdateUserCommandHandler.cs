using FluentResults;
using MediatR;
using UserService.Domain.Abstraction.Repositories;
using UserService.Domain.Constants.Errors;
using UserService.Domain.Contracts;
using UserService.Domain.Entities;

namespace UserService.Application.Commands.UpdateUser;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, Result<UserDto>>
{
    private readonly IUnitOfWork _uow;

    public UpdateUserCommandHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<Result<UserDto>> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _uow.Users.GetByIdAsync(request.Id, cancellationToken);
        if (user is null)
            return Result.Fail(UserError.NotFound(request.Id));

        user.FullName = request.FullName;
        user.Phone = request.Phone;
        user.Role = request.Role;
        user.ParentUserId = request.ParentUserId;

        _uow.Users.Update(user);
        await _uow.SaveChangesAsync(cancellationToken);

        return Result.Ok(Map(user));
    }

    private static UserDto Map(User u) =>
        new(
            u.Id,
            u.FullName,
            u.Email,
            u.Phone,
            u.Role,
            u.ParentUserId);
}
