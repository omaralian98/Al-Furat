using Al_Furat.Server.Data;
using Al_Furat.Server.Dtos;
using Al_Furat.Server.Enums;
using Al_Furat.Server.Interfaces;
using Al_Furat.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.Server.Services;

public class WorkProjectService(ApplicationDbContext context, IImageService imageService, IHttpContextAccessor httpContextAccessor)
    : IWorkProjectService
{
    public async Task<List<WorkProjectDto>> GetAllAsync()
    {
        return await context.WorkProjects
            .Include(w => w.MainImage)
            .Include(w => w.WorkProjectTranslations)
                .ThenInclude(t => t.WorkProjectContent)
                    .ThenInclude(c => c.WorkProjectContentBlocks)
                        .ThenInclude(b => b.Image)
            .Select(x => Convert(x, httpContextAccessor))
            .ToListAsync();
    }

    public async Task<WorkProjectDto?> GetByIdAsync(int id)
    {
        var entity = await context.WorkProjects
            .Include(w => w.MainImage)
            .Include(w => w.WorkProjectTranslations)
                .ThenInclude(t => t.WorkProjectContent)
                    .ThenInclude(c => c.WorkProjectContentBlocks)
                        .ThenInclude(b => b.Image)
            .FirstOrDefaultAsync(w => w.Id == id);

        return entity is null ? null : Convert(entity, httpContextAccessor);
    }

    public async Task<WorkProjectDto> CreateAsync(WorkProject createDto)
    {
        throw new NotImplementedException();
    }

    public async Task<WorkProjectDto> UpdateAsync(WorkProject updateDto)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> ExistsAsync(int id)
    {
        throw new NotImplementedException();
    }

    public async Task<WorkProjectDto> AddWorkProjectTranslationAsync(int projectId, WorkProjectTranslation content)
    {
        var project = await context.WorkProjects
            .Include(w => w.MainImage)
            .FirstOrDefaultAsync(w => w.Id == projectId);

        if (project is null)
        {
            throw new ArgumentException("Work project not found");
        }

        project.WorkProjectTranslations.Add(content);
        await context.SaveChangesAsync();

        return Convert(project, httpContextAccessor);
    }

    public async Task<bool> RemoveWorkProjectTranslationAsync(int projectId, int contentId)
    {
        var project = await context.WorkProjects
            .Include(w => w.MainImage)
            .FirstOrDefaultAsync(w => w.Id == projectId);

        var content = project?.WorkProjectTranslations.FirstOrDefault(c => c.Id == contentId);
        if (content is null)
        {
            return false;
        }

        project?.WorkProjectTranslations.Remove(content);
        await context.SaveChangesAsync();
        return true;
    }

    private static WorkProjectDto Convert(WorkProject workProject, IHttpContextAccessor httpContextAccessor)
    {
        LanguageCode requestedCultureCode = httpContextAccessor.GetLanguageCode();

        var translation = workProject.WorkProjectTranslations.FirstOrDefault(x => x.LanguageCode == requestedCultureCode) ??
                          workProject.WorkProjectTranslations.FirstOrDefault();

        List<WorkProjectContentBlockDto> blocks = translation?.WorkProjectContent?.WorkProjectContentBlocks
            ?.OrderBy(b => b.DisplayOrder)
            .Select(b => new WorkProjectContentBlockDto(
                b.Id,
                b.DisplayOrder,
                b.ContentBlockType.ToString(),
                ImageDto.Convert(b.Image),
                b.Content
            )).ToList() ?? [];

        return new WorkProjectDto(
            workProject.Id,
            workProject.CompletionDate,
            workProject.Client,
            workProject.Dimensions?.Value,
            System.Convert.ToInt32(workProject.Duration?.TotalDays ?? -1),
            ImageDto.Convert(workProject.MainImage),
            requestedCultureCode.ToString(),
            translation?.Title ?? "",
            translation?.Excerpt ?? "",
            translation?.Description,
            translation?.Technique,
            translation?.Materials,
            translation?.Location,
            blocks
        );
    }
}
