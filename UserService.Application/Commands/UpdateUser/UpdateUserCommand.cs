using FluentResults;
using MediatR;
using UserService.Domain.Contracts;

namespace UserService.Application.Commands.UpdateUser;

public record UpdateUserCommand(int Id, string FullName, string Phone, string Role, int? ParentUserId)
    : IRequest<Result<UserDto>>;
