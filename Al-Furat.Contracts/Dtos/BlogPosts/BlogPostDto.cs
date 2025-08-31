namespace Al_Furat.Contracts.Dtos.BlogPosts;

public record BlogPostDto(
    int Id,
    string Author,
    DateTime PublishDate,
    int ReadTimeInMinutes,
    ImageDto? FeaturedImage,
    string LanguageCode,
    string Title,
    string? Excerpt,
    string? Content,
    List<BlogPostTranslationDto> Translations
);
