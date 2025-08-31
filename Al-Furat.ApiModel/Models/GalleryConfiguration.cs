namespace Al_Furat.ApiModel.Models;

public class GalleryConfiguration : Entity
{
    public int? PageSize { get; set; }
    public string? ItemSelector { get; set; }
    public int? ColumnWidth { get; set; }
    public int? Gutter { get; set; }
    public bool? PercentPosition { get; set; }
    public string? Stamp { get; set; }
    public bool? FitWidth { get; set; }
    public bool? OriginLeft { get; set; }
    public bool? OriginTop { get; set; }
    public string? ContainerStyle { get; set; }
    public bool? Resize { get; set; }
    public bool? InitLayout { get; set; }
    public bool? HorizontalOrder { get; set; }
}