using System.Threading;
using System.Threading.Tasks;
using BlogPlatform.Domain.Entities;
using BlogPlatform.Domain.Interfaces;
using BlogPlatform.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BlogPlatform.Infrastructure.Repositories
{
    public class ProfileRepository : IProfileRepository
    {
        private readonly AppDbContext _profileDbContext;
        private readonly DbSet<Profile> _profiles;

        public ProfileRepository(AppDbContext context)
        {
            _profileDbContext = context ?? throw new ArgumentNullException(nameof(context));
            _profiles = _profileDbContext.Profiles;
        }

        public async Task<Profile?> GetByIdAsync(int id)
        {
            return await _profiles
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Profile?> GetByUserIdAsync(int userId)
        {
            return await _profiles
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.UserId == userId);
        }

        public async Task CreateAsync(Profile entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            await _profiles.AddAsync(entity);
            await _profileDbContext.SaveChangesAsync();
        }

        public async Task UpdateAsync(Profile entity, int id)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            if (entity.Id != id)
                throw new ArgumentException("Entity Id must match the provided id.", nameof(entity));

            var existing = await GetByIdAsync(id);
            if (existing == null)
                throw new KeyNotFoundException($"Profile with Id {id} not found.");

            _profileDbContext.Entry(existing).CurrentValues.SetValues(entity);
            await _profileDbContext.SaveChangesAsync();
        }
            

        public async Task DeleteAsync(Profile entity)
        {
            if (entity == null) throw new ArgumentNullException(nameof(entity));

            var tracked = await GetByIdAsync(entity.Id);
            if (tracked != null)
            {
                _profiles.Remove(tracked);
                await _profileDbContext.SaveChangesAsync();
            }
        }
    }
}