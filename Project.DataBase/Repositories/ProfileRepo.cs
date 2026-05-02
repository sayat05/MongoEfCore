using Microsoft.EntityFrameworkCore;
using Project.Core.Abstractions;
using Project.Core.Models;
using Project.DataBase.Database;
using Project.DataBase.MongoModels;

namespace Project.DataBase.Repositories;

public class ProfileRepo(MyAppContext context) : IProfileRepo
{
    public async Task<IEnumerable<Profile>> GetAll()
    {
        var profiles = await context.Profiles.AsNoTracking().ToListAsync();
        var userIds = profiles.Select(p => p.UserId).Distinct().ToList();
        
        var users = await context.Users
            .AsNoTracking()
            .Where(u => userIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id);
        
        var result = new List<Profile>();
        foreach (var p in profiles)
        {
            if (users.TryGetValue(p.UserId, out var userMongo))
            {
                result.Add(new Profile
                {
                    Id = p.Id,
                    Description = p.Description,
                    User = new User
                    {
                        Id = userMongo.Id,
                        Name = userMongo.Name,
                        Age = userMongo.Age,
                        Email = userMongo.Email
                    }
                });
            }
        }

        return result;
    }

    public async Task<Profile> Add(Profile profile)
    {
        var profileMongo = new ProfileMongo
        {
            Id = profile.Id, 
            UserId = profile.User.Id,
            Description = profile.Description
        };

        await context.Profiles.AddAsync(profileMongo);
        await context.SaveChangesAsync();

        return profile;
    }
}