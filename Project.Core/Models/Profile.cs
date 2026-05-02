namespace Project.Core.Models;

public class Profile
{
    public Guid Id { get; init; }
    public required User User { get; init; }
    public string? Description { get; set; }
}