using FluentResults;
using MediatR;
using UserService.Domain.Abstraction.Repositories;
using UserService.Domain.Abstraction.Services;
using UserService.Domain.Contracts;

namespace UserService.Application.Queries.GetAllUsers;

public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, Result<List<UserDto>>>
{
    private readonly IUnitOfWork _uow;
    private readonly IAuthGrpcClient _authGrpcClient;

    public GetAllUsersQueryHandler(IUnitOfWork uow, IAuthGrpcClient authGrpcClient)
    {
        _uow = uow;
        _authGrpcClient = authGrpcClient;
    }

    public async Task<Result<List<UserDto>>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await _uow.Users.GetAllAsync(cancellationToken);
        var userDtos = new List<UserDto>();

        foreach (var user in users)
        {
            var (login, role) = await _authGrpcClient.GetUserInfoAsync(user.Id, cancellationToken);
            userDtos.Add(new UserDto(user.Id, user.FullName, user.Email, user.Phone, user.ParentUserId, role, login));
        }

        return Result.Ok(userDtos);
    }
}
