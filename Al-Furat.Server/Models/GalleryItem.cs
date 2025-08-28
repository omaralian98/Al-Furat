namespace Al_Furat.Server.Models;

public class GalleryItem : Entity
{
    public int? DisplayOrder { get; set; }
    public int? ImageId { get; set; }
    public virtual Image? Image { get; set; }

    public virtual ICollection<Image> SubImages { get; set; } = [];
    
    public virtual ICollection<GalleryItemTranslation> GalleryItemTranslations { get; set; } = [];
}
