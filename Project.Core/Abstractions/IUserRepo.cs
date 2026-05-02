using Project.Core.Models;

namespace Project.Core.Abstractions;

public interface IUserRepo
{
    Task<IEnumerable<User>> GetAll();
    Task<User> Add(User user);
    Task<User?> GetBuId(Guid id);
}