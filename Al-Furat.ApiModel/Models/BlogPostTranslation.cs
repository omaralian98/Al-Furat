using System.ComponentModel.DataAnnotations;
using Al_Furat.ApiModel.Enums;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.ApiModel.Models;

[Owned]
public class BlogPostTranslation : Entity
{
    public LanguageCode LanguageCode { get; set; }

    [Required] [StringLength(200)] public string Title { get; set; } = string.Empty;

    [StringLength(500)] public string? Excerpt { get; set; }

    [StringLength(10000)] public string? Content { get; set; }
}