using Microsoft.EntityFrameworkCore;
using Project.Core.Abstractions;
using Project.Core.Models;
using Project.DataBase.Database;
using Project.DataBase.MongoModels;

namespace Project.DataBase.Repositories;

public class UserRepository(MyAppContext context) : IUserRepo
{
    public async Task<IEnumerable<User>> GetAll()
    {
        return (await context.Users.AsNoTracking().ToListAsync()).Select(u => new User
        {
            Id = u.Id,
            Name = u.Name,
            Age = u.Age,
            PhoneNumber = u.PhoneNumber,
            Email = u.Email
        });
    }

    public async Task<User> Add(User user)
    {
        var userMongo = new UserMongo
        {
            Name = user.Name,
            Age = user.Age,
            PhoneNumber = user.PhoneNumber,
            Email = user.Email
        };
        var entity = (await context.Users.AddAsync(userMongo)).Entity;
        await context.SaveChangesAsync();

        return new User
        {
            Id = entity.Id,
            Name = entity.Name,
            Age = entity.Age,
            PhoneNumber = entity.PhoneNumber,
            Email = entity.Email
        };
    }

    public async Task<User?> GetBuId(Guid id)
    {
        var userMongo = await context.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
        if (userMongo == null)
            return null;

        return new User
        {
            Id = userMongo.Id,
            Name = userMongo.Name,
            Age = userMongo.Age,
            PhoneNumber = userMongo.PhoneNumber,
            Email = userMongo.Email
        };
    }
}