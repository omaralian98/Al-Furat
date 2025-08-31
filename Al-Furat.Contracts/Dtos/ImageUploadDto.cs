using Microsoft.AspNetCore.Http;

namespace Al_Furat.Contracts.Dtos;

public record ImageUploadDto(
    IFormFile? File,
    string? AltText = null,
    string? Caption = null,
    string? Category = null,
    int? EntityId = null,
    string? EntityType = null
);
