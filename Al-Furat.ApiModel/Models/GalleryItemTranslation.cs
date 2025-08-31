using System.ComponentModel.DataAnnotations;
using Al_Furat.ApiModel.Enums;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.ApiModel.Models;

[Owned]
public class GalleryItemTranslation : Entity
{
    public LanguageCode LanguageCode { get; set; }

    [StringLength(200)] public string? Text { get; set; }
}