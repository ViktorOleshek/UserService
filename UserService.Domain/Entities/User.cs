namespace UserService.Domain.Entities;

public class User : BaseEntity<int>
{
    public string FullName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Phone { get; set; } = default!;
    public string Role { get; set; } = default!; // Admin/Teacher/Student/Parent
    public int? ParentUserId { get; set; }
}


