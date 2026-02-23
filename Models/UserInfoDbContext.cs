using Microsoft.EntityFrameworkCore;

namespace NHBackendMigration.Models
{
    public class UserInfoDbContext :DbContext
    {
        public UserInfoDbContext(DbContextOptions<UserInfoDbContext> options)
      : base(options)
        {
        }
        public DbSet<Account_Master> Account_Master { get; set; }
        public DbSet<Booking_Master> Booking_Master { get; set; }
        public DbSet<Booking_Detail> Booking_Detail { get; set; }
        public DbSet<Wishlist> Wishlist { get; set; }

    }
}
