using System.ComponentModel.DataAnnotations;

namespace Al_Furat.Server.Models;

public class Message : Entity
{
    [StringLength(100)]
    public string? Name { get; set; }
    
    [EmailAddress]
    [StringLength(100)]
    public string? Email { get; set; }
    
    [Required]
    [StringLength(2000)]
    public string MessageContent { get; set; } = string.Empty;
    
    public bool IsRead { get; set; }
}
