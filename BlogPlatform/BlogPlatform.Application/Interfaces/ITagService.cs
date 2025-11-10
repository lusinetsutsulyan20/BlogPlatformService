using BlogPlatform.Domain.Entities;

namespace BlogPlatform.Application.Interfaces
{
    public interface ITagService
    {
        Task<Tag?> GetByIdAsync(int id);
        Task<Tag?> GetByNameAsync(string name);
        Task<IReadOnlyList<Tag>> GetPopularTagsAsync(int top = 10);
        Task<Tag> CreateAsync(string name);
        Task UpdateAsync(int id, string name);
        Task DeleteAsync(int id);
    }
}