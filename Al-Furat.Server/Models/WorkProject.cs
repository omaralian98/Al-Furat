using System.ComponentModel.DataAnnotations;
using Al_Furat.Server.Enums;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.Server.Models;

public class WorkProject : Entity
{
    public DateTime? CompletionDate { get; set; }
    
    [StringLength(200)]
    public string? Client { get; set; }
    
    [StringLength(100)]
    public Dimension? Dimensions { get; set; }
    
    [StringLength(100)]
    public TimeSpan? Duration { get; set; }
    
    public int? MainImageId { get; set; }
    public virtual Image? MainImage { get; set; }

    public virtual ICollection<Image> GalleryImages { get; set; } = [];
    public virtual ICollection<WorkProjectTranslation> WorkProjectTranslations { get; set; } = [];
}
