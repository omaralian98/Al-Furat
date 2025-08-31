namespace Al_Furat.Contracts.Dtos.WorkProjects;

public record WorkProjectContentBlockDto(
    int Id,
    int DisplayOrder,
    string BlockType,
    string? Content,
    ImageDto? Image
);

public record CreateWorkProjectContentBlockDto(
    int DisplayOrder,
    string BlockType,
    string? Content,
    ImageUploadDto? Image
);


public record UpdateWorkProjectContentBlockDto(
    int Id,
    int DisplayOrder,
    string BlockType,
    string? Content,
    ImageDto? ExistingImage,
    ImageUploadDto? ImageToReplace
);