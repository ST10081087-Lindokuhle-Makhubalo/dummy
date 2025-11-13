using Microsoft.EntityFrameworkCore;

namespace ABC_RETAIL.Models
{
    public class LoginDbContext : DbContext
    {
        public LoginDbContext(DbContextOptions<LoginDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Cart> Cart { get; set; }
        public DbSet<EFProduct> EFProducts { get; set; }
        public DbSet<Order> Orders { get; set; }
    }
}
