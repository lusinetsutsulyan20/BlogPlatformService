using BlogPlatform.Application.Interfaces;
using BlogPlatform.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BlogPlatform.API.Controllers
{
    [Route("api/tags")]
    [ApiController]
    public class TagController : ControllerBase
    {
        private readonly ITagService _tagService;

        public TagController(ITagService tagService)
        {
            _tagService = tagService;
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<Tag>> Get(int id)
        {
            var tag = await _tagService.GetByIdAsync(id);
            return tag != null ? Ok(tag) : NotFound();
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult> Get([FromQuery] string? name, [FromQuery] int top = 10)
        {
            if (!string.IsNullOrWhiteSpace(name))
            {
                var tag = await _tagService.GetByNameAsync(name);
                return tag != null ? Ok(tag) : NotFound();
            }

            var popular = await _tagService.GetPopularTagsAsync(top);
            return Ok(popular);
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<Tag>> Create([FromBody] Tag newTag)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var tag = await _tagService.CreateAsync(newTag.Name);
            return CreatedAtAction(nameof(Get), new { id = tag.Id }, tag);
        }

        [HttpPut("{id}")]
        [Authorize]
        public async Task<IActionResult> Update(int id, [FromBody] Tag newTag)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            await _tagService.UpdateAsync(id, newTag.Name);
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> Delete(int id)
        {
            await _tagService.DeleteAsync(id);
            return NoContent();
        }
    }

}