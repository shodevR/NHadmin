using Microsoft.EntityFrameworkCore;
using static NHBackendMigration.Models.VisaService;

namespace NHBackendMigration.Models
{
    public class StaycationDBContext : DbContext
    {

        public StaycationDBContext(DbContextOptions<StaycationDBContext> options)
                    : base(options)
        {
        }

        // Staycation Entities
        public DbSet<Staycation_TypeEnt> StaycationTypes { get; set; }
        public DbSet<Staycations_Ent> Staycations { get; set; }
        public DbSet<Staycation_DescriptionEnt> StaycationDescriptions { get; set; }
        public DbSet<Staycations_TimeEnt> StaycationTimes { get; set; }
        //public DbSet<SStaycationsTimeEnt> SStaycationTimes { get; set; }
        public DbSet<StaycationMealEnt> StaycationMeals { get; set; }
        public DbSet<SaveStaycationMealEnt> SavedStaycationMeals { get; set; }
        public DbSet<StaycationsBuyingPrice> StaycationBuyingPrices { get; set; }
        public DbSet<SStaycationsBuyingPrice> SStaycationBuyingPrices { get; set; }
        public DbSet<StaycationsSellingPrice> StaycationSellingPrices { get; set; }
        public DbSet<SStaycationsSellingPrice> SStaycationSellingPrices { get; set; }
        public DbSet<Slab> Slabs { get; set; }
        //public DbSet<SStaycationType> SstaycationType { get; set; }
        public DbSet<StaycationFacility> StaycationFacilities { get; set; }
        public DbSet<StaycationFeature> StaycationFeature { get; set; }
        public DbSet<RoomFacility> RoomFacilities { get; set; }
        public DbSet<RoomMaster> SRoomMaster { get; set; }
        // Add PropertyType
        public DbSet<StaycationTempBookingDetail> StaycationTempBookingDetail { get; set; }
        public DbSet<PropertyType> PropertyTypes { get; set; }

        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
        //    base.OnModelCreating(modelBuilder);

        //    // Seed PropertyType data
        //    modelBuilder.Entity<PropertyType>().HasData(
        //        new PropertyType { Id = 1, Name = "Hotels" },
        //        new PropertyType { Id = 2, Name = "Apartments" },
        //        new PropertyType { Id = 3, Name = "Villas" },
        //        new PropertyType { Id = 4, Name = "Homestays" },
        //        new PropertyType { Id = 5, Name = "Resorts" },
        //        new PropertyType { Id = 6, Name = "Lodges" }
        //    );
        //}

        public DbSet<RoomOption> RoomOptions { get; set; }
        public DbSet<MealMap> MealsMap { get; set; }
        public DbSet<Meal> Meals { get; set; }
        public DbSet<Staycation_Image> Staycation_Image { get; set; }
        public DbSet<Staycation_PropertyImage> Staycation_PropertyImage { get; set; }
        public DbSet<HouseRule> HouseRule { get; set; }
        public DbSet<FacilityMapRoom> FacilityMapRooms { get; set; }
        public DbSet<FacilityMap> FacilityMaps { get; set; }
        //public DbSet<Staycation_States> Staycation_States { get; set; }
        public DbSet<Staycation_CityMaster> Staycation_CityMaster { get; set; }
        //public DbSet<Staycation_CityMap> Staycation_CityMap { get; set; }

        public DbSet<Staycation_Room_Image> Staycation_Room_Image { get; set; }


        public DbSet<StaycationCartDetail> StaycationCartDetail { get; set; }

        public DbSet<StaycationDeals> StaycationDeals { get; set; }

        public DbSet<StaycationCountryCityDynamicPage> StaycationCountryCityDynamicPage { get; set; }
        public DbSet<StaycationCountryCityDynamicPageBannerImages> StaycationCountryCityDynamicPageBannerImages { get; set; }
        public DbSet<StaycationCountryCityDynamicPageRaating> StaycationCountryCityDynamicPageRaating { get; set; }
        public DbSet<StaycationCountryCityDynamicPagePackage> StaycationCountryCityDynamicPagePackage { get; set; }
        public DbSet<StaycationCountryCityDynamicPageHeading> StaycationCountryCityDynamicPageHeading { get; set; }

        public DbSet<StaycationCountryCityDynamicPageFAQ> StaycationCountryCityDynamicPageFAQ { get; set; }

        public DbSet<SmartStaycationGroup> SmartStaycationGroup { get; set; }
        public DbSet<SmartStaycationInclusion> SmartStaycationInclusion { get; set; }
        public DbSet<SmartStaycationPrefferedHotel> SmartStaycationPrefferedHotel { get; set; }
        public DbSet<SmartStaycationExperience> SmartStaycationExperience { get; set; }
    }
}
