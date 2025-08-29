using Al_Furat.Server.Data;
using Al_Furat.Server.Dtos;
using Al_Furat.Server.Dtos.WorkProjects;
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
        var entity = await GetWorkProjectByIdOrDefault(id, cancellationToken);

        return entity is null ? null : Convert(entity, httpContextAccessor);
    }

    public async Task<WorkProjectDto> CreateAsync(CreateWorkProjectDto createDto,
        CancellationToken cancellationToken = default)
    {
        var entity = new WorkProject
        {
            CompletionDate = createDto.CompletionDate,
            Client = createDto.Client,
            Dimensions = createDto.Dimensions,
            Duration = createDto.DurationInDays.HasValue ? TimeSpan.FromDays(createDto.DurationInDays.Value) : null
        };

        if (createDto.MainImage is not null)
        {
            var newMainImage = await imageService.UploadImageAsyncReturnImage(createDto.MainImage);
            entity.MainImage = newMainImage;
            entity.MainImageId = newMainImage.Id;
        }

        foreach (var t in createDto.Translations)
        {
            if (!Enum.TryParse<LanguageCode>(t.LanguageCode, true, out var lang))
            {
                continue;
            }

            var translation = new WorkProjectTranslation
            {
                LanguageCode = lang,
                Title = t.Title,
                Excerpt = t.Excerpt,
                Description = t.Description,
                Technique = t.Technique,
                Materials = t.Materials,
                Location = t.Location
            };

            if (t.ContentBlocks is not null && t.ContentBlocks.Count > 0)
            {
                var content = new WorkProjectContent { WorkProjectTranslation = translation };

                foreach (var block in t.ContentBlocks)
                {
                    var newBlock = new WorkProjectContentBlock
                    {
                        DisplayOrder = block.DisplayOrder,
                        ContentBlockType = Enum.Parse<ContentBlockType>(block.BlockType, true),
                        Content = block.Content ?? string.Empty
                    };

                    if (block.Image is not null)
                    {
                        var uploadedImage = await imageService.UploadImageAsyncReturnImage(block.Image);
                        newBlock.Image = uploadedImage;
                        newBlock.ImageId = uploadedImage.Id;
                    }

                    content.WorkProjectContentBlocks.Add(newBlock);
                }

                translation.WorkProjectContent = content;
            }

            entity.WorkProjectTranslations.Add(translation);
        }

        await context.WorkProjects.AddAsync(entity, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return Convert(entity, httpContextAccessor);
    }

    public async Task<WorkProjectDto> UpdateAsync(UpdateWorkProjectDto updateDto,
        CancellationToken cancellationToken = default)
    {
        var entity = await GetWorkProjectByIdOrDefault(updateDto.Id, cancellationToken);

        if (entity is null)
        {
            throw new ArgumentException("Work project not found");
        }

        entity.CompletionDate = updateDto.CompletionDate;
        entity.Client = updateDto.Client;
        entity.Dimensions = updateDto.Dimensions; 
        entity.Duration = updateDto.DurationInDays.HasValue ? TimeSpan.FromDays(updateDto.DurationInDays.Value) : null;

        int? mainImageIdToDelete = null;

        if (updateDto.MainImageToReplace is not null)
        {
            var newImage = await imageService.UploadImageAsyncReturnImage(updateDto.MainImageToReplace);
            if (entity.MainImageId.HasValue)
            {
                mainImageIdToDelete = entity.MainImageId.Value;
            }

            entity.MainImage = newImage;
            entity.MainImageId = newImage.Id;
        }
        else if (updateDto.MainImage is null && entity.MainImageId.HasValue)
        {
            mainImageIdToDelete = entity.MainImageId.Value;
            entity.MainImage = null;
            entity.MainImageId = null;
        }

        HashSet<string> updateLangs = updateDto.Translations.Select(t => t.LanguageCode.ToLower()).ToHashSet();

        // Remove missing translations
        foreach (var tr in entity.WorkProjectTranslations
                     .Where(tr => !updateLangs.Contains(tr.LanguageCode.ToString().ToLower()))
                     .ToList())
        {
            context.Remove(tr);
        }

        foreach (var t in updateDto.Translations)
        {
            if (!Enum.TryParse<LanguageCode>(t.LanguageCode, true, out var lang))
            {
                continue;
            }

            var existingTr = entity.WorkProjectTranslations.FirstOrDefault(x => x.LanguageCode == lang);
            if (existingTr is null)
            {
                existingTr = new WorkProjectTranslation
                {
                    LanguageCode = lang,
                    Title = t.Title,
                    Excerpt = t.Excerpt,
                    Description = t.Description,
                    Technique = t.Technique,
                    Materials = t.Materials,
                    Location = t.Location
                };
                entity.WorkProjectTranslations.Add(existingTr);
            }
            else
            {
                existingTr.Title = t.Title;
                existingTr.Excerpt = t.Excerpt;
                existingTr.Description = t.Description;
                existingTr.Technique = t.Technique;
                existingTr.Materials = t.Materials;
                existingTr.Location = t.Location;
            }

            // Handle content blocks
            if (t.ContentBlocks is not null)
            {
                existingTr.WorkProjectContent ??= new WorkProjectContent();

                List<WorkProjectContentBlock> existingBlocks = existingTr.WorkProjectContent.WorkProjectContentBlocks.ToList();
                HashSet<int> updateBlockIds = t.ContentBlocks
                    .Where(cb => cb.Id > 0)
                    .Select(cb => cb.Id)
                    .ToHashSet();

                // Remove missing
                foreach (var b in existingBlocks
                             .Where(b => !updateBlockIds.Contains(b.Id)))
                {
                    context.Remove(b);
                }

                foreach (var blockDto in t.ContentBlocks)
                {
                    WorkProjectContentBlock block;

                    if (blockDto.Id > 0)
                    {
                        block = existingBlocks.First(b => b.Id == blockDto.Id);
                        block.DisplayOrder = blockDto.DisplayOrder;
                        block.ContentBlockType = Enum.Parse<ContentBlockType>(blockDto.BlockType, true);
                        block.Content = blockDto.Content ?? string.Empty;

                        if (blockDto.ImageToReplace is not null)
                        {
                            var uploaded = await imageService.UploadImageAsyncReturnImage(blockDto.ImageToReplace);
                            if (block.ImageId.HasValue)
                            {
                                await imageService.DeleteImageAsync(block.ImageId.Value);
                            }

                            block.Image = uploaded;
                            block.ImageId = uploaded.Id;
                        }
                        else if (blockDto.ExistingImage is null && block.ImageId.HasValue)
                        {
                            await imageService.DeleteImageAsync(block.ImageId.Value);
                            block.Image = null;
                            block.ImageId = null;
                        }
                    }
                    else
                    {
                        block = new WorkProjectContentBlock
                        {
                            DisplayOrder = blockDto.DisplayOrder,
                            ContentBlockType = Enum.Parse<ContentBlockType>(blockDto.BlockType, true),
                            Content = blockDto.Content ?? string.Empty
                        };

                        if (blockDto.ImageToReplace is not null)
                        {
                            var uploaded = await imageService.UploadImageAsyncReturnImage(blockDto.ImageToReplace);
                            block.Image = uploaded;
                            block.ImageId = uploaded.Id;
                        }

                        existingTr.WorkProjectContent.WorkProjectContentBlocks.Add(block);
                    }
                }
            }
        }

        context.WorkProjects.Update(entity);
        await context.SaveChangesAsync(cancellationToken);

        if (mainImageIdToDelete.HasValue)
        {
            await imageService.DeleteImageAsync(mainImageIdToDelete.Value);
        }

        return Convert(entity, httpContextAccessor);
    }


    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var project = await GetWorkProjectByIdOrDefault(id, cancellationToken);
        if (project is null)
        {
            return false;
        }


        var imageIds = project.WorkProjectTranslations
            .SelectMany(t => t.WorkProjectContent?.WorkProjectContentBlocks
                             ?? Enumerable.Empty<WorkProjectContentBlock>())
            .Select(b => b.ImageId)
            .Where(imageId => imageId.HasValue)
            .Select(imageId => imageId!.Value).ToList();

        if (project.MainImageId.HasValue)
        {
            imageIds.Add(project.MainImageId.Value);
        }

        context.Remove(project);
        await context.SaveChangesAsync(cancellationToken);

        foreach (var imageId in imageIds)
        {
            await imageService.DeleteImageAsync(imageId);
        }

        return true;
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return (await GetWorkProjectByIdOrDefault(id, cancellationToken)) is not null;
    }

    private Task<WorkProject?> GetWorkProjectByIdOrDefault(int id, CancellationToken cancellationToken = default)
    {
        return context.WorkProjects
            .Include(w => w.MainImage)
            .Include(w => w.WorkProjectTranslations)
            .ThenInclude(t => t.WorkProjectContent)
            .ThenInclude(c => c.WorkProjectContentBlocks)
            .ThenInclude(b => b.Image)
            .FirstOrDefaultAsync(w => w.Id == id, cancellationToken);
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
                b.Content,
                ImageDto.Convert(b.Image)
            )).ToList() ?? [];

        return new WorkProjectDto(
            workProject.Id,
            workProject.CompletionDate,
            workProject.Client,
            workProject.Dimensions,
            workProject.Duration.HasValue ? (int?)workProject.Duration.Value.TotalDays : null,
            ImageDto.Convert(workProject.MainImage),
            requestedCultureCode.ToString(),
            translation?.Title ?? "",
            translation?.Excerpt ?? "",
            translation?.Description,
            translation?.Technique,
            translation?.Materials,
            translation?.Location,
            blocks,
            workProject.WorkProjectTranslations.Select(t => new WorkProjectTranslationDto(
                t.LanguageCode.ToString(),
                t.Title,
                t.Excerpt,
                t.Description,
                t.Technique,
                t.Materials,
                t.Location,
                t.WorkProjectContent?.WorkProjectContentBlocks
                    .OrderBy(c => c.DisplayOrder)
                    .Select(c => new WorkProjectContentBlockDto(
                        c.Id,
                        c.DisplayOrder,
                        c.ContentBlockType.ToString(),
                        c.Content,
                        ImageDto.Convert(c.Image)
                    )).ToList()
            )).ToList()
        );
    }
}