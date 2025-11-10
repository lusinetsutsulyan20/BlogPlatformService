using BlogPlatform.Domain.Entities;

namespace BlogPlatform.Application.Interfaces
{
    public interface ICommentService
    {
        Task<Comment> GetByIdAsync(int id);
        Task<IReadOnlyList<Comment>> GetByPostIdAsync(int postId);
        Task<Comment> CreateAsync(Comment comment, int authorId);
        Task UpdateAsync(int id, Comment comment, int authorId);
        Task DeleteAsync(int id, int authorId);
    }
}