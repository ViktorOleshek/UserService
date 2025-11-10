namespace UserService.Domain.Contracts;

public record CreateUserRequest(string FullName, string Email, string Login, string Password, string Phone, string Role, int? ParentUserId);
public record UpdateUserRequest(string FullName, string Email, string Login, string Password, string Phone, string Role, int? ParentUserId);
public record UserDto(int Id, string FullName, string Email, string Phone, int? ParentUserId, string? Role = null, string? Login = null);


