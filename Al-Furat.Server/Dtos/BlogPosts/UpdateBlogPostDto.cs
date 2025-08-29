namespace Al_Furat.Server.Dtos.BlogPosts;

public record UpdateBlogPostDto(
    int Id,
    string Author,
    DateTime? PublishDate,
    int? ReadTimeInMinutes,
    ImageDto? FeaturedImage,
    ImageUploadDto? FeaturedImageToReplace,
    List<BlogPostTranslationDto>? Translations
);
