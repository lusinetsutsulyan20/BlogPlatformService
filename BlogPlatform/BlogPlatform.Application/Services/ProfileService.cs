using BlogPlatform.Application.Interfaces;
using BlogPlatform.Domain.Entities;
using BlogPlatform.Domain.Interfaces;

namespace BlogPlatform.Application.Services
{
    public class ProfileService : IProfileService
    {
        private readonly IProfileRepository _profileRepository;
        private readonly IRepository<User> _userRepository;

        public ProfileService(IProfileRepository profileRepository, IRepository<User> userRepository)
        {
            _profileRepository = profileRepository;
            _userRepository = userRepository;
        }

        public async Task<Profile?> GetByUserIdAsync(int userId)
            => await _profileRepository.GetByUserIdAsync(userId);

        public async Task<Profile> CreateOrUpdateAsync(int userId, Profile newProfile)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            var profile = await _profileRepository.GetByUserIdAsync(userId);

            if (profile == null)
            {
                profile = new Profile
                {
                    UserId = userId,
                    User = user,
                    FullName = newProfile.FullName,
                    Bio = newProfile.Bio,
                    AvatarUrl = newProfile.AvatarUrl
                };
                await _profileRepository.CreateAsync(profile);
            }
            else
            {
                profile.FullName = newProfile.FullName;
                profile.Bio = newProfile.Bio;
                profile.AvatarUrl = newProfile.AvatarUrl;
                await _profileRepository.UpdateAsync(profile, profile.Id);
            }

            return profile;
        }
    }
}