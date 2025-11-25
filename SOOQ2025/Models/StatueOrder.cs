using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace SOOQ2025.Models
{
    public class StatueOrder
    {

        [Key]
        public int IdStatue { get; set; }

        public DateTime Date { get; set; }
        
        public int? IdOrd { get; set; }

        [ForeignKey("IdOrd")]
        [InverseProperty("StatueOrders")]
        public virtual Order? Order { get; set; }
        public int IdOrder { get; internal set; }
    }
}
