using FluentResults;
using MediatR;
using UserService.Domain.Contracts;

namespace UserService.Application.Queries.GetUserById;

public record GetUserByIdQuery(int Id) : IRequest<Result<UserDto>>;
