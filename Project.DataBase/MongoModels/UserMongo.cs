namespace Project.DataBase.MongoModels;

public class UserMongo
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public int Age { get; set; }
    public string? PhoneNumber { get; set; }
    public required string Email { get; init; }
}
