using System.Net.Http.Json;
using Al_Furat.Contracts.Dtos;
using Al_Furat.Contracts.Interfaces;
using Microsoft.AspNetCore.Http;

namespace Al_Furat.ImageServiceClient;

public class ImageServiceHttpClient(HttpClient httpClient) : IImageService
{
    public async Task<ImageInfoDto> UploadImageAsync(ImageUploadDto uploadDto)
    {
        using var content = new MultipartFormDataContent();
        content.Add(new StreamContent(uploadDto.File?.OpenReadStream()), "file", uploadDto.File.FileName);
        content.Add(new StringContent(uploadDto.Category ?? ""), "Category");
        content.Add(new StringContent(uploadDto.EntityType ?? ""), "EntityType");
        content.Add(new StringContent(uploadDto.EntityId.ToString()), "EntityId");

        var response = await httpClient.PostAsync("api/images/upload", content);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<ImageInfoDto>())!;
    }

    public async Task<List<ImageInfoDto>> UploadMultipleImagesAsync(List<ImageUploadDto> uploadDtos)
    {
        using var content = new MultipartFormDataContent();
        foreach (var dto in uploadDtos)
        {
            content.Add(new StreamContent(dto.File.OpenReadStream()), "files", dto.File.FileName);
            content.Add(new StringContent(dto.Category ?? ""), "Category");
            content.Add(new StringContent(dto.EntityType ?? ""), "EntityType");
            content.Add(new StringContent(dto.EntityId.ToString()), "EntityId");
        }

        var response = await httpClient.PostAsync("api/images/upload/multiple", content);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<List<ImageInfoDto>>())!;
    }

    public async Task<ImageDto> UploadImageAsyncReturnImage(ImageUploadDto uploadDto)
    {
        // You may want a separate endpoint for this, but for now reuse `UploadImageAsync` and fetch the Image
        var info = await UploadImageAsync(uploadDto);
        var image = await GetImageByIdAsync(info.Id);
        if (image is null)
            throw new InvalidOperationException("Uploaded image could not be retrieved.");
        return new ImageDto(info.Id, info.Url, info.AltText, info.ContentType, info.Caption);
    }

    public async Task<List<ImageDto>> UploadMultipleImagesAsyncReturnImage(List<ImageUploadDto> uploadDtos)
    {
        var infos = await UploadMultipleImagesAsync(uploadDtos);
        return infos.Select(i => new ImageDto(i.Id, i.Url, i.AltText, i.ContentType, i.Caption)).ToList();
    }

    public async Task<ImageInfoDto?> GetImageByIdAsync(int id) =>
        await httpClient.GetFromJsonAsync<ImageInfoDto>($"api/images/{id}");

    public async Task<List<ImageInfoDto>> GetImagesByCategoryAsync(string category) =>
        await httpClient.GetFromJsonAsync<List<ImageInfoDto>>($"api/images/category/{category}") ?? [];

    public async Task<List<ImageInfoDto>> GetImagesByEntityAsync(string entityType, int entityId) =>
        await httpClient.GetFromJsonAsync<List<ImageInfoDto>>($"api/images/entity/{entityType}/{entityId}") ?? [];

    public async Task<List<ImageInfoDto>> GetImagesByIdsAsync(List<int> ids)
    {
        if (ids.Count == 0)
        {
            return [];
        }

        var response = await httpClient.PostAsJsonAsync("api/images/batch", ids);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<ImageInfoDto>>() ?? new List<ImageInfoDto>();
    }

    public async Task<List<ImageInfoDto>> GetAllImagesAsync() =>
        await httpClient.GetFromJsonAsync<List<ImageInfoDto>>("api/images/all") ?? [];

    public async Task<ImageInfoDto> UpdateImageMetadataAsync(int id, string? altText, string? caption)
    {
        var response = await httpClient.PutAsJsonAsync($"api/images/{id}", new UpdateImageMetadataDto(altText, caption));
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<ImageInfoDto>())!;
    }

    public async Task<bool> DeleteImageAsync(int id)
    {
        var response = await httpClient.DeleteAsync($"api/images/{id}");
        return response.IsSuccessStatusCode;
    }

    public async Task<bool> DeleteImagesByEntityAsync(string entityType, int entityId)
    {
        var response = await httpClient.DeleteAsync($"api/images/entity/{entityType}/{entityId}");
        return response.IsSuccessStatusCode;
    }

    public Task<bool> IsValidImageFileAsync(IFormFile? file)
    {
        if (file == null) return Task.FromResult(false);
        var allowed = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" };
        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        return Task.FromResult(allowed.Contains(ext));
    }
}
