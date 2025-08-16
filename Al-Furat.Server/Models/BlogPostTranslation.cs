using System.ComponentModel.DataAnnotations;
using Al_Furat.Server.Enums;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.Server.Models;

[Owned]
public class BlogPostTranslation : Entity
{
    public LanguageCode LanguageCode { get; set; }
    
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Excerpt { get; set; }

    [StringLength(10000)]
    public string? Content { get; set; }
}
