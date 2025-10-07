using MediatR;
using UserService.Domain.Abstraction.Repositories;

namespace UserService.Application.Commands.DeleteUser;

public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand>
{
    private readonly IUnitOfWork _uow;

    public DeleteUserCommandHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task Handle(DeleteUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _uow.Users.GetByIdAsync(request.Id, cancellationToken) 
            ?? throw new KeyNotFoundException($"User with id {request.Id} not found");

        _uow.Users.Remove(user);
        await _uow.SaveChangesAsync(cancellationToken);
    }
}
