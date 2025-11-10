using BlogPlatform.Domain.Entities;
using BlogPlatform.Domain.Interfaces;
using BlogPlatform.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BlogPlatform.Infrastructure.Repositories
{
    public class CommentRepository : ICommentRepository
    {
        private readonly AppDbContext _context;

        public CommentRepository(AppDbContext context)
        {
            _context = context;
        }


        public async Task CreateAsync(Comment entity)
        {
            await _context.Comments.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Comment entity)
        {
            _context.Comments.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<Comment> GetByIdAsync(int id)
        {
            var comment = await _context.Comments.FindAsync(id);
            if (comment == null)
                throw new KeyNotFoundException($"Comment with id {id} not found.");
            return comment;
        }
        
        public async Task<IReadOnlyList<Comment>> GetByPostIdAsync(int postId)
        {
            return await _context.Comments
                .Where(c => c.PostId == postId)
                .ToListAsync();
        }

        public async Task UpdateAsync(Comment entity, int id)
        {
            var existingComment = await _context.Comments.FindAsync(id);
            if (existingComment == null)
                throw new KeyNotFoundException($"Comment with id {id} not found.");

            existingComment.Content = entity.Content;

            _context.Comments.Update(existingComment);
            await _context.SaveChangesAsync();
        }
    }
}
