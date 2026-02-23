using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NHBackendMigration.Constant;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NHBackendMigration.Models
{
    #region Hotel DB 
    public class CountryRegion
    {
        [Key]
        public int Id { get; set; }
        public string CountryCode { get; set; }
        public string Type { get; set; }
        public string Iata { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string CountryNameJson { get; set; }
        public string NameJson { get; set; }
        public string HidsJson { get; set; }
        public string HotelsJson { get; set; }
        public int RegionId { get; set; }
    }
    public class DbHotels
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int Hid { get; set; }

        [Required]
        public string Name { get; set; }

        public string? Kind { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Region { get; set; }
        public string? CountryCode { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? PostalCode { get; set; }
        public string? Description { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        // ✅ ADDED: Critical missing fields
        public string? CheckInTime { get; set; }
        public string? CheckOutTime { get; set; }
        public string? StarCertificate { get; set; }

        // ✅ ADDED: Store SERP filters as JSON
        public string? SerpFiltersJson { get; set; }

        public string? KeysPickupType { get; set; }
        public string? KeysPickupAddress { get; set; }
        public bool IsContactless { get; set; }

        public int StarRating { get; set; }
        public bool Deleted { get; set; }
        public bool IsClosed { get; set; }
        public bool IsGenderSpecificationRequired { get; set; }
        public string? HotelChain { get; set; }
        public bool isExclusiveProperty { get; set; }
        public bool isUAEExclusive { get; set; }
        public bool isIndiaExclusive { get; set; }
        public string? Rating { get; set; }
        public bool isIndiaRecommend { get; set; }
        public bool isUAERecommend { get; set; }
        public string? StrikePrice { get; set; }
        public string? Offer { get; set; }
        public string? SeasonalDeal { get; set; }
        public bool isDeals { get; set; }
        public string? star_rating { get; set; }
        public string? tagline { get; set; }

        // ✅ CORRECTED: Navigation properties with virtual
        public virtual ICollection<HotelAmenityGroup> AmenityGroups { get; set; } = new List<HotelAmenityGroup>();
        public virtual ICollection<HotelImage> Images { get; set; } = new List<HotelImage>();
        public virtual ICollection<HotelPolicy> Policies { get; set; } = new List<HotelPolicy>();
        public virtual ICollection<RoomGroup> RoomGroups { get; set; } = new List<RoomGroup>();
        public virtual HotelFact Facts { get; set; }
        public virtual ICollection<HotelVisa> Visas { get; set; } = new List<HotelVisa>();
        public virtual ICollection<HotelPetPolicy> PetPolicies { get; set; } = new List<HotelPetPolicy>();
        public virtual ICollection<HotelDepositPolicy> DepositPolicies { get; set; } = new List<HotelDepositPolicy>();
        public virtual ICollection<HotelDescription> Descriptions { get; set; } = new List<HotelDescription>();

        // ✅ ADDED: Payment methods
        public virtual ICollection<HotelPaymentMethod> PaymentMethods { get; set; } = new List<HotelPaymentMethod>();
    }

    // ✅ ADDED: Payment methods entity
    public class HotelPaymentMethod
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string? Method { get; set; }

        [ForeignKey("Hotel")]
        public int HotelId { get; set; }
        public virtual DbHotels Hotel { get; set; }
    }

    public class HotelPolicy
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Paragraph { get; set; }

        [ForeignKey("Hotel")]
        public int HotelId { get; set; }
        public virtual DbHotels Hotel { get; set; }
    }

    public class RoomGroup
    {
        [Key]
        public int Id { get; set; }
        public int? RoomGroupId { get; set; }

        [Required]
        public string Name { get; set; }

        [ForeignKey("Hotel")]
        public int HotelId { get; set; }
        public virtual DbHotels Hotel { get; set; }

        public virtual ICollection<RoomAmenity> RoomAmenities { get; set; } = new List<RoomAmenity>();
        public virtual ICollection<RoomImage> RoomImages { get; set; } = new List<RoomImage>();
        public virtual ICollection<RoomDetail> Details { get; set; } = new List<RoomDetail>();
    }

    public class RoomImage
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string? Url { get; set; }

        [ForeignKey("RoomGroup")]
        public int RoomGroupId { get; set; }
        public virtual RoomGroup RoomGroup { get; set; }
    }
    #endregion

    #region Extended Hotel Entities
    public class HotelFact
    {
        [Key]
        public int Id { get; set; }

        public int? FloorsNumber { get; set; }
        public int? RoomsNumber { get; set; }
        public int? YearBuilt { get; set; }
        public int? YearRenovated { get; set; }

        public virtual ICollection<ElectricityDetail> ElectricityDetails { get; set; } = new List<ElectricityDetail>();

        [ForeignKey("Hotel")]
        public int HotelId { get; set; }
        public virtual DbHotels Hotel { get; set; }
    }

    public class ElectricityDetail
    {
        [Key]
        public int Id { get; set; }

        public string? Type { get; set; }  // "frequency", "voltage", "socket"
        public string? Value { get; set; }

        [ForeignKey("HotelFact")]
        public int HotelFactId { get; set; }
        public virtual HotelFact HotelFact { get; set; }
    }

    public class HotelVisa
    {
        [Key]
        public int Id { get; set; }

        // ✅ CORRECTED: Property name matches JSON
        public string? VisaSupport { get; set; }

        [ForeignKey("Hotel")]
        public int HotelId { get; set; }
        public virtual DbHotels Hotel { get; set; }
    }

    public class HotelPetPolicy
    {
        [Key]
        public int Id { get; set; }

        // ✅ CORRECTED: Property name matches JSON
        public string? Inclusion { get; set; }
        public string? Price { get; set; }
        public string? Currency { get; set; }
        public string? PriceUnit { get; set; }
        public string? PetsType { get; set; }

        [ForeignKey("Hotel")]
        public int HotelId { get; set; }
        public virtual DbHotels Hotel { get; set; }
    }

    public class HotelDepositPolicy
    {
        [Key]
        public int Id { get; set; }

        // ✅ CORRECTED: Property name matches JSON
        public string? Availability { get; set; }
        public string? Price { get; set; }
        public string? Currency { get; set; }
        public string? PriceUnit { get; set; }
        public string? PricingMethod { get; set; }
        public string? PaymentType { get; set; }
        public string? DepositType { get; set; }

        [ForeignKey("Hotel")]
        public int HotelId { get; set; }
        public virtual DbHotels Hotel { get; set; }
    }

    public class HotelDescription
    {
        [Key]
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Paragraphs { get; set; }

        [ForeignKey("Hotel")]
        public int HotelId { get; set; }
        public virtual DbHotels Hotel { get; set; }
    }

    public class RoomDetail
    {
        [Key]
        public int Id { get; set; }
        public string? BeddingType { get; set; }
        public string? MainName { get; set; }
        public string? Bathroom { get; set; }

        // RgExt fields
        public int? Class { get; set; }
        public int? Quality { get; set; }
        public int? Sex { get; set; }
        public int? BathroomType { get; set; }  // from rg_ext.bathroom
        public int? Bedding { get; set; }
        public int? Family { get; set; }
        public int? Capacity { get; set; }
        public int? Club { get; set; }
        public int? Bedrooms { get; set; }
        public int? Balcony { get; set; }
        public int? Floor { get; set; }
        public int? View { get; set; }

        [ForeignKey("RoomGroup")]
        public int RoomGroupId { get; set; }
        public virtual RoomGroup RoomGroup { get; set; }
    }
    #endregion
    public class HotelCartDetail
    {
        [Key]
        public int Id { get; set; }
        public int CartId { get; set; }
        public int Hid { get; set; }
        public string hash { get; set; }
        public string checkin { get; set; }
        public string checkout { get; set; }
        public string currency { get; set; }
        public string amount { get; set; }
        public string? residency { get; set; }
        public int rooms { get; set; }
        public string language { get; set; } = "en";
        public int adults { get; set; }
        public int children { get; set; }
        public int room_group_id { get; set; }
        public string roomname { get; set; }

        // New Fields from JSON
        public string book_hash { get; set; }
        public string match_hash { get; set; }
        public string? meal { get; set; }
        public bool has_breakfast { get; set; }
        public bool no_child_meal { get; set; }
        public string? payment_type { get; set; } // deposit / etc.
        public string payment_amount { get; set; }
        public string payment_currency_code { get; set; }

        public string? vat_amount { get; set; }
        public string? vat_currency_code { get; set; }

        public string? room_type { get; set; }
        public string? room_view { get; set; }
        public int? capacity { get; set; }
        public int bedrooms { get; set; }
        public int? bathrooms { get; set; }

        public string? daily_price { get; set; }
        public string? included_taxes { get; set; } // Optional: flattened JSON or stringified

        // Free cancellation before this date
        public string? free_cancellation_before { get; set; }

        // Navigation
        public ICollection<HotelCartPolicy> Policies { get; set; }
        public string? etgamount { get; set; }
    }
    public class CityIsoViewModel
    {
        public int CityId { get; set; }
        public string CityName { get; set; }
        public string Iso3Code { get; set; }
        public string CountryName { get; set; }
    }
    public class CityIsoPagedViewModel
    {
        public List<CityIsoViewModel> Cities { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int PageSize { get; set; }
    }
    #region TripAdvisor Review / Rating
    public class TripAdvisorHotelRating
    {
        [Key]
        public int Id { get; set; }
        public int HotelId { get; set; }
        public int Hid { get; set; }
        public string Name { get; set; } = "";
        public decimal? Rating { get; set; }
        public int? ReviewCount { get; set; }
        public DateTime LastUpdatedUtc { get; set; } = DateTime.UtcNow;
        public string ratingImage { get; set; } = "";
    }

    public class TripAdvisorReview
    {
        [Key]
        public int ReviewId { get; set; }
        public long TripAdvisorReviewId { get; set; }
        public int HotelId { get; set; }
        public int Hid { get; set; }
        public int Rating { get; set; }
        public string Title { get; set; } = "";
        public string Text { get; set; } = "";
        public string TripType { get; set; } = "";

        public DateTime PublishedDate { get; set; }
        public DateTime? TravelDate { get; set; }

        public string UserName { get; set; } = "";
        public string UserLocation { get; set; } = "";

        public ICollection<TripAdvisorReviewSubRating> SubRatings { get; set; }
    }
    public class TripAdvisorHitCount
    {
        [Key]
        public int Id { get; set; }
        public int HitCount { get; set; }
        public DateTime LastUpdated { get; set; } = DateTime.Now;
    }
    public class TripAdvisorReviewSubRating
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public int Value { get; set; }
        public int ReviewId { get; set; }
        public TripAdvisorReview Review { get; set; }
    }

    #endregion
    public class HotelCartPolicy
    {
        [Key]
        public int Id { get; set; }
        public int HotelCartDetailId { get; set; } // FK
        public string? start_at { get; set; }
        public string? end_at { get; set; }
        public string amount_charge { get; set; }
        public string amount_show { get; set; }

        public string show_amount_gross { get; set; }
        public string show_amount_net { get; set; }
        public string show_commission { get; set; }

        public string charge_amount_gross { get; set; }
        public string charge_amount_net { get; set; }
        public string charge_commission { get; set; }

        [ForeignKey("HotelCartDetailId")]
        public HotelCartDetail HotelCartDetail { get; set; }
    }
    public class HotelCartPolicytemp
    {
        [Key]
        public int Id { get; set; }
        [ForeignKey(nameof(HotelCartDetail))]
        public int HotelCartDetailId { get; set; } // FK
        public string? start_at { get; set; }
        public string? end_at { get; set; }
        public string amount_charge { get; set; }
        public string amount_show { get; set; }

        public string show_amount_gross { get; set; }
        public string show_amount_net { get; set; }
        public string show_commission { get; set; }

        public string charge_amount_gross { get; set; }
        public string charge_amount_net { get; set; }
        public string charge_commission { get; set; }

        [ForeignKey("HotelCartDetailId")]
        public HoteltempbookingDetails HotelCartDetail { get; set; }
    }
    public class HoteltempbookingDetails
    {
        public int Id { get; set; }
        public int CartId { get; set; }
        public int Hid { get; set; }
        public string hash { get; set; }
        public string checkin { get; set; }
        public string checkout { get; set; }
        public string currency { get; set; }
        public string amount { get; set; }
        public string residency { get; set; }
        public int rooms { get; set; }
        public string language { get; set; } = "en";
        public int adults { get; set; }
        public int children { get; set; }
        public int room_group_id { get; set; }
        public string roomname { get; set; }

        // New Fields from JSON
        public string book_hash { get; set; }
        public string match_hash { get; set; }
        public string? meal { get; set; }
        public bool has_breakfast { get; set; }
        public bool no_child_meal { get; set; }
        public string? payment_type { get; set; } // deposit / etc.
        public string payment_amount { get; set; }
        public string payment_currency_code { get; set; }

        public string? vat_amount { get; set; }
        public string? vat_currency_code { get; set; }

        public string? room_type { get; set; }
        public string? room_view { get; set; }
        public int? capacity { get; set; }
        public int bedrooms { get; set; }
        public int? bathrooms { get; set; }

        public string daily_price { get; set; }
        public string included_taxes { get; set; } // Optional: flattened JSON or stringified

        // Free cancellation before this date
        public string free_cancellation_before { get; set; }

        // Navigation
        public ICollection<HotelCartPolicytemp> Policies { get; set; }
        public string? etgamount { get; set; }
    }
    public class Reviews
    {
        [Key]
        public int Id { get; set; }
        public int ReviewId { get; set; }
        public int Hid { get; set; }
        public int HotelId { get; set; }

        public string Author { get; set; }
        public double Rating { get; set; }
        public string Created { get; set; }

        public string TravellerType { get; set; }
        public string TripType { get; set; }
        public string RoomName { get; set; }

        public string? ReviewPlus { get; set; }
        public string? ReviewMinus { get; set; }

        public double? HotelCleanness { get; set; }
        public double? HotelLocation { get; set; }
        public double? HotelPrice { get; set; }
        public double? HotelServices { get; set; }
        public double? HotelRoom { get; set; }
        public double? HotelMeal { get; set; }
        public double? HotelWifi { get; set; }
        public double? HotelHygiene { get; set; }

        public double? Cleanness { get; set; }
        public double? Location { get; set; }
        public double? Price { get; set; }
        public double? Services { get; set; }
        public double? Room { get; set; }
        public double? Meal { get; set; }
        public string? Wifi { get; set; }
        public string? Hygiene { get; set; }
    }
    public class HotelBookingDb
	{
		[Key]
		public int Id { get; set; }
		public string hash { get; set; }
		public string partnerId { get; set; }
		public DateTime bookingTime { get; set; }
		public string status { get; set; }
        public string itemid { get; set; }
        public string orderid { get; set; }
        public string amount { get; set; }
        public string currency { get; set; }                                    
        public string payable { get; set; }
        public string refunded { get; set; }
        public string sell { get; set; }

    }

    public class HotelAmenityGroup
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string GroupName { get; set; }

        [ForeignKey("Hotel")]
        public int HotelId { get; set; }
        public DbHotels Hotel { get; set; }

        public ICollection<HotelAmenity> Amenities { get; set; } = new List<HotelAmenity>();
    }
    public class HotelAmenity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public bool IsFree { get; set; }

        [ForeignKey("AmenityGroup")]
        public int AmenityGroupId { get; set; }
        public HotelAmenityGroup AmenityGroup { get; set; }
    }

    public class HotelImage
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Url { get; set; }

        public string? CategorySlug { get; set; }

        [ForeignKey("Hotel")]
        public int HotelId { get; set; }
        public DbHotels Hotel { get; set; }
    }
    public class HotelPolicies
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        [Required]
        public string Paragraph { get; set; }

        [ForeignKey("Hotel")]
        public int HotelId { get; set; }
        public DbHotels Hotel { get; set; }
    }
    
    public class RoomAmenity
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [ForeignKey("RoomGroup")]
        public int RoomGroupId { get; set; }
        public RoomGroup RoomGroup { get; set; }
    }
    
    public class HotelReview
    {
        [Key]
        public int ReviewId { get; set; }
        public string? UserName { get; set; }
        public string? UserImageUrl { get; set; }
        public string? Rating { get; set; }
        public string? ReviewText { get; set; }
        public List<string>? ReviewImages { get; set; }
        public DateTime VisitedDate { get; set; }
        [Required]
        public int Hid { get; set; }
    }
    public class HotelReviewListItem
    {
        public int ReviewId { get; set; }
        public string? UserName { get; set; }
        public string? UserImageUrl { get; set; }
        public string? Rating { get; set; }
        public string? ReviewText { get; set; }
        public DateTime VisitedDate { get; set; }
        public int Hid { get; set; }
        public string? HotelName { get; set; }
    }

    public class PagedResult<T>
    {
        public IEnumerable<T> Items { get; set; } = new List<T>();
        public int TotalCount { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
    }

    public class DiscoveredCountry
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
        public string? Image { get; set; }
        public string? AvgPrice { get; set; }
        public string? AltText { get; set; }
        public CountryOriginEnum forCountry { get; set; }
        public string? MobileImage { get; set; }
        public string? CityName { get; set; }
    }

    public class TopCity
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Image { get; set; }
        public string? AltText { get; set; }
        public string? AvgPrice { get; set; }
        public CountryOriginEnum forCountry { get; set; }
        public string? MobileImage { get; set; }
        public string? CountryCode { get; set; }
    }
    public class CountryManageViewModel
    {
        public DiscoveredCountry Country { get; set; }
        public IEnumerable<DiscoveredCountry> Countries { get; set; }

        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
    }
    public class TopCityManageViewModel
    {
        public TopCity City { get; set; } = new TopCity();
        public List<TopCity> Cities { get; set; } = new List<TopCity>();
        public string SelectedCountryId { get; set; }  // Changed from int? to string to match CountryCode
        public IEnumerable<SelectListItem> Countries { get; set; }

        // Pagination
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalCount { get; set; }
    }
    public class HotelDeals
    {
        [Key]
        public int Id { get; set; }
        public string? SelectedIds { get; set; }
        public int MappingPageId { get; set; }
        public bool StatusFlag { get; set; }
    }
    public class HotelCountryCityDynamicPage
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Slug { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public int Priority { get; set; }
    }
    public class CityDataFromCountryAndType
    {
        [Key]
        public int Id { get; set; }
        public string? CityName { get; set; }
        public string? AvgPrice { get; set; }
        public string? CityImage { get; set; }
        public string? CountryCode { get; set; }
        public string? Kind { get; set; }
        public bool StatusFlag { get; set; }
        public string? MobileImage { get; set; }
    }
    public class CityHotelViewModel
    {
        public int Id { get; set; }
        public string? CountryCode { get; set; }
        public string? Kind { get; set; }
        public string? CityName { get; set; }
        public string? AvgPrice { get; set; }
        public string? CityImage { get; set; }
        public bool StatusFlag { get; set; }
        public string? MobileImage { get; set; }
    }
    public class HotelCityActiveDump
    {
        public int Id { get; set; }
        public string City { get; set; }
        public DateTime UpdatedDateTime { get; set; }
        public string UpdatePlan { get; set; }
        public int UserHitCount { get; set; }
        public bool isUserHit { get; set; } = false;
    }
    public class HotelActiveHidDump
    {
        public int Id { get; set; }
        public string City { get; set; }
        public int Hid { get; set; }
    }
}