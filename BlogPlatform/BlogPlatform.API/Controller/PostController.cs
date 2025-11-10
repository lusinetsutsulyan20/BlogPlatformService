using BlogPlatform.Application.Interfaces;
using BlogPlatform.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BlogPlatform.API.Controllers
{
    [Route("api/posts")]
    [ApiController]
    public class PostController : ControllerBase
    {
        private readonly IPostService _postService;

        public PostController(IPostService postService)
        {
            _postService = postService;
        }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<Post>> Get(int id)
        {
            var post = await _postService.GetByIdAsync(id);
            return Ok(post);
        }

        [HttpGet("user/{userId}")]
        [AllowAnonymous]
        public async Task<ActionResult<IReadOnlyList<Post>>> GetByUser(int userId)
            => Ok(await _postService.GetByUserIdAsync(userId));

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<Post>> Create(Post newPost)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var post = new Post
            {
                Title = newPost.Title,
                Content = newPost.Content,
            };

            var created = await _postService.CreateAsync(post, CurrentUserId);

            return CreatedAtAction(
                nameof(Get),
                new { id = created.Id },
                created);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, Post newPost)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var post = new Post
            {
                Title = newPost.Title,
                Content = newPost.Content
            };

            await _postService.UpdateAsync(id, post, CurrentUserId);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            await _postService.DeleteAsync(id, CurrentUserId);
            return NoContent();
        }
    }
}