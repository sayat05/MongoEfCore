namespace Project.Core.DtoModels;

public class ProfileAddDto
{
    public Guid UserId { get; init; }
    public string? Description { get; set; }
}