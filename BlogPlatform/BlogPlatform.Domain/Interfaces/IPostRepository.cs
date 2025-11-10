using BlogPlatform.Domain.Entities;

namespace BlogPlatform.Domain.Interfaces
{
    public interface IPostRepository : IRepository<Post>
    {
        Task<IReadOnlyList<Post>> GetByUserIdAsync(int userId);
    }
}

