using System.ComponentModel.DataAnnotations;
using Al_Furat.Server.Enums;

namespace Al_Furat.Server.Models;

public class TeamMemberTranslation
{
    public int? TeamMemberId { get; set; }
    
    public virtual TeamMember? TeamMember { get; set; }
    
    public LanguageCode LanguageCode { get; set; }
    
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;
    
    [StringLength(200)]
    public string? Role { get; set; }
    
    [StringLength(1000)]
    public string? Bio { get; set; }
}
