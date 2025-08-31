using Al_Furat.Contracts.Dtos;
using Al_Furat.Contracts.Interfaces;
using Al_Furat.ImageService.Data;
using Al_Furat.ImageService.Interfaces;
using Al_Furat.ImageService.Models;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.ImageService.Services;

public class ImageService(ImageDbContext context, IImageStorage storage, ILogger<ImageService> logger)
    : IImageService
{
    public static readonly string BaseUrlPlaceholder = "{BASE_URL}";
    private readonly string[] _allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
    private const long MaxFileSize = 10 * 1024 * 1024; // 10MB

    public async Task<ImageInfoDto> UploadImageAsync(ImageUploadDto uploadDto)
    {
        var image = await UploadImageInternalAsync(uploadDto);
        return MapToDto(image);
    }

    public async Task<List<ImageInfoDto>> UploadMultipleImagesAsync(List<ImageUploadDto> uploadDtos)
    {
        var results = new List<ImageInfoDto>();
        foreach (var dto in uploadDtos)
        {
            try
            {
                var image = await UploadImageInternalAsync(dto);
                results.Add(MapToDto(image));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to upload image {FileName}", dto.File?.FileName);
            }
        }
        return results;
    }

    public async Task<ImageDto> UploadImageAsyncReturnImage(ImageUploadDto uploadDto)
    {
        var image = await UploadImageInternalAsync(uploadDto);
        return MapToImageDto(image);
    }

    public async Task<List<ImageDto>> UploadMultipleImagesAsyncReturnImage(List<ImageUploadDto> uploadDtos)
    {
        var results = new List<ImageDto>();
        foreach (var dto in uploadDtos)
        {
            try
            {
                var image = await UploadImageInternalAsync(dto);
                results.Add(MapToImageDto(image));
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to upload image {FileName}", dto.File?.FileName);
            }
        }
        return results;
    }

    public async Task<ImageInfoDto?> GetImageByIdAsync(int id)
    {
        var image = await context.Images.FirstOrDefaultAsync(i => i.Id == id);
        return image == null ? null : MapToDto(image);
    }

    public async Task<List<ImageInfoDto>> GetImagesByCategoryAsync(string category)
    {
        var images = await context.Images
            .Where(i => i.Category == category)
            .OrderBy(i => i.CreatedAt)
            .ToListAsync();
        return images.Select(MapToDto).ToList();
    }

    public async Task<List<ImageInfoDto>> GetImagesByEntityAsync(string entityType, int entityId)
    {
        var images = await context.Images
            .Where(i => i.EntityType == entityType && i.EntityId == entityId)
            .OrderBy(i => i.CreatedAt)
            .ToListAsync();
        return images.Select(MapToDto).ToList();
    }

    public async Task<List<ImageInfoDto>> GetImagesByIdsAsync(List<int> ids)
    {
        var images = await context.Images
            .Where(i => ids.Contains(i.Id))
            .Select(i => MapToDto(i))
            .ToListAsync();

        return images;
    }

    public async Task<List<ImageInfoDto>> GetAllImagesAsync()
    {
        var images = await context.Images
            .OrderBy(i => i.Category)
            .ThenBy(i => i.CreatedAt)
            .Select(i => MapToDto(i))
            .ToListAsync();
        
        return images;
    }

    public async Task<ImageInfoDto> UpdateImageMetadataAsync(int id, string? altText, string? caption)
    {
        var image = await context.Images.FirstOrDefaultAsync(i => i.Id == id);
        if (image == null) throw new ArgumentException("Image not found");

        image.AltText = altText;
        image.Caption = caption;
        image.UpdatedAt = DateTime.UtcNow;

        await context.SaveChangesAsync();
        return MapToDto(image);
    }

    public async Task<bool> DeleteImageAsync(int id)
    {
        var image = await context.Images.FirstOrDefaultAsync(i => i.Id == id);
        if (image == null) return false;

        var deleted = await storage.DeleteAsync(image.FilePath);

        context.Images.Remove(image);
        await context.SaveChangesAsync();
        return deleted;
    }

    public async Task<bool> DeleteImagesByEntityAsync(string entityType, int entityId)
    {
        var images = await context.Images
            .Where(i => i.EntityType == entityType && i.EntityId == entityId)
            .ToListAsync();

        foreach (var img in images)
        {
            await storage.DeleteAsync(img.FilePath);
        }

        context.Images.RemoveRange(images);
        await context.SaveChangesAsync();
        return true;
    }

    public Task<bool> IsValidImageFileAsync(IFormFile? file)
    {
        if (file == null || file.Length == 0 || file.Length > MaxFileSize) return Task.FromResult(false);
        var ext = Path.GetExtension(file.FileName)?.ToLowerInvariant();
        return Task.FromResult(_allowedExtensions.Contains(ext));
    }


    private async Task<Image> UploadImageInternalAsync(ImageUploadDto dto)
    {
        if (!await IsValidImageFileAsync(dto.File))
            throw new ArgumentException("Invalid image file");

        var relativePath = await storage.SaveAsync(dto.File!, dto.Category ?? "uploads");

        var image = new Image
        {
            FileName = Path.GetFileName(relativePath),
            FilePath = relativePath,
            Category = dto.Category,
            AltText = dto.AltText,
            Caption = dto.Caption,
            FileSize = dto.File!.Length,
            ContentType = dto.File.ContentType,
            EntityId = dto.EntityId,
            EntityType = dto.EntityType,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        context.Images.Add(image);
        await context.SaveChangesAsync();
        return image;
    }

    private static ImageInfoDto MapToDto(Image image)
        => new ImageInfoDto(
            Id: image.Id,
            FileName: image.FileName,
            FilePath: image.FilePath,
            Url: $"{BaseUrlPlaceholder}/{image.FilePath.Replace("\\", "/")}",
            AltText: image.AltText,
            Caption: image.Caption,
            Category: image.Category,
            FileSize: image.FileSize,
            ContentType: image.ContentType,
            UploadedAt: image.CreatedAt,
            EntityId: image.EntityId,
            EntityType: image.EntityType
        );

    private static ImageDto MapToImageDto(Image image)
        => new ImageDto(
            Id: image.Id,
            Url: $"{BaseUrlPlaceholder}/{image.FilePath.Replace("\\", "/")}",
            AltText: image.AltText,
            ContentType: image.ContentType,
            Caption: image.Caption
        );
}
