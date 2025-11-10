using BlogPlatform.Domain.Entities;

namespace BlogPlatform.Application.Interfaces
{
    public interface IProfileService
    {
        Task<Profile?> GetByUserIdAsync(int userId);
        Task<Profile> CreateOrUpdateAsync(int userId, Profile entity);
    }
}