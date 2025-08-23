using Al_Furat.Server.Interfaces;
using Al_Furat.Server.Models;
using Microsoft.AspNetCore.Mvc;

namespace Al_Furat.Server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BlogPostsController(IBlogPostService blogPostService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<BlogPost>>> GetBlogPosts()
    {
        return BadRequest();
        var posts = await blogPostService.GetAllAsync();
        return Ok(posts);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BlogPost>> GetBlogPost(int id)
    {
        var post = await blogPostService.GetByIdAsync(id);
        if (post is null)
        {
            return NotFound();
        }

        return Ok(post);
    }

    [HttpPost]
    public async Task<ActionResult<BlogPost>> CreateBlogPost(BlogPost post)
    {
        var createdPost = await blogPostService.CreateAsync(post);
        return CreatedAtAction(nameof(GetBlogPost), new { id = createdPost.Id }, createdPost);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBlogPost(int id, BlogPost post)
    {
        if (id != post.Id)
        {
            return BadRequest();
        }

        var updatedPost = await blogPostService.UpdateAsync(post);
        return Ok(updatedPost);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBlogPost(int id)
    {
        var result = await blogPostService.DeleteAsync(id);
        if (result == false)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpPost("{id}/localized-content")]
    public async Task<ActionResult<BlogPost>> AddBlogPostTranslation(int id, BlogPostTranslation content)
    {
        try
        {
            var post = await blogPostService.AddBlogPostTranslationAsync(id, content);
            return Ok(post);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id}/localized-content/{contentId}")]
    public async Task<IActionResult> RemoveBlogPostTranslation(int id, int contentId)
    {
        var result = await blogPostService.RemoveBlogPostTranslationAsync(id, contentId);
        if (result == false)
        {
            return NotFound();
        }

        return NoContent();
    }
}
