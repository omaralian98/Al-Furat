using Al_Furat.Server.Dtos;
using Al_Furat.Server.Models;

namespace Al_Furat.Server.Interfaces;

public interface IImageService
{
    public Task<ImageInfoDto> UploadImageAsync(ImageUploadDto uploadDto);
    public Task<List<ImageInfoDto>> UploadMultipleImagesAsync(List<ImageUploadDto> uploadDtos);
    public Task<Image> UploadImageAsyncReturnImage(ImageUploadDto uploadDto);
    public Task<List<Image>> UploadMultipleImagesAsyncReturnImage(List<ImageUploadDto> uploadDtos);
    
    public Task<ImageInfoDto?> GetImageByIdAsync(int id);
    public Task<List<ImageInfoDto>> GetImagesByCategoryAsync(string category);
    public Task<List<ImageInfoDto>> GetImagesByEntityAsync(string entityType, int entityId);
    public Task<List<ImageInfoDto>> GetAllImagesAsync();
    
    public Task<byte[]?> GetImageBytesAsync(string filePath);
    public Task<string?> GetImageContentTypeAsync(string filePath);
    public Task<bool> ImageExistsAsync(string filePath);
    
    public Task<ImageInfoDto> UpdateImageMetadataAsync(int id, string? altText, string? caption);
    
    public Task<bool> DeleteImageAsync(int id);
    public Task<bool> DeleteImagesByEntityAsync(string entityType, int entityId);
    
    public Task<string> GenerateUniqueFileNameAsync(string originalFileName, string category);
    public Task<bool> IsValidImageFileAsync(IFormFile? file);
    public Task<string> GetImageUrlAsync(string filePath);
    public Task<string> GetThumbnailUrlAsync(string filePath, int width = 150, int height = 150);
} 
 
 
 