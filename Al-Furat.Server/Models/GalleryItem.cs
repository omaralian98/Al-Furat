namespace Al_Furat.Server.Models;

public class GalleryItem : Entity
{
    public int? DisplayOrder { get; set; }
    public int? GalleryImageId { get; set; }
    public virtual Image? GalleryImage { get; set; }
}
