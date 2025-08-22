using System.ComponentModel.DataAnnotations;
using Al_Furat.Server.Enums;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.Server.Models;

[Index(nameof(Technique))]
public class WorkProjectTranslation : Entity
{
    public LanguageCode LanguageCode { get; set; }
    
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;
    
    [StringLength(500)]
    public string? Excerpt { get; set; }
    
    [StringLength(10000)]
    public string? Description { get; set; }
    
    [StringLength(200)]
    public string? Technique { get; set; }
    
    [StringLength(500)]
    public string? Materials { get; set; }
    
    [StringLength(200)]
    public string? Location { get; set; }
    
    public int? WorkProjectContentId { get; set; }
    public virtual WorkProjectContent? WorkProjectContent { get; set; }
}