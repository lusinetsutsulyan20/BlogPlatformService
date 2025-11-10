using BlogPlatform.Application.Interfaces;
using BlogPlatform.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BlogPlatform.API.Controllers
{
    [Route("api/profiles")]
    [ApiController]
    public class ProfileController : ControllerBase
    {
        private readonly IProfileService _profileService;

        public ProfileController(IProfileService profileService)
        {
            _profileService = profileService;
        }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet("me")]
        [Authorize]
        public async Task<ActionResult<Profile>> GetMyProfile()
        {
            var profile = await _profileService.GetByUserIdAsync(CurrentUserId);
            return profile != null ? Ok(profile) : NotFound();
        }

        [HttpGet("user/{userId}")]
        [AllowAnonymous]
        public async Task<ActionResult<Profile>> GetByUserId(int userId)
        {
            var profile = await _profileService.GetByUserIdAsync(userId);
            return profile != null ? Ok(profile) : NotFound();
        }

        [HttpPut("me")]
        [Authorize]
        public async Task<ActionResult<Profile>> UpdateMyProfile([FromBody] Profile newProfile)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var profile = await _profileService.CreateOrUpdateAsync(CurrentUserId, newProfile);
            return Ok(profile);
        }
    }

}