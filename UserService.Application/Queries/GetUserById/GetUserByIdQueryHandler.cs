using FluentResults;
using MediatR;
using UserService.Domain.Abstraction.Repositories;
using UserService.Domain.Constants.Errors;
using UserService.Domain.Contracts;

namespace UserService.Application.Queries.GetUserById;

public class GetUserByIdQueryHandler : IRequestHandler<GetUserByIdQuery, Result<UserDto>>
{
    private readonly IUnitOfWork _uow;

    public GetUserByIdQueryHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<Result<UserDto>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
    {
        var user = await _uow.Users.GetByIdAsync(request.Id, cancellationToken);
        if (user is null)
            return Result.Fail(UserError.NotFound(request.Id));

        return Result.Ok(Map(user));
    }

    private static UserDto Map(UserService.Domain.Entities.User u) =>
        new(u.Id, u.FullName, u.Email, u.Phone, u.Role, u.ParentUserId);
}
