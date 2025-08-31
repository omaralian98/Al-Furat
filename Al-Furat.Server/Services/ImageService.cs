// using Al_Furat.ApiModel.Data;
// using Al_Furat.ApiModel.Models;
// using Al_Furat.Server.Dtos;
// using Al_Furat.Server.Interfaces;
// using Microsoft.EntityFrameworkCore;
//
// namespace Al_Furat.Server.Services;
//
// public class ImageService(
//     ApplicationDbContext context,
//     IWebHostEnvironment environment,
//     ILogger<ImageService> logger) : IImageService
// {
//     private const string DefaultDirectory = "images";
//     private const string DefaultCategory = "uploads";
//     private readonly string _wwwrootPath = environment.WebRootPath;
//
//     private readonly string[] _allowedExtensions = [".jpg", ".jpeg", ".png", ".gif", ".webp"];
//     private readonly string[] _allowedMimeTypes = ["image/jpeg", "image/png", "image/gif", "image/webp"];
//
//     private const long MaxFileSize = 10 * 1024 * 1024; // Maximum file size (10MB)
//
//     public async Task<ImageInfoDto> UploadImageAsync(ImageUploadDto uploadDto)
//     {
//         var image = await UploadImageAsyncReturnImage(uploadDto);
//         
//         return MapToDto(image);
//     }
//
//     public async Task<Image> UploadImageAsyncReturnImage(ImageUploadDto uploadDto)
//     {
//         try
//         {
//             if (await IsValidImageFileAsync(uploadDto.File) == false)
//             {
//                 throw new ArgumentException("Invalid image file");
//             }
//
//             var uniqueFileName =
//                 await GenerateUniqueFileNameAsync(uploadDto.File!.FileName, uploadDto.Category ?? DefaultCategory);
//
//             var categoryPath = Path.Combine(_wwwrootPath, DefaultDirectory, uploadDto.Category ?? DefaultCategory);
//             Directory.CreateDirectory(categoryPath);
//
//             var fullFilePath = Path.Combine(categoryPath, uniqueFileName);
//             var relativeFilePath = $"{DefaultDirectory}/{uploadDto.Category ?? DefaultCategory}/{uniqueFileName}";
//
//             await using var stream = new FileStream(fullFilePath, FileMode.Create);
//             await uploadDto.File.CopyToAsync(stream);
//
//             var image = new Image
//             {
//                 FileName = uniqueFileName,
//                 FilePath = relativeFilePath,
//                 Category = uploadDto.Category ?? DefaultCategory,
//                 AltText = uploadDto.AltText,
//                 Caption = uploadDto.Caption,
//                 FileSize = uploadDto.File.Length,
//                 ContentType = uploadDto.File.ContentType,
//                 EntityId = uploadDto.EntityId,
//                 EntityType = uploadDto.EntityType
//             };
//
//             context.Images.Add(image);
//             await context.SaveChangesAsync();
//             
//             return image;
//         }
//         catch (Exception ex)
//         {
//             logger.LogError(ex, "Error uploading image: {FileName}", uploadDto.File?.FileName);
//             throw;
//         }
//     }
//
//     public async Task<List<ImageInfoDto>> UploadMultipleImagesAsync(List<ImageUploadDto> uploadDtos)
//     {
//         List<ImageInfoDto> results = [];
//
//         foreach (var uploadDto in uploadDtos)
//         {
//             try
//             {
//                 var result = await UploadImageAsync(uploadDto);
//                 results.Add(result);
//             }
//             catch (Exception ex)
//             {
//                 logger.LogError(ex, "Error uploading image: {FileName}", uploadDto.File?.FileName);
//             }
//         }
//
//         return results;
//     }
//     
//     public async Task<List<Image>> UploadMultipleImagesAsyncReturnImage(List<ImageUploadDto> uploadDtos)
//     {
//         List<Image> results = [];
//
//         foreach (var uploadDto in uploadDtos)
//         {
//             try
//             {
//                 var result = await UploadImageAsyncReturnImage(uploadDto);
//                 results.Add(result);
//             }
//             catch (Exception ex)
//             {
//                 logger.LogError(ex, "Error uploading image: {FileName}", uploadDto.File?.FileName);
//             }
//         }
//
//         return results;
//     }
//
//     public async Task<ImageInfoDto?> GetImageByIdAsync(int id)
//     {
//         var image = await context.Images
//             .FirstOrDefaultAsync(i => i.Id == id);
//
//         return image is not null ? MapToDto(image) : null;
//     }
//
//     public async Task<List<ImageInfoDto>> GetImagesByCategoryAsync(string category)
//     {
//         var images = await context.Images
//             .Where(i => i.Category == category)
//             .OrderBy(i => i.CreatedAt)
//             .ToListAsync();
//
//         return images.Select(MapToDto).ToList();
//     }
//
//     public async Task<List<ImageInfoDto>> GetImagesByEntityAsync(string entityType, int entityId)
//     {
//         var images = await context.Images
//             .Where(i => i.EntityType == entityType && i.EntityId == entityId)
//             .OrderBy(i => i.CreatedAt)
//             .ToListAsync();
//
//         return images.Select(MapToDto).ToList();
//     }
//
//     public async Task<List<ImageInfoDto>> GetAllImagesAsync()
//     {
//         var images = await context.Images
//             .OrderBy(i => i.Category)
//             .ThenBy(i => i.CreatedAt)
//             .ToListAsync();
//
//         return images.Select(MapToDto).ToList();
//     }
//
//     public async Task<byte[]?> GetImageBytesAsync(string filePath)
//     {
//         try
//         {
//             var fullPath = Path.Combine(environment.WebRootPath, filePath.TrimStart('/'));
//             if (File.Exists(fullPath))
//             {
//                 return await File.ReadAllBytesAsync(fullPath);
//             }
//
//             return null;
//         }
//         catch (Exception ex)
//         {
//             logger.LogError(ex, "Error reading image file: {FilePath}", filePath);
//             return null;
//         }
//     }
//
//     public Task<string?> GetImageContentTypeAsync(string filePath)
//     {
//         try
//         {
//             var fullPath = Path.Combine(environment.WebRootPath, filePath.TrimStart('/'));
//             if (File.Exists(fullPath) == false)
//             {
//                 return Task.FromResult<string?>(null);
//             }
//
//             var extension = Path.GetExtension(fullPath).ToLowerInvariant();
//             return Task.FromResult(extension switch
//             {
//                 ".jpg" or ".jpeg" => "image/jpeg",
//                 ".png" => "image/png",
//                 ".gif" => "image/gif",
//                 ".webp" => "image/webp",
//                 _ => "application/octet-stream"
//             })!;
//         }
//         catch (Exception ex)
//         {
//             logger.LogError(ex, "Error getting content type for: {FilePath}", filePath);
//             return Task.FromResult<string?>(null);
//         }
//     }
//
//     public Task<bool> ImageExistsAsync(string filePath)
//     {
//         try
//         {
//             var fullPath = Path.Combine(environment.WebRootPath, filePath.TrimStart('/'));
//             return Task.FromResult(File.Exists(fullPath));
//         }
//         catch
//         {
//             return Task.FromResult(false);
//         }
//     }
//
//     public async Task<ImageInfoDto> UpdateImageMetadataAsync(int id, string? altText, string? caption)
//     {
//         var image = await context.Images
//             .FirstOrDefaultAsync(i => i.Id == id);
//
//         if (image is null)
//         {
//             throw new ArgumentException("Image not found");
//         }
//
//         image.AltText = altText;
//         image.Caption = caption;
//         image.UpdatedAt = DateTime.UtcNow;
//
//         await context.SaveChangesAsync();
//
//         return MapToDto(image);
//     }
//
//     public async Task<bool> DeleteImageAsync(int id)
//     {
//         var image = await context.Images
//             .FirstOrDefaultAsync(i => i.Id == id);
//
//         if (image is null)
//         {
//             return false;
//         }
//
//         try
//         {
//             var fullPath = Path.Combine(_wwwrootPath, image.FilePath.TrimStart('/'));
//             if (File.Exists(fullPath))
//             {
//                 File.Delete(fullPath);
//             }
//
//             context.Remove(image);
//             await context.SaveChangesAsync();
//             return true;
//         }
//         catch (Exception ex)
//         {
//             logger.LogError(ex, "Error deleting image: {Id}", id);
//             return false;
//         }
//     }
//
//     public async Task<bool> DeleteImagesByEntityAsync(string entityType, int entityId)
//     {
//         var images = await context.Images
//             .Where(i => i.EntityType == entityType && i.EntityId == entityId)
//             .ToListAsync();
//
//         if (images.Count == 0)
//         {
//             return true;
//         }
//
//         try
//         {
//             foreach (var image in images)
//             {
//                 var fullPath = Path.Combine(_wwwrootPath, image.FilePath.TrimStart('/'));
//                 if (File.Exists(fullPath))
//                 {
//                     File.Delete(fullPath);
//                 }
//             }
//
//             context.RemoveRange(images);
//             await context.SaveChangesAsync();
//             return true;
//         }
//         catch (Exception ex)
//         {
//             logger.LogError(ex, "Error deleting images for entity: {EntityType} {EntityId}", entityType, entityId);
//             return false;
//         }
//     }
//
//     public Task<string> GenerateUniqueFileNameAsync(string originalFileName, string category)
//     {
//         var extension = Path.GetExtension(originalFileName).ToLowerInvariant();
//         var baseName = Path.GetFileNameWithoutExtension(originalFileName);
//         var timestamp = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss");
//         var random = Guid.NewGuid().ToString("N")[..8];
//
//         return Task.FromResult($"{baseName}_{timestamp}_{random}{extension}");
//     }
//
//     public Task<bool> IsValidImageFileAsync(IFormFile? file)
//     {
//         var extension = Path.GetExtension(file?.FileName)?.ToLowerInvariant();
//
//         return Task.FromResult(file is not null &&
//                                file.Length != 0 &&
//                                file.Length <= MaxFileSize &&
//                                _allowedExtensions.Contains(extension) &&
//                                _allowedMimeTypes.Contains(file.ContentType));
//     }
//
//     public Task<string> GetImageUrlAsync(string filePath)
//     {
//         var relativePath = filePath.Replace("wwwroot/", "").Replace("\\", "/");
//         return Task.FromResult($"/{relativePath}");
//     }
//
//     public async Task<string> GetThumbnailUrlAsync(string filePath, int width = 150, int height = 150)
//     {
//         // Possible feature
//         return await GetImageUrlAsync(filePath);
//     }
//
//     private static ImageInfoDto MapToDto(Image image)
//     {
//         return new ImageInfoDto(Id: image.Id, FileName: image.FileName, FilePath: image.FilePath, Url: image.Url,
//             AltText: image.AltText, Caption: image.Caption, Category: image.Category, FileSize: image.FileSize,
//             ContentType: image.ContentType, UploadedAt: image.CreatedAt, EntityId: image.EntityId,
//             EntityType: image.EntityType);
//     }
// }