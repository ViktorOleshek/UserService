namespace UserService.Domain.Contracts;

public record CreateUserRequest(string FullName, string Email, string Phone, string Role, int? ParentUserId);
public record UpdateUserRequest(string FullName, string Phone, string Role, int? ParentUserId);
public record UserDto(int Id, string FullName, string Email, string Phone, string Role, int? ParentUserId);


