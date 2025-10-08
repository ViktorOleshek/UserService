using FluentResults;
using MediatR;

namespace UserService.Application.Commands.DeleteUser;

public record DeleteUserCommand(int Id) : IRequest<Result>;
