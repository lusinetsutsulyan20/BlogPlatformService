using BlogPlatform.Application.Interfaces;
using BlogPlatform.Domain.Entities;
using BlogPlatform.Domain.Interfaces;

namespace BlogPlatform.Application.Services
{
    public class PostService : IPostService
    {
        private readonly IPostRepository _postRepository;
        private readonly IRepository<User> _userRepository;

        public PostService(IPostRepository postRepository, IRepository<User> userRepository)
        {
            _postRepository = postRepository;
            _userRepository = userRepository;
        }

        public async Task<Post> GetByIdAsync(int id)
            => await _postRepository.GetByIdAsync(id);

        public async Task<IReadOnlyList<Post>> GetByUserIdAsync(int userId)
            => await _postRepository.GetByUserIdAsync(userId);

        public async Task<Post> CreateAsync(Post post, int authorId)
        {
            if (string.IsNullOrWhiteSpace(post.Title))
                throw new ArgumentException("Post title is required.");

            if (string.IsNullOrWhiteSpace(post.Content))
                throw new ArgumentException("Post content is required.");

            var author = await _userRepository.GetByIdAsync(authorId);
            post.AuthorId = authorId;
            post.Author = author;
            post.CreatedAt = DateTime.UtcNow;

            await _postRepository.CreateAsync(post);
            return post;
        }

        public async Task UpdateAsync(int id, Post post, int authorId)
        {
            var existing = await _postRepository.GetByIdAsync(id);

            if (existing.AuthorId != authorId)
                throw new UnauthorizedAccessException("You can only edit your own posts.");

            if (string.IsNullOrWhiteSpace(post.Title))
                throw new ArgumentException("Post title is required.");

            if (string.IsNullOrWhiteSpace(post.Content))
                throw new ArgumentException("Post content is required.");

            existing.Title = post.Title;
            existing.Content = post.Content;

            await _postRepository.UpdateAsync(existing, id);
        }

        public async Task DeleteAsync(int id, int authorId)
        {
            var existing = await _postRepository.GetByIdAsync(id);

            if (existing.AuthorId != authorId)
                throw new UnauthorizedAccessException("You can only delete your own posts.");

            await _postRepository.DeleteAsync(existing);
        }
    }
}