using System.ComponentModel.DataAnnotations;

namespace SOOQ2025.ViewModel
{
    public class UserVM
    {
        public string Id { get; set; } =null!;

        [Required(ErrorMessage = "يجب إدخال الاسم الكامل ")]
        [StringLength(50)]
        public string Fullname { get; set; } = null!;

        [Required(ErrorMessage = "يجب إدخال الايميل ")]
        [StringLength(30)]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "يجب إدخال كلمه المرور ")]
        [MinLength(8)]
        public string? Password { get; set; } = null!;


        [Compare("Password")]
        [Required(ErrorMessage = " لا تطابق كلمة المرور ")]
        public string? ConfirmPassword { get; set; } = null!;

        public int IsActive { get; set; } = 1;
    }
}
