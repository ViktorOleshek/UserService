using FluentResults;
using MediatR;
using UserService.Domain.Contracts;

namespace UserService.Application.Commands.CreateUser;

public record CreateUserCommand(string FullName, string Email, string Login, string Password, string Phone, string Role, int? ParentUserId)
    : IRequest<Result<UserDto>>;
