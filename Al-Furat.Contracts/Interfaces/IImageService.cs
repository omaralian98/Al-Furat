using Al_Furat.Contracts.Dtos;
using Microsoft.AspNetCore.Http;

namespace Al_Furat.Contracts.Interfaces;

public interface IImageService
{
    Task<ImageInfoDto> UploadImageAsync(ImageUploadDto uploadDto);
    Task<List<ImageInfoDto>> UploadMultipleImagesAsync(List<ImageUploadDto> uploadDtos);
    Task<ImageDto> UploadImageAsyncReturnImage(ImageUploadDto uploadDto);
    Task<List<ImageDto>> UploadMultipleImagesAsyncReturnImage(List<ImageUploadDto> uploadDtos);
    Task<ImageInfoDto?> GetImageByIdAsync(int id);
    Task<List<ImageInfoDto>> GetImagesByCategoryAsync(string category);
    Task<List<ImageInfoDto>> GetImagesByEntityAsync(string entityType, int entityId);
    Task<List<ImageInfoDto>> GetImagesByIdsAsync(List<int> ids);
    Task<List<ImageInfoDto>> GetAllImagesAsync();
    Task<ImageInfoDto> UpdateImageMetadataAsync(int id, string? altText, string? caption);
    Task<bool> DeleteImageAsync(int id);
    Task<bool> DeleteImagesByEntityAsync(string entityType, int entityId);
    Task<bool> IsValidImageFileAsync(IFormFile? file);
}
