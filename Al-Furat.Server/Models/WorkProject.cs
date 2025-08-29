using System.ComponentModel.DataAnnotations;

namespace Al_Furat.Server.Models;

public class WorkProject : Entity
{
    public DateTime? CompletionDate { get; set; }
    
    [StringLength(200)]
    public string? Client { get; set; }
    
    [StringLength(100)]
    public string? Dimensions { get; set; }
    
    [StringLength(100)]
    public TimeSpan? Duration { get; set; }
    
    public int? MainImageId { get; set; }
    public virtual Image? MainImage { get; set; }

    public virtual ICollection<WorkProjectTranslation> WorkProjectTranslations { get; set; } = [];
}
