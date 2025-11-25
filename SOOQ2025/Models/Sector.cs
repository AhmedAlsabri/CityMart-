using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.EntityFrameworkCore;
using static System.Collections.Specialized.BitVector32;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace SOOQ2025.Models
{
    public class Sector
    {
        public Sector()
        {
            Sections = new HashSet<Section>();
            Wholesalers = new HashSet<Wholesaler>();
        }


        [Key]
        public int  IdSector { get; set; }
        [StringLength(50)]
        public string Name { get; set; } = null!;
        public string? Img { get; set; }

        [InverseProperty("Sector")]
        public virtual ICollection<Section> Sections { get; set; }

        [InverseProperty("Sector")]
        public virtual ICollection<Wholesaler> Wholesalers { get; set; }
        public class ResultModel<T>
        {

            public T Data { get; set; }


            public bool Success { get; set; } = false;


            public string Massage { get; set; } = "";

        }
    }

}
    

