using Microsoft.EntityFrameworkCore;
using static NHBackendMigration.Models.VisaService;

namespace NHBackendMigration.Models
{
    public class HolidayDbContext : DbContext
    {
        public HolidayDbContext(DbContextOptions<HolidayDbContext> options) : base(options)
        {
        }

        public DbSet<Package_Type> Package_Type { get; set; }
        public DbSet<Package_Cancellation> Package_Cancellation { get; set; }
        public DbSet<Package_Details> Package_Details { get; set; }
        public DbSet<Package_Description> Package_Description { get; set; }
        public DbSet<Package_States> Package_States { get; set; }
        public DbSet<Package_CityMaster> Package_CityMaster { get; set; }
        public DbSet<Package_CityMap> Package_CityMap { get; set; }
        public DbSet<Package_Itinerary> Package_Itinerary { get; set; }
        public DbSet<Package_Sightseeing> Package_Sightseeing { get; set; }
        public DbSet<Package_Transfers_Map> Package_Transfers_Map { get; set; }
        public DbSet<Package_Price> Package_Price { get; set; }
        public DbSet<Package_Image> Package_Image { get; set; }
        public DbSet<Package_Slab> Package_Slab { get; set; }
        public DbSet<Package_Settings> Package_Settings { get; set; }
        public DbSet<Package_Occupancy> Package_Occupancy { get; set; }
        public DbSet<Package_Date> Package_Date { get; set; }

        public DbSet<PackageCityDetail> PackageCityDetail { get; set; }
        public DbSet<Package_Itinerary_Image> Package_Itinerary_Image { get; set; }
        public DbSet<Package_ItineraryActivity_Image> Package_ItineraryActivity_Image { get; set; }
        public DbSet<Package_Sightseeing_Image> Package_Sightseeing_Image { get; set; }
        public DbSet<Package_Inclusion_Exclusion> Package_Inclusion_Exclusion { get; set; }

        public DbSet<Package_Accommodation_Types> Package_Accommodation_Types { get; set; }
        public DbSet<Package_Transfer_Types> Package_Transfer_Types { get; set; }
        public DbSet<Package_Meals_Types> Package_Meals_Types { get; set; }
        public DbSet<Package_Hotels_Map> Package_Hotels_Map { get; set; }
        public DbSet<Package_Hotels_Image> Package_Hotels_Image { get; set; }

        public DbSet<DiscoverOpt> DiscoverOpt { get; set; }
        public DbSet<Package_DynamicPage> Package_DynamicPage { get; set; }
        public DbSet<Package_DynamicPageDetails> Package_DynamicPageDetails { get; set; }
        public DbSet<Package_DynamicPageDescription> Package_DynamicPageDescription { get; set; }
        public DbSet<Package_DynamicBannerImage> Package_DynamicBannerImage { get; set; }
        public DbSet<PageOptions> PageOptions { get; set; }
        public DbSet<HolidayCartDetail> HolidayCartDetail { get; set; }
        public DbSet<HolidayDeals> HolidayDeals { get; set; }
        public DbSet<Enquiry> Enquiry { get; set; }
        public DbSet<CountryCityDynamicPage> CountryCityDynamicPage { get; set; }
        public DbSet<CountryCityDynamicPageBannerImages> CountryCityDynamicPageBannerImages { get; set; }
        public DbSet<CountryCityDynamicPageRaating> CountryCityDynamicPageRaating { get; set; }
        public DbSet<CountryCityDynamicPageFAQ> CountryCityDynamicPageFAQ { get; set; }
        public DbSet<CountryCityDynamicPagePackage> CountryCityDynamicPagePackage { get; set; }
        public DbSet<CountryCityDynamicPageHeading> CountryCityDynamicPageHeading { get; set; }
        public DbSet<HolidayMaster> HolidayMaster { get; set; }
        public DbSet<PackageFeature> PackageFeature { get; set; }
        public DbSet<PackageCountryImage> PackageCountryImage { get; set; }
        public DbSet<Downloaditernary> Downloaditernary { get; set; }
        public DbSet<Package_Cart_AgeEnt> Package_Cart_AgeEnt { get; set; }
        public DbSet<Package_BestTimeToVisitMst> Package_BestTimeToVisitMst { get; set; }
        public DbSet<HolidayTempBookingDetail> HolidayTempBookingDetail { get; set; }
        public DbSet<Package_TempBooking_AgeEnt> Package_TempBooking_AgeEnt { get; set; }

        public DbSet<SmartHolidayTripType> SmartHolidayTripType { get; set; }
        public DbSet<SmartHolidayInterest> SmartHolidayInterest { get; set; }
        public DbSet<SmartHolidayExperience> SmartHolidayExperience { get; set; }
    }
}
