using BlogPlatform.Domain.Entities;

namespace BlogPlatform.Domain.Interfaces
{
    public interface ITagRepository : IRepository<Tag>
    {
        Task<Tag?> GetByNameAsync(string name, CancellationToken ct = default);
        Task<IReadOnlyList<Tag>> GetPopularTagsAsync(int top = 10);
    }
}
