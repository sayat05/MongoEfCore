using Project.Core.Models;

namespace Project.Core.Abstractions;

public interface IProfileRepo
{
    Task<IEnumerable<Profile>> GetAll();
    Task<Profile> Add(Profile profile);
}