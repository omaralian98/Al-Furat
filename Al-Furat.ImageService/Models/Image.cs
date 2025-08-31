namespace Al_Furat.ImageService.Models;

public class Image
{
    public int Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string? Category { get; set; }
    public string? AltText { get; set; }
    public string? Caption { get; set; }
    public long FileSize { get; set; }
    public string? ContentType { get; set; }
    public int? EntityId { get; set; }
    public string? EntityType { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
