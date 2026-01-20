using System.ComponentModel.DataAnnotations;

namespace Tiny_tales.Models.ViewModels
{
    public class EditProfileViewModel
    {
        [Required]
        [StringLength(30, MinimumLength = 2)]
        [Display(Name = "Display name")]
        public string DisplayName { get; set; } = "";

        [StringLength(500)]
        [Display(Name = "Bio")]
        public string? Bio { get; set; }

        // Read-only info
        public string Email { get; set; } = "";
        public string UserName { get; set; } = "";
    }
}
