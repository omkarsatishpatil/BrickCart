using System.ComponentModel.DataAnnotations;

namespace bhatti2.Models
{
    public class Order
    {
        [Key]
        public int oid {  get; set; }
        public int Breadquantity {  get; set; }
        public int Breadrate {  get; set; }
        public int Breadamount {  get; set; }

        public int Thoklaquantity {  get; set; }
        public int Thoklarate { get; set; }
        public int Thoklaamount { get;  set; }

        public int totalamount {  get; set; }
    }
}
