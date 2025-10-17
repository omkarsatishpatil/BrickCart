using System.ComponentModel.DataAnnotations;

namespace bhatti2.Models
{
    public class Owner
    {
        [Key]
        public int oid { get; set; }
        public String oname { get; set; }
        public String oemail { get; set; }
        public String opass { get; set; }
        public String omob { get; set; }
        public String oaddress { get; set; }
    }
}
