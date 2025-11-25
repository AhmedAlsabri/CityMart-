using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace SOOQ2025.ViewModel
{
    public class WholesalerVM
    {
        // خصائص تاجر الجمله  prop for wholesaler
        public int IdWho { get; set; }
        [Required(ErrorMessage = "يجب إدخال العنوان ")]

        [StringLength(30)]
        public string? Address { get; set; }
        [Required(ErrorMessage = "يجب إدخال رقم الهاتف ")]

       // [Range(0, 9, ErrorMessage = "يتضمن 9 ارقام ")]
        public int Phone { get; set; }
        [Required(ErrorMessage = "يجب إدخال الاسم التجاري")]
        [StringLength(50)]
        public string? Nametrading { get; set; }

        [Required(ErrorMessage = "يجب إدخال شعار الماركة ")]
        public string? logo { get; set; }

        [Required(ErrorMessage = "يجب إدخال صورة السجل التجاري   ")]
        public string? recordImg { get; set; }
        public string? UserId { get; set; }
        [Required(ErrorMessage = "يجب إدخال القسم   ")]
        public int IdSector { get; set; }
        public List<SelectListItem>? Sectors{ get; set; }
        

        //SysUser

        [Required(ErrorMessage = "يجب إدخال الاسم الكامل ")]
        [StringLength(50)]
        public string Fullname { get; set; } = null!;

        [Required(ErrorMessage = "يجب إدخال الايميل ")]
        [StringLength(30)]

        public string Email { get; set; } = null!;
        [Required(ErrorMessage = "يجب إدخال كلمة المرور ")]
        public string Password { get; set; } = null!;
        [Required(ErrorMessage = " لا تطابق كلمة المرور ")]
        [Compare("Password")]
        public string ConfirmPassword { get; set; } = null!;
       public int IsActive { get; set; }
    }
}
