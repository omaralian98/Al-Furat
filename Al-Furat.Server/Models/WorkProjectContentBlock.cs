using System.ComponentModel.DataAnnotations;
using Al_Furat.Server.Enums;

namespace Al_Furat.Server.Models;

public class WorkProjectContentBlock : Entity
{
    public int DisplayOrder { get; set; }
    public ContentBlockType ContentBlockType { get; set; }
    
    [StringLength(5000)]
    public string Content { get; set; } = string.Empty;

    public int? ImageId { get; set; }
    public virtual Image? Image { get; set; }

    public int WorkProjectContentId { get; set; }
    public virtual WorkProjectContent WorkProjectContent { get; set; } = null!;
}
