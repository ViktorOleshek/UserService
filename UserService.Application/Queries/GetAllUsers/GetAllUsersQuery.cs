using FluentResults;
using MediatR;
using UserService.Domain.Contracts;

namespace UserService.Application.Queries.GetAllUsers;

public record GetAllUsersQuery : IRequest<Result<List<UserDto>>>;
