using Microsoft.EntityFrameworkCore;
using NHBackendMigration.ViewModel;

namespace NHBackendMigration.Models
{
    public class CouponDbContext:DbContext
    {
        public CouponDbContext(DbContextOptions<CouponDbContext> options): base(options)
        {
        }
        public DbSet<Coupon> Coupon { get; set; }
        public DbSet<Category> Category { get; set; }
        public DbSet<CouponDetail> CouponDetail { get; set; }
        public DbSet<StatementDetail> StatementDetail { get; set; }
        public DbSet<AppliedCoupon> AppliedCoupon { get; set; }
        public DbSet<SpecialCouponMap> SpecialCouponMap { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Coupon>(entity =>
            {
                entity.ToTable("Coupon");

                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.Name).HasColumnName("Name");
                entity.Property(e => e.Description).HasColumnName("Description");
                entity.Property(e => e.DiscountType).HasColumnName("DiscountType");
                entity.Property(e => e.Code).HasColumnName("Code");
                entity.Property(e => e.Percentage).HasColumnName("Percentage");
                entity.Property(e => e.MaxDiscount).HasColumnName("MaxDiscount");
                entity.Property(e => e.MinSpend).HasColumnName("MinSpend");
                entity.Property(e => e.MaxSpend).HasColumnName("MaxSpend");
                entity.Property(e => e.IsActive).HasColumnName("IsActive");
                entity.Property(e => e.Value).HasColumnName("Value");
                entity.Property(e => e.ExpiryDate).HasColumnName("ExpiryDate");
                entity.Property(e => e.AvailableFrom).HasColumnName("AvailableFrom");
                entity.Property(e => e.CategoryId).HasColumnName("CategoryId");
                entity.Property(e => e.Module).HasColumnName("Module");
                entity.Property(e => e.ImagePath).HasColumnName("ImagePath");
            });
            modelBuilder.Entity<Category>(entity =>
            {
                entity.ToTable("Category");

                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.Name).HasColumnName("Name");
                entity.Property(e => e.IsActive).HasColumnName("IsActive");
            });
            modelBuilder.Entity<CouponDetail>(entity =>
            {
                entity.ToTable("CouponDetail");

                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.FieldName).HasColumnName("FieldName");
                entity.Property(e => e.CouponId).HasColumnName("CouponId");
                entity.Property(e => e.FieldValue).HasColumnName("FieldValue");
            });
        }
    }
}
