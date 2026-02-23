using NHBackendMigration.Constant;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NHBackendMigration.Models
{
    public class Holidays
    {
    }

    public class Package_Type
    {
        [Key]
        public int PackageTypeId { get; set; }
        public string? PackageTypeName { get; set; }
        public string? Icon { get; set; }
        public bool StatusFlag { get; set; }
        public string? Slug { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class Package_Cancellation
    {
        [Key]
        public int CancellationId { get; set; }
        public string? CancellationName { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class Package_Accommodation_Types
    {
        [Key]
        public int AccommodationTypesId { get; set; }
        public string? AccommodationTypesName { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

    public class Package_Transfer_Types
    {
        [Key]
        public int TransferTypesId { get; set; }
        public string? TransferTypesName { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

    public class Package_Meals_Types
    {
        [Key]
        public int PackageMealId { get; set; }
        public string? PackageMealName { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

    public class Package_Hotels_Map
    {
        [Key]
        public int HotelMapId { get; set; }
        public int CityMapId { get; set; }
        public int SlabId { get; set; }
        public int AccommodationTypesId { get; set; }
        public int PackageId { get; set; }
        public string? HotelName { get; set; }
        public string? HotelNote { get; set; }
        public string? CheckInTime { get; set; }
        public string? CheckOutTime { get; set; }
        public string? ForDays { get; set; }
        public string? MealsTypeId { get; set; }
        public string? TransferTypeId { get; set; }

        public decimal Rating { get; set; } = 1;
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class Package_Hotels_Image
    {
        [Key]
        public int PackageHotelsImageId { get; set; }
        public int HotelMapId { get; set; }
        public int PackageId { get; set; }
        public string? ImagePath { get; set; }
        public string? AlternateText { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

    public class Package_Details
    {
        [Key]
        public int PackageId { get; set; }
        public string? PackageName { get; set; }
        public string? Slug { get; set; }
        //public int TypeId { get; set; }
        public string TypeIdList { get; set; }

        public int CancellationPolicyId { get; set; }
        public bool IsDynamicPackage { get; set; }
        public int Nights { get; set; }
        public bool IsFlightIncluded { get; set; } = false;
        public bool IsHotelIncluded { get; set; } = false;
        public bool IsTransferIncluded { get; set; } = false;
        public bool IsMealsIncluded { get; set; } = false;
        public bool IsActivityIncluded { get; set; } = false;
        public bool IsVisaIncluded { get; set; } = false;
        public string? ShortDescription { get; set; }
        public string? Tnc { get; set; }
        public string? AvailableMonths { get; set; }
        public string? CancellationPolicy { get; set; }
        public string? Notes { get; set; }
        public string? ConfirmationPolicy { get; set; }
        public string? InclusionPdf { get; set; }
        public bool StatusFlag { get; set; }
        public bool IsSoldOut { get; set; } = false;
        public decimal CutPrice { get; set; }
        public bool IsCountdownShow { get; set; } = false;
        public DateTime? CountdownDate { get; set; }
        public string? TagOnThumbnail { get; set; }
        public string? Tag2 { get; set; }

        public bool IsIndia { get; set; } = false;
        public bool IsUAE { get; set; } = false;
        public string? FeatureIds { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public string? GrandTotalTag { get; set; }
        public string? DiscountTag { get; set; }
        public string? CouponTag { get; set; }
        public string? SeatsLeftTag { get; set; }
        public string? SmartExperience { get; set; }
        public string? SmartInterest { get; set; }
        public string? SmartTripType { get; set; }
        public string? CountdownTag { get; set; }
    }
    public class Package_Description
    {
        [Key]
        public int DescriptionId { get; set; }
        public string? DescriptionName { get; set; }
        public int PackageId { get; set; }
        public bool StatusFlag { get; set; }
        public string? Description { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

    public class Package_States
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Slug { get; set; }
        public string? Type { get; set; }
        public int CountryId { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

    public class Package_CityMaster
    {
        [Key]
        public int CityId { get; set; }
        public string CityName { get; set; }
        public string? Slug { get; set; }
        public string? SlugPackage { get; set; }
        public string? ImageURL { get; set; }
        public string? Alttag { get; set; }
        public int CountryId { get; set; }
        public int? StateId { get; set; } = 0;
        public string? Type { get; set; }
        public bool StatusFlag { get; set; } = true;
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

    public class Package_CityMap
    {
        [Key]
        public int CityMapId { get; set; }
        public int PackageId { get; set; }
        public int CityId { get; set; }
        public int Nights { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public bool IsCountry { get; set; } = false;
        public int CountryId { get; set; } = 0;
    }
    public class Package_Itinerary
    {
        [Key]
        public int ItineraryId { get; set; }
        public int Day { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public bool StatusFlag { get; set; }
        public int PackageId { get; set; }
        public string? MealsTypeId { get; set; }
        public string? TransferTypeId { get; set; }
        public string? FlightText { get; set; }
        public string? TransferText { get; set; }
        public string? HotelStayText { get; set; }
        public string? ActivityText { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

    public class Package_Sightseeing
    {
        [Key]
        public int SightseeingId { get; set; }
        public int Day { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public bool StatusFlag { get; set; }
        public int PackageId { get; set; }
        public string? MealsTypeId { get; set; }
        public string? TransferTypeId { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }


    public class Package_Sightseeing_Image
    {
        [Key]
        public int PackageSightseeingImageId { get; set; }
        public int SightseeingId { get; set; }
        public int PackageId { get; set; }
        public string? ImagePath { get; set; }
        public string? AlternateText { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }

    }
    public class Package_Inclusion_Exclusion
    {
        [Key]
        public int InclusionExclusionId { get; set; }
        public int PackageId { get; set; }
        public string Inclusion { get; set; }
        public string Exclusion { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class Package_Transfers_Map
    {
        [Key]
        public int TransfersMapId { get; set; }
        public int Day { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public bool StatusFlag { get; set; }
        public int PackageId { get; set; }
        public string? TransferTypeId { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }





    public class Package_Itinerary_Image
    {
        [Key]
        public int PackageItineraryImageId { get; set; }
        public int ItineraryId { get; set; }
        public int PackageId { get; set; }
        public string? ImagePath { get; set; }
        public string? AlternateText { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }

    }
    public class Package_ItineraryActivity_Image
    {
        [Key]
        public int PackageItineraryActivityImageId { get; set; }
        public int ItineraryId { get; set; }
        public int PackageId { get; set; }
        public string? ImagePath { get; set; }
        public string? AlternateText { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }

    }

    public class Package_Image
    {
        [Key]
        public int PackageImageId { get; set; }
        public int PackageId { get; set; }
        public string? ImagePath { get; set; }
        public int IsFrontImage { get; set; }
        public bool StatusFlag { get; set; }
        public string? AlternateText { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class Package_Price
    {
        [Key]
        public int PriceId { get; set; }
        public string? OptionName { get; set; }
        public int FromAdult { get; set; }
        public int ToAdult { get; set; }
        public decimal Price { get; set; }
        public int PackageId { get; set; }
        public bool StatusFlag { get; set; }
        public int SlabId { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

    public class Package_Slab
    {
        [Key]
        public int SlabId { get; set; }
        public string? SlabName { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int PackageId { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class Package_Settings
    {
        [Key]
        public int SettingId { get; set; }
        public int Child1From { get; set; }
        public int Child1To { get; set; }
        public int Child2From { get; set; }
        public int Child2To { get; set; }
        public int InfantFrom { get; set; }
        public int InfantTo { get; set; }
        public int PackageId { get; set; }
        public bool StatusFlag { get; set; }
        public decimal Child1Price { get; set; }
        public decimal Child2Price { get; set; }
        public decimal InfantPrice { get; set; }
        public string? Child1Name { get; set; }
        public string? Child2Name { get; set; }
        public string? InfantName { get; set; }
        public int SlabId { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class Package_Occupancy
    {
        [Key]
        public int OccupancyId { get; set; }
        public int Adult { get; set; }
        public int Child1 { get; set; }
        public int Child2 { get; set; }
        public int Infant { get; set; }
        public int MaxPax { get; set; }
        public int PackageId { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }

    }
    public class Package_Date
    {
        [Key]
        public int DateId { get; set; }
        public DateTime Date { get; set; }
        public int PackageId { get; set; }
        public bool StatusFlag { get; set; }
        public string PropertyName { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

    public class PackageCityDetail
    {
        [Key]
        public int PackageCityDetailId { get; set; }
        public int CountryId { get; set; }
        public int CityId { get; set; }
        public string? PackageType { get; set; }
        public string? slug { get; set; }
        public int BannerImage { get; set; }
        [NotMapped]
        public IFormFile? BannerImage1 { get; set; }

        public string? BestTimeToVisit { get; set; }

        public bool Status { get; set; }

        public DateTime CreatedDate { get; set; }
        [NotMapped]
        public string? CountryName { get; set; }
        [NotMapped]
        public string? CityName { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

    public class DiscoverOpt
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(255)]
        public string Name { get; set; }

        [Required]
        [StringLength(255)]
        public string Slug { get; set; }
        public CountryOriginEnum CountryEnum { get; set; }
        [Required]
        public int? CountryId { get; set; }

        [Required]
        public int? CityId { get; set; }
        public DiscoverMore SectionModule { get; set; }
        public bool IsActive { get; set; }  // New field
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

    public class Package_DynamicPage
    {
        [Key]
        public int Pageid { get; set; }
        public string PageName { get; set; }
        public string PageSlug { get; set; }
        public string PageDescription { get; set; }
        public bool StatusFlag { get; set; }
        public DiscoverMore SectionModule { get; set; }
    }
    public class Package_DynamicPageDetails
    {
        [Key]
        public int DynamicPageid { get; set; }
        public int? Pageid { get; set; }
        public string? PackageId { get; set; }
        public bool StatusFlag { get; set; }
        public string? HeadingText { get; set; }
        public int? MappingPageId { get; set; }
    }

    public class Package_DynamicPageDescription
    {
        [Key]
        public int DynamicPageDescriptionid { get; set; }
        public int? DynamicPageid { get; set; }
        public string? Description { get; set; }
    }
    public class Package_DynamicBannerImage
    {
        [Key]
        public int DynamicBannerImageid { get; set; }
        public int? Pageid { get; set; }
        public string? ImagePath { get; set; }
        public string? Title { get; set; }
        public string? URL { get; set; }
        public int? MappingPageId { get; set; }
        public bool StatusFlag { get; set; }
    }
    public class PageOptions
    {
        [Key]
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Option { get; set; }
        public int? PageId { get; set; }
        public bool StatusFlag { get; set; }
        public int? Priority { get; set; }
    }
    public class HolidayCartDetail
    {
        [Key]
        public int Id { get; set; }
        public int CartId { get; set; }
        public int PackageId { get; set; }
        public int OptionId { get; set; }
        public int Adult { get; set; }
        public int? Child { get; set; }
        public int? Infant { get; set; }
        public int SlabId { get; set; } = 0;
        public DateTime TravelDate { get; set; }
    }
    public class HolidayDeals
    {
        [Key]
        public int Id { get; set; }
        public string? SelectedIds { get; set; }
        public int MappingPageId { get; set; }
        public bool StatusFlag { get; set; }
    }
    public class Enquiry
    {
        [Key]
        public int Id { get; set; }
        public int CityId { get; set; }
        public string Nigths { get; set; }
        public string TripType { get; set; }
        public bool IsTravellingWithPets { get; set; }
        public string InterestCategory { get; set; }
        public string EmailAddress { get; set; }
        public DateTime EnquiryDate { get; set; }
        public string PhoneNumber { get; set; }
    }
    public class CountryCityDynamicPage
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Slug { get; set; }
        public bool StatusFlag { get; set; }
        public int CountryEnum { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class CountryCityDynamicPageBannerImages
    {
        [Key]
        public int Id { get; set; }
        public int PageId { get; set; }
        public string Title { get; set; }
        public string imageURL { get; set; }
        public string imageAlt { get; set; }
        public string ButtonURL { get; set; }
        public string ButtonTitle { get; set; }
        public bool statusflag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class CountryCityDynamicPageRaating
    {
        [Key]
        public int Id { get; set; }
        public int PageId { get; set; }
        public string TripAdvisorRating { get; set; }
        public string TrustpilotRating { get; set; }
        public string GoogleRating { get; set; }
        public string ReviewsRating { get; set; }
        public bool statusflag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class CountryCityDynamicPagePackage
    {
        [Key]
        public int Id { get; set; }
        public int PageId { get; set; }
        public string Title { get; set; }
        public string Data { get; set; }
        public bool statusflag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class CountryCityDynamicPageHeading
    {
        [Key]
        public int Id { get; set; }
        public int PageId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool statusflag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class CountryCityDynamicPageFAQ
    {
        [Key]
        public int Id { get; set; }
        public int PageId { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class HolidayMaster
    {
        [Key]
        public int Id { get; set; }
        public int CountryEnum { get; set; }
        public int CountryId { get; set; }
        public string ImageURL { get; set; }
        public string Slug { get; set; }
        public int Visa { get; set; }
        public bool Statusflag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class PackageFeature
    {
        [Key]
        public int FeatureId { get; set; }
        public string FeatureName { get; set; }
        public string? Icon { get; set; }
        public bool Status { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class PackageCountryImage
    {
        [Key]
        public int id { get; set; }
        public int CountryId { get; set; }
        public string ImagePath { get; set; }

    }
    public class PackageCountryImageDTO
    {

        public int? id { get; set; }
        public int CountryId { get; set; }
        public string ImagePath { get; set; }

    }

    public class Downloaditernary
    {
        [Key]
        public int Id { get; set; }
        public string name { get; set; }
        public string Email { get; set; }
        public string PhoneNo { get; set; }
        public int PackageId { get; set; }
        public string? CountryCode { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public int CountryEnum { get; set; }
        public string? CurrentPageUrl { get; set; }
    }
    public class Package_Cart_AgeEnt
    {
        [Key]
        public int Package_Cart_AgeEntId { get; set; }
        public int HolidayCartDetailId { get; set; }
        public int CartId { get; set; }
        public int PackageId { get; set; }
        public int Age { get; set; }
        public string Type { get; set; }
    }
    public class Package_TempBooking_AgeEnt
    {
        [Key]
        public int Package_TempBooking_AgeEntId { get; set; }
        public int HolidayCartDetailId { get; set; }
        public int CartId { get; set; }
        public int PackageId { get; set; }
        public int Age { get; set; }
        public string Type { get; set; }
    }
    public class HolidayTempBookingDetail
    {
        [Key]
        public int Id { get; set; }
        public int CartId { get; set; }
        public int PackageId { get; set; }
        public int OptionId { get; set; }
        public int Adult { get; set; }
        public int? Child { get; set; }
        public int? Infant { get; set; }
        public int SlabId { get; set; } = 0;
        public DateTime TravelDate { get; set; }
    }
    public class Package_BestTimeToVisitMst
    {
        [Key]
        public int Id { get; set; }
        public int CountryEnum { get; set; }
        public string Month { get; set; }
        public string CityIds { get; set; }

        [NotMapped]
        public string CityNames { get; set; }
    }
    public class SmartHolidayTripType
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string WebImage { get; set; }
        public string? MobileImage { get; set; }
        public string AltText { get; set; }
        public bool IsActive { get; set; }
    }
    public class SmartHolidayInterest
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
    }
    public class SmartHolidayExperience
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
    }
}
