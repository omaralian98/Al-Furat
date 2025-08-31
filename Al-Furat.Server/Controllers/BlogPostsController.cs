using Al_Furat.Contracts.Dtos;
using Al_Furat.Contracts.Dtos.BlogPosts;
using Al_Furat.Contracts.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Al_Furat.Server.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class BlogPostsController(IBlogPostService blogPostService) : ControllerBase
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<ActionResult<List<BlogPostDto>>> GetBlogPosts([FromQuery]QueryParametersDto? queryParametersDto = null, CancellationToken cancellationToken = default)
    {
        var posts = await blogPostService.GetAllAsync(queryParametersDto, cancellationToken);
        return Ok(posts);
    }
    
    [AllowAnonymous]
    [HttpGet("{id}")]
    public async Task<ActionResult<BlogPostDto>> GetBlogPost(int id, CancellationToken cancellationToken = default)
    {
        var post = await blogPostService.GetByIdAsync(id, cancellationToken);
        if (post is null)
        {
            return NotFound();
        }

        return Ok(post);
    }

    [HttpPost]
    public async Task<ActionResult<BlogPostDto>> CreateBlogPost([FromForm]CreateBlogPostDto post, CancellationToken cancellationToken = default)
    {
        var createdPost = await blogPostService.CreateAsync(post, cancellationToken);
        return CreatedAtAction(nameof(GetBlogPost), new { id = createdPost.Id }, createdPost);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateBlogPost([FromForm]UpdateBlogPostDto post, CancellationToken cancellationToken = default)
    {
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
