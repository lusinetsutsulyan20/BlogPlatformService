using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BlogPlatform.Domain.Entities;
using BlogPlatform.Domain.Interfaces;
using BlogPlatform.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BlogPlatform.Infrastructure.Repositories
{
    public class TagRepository : ITagRepository
    {
        private readonly AppDbContext _dbContext;
        private readonly DbSet<Tag> _tags;

        public TagRepository(AppDbContext context)
        {
            _dbContext = context ?? throw new ArgumentNullException(nameof(context));
            _tags      = _dbContext.Tags;
        }

        public async Task<Tag?> GetByIdAsync(int id)
        {
            return await _tags
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task CreateAsync(Tag entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            await _tags.AddAsync(entity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(Tag entity, int id)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            if (entity.Id != id) throw new ArgumentException("Entity Id must match the supplied id.", nameof(entity));

            var existing = await GetByIdAsync(id);
            if (existing == null)
                throw new KeyNotFoundException($"Tag with Id {id} not found.");

            _dbContext.Entry(existing).CurrentValues.SetValues(entity);
            await _dbContext.SaveChangesAsync();
        }

        public async Task DeleteAsync(Tag entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            var tracked = await GetByIdAsync(entity.Id);
            if (tracked == null)
                throw new KeyNotFoundException($"Tag with Id {entity.Id} not found.");

            _tags.Remove(tracked);
            await _dbContext.SaveChangesAsync();
        }

        public async Task<Tag?> GetByNameAsync(string name, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(name))
                return null;

            return await _tags
                .FirstOrDefaultAsync(t => t.Name == name, ct);
        }

        public async Task<IReadOnlyList<Tag>> GetPopularTagsAsync(int top = 10)
        {
            if (top <= 0) top = 10;

            return await _tags
                .OrderByDescending(t => t.Posts.Count)
                .Take(top)
                .ToListAsync();
        }

    }
}