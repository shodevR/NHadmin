using Microsoft.EntityFrameworkCore;
using NHBackendMigration.ViewModel;

namespace NHBackendMigration.Models
{
    public class ActivitiesDbContext : DbContext
    {
        public ActivitiesDbContext(DbContextOptions<ActivitiesDbContext> options) : base(options)
        {
        }
        public DbSet<ActivityTempBookingDetail> ActivityTempBookingDetail { get; set; }
        public DbSet<ActivitiesTransfers> ActivitiesTransfers { get; set; }
        public DbSet<ActivitiesSlab> ActivitiesSlab { get; set; }
        public DbSet<ActivitiesSellingPrice> ActivitiesSellingPrice { get; set; }
        public DbSet<ActivitiesOptions> ActivitiesOptions { get; set; }
        public DbSet<ActivitiesImages> ActivitiesImages { get; set; }
        public DbSet<ActivitiesDescriptions> ActivitiesDescriptions { get; set; }
        public DbSet<ActivitiesCustomDescription> ActivitiesCustomDescription { get; set; }
        public DbSet<ActivitiesBuyingPrice> ActivitiesBuyingPrice { get; set; }
        public DbSet<ActivitiesType> ActivitiesType { get; set; }
        public DbSet<CartActivities> CartActivities { get; set; }
        public DbSet<ActivitiesIncludesType> ActivitiesIncludesType { get; set; }
        public DbSet<ActivitiesDetails> ActivitiesDetails { get; set; }
        public DbSet<ActivitiesStates> ActivitiesStates { get; set; }
        public DbSet<ActivitiesCity> ActivitiesCity { get; set; }
        public DbSet<ActivitiesCancellationPolicy> ActivitiesCancellationPolicy { get; set; }
        public DbSet<ActivitiesTransfersMaster> ActivitiesTransfersMaster { get; set; }
        public DbSet<ActivitiesInclusionExclusion> ActivitiesInclusionExclusion { get; set; }
        public DbSet<ActivitiesOperatingHours> ActivitiesOperatingHours { get; set; }
        public DbSet<ActivitiesTimeslot> ActivitiesTimeslot { get; set; }
        public DbSet<ActivitiesOptionDays> ActivitiesOptionDays { get; set; }
        public DbSet<ActivitiesMapIncluded> ActivitiesMapIncluded { get; set; }
        public DbSet<ActivitiesCartDetail> ActivitiesCartDetail { get; set; }
        public DbSet<ActivitiesDeals> ActivityDeals { get; set; }
        public DbSet<ActivitiesCountryCityDynamicPage> ActivityCountryCityDynamicPage { get; set; }
        public DbSet<ActivitiesCountryCityDynamicPageBannerImages> ActivityCountryCityDynamicPageBannerImages { get; set; }
        public DbSet<ActivitiesCountryCityDynamicPageRaating> ActivityCountryCityDynamicPageRaating { get; set; }
        public DbSet<ActivitiesCountryCityDynamicPagePackage> ActivityCountryCityDynamicPagePackage { get; set; }
        public DbSet<ActivitiesCountryCityDynamicPageHeading> ActivityCountryCityDynamicPageHeading { get; set; }
        public DbSet<ActivitiesCountryCityDynamicPageFAQ> ActivityCountryCityDynamicPageFAQ { get; set; }
        public DbSet<FeaturedActivities> FeaturedActivities { get; set; }
        public DbSet<ThingsToDoActivityPage> ThingsToDoActivityPage { get; set; }

        public DbSet<SmartActivityType> SmartActivityType { get; set; }
        public DbSet<SmartActivityGroup> SmartActivityGroup { get; set; }
        public DbSet<SmartActivityExperience> SmartActivityExperience { get; set; }
        public DbSet<SmartActivityAddOn> SmartActivityAddOn { get; set; }
    }
}