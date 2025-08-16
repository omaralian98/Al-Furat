using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Al_Furat.Server.Models;

[Index(nameof(Email), IsUnique = true)]
public class TeamMember : Entity
{
    [Required]
    [EmailAddress]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;
    
    [StringLength(20)]
    public string? Phone { get; set; }
    public int? ProfileImageId { get; set; }
    
    public virtual Image? ProfileImage { get; set; }

    public virtual ICollection<SocialLink> SocialLinks { get; set; } = [];
    public virtual ICollection<TeamMemberTranslation> TeamMemberTranslations { get; set; } = [];
}