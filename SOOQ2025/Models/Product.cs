using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using static System.Collections.Specialized.BitVector32;

namespace SOOQ2025.Models
{
    public class Product
    {
        public Product()
        {

            Orders = new HashSet<Order>();
        }
        [Key]
        public int IdPro { get; set; }
        [StringLength(50)]
        [Required(ErrorMessage = "يجب إدخال اسم للمنتج ")]
        public string Name { get; set; } = null!;
        // [Required(ErrorMessage = "يجب إدخال الصورة المنتج ")]
        public string? prodImage { get; set; } 

        [StringLength(50)]
        [Required(ErrorMessage = "يجب إدخال وصف للمنتج ")]
        public string Descrption { get; set; } = null!;
        [StringLength(50)]
        [Required(ErrorMessage = "يجب إدخال الوحدة ")]
        public string Unite { get; set; } = null!;
     
        public int IdCateg { get; set; }
     
        public int IdWho { get; set; }
        //public List<SelectListItem> Wholesalers { get; set; }

        //[StringLength(50)]
        //public string OrderDetail { get; set; } = null!;

        [ForeignKey("IdCateg")]
        [InverseProperty("Products")]
        public virtual Categories?  Categroy { get; set; } = null!;

        [ForeignKey("IdWho")]
        [InverseProperty("Products")]
        public virtual Wholesaler? Wholesaler { get; set; } = null!;

        [InverseProperty("Product")]
        public virtual ICollection<Order> Orders { get; set; }

        public class ResultModel<T>
        {

            public T Data { get; set; }


            public bool Success { get; set; } = false;


            public string Massage { get; set; } = "";

        }

    }

}
