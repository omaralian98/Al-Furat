using Al_Furat.Server.Data;
using Al_Furat.Server.Dtos;
using Al_Furat.Server.Interfaces;
using Al_Furat.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.Server.Services;

public class WorkProjectService(ApplicationDbContext context, IImageService imageService)
    : GenericService<WorkProject>(context), IWorkProjectService
{
    public override async Task<List<WorkProject>> GetAllAsync()
    {
        return await DbSet
            .Include(w => w.GalleryImages)
            .Include(w => w.LocalizedContents)
            .ToListAsync();
    }

    public override async Task<WorkProject?> GetByIdAsync(int id)
    {
        return await DbSet
            .Include(w => w.GalleryImages)
            .Include(w => w.LocalizedContents)
            .FirstOrDefaultAsync(w => w.Id == id);
    }

    public async Task<WorkProject> AddGalleryImageAsync(int projectId, ImageUploadDto image)
    {
        var project = await GetByIdAsync(projectId);
        if (project is null)
        {
            throw new ArgumentException("Work project not found");
        }
        
        var uploadedImage = await imageService.UploadImageAsyncReturnImage(image);
        
        project.GalleryImages.Add(uploadedImage);
        await Context.SaveChangesAsync();
        
        return project;
    }

    public async Task<bool> RemoveGalleryImageAsync(int projectId, int imageId)
    {
        var project = await GetByIdAsync(projectId);

        var image = project?.GalleryImages.FirstOrDefault(i => i.Id == imageId);
        if (image is null)
        {
            return false;
        }

        project?.GalleryImages.Remove(image);
        await Context.SaveChangesAsync();
        return true;
    }

    public async Task<WorkProject> AddLocalizedContentAsync(int projectId, LocalizedContent content)
    {
        var project = await GetByIdAsync(projectId);
        if (project is null)
        {
            throw new ArgumentException("Work project not found");
        }

        project.LocalizedContents.Add(content);
        await Context.SaveChangesAsync();
        return project;
    }

    public async Task<bool> RemoveLocalizedContentAsync(int projectId, int contentId)
    {
        var project = await GetByIdAsync(projectId);

        var content = project?.LocalizedContents.FirstOrDefault(c => c.Id == contentId);
        if (content is null)
        {
            return false;
        }

        project?.LocalizedContents.Remove(content);
        await Context.SaveChangesAsync();
        return true;
    }
}
