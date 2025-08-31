using Al_Furat.ApiModel.Data;
using Al_Furat.ApiModel.Enums;
using Al_Furat.ApiModel.Models;
using Al_Furat.Contracts.Dtos;
using Al_Furat.Contracts.Dtos.BlogPosts;
using Al_Furat.Contracts.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.Server.Services;

public class BlogPostService(
    ApplicationDbContext context,
    IImageService imageService,
    IHttpContextAccessor httpContextAccessor)
    : IBlogPostService
{
    public async Task<PagedResultDto<BlogPostDto>> GetAllAsync(QueryParametersDto? queryParametersDto = null,
        CancellationToken cancellationToken = default)
    {
        var parameters = QueryParametersDto.Create(queryParametersDto);

        var items = await context.BlogPosts
            .Include(b => b.FeaturedImage)
            .OrderByDescending(b => b.PublishDate)
            .Skip((parameters.PageNumber - 1) * parameters.PageSize)
            .Take(parameters.PageSize)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var total = await context.BlogPosts.CountAsync(cancellationToken);

        List<BlogPostDto> itemsDtos = [];

        foreach (var item in items)
        {
            itemsDtos.Add(await ConvertAsync(item));
        }
        
        return PagedResultDto<BlogPostDto>.Create(
            itemsDtos,
            total,
            parameters.PageNumber,
            parameters.PageSize
        );
    }

    public async Task<BlogPostDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await GetBlogPostByIdOrDefault(id, cancellationToken);

        return entity is null ? null : await ConvertAsync(entity);
    }

    public async Task<BlogPostDto> CreateAsync(CreateBlogPostDto createDto,
        CancellationToken cancellationToken = default)
    {
        var entity = new BlogPost
        {
            Author = createDto.Author,
            PublishDate = createDto.PublishDate ?? DateTime.UtcNow,
            ReadTimeInMinutes = createDto.ReadTimeInMinutes ?? 0
        };

        int? featuredImageIdToDelete = null;

        if (createDto.FeaturedImage is not null)
        {
            var uploaded = await imageService.UploadImageAsyncReturnImage(createDto.FeaturedImage);
            
            entity.FeaturedImageId = uploaded.Id;
        }

        if (createDto.Translations is not null && createDto.Translations.Count > 0)
        {
            foreach (var t in createDto.Translations)
            {
                if (Enum.TryParse<LanguageCode>(t.LanguageCode, ignoreCase: true, out var languageCode) == false)
                {
                    continue;
                }

                var translation = new BlogPostTranslation
                {
                    LanguageCode = languageCode,
                    Title = t.Title,
                    Excerpt = t.Excerpt,
                    Content = t.Content
                };

                entity.BlogPostTranslations.Add(translation);
            }
        }

        await context.BlogPosts.AddAsync(entity, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        if (featuredImageIdToDelete.HasValue)
        {
            await imageService.DeleteImageAsync(featuredImageIdToDelete.Value);
        }

        return await ConvertAsync(entity);
    }

    public async Task<BlogPostDto> UpdateAsync(UpdateBlogPostDto updateDto,
        CancellationToken cancellationToken = default)
    {
        var entity = await GetBlogPostByIdOrDefault(updateDto.Id, cancellationToken);

        if (entity is null)
        {
            throw new ArgumentException("Blog post not found");
        }

        entity.Author = updateDto.Author;
        entity.PublishDate = updateDto.PublishDate ?? entity.PublishDate;
        entity.ReadTimeInMinutes = updateDto.ReadTimeInMinutes ?? entity.ReadTimeInMinutes;

        int? featuredImageIdToDelete = null;

        if (updateDto.FeaturedImageToReplace is not null)
        {
            var newImage = await imageService.UploadImageAsyncReturnImage(updateDto.FeaturedImageToReplace);
            if (entity.FeaturedImageId.HasValue)
            {
                featuredImageIdToDelete = entity.FeaturedImageId.Value;
            }

            entity.FeaturedImageId = newImage.Id;
        }
        else if (updateDto.FeaturedImage is null && entity.FeaturedImageId.HasValue)
        {
            featuredImageIdToDelete = entity.FeaturedImageId.Value;
            entity.FeaturedImage = null;
            entity.FeaturedImageId = null;
        }

        HashSet<LanguageCode> dtoLangCodes = (updateDto.Translations ?? [])
            .Select(t =>
                Enum.TryParse<LanguageCode>(t.LanguageCode, ignoreCase: true, out var lc) ? lc : (LanguageCode?)null
            )
            .Where(x => x.HasValue)
            .Select(x => x!.Value)
            .ToHashSet();

        foreach (var trToRemove in entity.BlogPostTranslations
                     .Where(tr => !dtoLangCodes.Contains(tr.LanguageCode))
                     .ToList())
        {
            entity.BlogPostTranslations.Remove(trToRemove);
        }

        if (updateDto.Translations is not null)
        {
            foreach (var tDto in updateDto.Translations)
            {
                if (!Enum.TryParse<LanguageCode>(tDto.LanguageCode, ignoreCase: true, out var lang))
                {
                    continue;
                }

                var existing = entity.BlogPostTranslations.FirstOrDefault(x => x.LanguageCode == lang);
                if (existing is null)
                {
                    var newTranslation = new BlogPostTranslation
                    {
                        LanguageCode = lang,
                        Title = tDto.Title,
                        Excerpt = tDto.Excerpt,
                        Content = tDto.Content
                    };
                    entity.BlogPostTranslations.Add(newTranslation);
                }
                else
                {
                    existing.Title = tDto.Title;
                    existing.Excerpt = tDto.Excerpt;
                    existing.Content = tDto.Content;
                }
            }
        }

        context.BlogPosts.Update(entity);
        await context.SaveChangesAsync(cancellationToken);

        if (featuredImageIdToDelete.HasValue)
        {
            await imageService.DeleteImageAsync(featuredImageIdToDelete.Value);
        }

        return await ConvertAsync(entity);
    }


    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var blogPost = await GetBlogPostByIdOrDefault(id, cancellationToken);
        if (blogPost is null)
        {
            return false;
        }

        var imageId = blogPost.FeaturedImageId;
        context.Remove(blogPost);
        await context.SaveChangesAsync(cancellationToken);

        if (imageId.HasValue)
        {
            await imageService.DeleteImageAsync(imageId.Value);
        }

        return true;
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken cancellationToken = default)
    {
        return (await GetBlogPostByIdOrDefault(id, cancellationToken)) is not null;
    }

    private Task<BlogPost?> GetBlogPostByIdOrDefault(int id, CancellationToken cancellationToken = default)
    {
        return context.BlogPosts
            .Include(bp => bp.FeaturedImage)
            .FirstOrDefaultAsync(bp => bp.Id == id, cancellationToken);
    }

    public async Task<BlogPostDto> ConvertAsync(BlogPost blogPost)
    {
        LanguageCode requestedCultureCode = httpContextAccessor.GetLanguageCode();

        var translation =
            blogPost.BlogPostTranslations.FirstOrDefault(x => x.LanguageCode == requestedCultureCode) ??
            blogPost.BlogPostTranslations.FirstOrDefault();

        List<int?> allImageIds = [blogPost.FeaturedImage?.ImageId];
        

        var imagesLookup = await GetImageDtosLookupAsync(allImageIds);

        ImageDto? featuredImageDto = blogPost.FeaturedImage?.ImageId is { } fid && imagesLookup.TryGetValue(fid, out var fDto) ? fDto : null;

        var translationsDto = blogPost.BlogPostTranslations
            .Select(t => new BlogPostTranslationDto(t.LanguageCode.ToString(), t.Title, t.Excerpt, t.Content))
            .ToList();

        return new BlogPostDto(
            blogPost.Id,
            blogPost.Author,
            blogPost.PublishDate,
            blogPost.ReadTimeInMinutes,
            featuredImageDto,
            requestedCultureCode.ToString(),
            translation?.Title ?? string.Empty,
            translation?.Excerpt,
            translation?.Content,
            translationsDto
        );
    }
    private async Task<Dictionary<int, ImageDto?>> GetImageDtosLookupAsync(IEnumerable<int?> maybeIds)
    {
        List<int> ids = maybeIds
            .Where(id => id is > 0)
            .Select(id => id!.Value)
            .Distinct()
            .ToList();

        Dictionary<int, ImageDto?> lookup = new Dictionary<int, ImageDto?>();

        if (ids.Count == 0)
        {
            return lookup;
        }

        try
        {
            var infos = await imageService.GetImagesByIdsAsync(ids);
            foreach (var info in infos)
            {
                lookup[info.Id] = new ImageDto(info.Id, info.Url, info.AltText, info.ContentType, info.Caption);
            }

            // ensure any missing ids are present with null
            foreach (var id in ids.Where(id => !lookup.ContainsKey(id)))
            {
                lookup[id] = null;
            }

            return lookup;
        }
        catch
        {
            var tasks = ids.Select(async id =>
            {
                try
                {
                    var info = await imageService.GetImageByIdAsync(id);
                    return (id,
                        info is null
                            ? null
                            : new ImageDto(info.Id, info.Url, info.AltText, info.ContentType, info.Caption));
                }
                catch
                {
                    return (id, null);
                }
            });

            (int id, ImageDto?)[] results = await Task.WhenAll(tasks);
            foreach (var (id, dto) in results)
            {
                lookup[id] = dto;
            }

            return lookup;
        }
    }
}