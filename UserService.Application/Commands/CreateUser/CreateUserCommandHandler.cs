using MediatR;
using UserService.Domain.Abstraction.Repositories;
using UserService.Domain.Contracts;
using UserService.Domain.Entities;

namespace UserService.Application.Commands.CreateUser;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserDto>
{
    private readonly IUnitOfWork _uow;

    public CreateUserCommandHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        if (await _uow.Users.EmailExistsAsync(request.Email, cancellationToken))
            throw new InvalidOperationException("Email already exists");

        var user = new User
        {
            FullName = request.FullName,
            Email = request.Email,
            Phone = request.Phone,
            Role = request.Role,
            ParentUserId = request.ParentUserId
        };

        await _uow.Users.AddAsync(user, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);

        return Map(user);
    }

    private static UserDto Map(User u) => new(u.Id, u.FullName, u.Email, u.Phone, u.Role, u.ParentUserId);
}
