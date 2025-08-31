namespace Al_Furat.Contracts.Dtos.BlogPosts;

public record UpdateBlogPostDto(
    int Id,
    string Author,
    DateTime? PublishDate,
    int? ReadTimeInMinutes,
    ImageDto? FeaturedImage,
    ImageUploadDto? FeaturedImageToReplace,
    List<BlogPostTranslationDto>? Translations
);
