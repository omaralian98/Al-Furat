using Al_Furat.Server.Data;
using Al_Furat.Server.Dtos;
using Al_Furat.Server.Enums;
using Al_Furat.Server.Interfaces;
using Al_Furat.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.Server.Services;

public class WorkProjectService(ApplicationDbContext context, IImageService imageService, IHttpContextAccessor httpContextAccessor)
    : GenericService<WorkProject, WorkProjectDto>(context, project => Convert(project, httpContextAccessor)), IWorkProjectService
{
    private readonly ApplicationDbContext _context = context;

    public override async Task<List<WorkProjectDto>> GetAllAsync()
    {
        return await DbSet
            .Include(w => w.GalleryImages)
            .Include(w => w.MainImage)
            .Select(x => Convert(x, httpContextAccessor))
            .ToListAsync();
    }

    public override async Task<WorkProjectDto?> GetByIdAsync(int id)
    {
        var entity = await DbSet
            .Include(w => w.GalleryImages)
            .Include(w => w.MainImage)
            .FirstOrDefaultAsync(w => w.Id == id);

        return entity is null ? null : Convert(entity, httpContextAccessor);
    }

    public async Task<WorkProjectDto> AddGalleryImageAsync(int projectId, ImageUploadDto image)
    {
        var project = await DbSet
            .Include(w => w.GalleryImages)
            .Include(w => w.MainImage)
            .FirstOrDefaultAsync(w => w.Id == projectId);

        if (project is null)
        {
            throw new ArgumentException("Work project not found");
        }

        var uploadedImage = await imageService.UploadImageAsyncReturnImage(image);

        project.GalleryImages.Add(uploadedImage);
        await _context.SaveChangesAsync();

        return Convert(project, httpContextAccessor);
    }

    public async Task<bool> RemoveGalleryImageAsync(int projectId, int imageId)
    {
        var project = await DbSet
            .Include(w => w.GalleryImages)
            .Include(w => w.MainImage)
            .FirstOrDefaultAsync(w => w.Id == projectId);

        var image = project?.GalleryImages.FirstOrDefault(i => i.Id == imageId);
        if (image is null)
        {
            return false;
        }

        project?.GalleryImages.Remove(image);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<WorkProjectDto> AddWorkProjectTranslationAsync(int projectId, WorkProjectTranslation content)
    {
        var project = await DbSet
            .Include(w => w.GalleryImages)
            .Include(w => w.MainImage)
            .FirstOrDefaultAsync(w => w.Id == projectId);

        if (project is null)
        {
            throw new ArgumentException("Work project not found");
        }

        project.WorkProjectTranslations.Add(content);
        await _context.SaveChangesAsync();

        return Convert(project, httpContextAccessor);
    }

    public async Task<bool> RemoveWorkProjectTranslationAsync(int projectId, int contentId)
    {
        var project = await DbSet
            .Include(w => w.GalleryImages)
            .Include(w => w.MainImage)
            .FirstOrDefaultAsync(w => w.Id == projectId);

        var content = project?.WorkProjectTranslations.FirstOrDefault(c => c.Id == contentId);
        if (content is null)
        {
            return false;
        }

        project?.WorkProjectTranslations.Remove(content);
        await _context.SaveChangesAsync();
        return true;
    }

    private static WorkProjectDto Convert(WorkProject workProject, IHttpContextAccessor httpContextAccessor)
    {
        LanguageCode requestedCultureCode = httpContextAccessor.GetLanguageCode();

        var translation = workProject.WorkProjectTranslations.FirstOrDefault(x => x.LanguageCode == requestedCultureCode) ??
                          workProject.WorkProjectTranslations.FirstOrDefault();

        return new WorkProjectDto(
            workProject.Id,
            workProject.CompletionDate,
            workProject.Client,
            workProject.Dimensions,
            System.Convert.ToInt32(workProject.Duration.HasValue ? workProject.Duration.Value.TotalDays : -1),
            ImageDto.Convert(workProject.MainImage),
            workProject.GalleryImages.Select(ImageDto.Convert).ToList() ?? [],
            requestedCultureCode.ToString(),
            translation?.Title ?? "",
            translation?.Excerpt ?? "",
            translation?.Description,
            translation?.Technique,
            translation?.Materials,
            translation?.Location
        );
    }
}
