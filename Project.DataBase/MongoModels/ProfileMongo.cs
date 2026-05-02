namespace Project.DataBase.MongoModels;

public class ProfileMongo
{
    public Guid Id { get; init; }
    public Guid UserId { get; set; }
    public string? Description { get; set; }
}
