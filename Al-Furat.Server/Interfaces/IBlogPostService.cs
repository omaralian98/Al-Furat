using Al_Furat.Server.Dtos;
using Al_Furat.Server.Models;

namespace Al_Furat.Server.Interfaces;

public interface IBlogPostService : IGenericService<BlogPost, BlogPostDto>
{
    public Task<BlogPostDto> AddBlogPostTranslationAsync(int postId, BlogPostTranslation content);
    public Task<bool> RemoveBlogPostTranslationAsync(int postId, int contentId);
} 