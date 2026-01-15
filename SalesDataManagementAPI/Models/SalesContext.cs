using Microsoft.EntityFrameworkCore;

namespace SalesDataManagementAPI.Models
{
    public class SalesContext: DbContext
    {
        public SalesContext(DbContextOptions options) : base(options)
        { 
            Database.EnsureCreated();
        }

        public virtual DbSet<CustomerInfo> Customers { get; set; }
        public virtual DbSet<ProductInfo> Products { get; set; }
        public virtual DbSet<OrderInfo> Orders { get; set; }
    }
}
