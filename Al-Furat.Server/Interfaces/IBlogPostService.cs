using Al_Furat.Server.Models;

namespace Al_Furat.Server.Interfaces;

public interface IBlogPostService : IGenericService<BlogPost>
{
    public Task<BlogPost> AddLocalizedContentAsync(int postId, LocalizedContent content);
    public Task<bool> RemoveLocalizedContentAsync(int postId, int contentId);
} 