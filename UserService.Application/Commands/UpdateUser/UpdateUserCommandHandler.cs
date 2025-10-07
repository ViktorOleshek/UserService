using MediatR;
using UserService.Domain.Abstraction.Repositories;
using UserService.Domain.Contracts;

namespace UserService.Application.Commands.UpdateUser;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserDto>
{
    private readonly IUnitOfWork _uow;

    public UpdateUserCommandHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _uow.Users.GetByIdAsync(request.Id, cancellationToken) 
            ?? throw new KeyNotFoundException($"User with id {request.Id} not found");

        user.FullName = request.FullName;
        user.Phone = request.Phone;
        user.Role = request.Role;
        user.ParentUserId = request.ParentUserId;

        _uow.Users.Update(user);
        await _uow.SaveChangesAsync(cancellationToken);

        return Map(user);
    }

    private static UserDto Map(UserService.Domain.Entities.User u) => 
        new(u.Id, u.FullName, u.Email, u.Phone, u.Role, u.ParentUserId);
}
