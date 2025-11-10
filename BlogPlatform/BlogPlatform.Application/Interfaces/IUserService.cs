    using BlogPlatform.Domain.Entities;

namespace BlogPlatform.Application.Interfaces
{
    public interface IUserService 
    {
        Task<User> GetByIdAsync(int id);
        Task CreateAsync(User entity);
        Task UpdateAsync(User entity, int id);
        Task DeleteAsync(User entity);

    }
}
