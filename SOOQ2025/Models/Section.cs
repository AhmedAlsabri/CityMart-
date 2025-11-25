using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace SOOQ2025.Models
{
    public class Section
    {
        public Section()
        {
           // Categroys = new HashSet<Categroy>();
        }
        [Key]
      
        public int IdSection { get; set; }
        [StringLength(50)]
        public string Name { get; set; } = null!;
        public string? SectionImg { get; set; }
   

        public int? IdSector { get; set; }

        [ForeignKey("IdSector")]
        [InverseProperty("Sections")]
        public virtual Sector? Sector { get; set; }


        [InverseProperty("Section")]
        public virtual ICollection<Categories>? Categroys { get; set; }
        public class ResultModel<T>
        {

            public T Data { get; set; }


            public bool Success { get; set; } = false;


            public string Massage { get; set; } = "";

        }
    }

}
