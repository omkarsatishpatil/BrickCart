using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace bhatti2.Models
{
    public class Thokla
    {
        [Key]
        public int tid { get; set; }
        public int Thoklaquantity { get; set; }
        public int Thoklarate { get; set; }
        public int Thoklaamount { get; set; }
       
        
        [ForeignKey("Customer")]
        public int? cid { get; set; }

        // Navigation property
        public Customer? Customer { get; set; }
    }
}
