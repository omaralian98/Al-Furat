namespace Al_Furat.ImageService.Interfaces;

public interface IImageStorage
{
    Task<string> SaveAsync(IFormFile file, string category);
    Task<byte[]?> GetBytesAsync(string relativePath);
    Task<bool> DeleteAsync(string relativePath);
    Task<bool> ExistsAsync(string relativePath);
}
