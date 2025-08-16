using System.ComponentModel.DataAnnotations;
using Al_Furat.Server.Enums;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.Server.Models;

[Owned]
public class TeamMemberTranslation : Entity
{
    public LanguageCode LanguageCode { get; set; }
    
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(200)]
    public string? Role { get; set; }
    
    [StringLength(1000)]
    public string? Bio { get; set; }
}
