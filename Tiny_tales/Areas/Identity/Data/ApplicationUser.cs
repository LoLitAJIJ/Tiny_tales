using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Tiny_tales.Areas.Identity.Data;

public class ApplicationUser : IdentityUser
{
    [MaxLength(80)]
    [Display(Name = "Display name")]
    public string? DisplayName { get; set; } = "";

    [MaxLength(500)]
    public string? Bio { get; set; }
}

