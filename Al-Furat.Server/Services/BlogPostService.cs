using Al_Furat.Server.Data;
using Al_Furat.Server.Dtos;
using Al_Furat.Server.Dtos.BlogPosts;
using Al_Furat.Server.Enums;
using Al_Furat.Server.Interfaces;
using Al_Furat.Server.Models;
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
            .Select(x => Convert(x, httpContextAccessor))
            .Skip((parameters.PageNumber - 1) * parameters.PageSize)
            .Take(parameters.PageSize)
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var total = await context.BlogPosts.CountAsync(cancellationToken);

        return PagedResultDto<BlogPostDto>.Create(
            items,
            total,
            parameters.PageNumber,
            parameters.PageSize
        );
    }

    public async Task<BlogPostDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var entity = await GetBlogPostByIdOrDefault(id, cancellationToken);

        return entity is null ? null : Convert(entity, httpContextAccessor);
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
            entity.FeaturedImage = uploaded;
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

        return Convert(entity, httpContextAccessor);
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

            entity.FeaturedImage = newImage;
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

        return Convert(entity, httpContextAccessor);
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

    private static BlogPostDto Convert(BlogPost blogPost, IHttpContextAccessor httpContextAccessor)
    {
        LanguageCode requestedCultureCode = httpContextAccessor.GetLanguageCode();

        var translation =
            blogPost.BlogPostTranslations.FirstOrDefault(x => x.LanguageCode == requestedCultureCode) ??
            blogPost.BlogPostTranslations.FirstOrDefault();

        return new BlogPostDto(
            blogPost.Id,
            blogPost.Author,
            blogPost.PublishDate,
            blogPost.ReadTimeInMinutes,
            ImageDto.Convert(blogPost.FeaturedImage),
            requestedCultureCode.ToString(),
            translation?.Title ?? string.Empty,
            translation?.Excerpt,
            translation?.Content,
            blogPost.BlogPostTranslations.Select(t => new BlogPostTranslationDto(
                t.LanguageCode.ToString(),
                t.Title,
                t.Excerpt,
                t.Content
            )).ToList()
        );
    }
}