using System.ComponentModel.DataAnnotations;

namespace bhatti2.Models
{
    public class Customer
    {
        [Key]
        public int cid{get;set;}
        [Required]
        public String cname{get;set; }
        [Required]
        public String cemail{get;set; }
        [Required]
        public String cpass { get;set; }
        [Required]
        public String cmobile { get;set; }
        [Required]
        public String caddress {get;set; }
        public ICollection<Bread> Breads { get; set; }
        public ICollection<Thokla> Thoklas { get; set; }
    }
}
