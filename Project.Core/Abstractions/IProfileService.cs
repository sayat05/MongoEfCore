using Project.Core.DtoModels;
using Project.Core.Models;

namespace Project.Core.Abstractions;

public interface IProfileService
{
    Task<IEnumerable<Profile>> GetAll();
    Task<Profile?> Add(ProfileAddDto dto);
}