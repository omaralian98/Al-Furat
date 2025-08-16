using System.ComponentModel.DataAnnotations;

namespace Al_Furat.Server.Models;

public class GalleryItem : Entity
{
    [StringLength(200)]
    public string? Text { get; set; }
    
    public int? ColumnsCount { get; set; }
    
    public int? RowsCount { get; set; }
    
    public int DisplayOrder { get; set; }
    
    public int? ParentId { get; set; }
    
    public virtual GalleryItem? Parent { get; set; }
    public int? GalleryImageId { get; set; }
    public virtual Image? GalleryImage { get; set; }

    public virtual ICollection<GalleryItem> SubItems { get; set; } = [];
    public virtual ICollection<LocalizedContent> LocalizedContents { get; set; } = [];
}
