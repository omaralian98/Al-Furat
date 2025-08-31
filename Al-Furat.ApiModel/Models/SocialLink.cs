using System.ComponentModel.DataAnnotations;
using Al_Furat.ApiModel.Enums;

namespace Al_Furat.ApiModel.Models;

public class SocialLink : Entity
{
    [Required] public Platform Platform { get; set; }

    [Required] [StringLength(500)] public string Url { get; set; } = string.Empty;
}