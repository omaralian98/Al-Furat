using Al_Furat.ImageService.Interfaces;

namespace Al_Furat.ImageService.Services;

public class LocalFileStorage : IImageStorage
{
    private readonly string _rootPath;

    public LocalFileStorage(IWebHostEnvironment env)
    {
        _rootPath = Path.Combine(env.WebRootPath, "images");
        if (!Directory.Exists(_rootPath))
        {
            Directory.CreateDirectory(_rootPath);
        }
    }

    public async Task<string> SaveAsync(IFormFile file, string category)
    {
        var dir = Path.Combine(_rootPath, category);
        Directory.CreateDirectory(dir);

        var uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
        var fullPath = Path.Combine(dir, uniqueFileName);

        await using var stream = new FileStream(fullPath, FileMode.Create);
        await file.CopyToAsync(stream);

        // Return relative path (to serve via HTTP)
        return Path.Combine("images", category, uniqueFileName).Replace("\\", "/");
    }

    public Task<byte[]?> GetBytesAsync(string relativePath)
    {
        var fullPath = Path.Combine(_rootPath, Path.GetFileName(relativePath));
        return File.Exists(fullPath) ? File.ReadAllBytesAsync(fullPath) : Task.FromResult<byte[]?>(null);
    }

    public Task<bool> DeleteAsync(string relativePath)
    {
        var fullPath = Path.Combine(_rootPath, Path.GetFileName(relativePath));
        if (!File.Exists(fullPath))
        {
            return Task.FromResult(false);
        }

        File.Delete(fullPath);
        return Task.FromResult(true);
    }

    public Task<bool> ExistsAsync(string relativePath)
    {
        var fullPath = Path.Combine(_rootPath, Path.GetFileName(relativePath));
        return Task.FromResult(File.Exists(fullPath));
    }
}