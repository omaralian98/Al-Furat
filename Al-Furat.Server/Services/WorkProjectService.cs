using Al_Furat.Server.Data;
using Al_Furat.Server.Dtos;
using Al_Furat.Server.Enums;
using Al_Furat.Server.Interfaces;
using Al_Furat.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.Server.Services;

public class WorkProjectService(
    ApplicationDbContext context,
    IImageService imageService,
    IHttpContextAccessor httpContextAccessor)
    : IWorkProjectService
{
    public async Task<PagedResultDto<WorkProjectDto>> GetAllAsync(QueryParametersDto? queryParametersDto = null,
        CancellationToken cancellationToken = default)
    {
        var parameters = QueryParametersDto.Create(queryParametersDto);

        var items = await context.WorkProjects
            .Include(w => w.MainImage)
            .Include(w => w.WorkProjectTranslations)
            .ThenInclude(t => t.WorkProjectContent)
            .ThenInclude(c => c.WorkProjectContentBlocks)
            .ThenInclude(b => b.Image)
            .Select(x => Convert(x, httpContextAccessor))
            .Skip((parameters.PageNumber - 1) * parameters.PageSize)
            .Take(parameters.PageSize)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var total = await context.WorkProjects.CountAsync(cancellationToken);

        return PagedResultDto<WorkProjectDto>.Create(
            items,
            total,
            parameters.PageNumber,
            parameters.PageSize
        );
    }

    public async Task<WorkProjectDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await context.WorkProjects
            .Include(w => w.MainImage)
            .Include(w => w.WorkProjectTranslations)
            .ThenInclude(t => t.WorkProjectContent)
            .ThenInclude(c => c.WorkProjectContentBlocks)
            .ThenInclude(b => b.Image)
            .FirstOrDefaultAsync(w => w.Id == id, cancellationToken);

        return entity is null ? null : Convert(entity, httpContextAccessor);
    }

    public async Task<WorkProjectDto> CreateAsync(WorkProject createDto, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task<WorkProjectDto> UpdateAsync(WorkProject updateDto, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    private static WorkProjectDto Convert(WorkProject workProject, IHttpContextAccessor httpContextAccessor)
    {
        LanguageCode requestedCultureCode = httpContextAccessor.GetLanguageCode();

        var translation =
            workProject.WorkProjectTranslations.FirstOrDefault(x => x.LanguageCode == requestedCultureCode) ??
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