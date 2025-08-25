using Al_Furat.Server.Data;
using Al_Furat.Server.Dtos;
using Al_Furat.Server.Enums;
using Al_Furat.Server.Interfaces;
using Al_Furat.Server.Models;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.Server.Services;

public class BlogPostService(ApplicationDbContext context, IHttpContextAccessor httpContextAccessor)
    : IBlogPostService
{
    public async Task<PagedResultDto<BlogPostDto>> GetAllAsync(QueryParametersDto? queryParametersDto = null,
        CancellationToken cancellationToken = default)
    {
        var parameters = QueryParametersDto.Create(queryParametersDto);

        var items = await context.BlogPosts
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
        var entity = await context.BlogPosts
            .Include(b => b.BlogPostTranslations)
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

        return entity is null ? null : Convert(entity, httpContextAccessor);
    }

    public async Task<BlogPostDto> CreateAsync(BlogPost createDto, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
    }

    public async Task<BlogPostDto> UpdateAsync(BlogPost updateDto, CancellationToken cancellationToken = default)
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

    private static BlogPostDto Convert(BlogPost blogPost, IHttpContextAccessor httpContextAccessor)
    {
        LanguageCode requestedCultureCode = httpContextAccessor.GetLanguageCode();

        var translation = blogPost.BlogPostTranslations.FirstOrDefault(x => x.LanguageCode == requestedCultureCode) ??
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
            translation?.Content
        );
    }
}