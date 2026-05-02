using Project.Core.Abstractions;
using Project.Core.DtoModels;
using Project.Core.Models;

namespace Project.Infrastructure.Services;

public class ProfileService(IProfileRepo profileRepo, IUserRepo userRepo) : IProfileService
{
    public async Task<IEnumerable<Profile>> GetAll()
    {
        return await profileRepo.GetAll();
    }

    public async Task<Profile?> Add(ProfileAddDto dto)
    {
        var user = await userRepo.GetBuId(dto.UserId);
        if (user == null)
            return null;

        var profile = new Profile
        {
            Description = dto.Description,
            User = user
        };

        return await profileRepo.Add(profile);
    }
}