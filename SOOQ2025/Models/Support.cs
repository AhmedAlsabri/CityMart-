using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace SOOQ2025.Models
{
    public class Support
    {

       
        [StringLength(50)]
        [Key]
        public int id { get; set; }
        public string UserName { get; set; } = null!;
        
        public string Recive { get; set; } = null!;
     
        public DateTime Date { get; set; }
    
        public int PhoneUser { get; set; }
    }
}
