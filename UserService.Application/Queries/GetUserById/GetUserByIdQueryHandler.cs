using MediatR;
using UserService.Domain.Abstraction.Repositories;
using UserService.Domain.Contracts;

namespace UserService.Application.Queries.GetUserById;

public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, UserDto?>
{
    private readonly IUnitOfWork _uow;

    public GetUserByIdQueryHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<UserDto?> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await _uow.Users.GetByIdAsync(request.Id, cancellationToken);
        return user is null ? null : Map(user);
    }

    private static UserDto Map(UserService.Domain.Entities.User u) => 
        new(u.Id, u.FullName, u.Email, u.Phone, u.Role, u.ParentUserId);
}
