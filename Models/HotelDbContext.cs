using DocumentFormat.OpenXml.Bibliography;
using Microsoft.EntityFrameworkCore;
using NHBackendMigration.ViewModel;

namespace NHBackendMigration.Models
{
    public class HotelDbContext : DbContext
    {
        public HotelDbContext(DbContextOptions<HotelDbContext> options) : base(options)
        {
        }
        public DbSet<HotelCartPolicy> HotelCartPolicies { get; set; }
        public DbSet<HotelCartDetail> HotelCartDetails { get; set; }
        public DbSet<HoteltempbookingDetails> HoteltempbookingDetails { get; set; }
        public DbSet<HotelBookingDb> HotelBookings { get; set; }
        public DbSet<DbHotels> Hotels { get; set; }
        public DbSet<HotelDeals> HotelDeals { get; set; }
        public DbSet<HotelAmenityGroup> AmenityGroups { get; set; }
        public DbSet<HotelAmenity> Amenities { get; set; }
        public DbSet<HotelImage> Images { get; set; }
        public DbSet<HotelPolicies> Policies { get; set; }
        public DbSet<RoomGroup> RoomGroups { get; set; }
        public DbSet<RoomAmenity> RoomAmenities { get; set; }
        public DbSet<TopCity> TopCity { get; set; }
        public DbSet<DiscoveredCountry> DiscoveredCountry { get; set; }
        public DbSet<HotelReview> HotelReviews { get; set; }
        public DbSet<HotelCountryCityDynamicPage> HotelCountryCityDynamicPage { get; set; }
        public DbSet<CityDataFromCountryAndType> CityDataFromCountryAndTypes { get; set; }
        public DbSet<CountryRegion> CountryRegions { get; set; }
        public DbSet<HotelFact> Facts { get; set; }
        public DbSet<HotelVisa> Visas { get; set; }
        public DbSet<HotelPetPolicy> PetPolicies { get; set; }
        public DbSet<HotelDepositPolicy> DepositPolicies { get; set; }
        public DbSet<HotelDescription> Descriptions { get; set; }
        public DbSet<RoomDetail> RoomDetails { get; set; }
        public DbSet<HotelPaymentMethod> PaymentMethods { get; set; }
        public DbSet<RoomImage> RoomImages { get; set; }
        public DbSet<ElectricityDetail> ElectricityDetails { get; set; }
        public DbSet<Reviews> Reviews { get; set; }
        public DbSet<HotelCityActiveDump> HotelCityActiveDump { get; set; }
        public DbSet<HotelActiveHidDump> HotelActiveHidDump { get; set; }
        public DbSet<TripAdvisorHotelRating> TripAdvisorHotelRating { get; set; }
        public DbSet<TripAdvisorReview> TAdvisorReview { get; set; }
        public DbSet<TripAdvisorReviewSubRating> TAdvisorReviewSubRating { get; set; }
        public DbSet<TripAdvisorHitCount> TripAdvisorHitCount { get; set; }
    }
}