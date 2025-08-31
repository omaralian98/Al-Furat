namespace Al_Furat.Contracts.Dtos.BlogPosts;

public record CreateBlogPostDto(
    string Author,
    DateTime? PublishDate,
    int? ReadTimeInMinutes,
    ImageUploadDto? FeaturedImage,
    List<BlogPostTranslationDto>? Translations
);
