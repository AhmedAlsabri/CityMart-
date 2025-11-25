using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace SOOQ2025.Models
{
    public class Retrailer
    {

        public Retrailer()
        {
           
            Orders = new HashSet<Order>();
        }

        [Key]
        public int IdRetrail { get; set; } 
        [Required(ErrorMessage = "يجب إدخال العنوان ")]
        [StringLength(30)]
        public string? Address { get; set; }
        [Required(ErrorMessage = "يجب إدخال رقم الهاتف ")]
        [Range(0, 9, ErrorMessage = "يتضمن 9 ارقام ")]
        public int Phone { get; set; }
        [Required(ErrorMessage = "يجب إدخال الاسم التجاري")]
        [StringLength(50)]
        public string? Nametrading { get; set; }
        [Required(ErrorMessage = "يجب إدخال الصورة الشخصية ")]

        public string? infocard { get; set; }

        [Required(ErrorMessage = "يجب إدخال صورة عقد المحل")]
        public string? Contracttrading { get; set; }
        public string UserId { get; set; }

        [InverseProperty("Retrailer")]
        public virtual ICollection<Order> Orders { get; set; }


        public class ResultModel<T>
        {

            public T Data { get; set; }


            public bool Success { get; set; } = false;


            public string Massage { get; set; } = "";

        }
    }
}
