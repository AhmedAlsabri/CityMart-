using System.ComponentModel.DataAnnotations;

namespace SOOQ2025.ViewModel
{
    public class LoginVM
    {
            [Required]
            [MinLength(6)]
            public string Email { get; set; } = null!;
            [Required]
            [MinLength(8)]
            public string Password { get; set; } = null!;
            public bool RememberMe { get; set; } = false;
 
    }
}
