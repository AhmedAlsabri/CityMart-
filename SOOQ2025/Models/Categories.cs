using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using SOOQ2025.ViewModel;
using static System.Collections.Specialized.BitVector32;

namespace SOOQ2025.Models
{
    public class Categories
    {
        public Categories()
        {
            Products = new HashSet<Product>();
        }

        [Key]
        public int Idcategories { get; set; }

        public string name { get; set; }

        public string? catImage { get; set; }

        public int? idsections  { get; set; }


        [ForeignKey("idsections")]
        [InverseProperty("Categroys")]
        public virtual Section? Section { get; set; }

        [InverseProperty("Categroy")]
        public virtual ICollection<Product>? Products { get; set; }
    }

    public class ResultModel<T>
    {

        public T Data { get; set; }


        public bool Success { get; set; } = false;


        public string Massage { get; set; } = "";

    }


}

