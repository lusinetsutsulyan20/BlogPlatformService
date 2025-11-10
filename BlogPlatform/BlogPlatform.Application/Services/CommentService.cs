using BlogPlatform.Application.Interfaces;
using BlogPlatform.Domain.Entities;
using BlogPlatform.Domain.Interfaces;

namespace BlogPlatform.Application.Services
{
    public class CommentService : ICommentService
    {
        private readonly ICommentRepository _commentRepository;
        private readonly IRepository<User> _userRepository;   

        public CommentService(ICommentRepository commentRepository,
                              IRepository<User> userRepository)
        {
            _commentRepository = commentRepository;
            _userRepository = userRepository;
        }

        public async Task<Comment> GetByIdAsync(int id)
            => await _commentRepository.GetByIdAsync(id);

        public async Task<IReadOnlyList<Comment>> GetByPostIdAsync(int postId)
            => await _commentRepository.GetByPostIdAsync(postId);

        public async Task<Comment> CreateAsync(Comment comment, int authorId)
        {
            if (string.IsNullOrWhiteSpace(comment.Content))
                throw new ArgumentException("Comment content cannot be empty.");

            var author = await _userRepository.GetByIdAsync(authorId);
            comment.AuthorId = authorId;
            comment.Author   = author;   

            await _commentRepository.CreateAsync(comment);
            return comment;
        }

        public async Task UpdateAsync(int id, Comment comment, int authorId)
        {
            var existing = await _commentRepository.GetByIdAsync(id);

            if (existing.AuthorId != authorId)
                throw new UnauthorizedAccessException("You can only edit your own comments.");

            if (string.IsNullOrWhiteSpace(comment.Content))
                throw new ArgumentException("Comment content cannot be empty.");

            existing.Content = comment.Content;
            await _commentRepository.UpdateAsync(existing, id);
        }

        public async Task DeleteAsync(int id, int authorId)
        {
            var existing = await _commentRepository.GetByIdAsync(id);

            if (existing.AuthorId != authorId)
                throw new UnauthorizedAccessException("You can only delete your own comments.");

            await _commentRepository.DeleteAsync(existing);
        }
    }
}