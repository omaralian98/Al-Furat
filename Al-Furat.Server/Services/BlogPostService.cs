using Al_Furat.Server.Data;
using Al_Furat.Server.Dtos;
using Al_Furat.Server.Enums;
using Al_Furat.Server.Interfaces;
using Al_Furat.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.Server.Services;

public class BlogPostService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
    : IBlogPostService
{
    public async Task<List<BlogPostDto>> GetAllAsync()
    {
        return await context.BlogPosts
            .OrderByDescending(b => b.PublishDate)
            .Select(x => Convert(x, httpContextAccessor))
            .ToListAsync();
    }

    public async Task<BlogPostDto?> GetByIdAsync(int id)
    {
        var entity = await context.BlogPosts
            .Include(b => b.BlogPostTranslations)
            .FirstOrDefaultAsync(b => b.Id == id);
        
        return entity is null ? null : Convert(entity, httpContextAccessor);
    }

    public Task<BlogPostDto> CreateAsync(BlogPost createDto)
    {
        throw new NotImplementedException();
    }

    public Task<BlogPostDto> UpdateAsync(BlogPost updateDto)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<bool> ExistsAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<BlogPostDto> AddBlogPostTranslationAsync(int postId, BlogPostTranslation content)
    {
        var post = await context.BlogPosts.FirstOrDefaultAsync(x => x.Id == postId);
        if (post is null)
        {
            throw new ArgumentException("Blog post not found");
        }
        
        
        post.BlogPostTranslations.Add(content);
        context.BlogPosts.Update(post);
        await context.SaveChangesAsync();
        
        return Convert(post, httpContextAccessor);
    }

    public async Task<bool> RemoveBlogPostTranslationAsync(int postId, int contentId)
    {
        var post = await context.BlogPosts.FirstOrDefaultAsync(x => x.Id == postId);

        var content = post?.BlogPostTranslations.FirstOrDefault(c => c.Id == contentId);
        if (content is null)
        {
            return false;
        }

        post?.BlogPostTranslations.Remove(content);
        context.BlogPosts.Update(post!);
        await context.SaveChangesAsync();
        return true;
    }


    private static BlogPostDto Convert(BlogPost blogPost, IHttpContextAccessor httpContextAccessor)
    {
        LanguageCode requestedCultureCode = httpContextAccessor.GetLanguageCode();

        var translation = blogPost.BlogPostTranslations.FirstOrDefault(x => x.LanguageCode == requestedCultureCode) ??
                          blogPost.BlogPostTranslations.FirstOrDefault();

        return new BlogPostDto(
            blogPost.Id,
            blogPost.Author,
            blogPost.PublishDate,
            blogPost.ReadTimeInMinutes,
            ImageDto.Convert(blogPost.FeaturedImage), 
            requestedCultureCode.ToString(),
            translation?.Title ?? string.Empty,
            translation?.Excerpt,
            translation?.Content
        );
    }
}
