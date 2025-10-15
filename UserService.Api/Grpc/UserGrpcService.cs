using Grpc.Core;
using MediatR;
using Shared.Protos.User;
using UserService.Application.Queries.GetUserById;

namespace UserService.Api.Grpc;

public class UserGrpcService : Shared.Protos.User.UserService.UserServiceBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<UserGrpcService> _logger;

    public UserGrpcService(IMediator mediator, ILogger<UserGrpcService> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public override async Task<UserResponse> GetUserById(GetUserByIdRequest request, ServerCallContext context)
    {
        _logger.LogInformation("GetUserById called for userId: {UserId}", request.UserId);

        var query = new GetUserByIdQuery(request.UserId);
        var result = await _mediator.Send(query, context.CancellationToken);

        if (result.IsFailed)
        {
            _logger.LogWarning("User not found: {UserId}", request.UserId);
            throw new RpcException(new Status(StatusCode.NotFound, $"User with ID {request.UserId} not found"));
        }

        var user = result.Value;
        var response = new UserResponse
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Phone = user.Phone,
            Role = user.Role,
        };

        if (user.ParentUserId.HasValue)
        {
            response.ParentUserId = user.ParentUserId.Value;
        }

        return response;
    }

    public override async Task<GetUsersByIdsResponse> GetUsersByIds(GetUsersByIdsRequest request, ServerCallContext context)
    {
        _logger.LogInformation("GetUsersByIds called for {Count} users", request.UserIds.Count);

        var response = new GetUsersByIdsResponse();

        foreach (var userId in request.UserIds)
        {
            var query = new GetUserByIdQuery(userId);
            var result = await _mediator.Send(query, context.CancellationToken);

            if (result.IsSuccess)
            {
                var user = result.Value;
                var userResponse = new UserResponse
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    Email = user.Email,
                    Phone = user.Phone,
                    Role = user.Role,
                };

                if (user.ParentUserId.HasValue)
                {
                    userResponse.ParentUserId = user.ParentUserId.Value;
                }

                response.Users.Add(userResponse);
            }
            else
            {
                _logger.LogWarning("User not found: {UserId}", userId);
            }
        }

        return response;
    }

    public override async Task<GetUserDisplayNamesResponse> GetUserDisplayNames(GetUserDisplayNamesRequest request, ServerCallContext context)
    {
        _logger.LogInformation("GetUserDisplayNames called for {Count} users", request.UserIds.Count);

        var response = new GetUserDisplayNamesResponse();

        foreach (var userId in request.UserIds)
        {
            var query = new GetUserByIdQuery(userId);
            var result = await _mediator.Send(query, context.CancellationToken);

            if (result.IsSuccess)
            {
                var user = result.Value;
                response.UserDisplayNames.Add(new UserDisplayName
                {
                    UserId = user.Id,
                    DisplayName = user.FullName,
                });
            }
            else
            {
                _logger.LogWarning("User not found: {UserId}", userId);
            }
        }

        return response;
    }
}

