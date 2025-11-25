using System.ComponentModel.DataAnnotations;

namespace SOOQ2025.ViewModel
{
    public class RetrailerVM
    {

        // prop Retralier  ت
        // اجر التجزئه
        public int IdRetrail { get; set; }
        [Required(ErrorMessage = "يجب إدخال العنوان ")]
        [StringLength(30)]
        public string? Address { get; set; }
        [Required(ErrorMessage = "يجب إدخال رقم الهاتف ")]
        //[Range(1, 9, ErrorMessage = "يتضمن 9 ارقام ")]
        public int Phone { get; set; }
        [Required(ErrorMessage = "يجب إدخال الاسم التجاري")]
        [StringLength(50)]
        public string? Nametrading { get; set; }
        [Required(ErrorMessage = "يجب إدخال الصورة الشخصية ")]

        public string? infocard { get; set; }

        [Required(ErrorMessage = "يجب إدخال صورة عقد المحل")]
        public string? Contracttrading { get; set; }
        public string UserId { get; set; }

        // Prop for SysUser



        [Required(ErrorMessage = "يجب إدخال الاسم الكامل ")]
        [StringLength(50)]
        public string FullName { get; set; } = null!;
        [StringLength(30)]

        public string Email { get; set; } = null!;
        public string Password { get; set; } =null!;
        [Compare("Password")]
        public string ConfirmPassword { get; set; } = null!;
     //   public int  IsActive { get; set; }
    }
}
