using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace bhatti2.Models
{
    public class Bread
    {
        [Key]
        public int bid {  get; set; }
        public int Breadquantity {  get; set; }
        public int Breadrate { get; set; }
        public int Breadamount {  get; set; }

        [ForeignKey("Customer")]
        public int? cid { get; set; }

        // Navigation property
        public Customer? Customer { get; set; }
    }
}
