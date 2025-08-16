using Al_Furat.Server.Dtos;
using Al_Furat.Server.Models;

namespace Al_Furat.Server.Interfaces;

public interface IWorkProjectService : IGenericService<WorkProject>
{
    public Task<WorkProject> AddGalleryImageAsync(int projectId, ImageUploadDto image);
    public Task<bool> RemoveGalleryImageAsync(int projectId, int imageId);
    public Task<WorkProject> AddLocalizedContentAsync(int projectId, LocalizedContent content);
    public Task<bool> RemoveLocalizedContentAsync(int projectId, int contentId);
}
