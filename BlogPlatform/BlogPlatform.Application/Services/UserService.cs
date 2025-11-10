using BlogPlatform.Application.Interfaces;
using BlogPlatform.Domain.Entities;
using BlogPlatform.Domain.Interfaces;
using System.Data.Common;

namespace BlogPlatform.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task CreateAsync(User entity)
        {
            await _userRepository.CreateAsync(entity);
        }

        public async Task DeleteAsync(User entity)
        {   
            await _userRepository.DeleteAsync(entity);
        }

        public async Task<User> GetByIdAsync(int id)
        {
            return await _userRepository.GetByIdAsync(id);
        }

        public async Task UpdateAsync(User entity, int id)
        {
            await  _userRepository.UpdateAsync(entity, id);
        }
    }
}
