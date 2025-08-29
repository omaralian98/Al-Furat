namespace Al_Furat.Server.Dtos.BlogPosts;

public record CreateBlogPostDto(
    string Author,
    DateTime? PublishDate,
    int? ReadTimeInMinutes,
    ImageUploadDto? FeaturedImage,
    List<BlogPostTranslationDto>? Translations
);
