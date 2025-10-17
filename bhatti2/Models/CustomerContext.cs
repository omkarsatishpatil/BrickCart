using Microsoft.EntityFrameworkCore;

namespace bhatti2.Models
{
    public class CustomerContext:DbContext
    {

        public CustomerContext(DbContextOptions options) : base(options) { }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Order> Orders {  get; set; }

        public DbSet<Bread>Breads { get; set; }
        public DbSet<Thokla>Thoklas { get; set; }
        public DbSet<Owner> Owners { get; set; }
      

    }
}
