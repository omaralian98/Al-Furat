namespace Al_Furat.Contracts.Dtos.GalleryItems;

public record GalleryConfigurationDto(
    int? PageSize,
    string? ItemSelector,
    int? ColumnWidth,
    int? Gutter,
    bool? PercentPosition,
    string? Stamp,
    bool? FitWidth,
    bool? OriginLeft,
    bool? OriginTop,
    string? ContainerStyle,
    bool? Resize,
    bool? InitLayout,
    bool? HorizontalOrder
);