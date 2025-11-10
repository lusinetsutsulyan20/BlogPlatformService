using BlogPlatform.Domain.Entities;
using BlogPlatform.Domain.Interfaces;
using BlogPlatform.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BlogPlatform.Infrastructure.Repositories
{
    public class PostRepository : IPostRepository
    {
        private readonly AppDbContext _postDbContext;

        public PostRepository(AppDbContext context)
        {
            _postDbContext = context;
        }


        public async Task CreateAsync(Post entity)
        {
            await _postDbContext.Posts.AddAsync(entity);
            await _postDbContext.SaveChangesAsync();
        }


        public async Task DeleteAsync(Post entity)
        {
            _postDbContext.Posts.Remove(entity);
            await _postDbContext.SaveChangesAsync();
        }


        public async Task<Post> GetByIdAsync(int id)
        {
            var post = await _postDbContext.Posts
                .Include(p => p.Tags)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (post == null)
                throw new KeyNotFoundException($"Post with id {id} not found.");

            return post;
        }

        public async Task<IReadOnlyList<Post>> GetByUserIdAsync(int userId)
        {
            return await _postDbContext.Posts
                .Include(p => p.Tags)
                .Where(p => p.AuthorId == userId)
                .ToListAsync();
        }
        public async Task UpdateAsync(Post entity, int id)
        {
            var existingPost = await _postDbContext.Posts.FindAsync(id);
            if (existingPost == null)
                throw new KeyNotFoundException($"Post with id {id} not found.");

            existingPost.Title = entity.Title;
            existingPost.Content = entity.Content;

            _postDbContext.Posts.Update(existingPost);
            await _postDbContext.SaveChangesAsync();
        }

    }
}
