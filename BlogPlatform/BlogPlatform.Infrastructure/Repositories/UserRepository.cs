using BlogPlatform.Infrastructure.Data;
using BlogPlatform.Domain.Entities;
using BlogPlatform.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BlogPlatform.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _userDbContext;
        public UserRepository(AppDbContext  userDbContext)
        {
            _userDbContext = userDbContext;
        }


        async Task IRepository<User>.CreateAsync(User user)
        {
            await _userDbContext.Users.AddAsync(user);
            await _userDbContext.SaveChangesAsync();
        }
        async Task IRepository<User>.DeleteAsync(User e)
        {
            await _userDbContext.Users
            .Where(model => model.Id == e.Id)
            .ExecuteDeleteAsync();
        }

        async Task<bool> IUserRepository.ExistsByEmailAsync(string email)
        {
            var user = await _userDbContext.Users
                       .FirstOrDefaultAsync(model => model.Email == email);

            return user != null;
        }

        async Task<User?> IUserRepository.GetByEmailAsync(string email)
        {
            return await _userDbContext.Users
                       .FirstOrDefaultAsync(model => model.Email == email);
        }


        async Task<User?> IRepository<User>.GetByIdAsync(int id)
        {
            return await _userDbContext.Users
                   .FirstOrDefaultAsync(model => model.Id == id);
        }

        async Task<User?> IUserRepository.GetByUsernameAsync(string username)
        {
            return await _userDbContext.Users
                   .FirstOrDefaultAsync(model => model.Username == username);
        }

        public async Task UpdateAsync(User entity, int id)
        {
            await _userDbContext.Users
            .Where(model => model.Id == id)
            .ExecuteUpdateAsync(s => s
                .SetProperty(u => u.Username, u => entity.Username)
                .SetProperty(u => u.Email, u => entity.Email)
            );
        }

        
    }
}
