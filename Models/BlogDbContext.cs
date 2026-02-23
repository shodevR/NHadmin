using Microsoft.EntityFrameworkCore;

namespace NHBackendMigration.Models
{
    public class BlogDbContext : DbContext
    {
        public BlogDbContext(DbContextOptions<BlogDbContext> options) : base(options)
        {
        }
        public DbSet<BlogCategoryMaster> BlogCategoryMaster { get; set; }
        public DbSet<BlogComment> BlogComment { get; set; }
        public DbSet<BlogDetail> BlogDetail { get; set; }
        public DbSet<BlogRegionMaster> BlogRegionMaster { get; set; }
        public DbSet<BlogCategoryMap> BlogCategoryMap { get; set; }
        public DbSet<BlogRegionMap> BlogRegionMap { get; set; }
        public DbSet<BlogFaq> BlogFaq { get; set; }
        public DbSet<BlogSubscriber> BlogSubscriber { get; set; }
        public DbSet<TravelGuide> TravelGuide { get; set; }
        public DbSet<TravelGuideDescription> TravelGuideDescription { get; set; }
        public DbSet<TravelGuideDescList> TravelGuideDescList { get; set; }
        public DbSet<EnquiryBlog> EnquiryBlog { get; set; }
        public DbSet<AuthorProfile> AuthorProfile { get; set; }
        public DbSet<BlogEnq> BlogEnq { get; set; }

    }
}
