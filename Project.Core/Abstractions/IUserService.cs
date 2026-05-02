using Project.Core.DtoModels;
using Project.Core.Models;

namespace Project.Core.Abstractions;

public interface IUserService
{
    Task<IEnumerable<User>> GetAll();
    Task<User> Add(UserAddDto dto);
    Task<User?> GetBuId(Guid id);
    
}