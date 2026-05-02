using Project.Core.Abstractions;
using Project.Core.DtoModels;
using Project.Core.Models;

namespace Project.Infrastructure.Services;

public class UserService(IUserRepo repo) : IUserService
{
    public async Task<IEnumerable<User>> GetAll()
    {
        return await repo.GetAll();
    }

    public Task<User> Add(UserAddDto dto)
    {
        var user = new User
        {
            Name = dto.Name,
            Age = dto.Age,
            PhoneNumber = dto.PhoneNumber,
            Email = dto.Email
        };
        return repo.Add(user);
    }

    public Task<User?> GetBuId(Guid id)
    {
        return repo.GetBuId(id);
    }
}