using BlogPlatform.Application.Interfaces;
using BlogPlatform.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BlogPlatform.API.Controllers
{
    [Route("api/posts/{postId}/comments")]
    [ApiController]
    public class CommentController : ControllerBase
    {
        private readonly ICommentService _commentService;

        public CommentController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<Comment>> Get(int postId, int id)
        {
            var comment = await _commentService.GetByIdAsync(id);
            if (comment.PostId != postId) return NotFound();
            return Ok(comment);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IReadOnlyList<Comment>>> GetAll(int postId)
            => Ok(await _commentService.GetByPostIdAsync(postId));

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<Comment>> Create(int postId, Comment com)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var comment = new Comment
            {
                Content = com.Content,
                PostId  = postId,
                CreatedAt = DateTime.UtcNow
            };

            var created = await _commentService.CreateAsync(comment, CurrentUserId);

            return CreatedAtAction(
                nameof(Get),
                new { postId, id = created.Id },
                created);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int postId, int id, Comment com)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var comment = new Comment { Content = com.Content };
            await _commentService.UpdateAsync(id, comment, CurrentUserId);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int postId, int id)
        {
            await _commentService.DeleteAsync(id, CurrentUserId);
            return NoContent();
        }
    }
}