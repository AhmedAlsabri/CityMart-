using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace SOOQ2025.Models
{
    public class Order
    {
        public Order()
        {
            StatueOrders = new HashSet<StatueOrder>();
        }

        [Key]
        public int IdOrder { get; set; }
       
        public int? Quentity { get; set; }
      
        public int? Retrail { get; set; }
    
        public int? IdRetrail { get; set; }
     
        public int? IdPro { get; set; }
       
        public int? Price { get; set; }

        [ForeignKey("IdPro")]
        [InverseProperty("Orders")]
        public virtual Product?Product { get; set; }

        [ForeignKey("IdRetrail")]
        [InverseProperty("Orders")]
        public virtual Retrailer? Retrailer { get; set; }

        [InverseProperty("Order")]
        public virtual ICollection<StatueOrder> StatueOrders { get; set; }
    }
}
