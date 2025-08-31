namespace Al_Furat.Contracts.Dtos.BlogPosts;

public record BlogPostTranslationDto(
    string LanguageCode,
    string Title,
    string? Excerpt,
    string? Content
);
