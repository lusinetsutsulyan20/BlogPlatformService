using BlogPlatform.Domain.Entities;

namespace BlogPlatform.Application.Interfaces
{
    public interface IPostService
    {
        Task<Post> GetByIdAsync(int id);
        Task<IReadOnlyList<Post>> GetByUserIdAsync(int userId);
        Task<Post> CreateAsync(Post post, int authorId);
        Task UpdateAsync(int id, Post post, int authorId);
        Task DeleteAsync(int id, int authorId);
    }
}