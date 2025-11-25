using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace SOOQ2025.Models
{
    public class Wholesaler
    {
        public Wholesaler()
        {
           
            Products = new HashSet<Product>();
        }

        [Key] 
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
        public string recordImg { get; set; }

        public string? UserId { get; set; }
        public User? User { get; set; }
              
        public int IdSector { get; set; }

        [ForeignKey("IdSector")]
        [InverseProperty("Wholesalers")]
        public virtual Sector? Sector{ get; set; }

        [InverseProperty("Wholesaler")]
        public virtual ICollection<Product> Products { get; set; }

        public class ResultModel<T>
        {

            public T Data { get; set; }


            public bool Success { get; set; } = false;


            public string Massage { get; set; } = "";

        }
    }
}
