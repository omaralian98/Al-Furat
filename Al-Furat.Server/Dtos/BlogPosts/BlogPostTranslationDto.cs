namespace Al_Furat.Server.Dtos.BlogPosts;

public record BlogPostTranslationDto(
    string LanguageCode,
    string Title,
    string? Excerpt,
    string? Content
);
