namespace Al_Furat.Server.Models;

public class GalleryItem : Entity
{
    public int? ColumnsCount { get; set; }
    
    public int? RowsCount { get; set; }
    
    public int DisplayOrder { get; set; }
    
    public int? GalleryImageId { get; set; }
    public virtual Image? GalleryImage { get; set; }

    public virtual ICollection<GalleryItem> SubItems { get; set; } = [];
    public virtual ICollection<GalleryItemTranslation> GalleryItemTranslations { get; set; } = [];
}