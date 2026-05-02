namespace Project.Core.DtoModels;

public class UserAddDto
{
    public string? Name { get; set; }
    public int Age { get; set; }
    public required string Email { get; init; }
}