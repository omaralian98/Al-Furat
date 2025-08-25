using System.ComponentModel.DataAnnotations;

namespace Al_Furat.Server.Models;

public class CompanyProfile : Entity
{
    [EmailAddress]
    [StringLength(100)]
    public string? Email { get; set; }
    
    [StringLength(20)]
    public string? Phone { get; set; }

    public virtual List<SocialLink> SocialLinks { get; set; } = [];
    
    public virtual List<CompanyProfileTranslation> CompanyProfileTranslations { get; set; } = [];
}
