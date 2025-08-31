using System.ComponentModel.DataAnnotations;
using Al_Furat.ApiModel.Enums;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.ApiModel.Models;

[Owned]
public class CompanyProfileTranslation : Entity
{
    public LanguageCode LanguageCode { get; set; }

    [StringLength(200)] public string? Name { get; set; }

    [StringLength(200)] public string? Location { get; set; }
}