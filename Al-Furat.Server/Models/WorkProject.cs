using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.Server.Models;

[Index(nameof(Technique))]
public class WorkProject : Entity
{
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;
    
    [StringLength(2000)]
    public string? Description { get; set; }
    
    [StringLength(200)]
    public string? Technique { get; set; }
    
    [StringLength(500)]
    public string? Materials { get; set; }
    
    public DateTime? CompletionDate { get; set; }
    
    [StringLength(200)]
    public string? Client { get; set; }
    
    [StringLength(200)]
    public string? Location { get; set; }
    
    [StringLength(100)]
    public string? Dimensions { get; set; }
    
    [StringLength(100)]
    public string? Duration { get; set; }
    
    public int? MainImageId { get; set; }
    public virtual Image? MainImage { get; set; }

    public virtual ICollection<Image> GalleryImages { get; set; } = [];
    public virtual ICollection<LocalizedContent> LocalizedContents { get; set; } = new List<LocalizedContent>();
}
