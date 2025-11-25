using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace SOOQ2025.Models
{
    [Table("Users")] // تم تغيير اسم الجدول إلى Users
   
    public class User: IdentityUser
    {
        public User()
        {
            
        }
        [Key]

        [Required(ErrorMessage = "يجب إدخال الاسم الكامل ")]
        [StringLength(50)]
        public string Fullname { get; set; } = null!;
        [Required]
        [MinLength(8)]

        public override string Email { get; set; } = null!;
        public int IsActive { get; set; } = 1;



        //  public virtual ICollection<Wholesaler> Wholesalers { get; set; }
        //[Required(ErrorMessage = "يجب إدخال كلمة المرور ")]
        //public string Password { get; set; }
        //[Required(ErrorMessage = " لا تطابق كلمة المرور ")]
        //[Compare("Password")]
        //public string ConfirmPassword { get; set; } = null!;
    }
}
