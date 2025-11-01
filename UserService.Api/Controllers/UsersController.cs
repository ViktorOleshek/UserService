using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserService.Application.Commands.CreateUser;
using UserService.Application.Commands.DeleteUser;
using UserService.Application.Commands.UpdateUser;
using UserService.Application.Queries.GetAllUsers;
using UserService.Application.Queries.GetUserById;
using UserService.Domain.Contracts;
using System.ComponentModel.DataAnnotations;

namespace UserService.Api.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;
    public UsersController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    [Authorize]
    public async Task<ActionResult<List<UserDto>>> GetAll(CancellationToken ct)
    {
        var query = new GetAllUsersQuery();
        var result = await _mediator.Send(query, ct);
        if (result.IsFailed)
        {
            return BadRequest(result.Errors.First().Message);
        }
        return Ok(result.Value);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<UserDto>> Create([FromBody] CreateUserRequest request, CancellationToken ct)
    {
        var command = new CreateUserCommand(request.FullName, request.Email, request.Login, request.Password, request.Phone, request.Role, request.ParentUserId);
        var result = await _mediator.Send(command, ct);
        if (result.IsFailed)
        {
            var hasEmail = result.Errors.Any(e => e.Metadata.ContainsKey("email"));
            if (hasEmail) return Conflict(result.Errors.First().Message);
            return BadRequest(result.Errors.First().Message);
        }
        var created = result.Value;
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpGet("{id:int}")]
    [Authorize]
    public async Task<ActionResult<UserDto>> GetById([FromRoute] int id, CancellationToken ct)
    {
        var query = new GetUserByIdQuery(id);
        var result = await _mediator.Send(query, ct);
        if (result.IsFailed)
        {
            return NotFound(result.Errors.First().Message);
        }
        return Ok(result.Value);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<UserDto>> Update([FromRoute] int id, [FromBody] UpdateUserRequest request, CancellationToken ct)
    {
        var command = new UpdateUserCommand(id, request.FullName, request.Email, request.Login, request.Password, request.Phone, request.Role, request.ParentUserId);
        var result = await _mediator.Send(command, ct);
        if (result.IsFailed)
        {
            var notFound = result.Errors.Any(e => e.Metadata.ContainsKey("userId"));
            if (notFound) return NotFound(result.Errors.First().Message);
            return BadRequest(result.Errors.First().Message);
        }
        return Ok(result.Value);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken ct)
    {
        var command = new DeleteUserCommand(id);
        var result = await _mediator.Send(command, ct);
        if (result.IsFailed)
        {
            var notFound = result.Errors.Any(e => e.Metadata.ContainsKey("userId"));
            if (notFound) return NotFound(result.Errors.First().Message);
            return BadRequest(result.Errors.First().Message);
        }
        return NoContent();
    }

    [HttpPost("by-ids")]
    [Authorize]
    public async Task<ActionResult<List<UserDto>>> GetByIds([FromBody] GetUsersByIdsRequest request, CancellationToken ct)
    {
        var users = new List<UserDto>();
        foreach (var userId in request.Ids)
        {
            var query = new GetUserByIdQuery(userId);
            var result = await _mediator.Send(query, ct);
            if (result.IsSuccess)
            {
                users.Add(result.Value);
            }
        }
        return Ok(users);
    }
}

public record GetUsersByIdsRequest([Required] List<int> Ids);
