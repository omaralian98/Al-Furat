using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.Server.Models;

[Index(nameof(Category))]
[Index(nameof(EntityType))]
[Index(nameof(EntityId))]
public class Image : Entity
{
    [Required]
    [StringLength(255)]
    public string FileName { get; set; } = string.Empty;
    
    [Required]
    [StringLength(500)]
    public string FilePath { get; set; } = string.Empty;
    
    [Required]
    [StringLength(100)]
    public string Category { get; set; } = string.Empty;
    
    [StringLength(200)]
    public string? AltText { get; set; }
    
    [StringLength(500)]
    public string? Caption { get; set; }
    
    public long FileSize { get; set; }
    
    [Required]
    [StringLength(100)]
    public string ContentType { get; set; } = string.Empty;
    
    public int? EntityId { get; set; }
    
    [StringLength(100)]
    public string? EntityType { get; set; }
    
    
    [NotMapped]
    public string Url => $"/images/{Category}/{FileName}";
    
    [NotMapped]
    public string FullPath => Path.Combine("wwwroot", FilePath.TrimStart('/'));
}
