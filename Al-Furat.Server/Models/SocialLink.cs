using System.ComponentModel.DataAnnotations;
using Al_Furat.Server.Enums;

namespace Al_Furat.Server.Models;

public class SocialLink : Entity
{
    [Required]
    public Platform Platform { get; set; }
    
    [Required]
    [StringLength(500)]
    public string Url { get; set; } = string.Empty;
    
    public int TeamMemberId { get; set; }
    public virtual TeamMember TeamMember { get; set; } = null!;
}
