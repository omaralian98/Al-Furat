using System.ComponentModel.DataAnnotations;

namespace Al_Furat.Server.Models;

public class BlogPostTranslation : Entity
{
    public int? BlogPostId { get; set; }
    
    public virtual BlogPost? BlogPost { get; set; }
    
    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Excerpt { get; set; }

    [StringLength(10000)]
    public string? Content { get; set; }
}
