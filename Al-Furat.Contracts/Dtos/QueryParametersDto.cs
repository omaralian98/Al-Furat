namespace Al_Furat.Contracts.Dtos;

public record QueryParametersDto(
    int PageNumber = 1,
    int PageSize = 10,
    string? SearchTerm = null,
    string? SortBy = null,
    string SortDirection = "asc",
    Dictionary<string, string>? Filters = null
)
{
    public const int MaxPageSize = 100;
    public const int DefaultPageSize = 10;
    
    public static QueryParametersDto Create(
        int pageNumber = 1,
        int pageSize = DefaultPageSize,
        string? searchTerm = null,
        string? sortBy = null,
        string sortDirection = "asc",
        Dictionary<string, string>? filters = null)
    {
        pageNumber = Math.Max(1, pageNumber);
        pageSize = Math.Min(Math.Max(1, pageSize), MaxPageSize);
        sortDirection = sortDirection.ToLowerInvariant() switch
        {
            "desc" => "desc",
            _ => "asc"
        };
        
        return new QueryParametersDto(
            PageNumber: pageNumber,
            PageSize: pageSize,
            SearchTerm: searchTerm?.Trim(),
            SortBy: sortBy?.Trim(),
            SortDirection: sortDirection,
            Filters: filters
        );
    }
    
    public static QueryParametersDto Create(QueryParametersDto? queryParametersDto)
    {
        return queryParametersDto is null
            ? Create()
            : Create(
                queryParametersDto.PageNumber,
                queryParametersDto.PageSize,
                queryParametersDto.SearchTerm,
                queryParametersDto.SortBy,
                queryParametersDto.SortDirection,
                queryParametersDto.Filters
            );
    }
} 
