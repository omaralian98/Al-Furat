using Al_Furat.Server.Data;
using Al_Furat.Server.Interfaces;
using Al_Furat.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.Server.Services;

public class BlogPostService(ApplicationDbContext context) : GenericService<BlogPost>(context), IBlogPostService
{
    public override async Task<List<BlogPost>> GetAllAsync()
    {
        return await DbSet
            .Include(b => b.LocalizedContents)
            .OrderByDescending(b => b.PublishDate)
            .ToListAsync();
    }

    public override async Task<BlogPost?> GetByIdAsync(int id)
    {
        return await DbSet
            .Include(b => b.LocalizedContents)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<BlogPost> AddLocalizedContentAsync(int postId, LocalizedContent content)
    {
        var post = await GetByIdAsync(postId);
        if (post is null)
        {
            throw new ArgumentException("Blog post not found");
        }

        post.LocalizedContents.Add(content);
        await Context.SaveChangesAsync();
        return post;
    }

    public async Task<bool> RemoveLocalizedContentAsync(int postId, int contentId)
    {
        var post = await GetByIdAsync(postId);

        var content = post?.LocalizedContents.FirstOrDefault(c => c.Id == contentId);
        if (content is null)
        {
            return false;
        }

        post?.LocalizedContents.Remove(content);
        await Context.SaveChangesAsync();
        return true;
    }
} 
 
 
 