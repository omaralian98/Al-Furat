using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.Server.Models;

[Index(nameof(Author))]
[Index(nameof(PublishDate))]
public class BlogPost : Entity
{
    [Required]
    [StringLength(100)]
    public string Author { get; set; } = string.Empty;
    public DateTime PublishDate { get; set; } = DateTime.UtcNow;
    public int ReadTimeInMinutes { get; set; }
    
    public int? FeaturedImageId { get; set; }
    public virtual Image? FeaturedImage { get; set; }

    public virtual ICollection<BlogPostTranslation> BlogPostTranslations { get; set; } = [];
}