namespace Project.Core.Models;

public class User
{
    public Guid Id { get; init; }
    public string? Name { get; set; }
    public int Age { get; set; }
    public string? PhoneNumber { get; set; }
    public required string Email { get; init; }
}