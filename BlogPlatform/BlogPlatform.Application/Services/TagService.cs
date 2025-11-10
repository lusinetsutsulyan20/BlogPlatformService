using BlogPlatform.Application.Interfaces;
using BlogPlatform.Domain.Entities;
using BlogPlatform.Domain.Interfaces;

namespace BlogPlatform.Application.Services
{
    public class TagService : ITagService
    {
        private readonly ITagRepository _tagRepository;

        public TagService(ITagRepository tagRepository)
        {
            _tagRepository = tagRepository;
        }

        public async Task<Tag?> GetByIdAsync(int id)
            => await _tagRepository.GetByIdAsync(id);

        public async Task<Tag?> GetByNameAsync(string name)
            => await _tagRepository.GetByNameAsync(name);

        public async Task<IReadOnlyList<Tag>> GetPopularTagsAsync(int top = 10)
            => await _tagRepository.GetPopularTagsAsync(top);

        public async Task<Tag> CreateAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Tag name is required.");

            name = name.Trim().ToLowerInvariant();

            var existing = await _tagRepository.GetByNameAsync(name);
            if (existing != null)
                return existing; 

            var tag = new Tag { Name = name };
            await _tagRepository.CreateAsync(tag);
            return tag;
        }

        public async Task UpdateAsync(int id, string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Tag name is required.");

            name = name.Trim().ToLowerInvariant();

            var tag = await _tagRepository.GetByIdAsync(id)
                      ?? throw new KeyNotFoundException($"Tag with id {id} not found.");

            if (tag.Name == name) return;

            var duplicate = await _tagRepository.GetByNameAsync(name);
            if (duplicate != null && duplicate.Id != id)
                throw new InvalidOperationException($"Tag '{name}' already exists.");

            tag.Name = name;
            await _tagRepository.UpdateAsync(tag, id);
        }

        public async Task DeleteAsync(int id)
        {
            var tag = await _tagRepository.GetByIdAsync(id)
                      ?? throw new KeyNotFoundException($"Tag with id {id} not found.");

            if (tag.Posts.Any())
                throw new InvalidOperationException("Cannot delete tag used in posts.");

            await _tagRepository.DeleteAsync(tag);
        }
    }
}