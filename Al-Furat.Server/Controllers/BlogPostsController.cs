using Al_Furat.Server.Dtos;
using Al_Furat.Server.Interfaces;
using Al_Furat.Server.Models;
using Microsoft.AspNetCore.Mvc;

namespace Al_Furat.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BlogPostsController(IBlogPostService blogPostService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<BlogPost>>> GetBlogPosts([FromQuery]QueryParametersDto? queryParametersDto = null, CancellationToken cancellationToken = default)
    {
        return BadRequest();
        var posts = await blogPostService.GetAllAsync(queryParametersDto, cancellationToken);
        return Ok(posts);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BlogPost>> GetBlogPost(int id, CancellationToken cancellationToken = default)
    {
        var post = await blogPostService.GetByIdAsync(id, cancellationToken);
        if (post is null)
        {
            return NotFound();
        }

        return Ok(post);
    }

    [HttpPost]
    public async Task<ActionResult<BlogPost>> CreateBlogPost(BlogPost post, CancellationToken cancellationToken = default)
    {
        var createdPost = await blogPostService.CreateAsync(post, cancellationToken);
        return CreatedAtAction(nameof(GetBlogPost), new { id = createdPost.Id }, createdPost);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBlogPost(int id, BlogPost post, CancellationToken cancellationToken = default)
    {
        if (id != post.Id)
        {
            return BadRequest();
        }

        var updatedPost = await blogPostService.UpdateAsync(post, cancellationToken);
        return Ok(updatedPost);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBlogPost(int id, CancellationToken cancellationToken = default)
    {
        var result = await blogPostService.DeleteAsync(id, cancellationToken);
        if (result == false)
        {
            return NotFound();
        }

        return NoContent();
    }
}
