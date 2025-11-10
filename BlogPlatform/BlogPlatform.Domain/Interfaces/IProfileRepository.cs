using BlogPlatform.Domain.Entities;

namespace BlogPlatform.Domain.Interfaces
{
    public interface IProfileRepository : IRepository<Profile>
    {
        Task<Profile?> GetByUserIdAsync(int userId);
    }
}