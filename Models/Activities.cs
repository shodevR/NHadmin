using Microsoft.AspNetCore.Mvc.ApiExplorer;
using System.ComponentModel.DataAnnotations;
namespace NHBackendMigration.Models
{
    public class ActivitiesDetails
    {
        [Key]
        public int ActivityId { get; set; }
        public string ActivityName { get; set; }
        public int CountryId { get; set; }
        public int StateId { get; set; }
        public int CityId { get; set; }
        //public int ActivityTypeId { get; set; }
        public string? Duration { get; set; } = "";
        public int CancellationPolicyId { get; set; }
        public string Slug { get; set; }
        public string ChildAge { get; set; } = "";
        public string InfantAge { get; set; } = "";
        public bool ChildNotAllowed { get; set; } = false;
        public bool InfantNotAllowed { get; set; } = false;
        public decimal CutPricePercent { get; set; } = 0;
        public string? TagOnThumbnail { get; set; } = "";
        public string? Tag2OfCard { get; set; } = "";
        public bool IsInstantConfirm { get; set; } = false;
        public decimal? Rating { get; set; } = 0;
        public string? ReviewRemark { get; set; } = "";
        public long? NoOfReviews { get; set; } = 0;
        public bool StatusFlag { get; set; } = true;
        public string? ShortDescription { get; set; } = "";
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }

        public bool IsMorning { get; set; } = false;
        public bool IsAfternoon { get; set; } = false;
        public bool IsEveningNight { get; set; } = false;
        public bool IsCountdownShow { get; set; } = false;
        public DateTime? CountdownDate { get; set; }
        public string ActivityTypesId { get; set; } = "";
        public string? GrandTotalTag { get; set; }
        public string? DiscountTag { get; set; }
        public string? CouponTag { get; set; }
        public string? SeatsLeftTag { get; set; }
        public string? SmartType { get; set; }
        public string? SmartGroup { get; set; }
        public string? SmartExperience { get; set; }
        public string? SmartAddOn { get; set; }
        public string? CountdownTag { get; set; }
    }
    public class ActivityTempBookingDetail
    {
        [Key]
        public int Id { get; set; }
        public int CartId { get; set; }
        public int ActivityId { get; set; }
        public int OptionId { get; set; }
        public int Adult { get; set; }
        public int? Child { get; set; }
        public int? Infant { get; set; }
        public int TransferId { get; set; }
        public DateTime TravelDate { get; set; }
        public TimeSpan? StartTime { get; set; }
    }
    public class ActivitiesTransfers
    {
        [Key]
        public int ActivitiesTransfersId { get; set; }
        public int ActivityId { get; set; }
        public int TransferId { get; set; }
        public bool IsActive { get; set; }
        public bool StatusFlag { get; set; }

    }
    public class ActivitiesSlab
    {
        [Key]
        public int SlabId { get; set; }
        public int ActivityId { get; set; }
        public string SlabName { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public DateTime BookingFromDate { get; set; }
        public DateTime BookingToDate { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

    public class ActivitiesImages
    {
        [Key]
        public int ImageId { get; set; }
        public int ActivityId { get; set; }
        public string ImagePath { get; set; }
        public bool StatusFlag { get; set; }
        public int IsFrontImage { get; set; }
        public string AlternateText { get; set; }
        public bool IsHomeImage { get; set; } = false;
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public bool IsLandingPageImage { get; set; } = false;
    }
    public class ActivitiesDescriptions
    {
        [Key]
        public int Id { get; set; }
        public int ActivityId { get; set; }
        public string HighlightsDescription { get; set; } = "";
        public string AdditionalInformation { get; set; } = "";
        public string TermsAndConditions { get; set; } = "";
        public string HowToRedeem { get; set; } = "";
        public string CancellationPolicies { get; set; } = "";
        public string DisciplinaryMeasures { get; set; } = "";
        public string FAQs { get; set; } = "";
        public string ImportantInformation { get; set; } = "";
        public string ItineraryDescription { get; set; } = "";
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class ActivitiesCustomDescription
    {
        [Key]
        public int DescriptionId { get; set; }
        public int ActivityId { get; set; }
        public string DescriptionName { get; set; }
        public string Description { get; set; }
        public bool StatusFlag { get; set; }
    }
    public class ActivitiesBuyingPrice
    {
        [Key]
        public int BuyingId { get; set; }
        public int ActivityId { get; set; }
        public int SlabId { get; set; } = 0;
        public string Type { get; set; }
        public int OptionId { get; set; } = 0;
        public int TransferId { get; set; } = 0;
        public decimal AdultPrice { get; set; }
        public decimal ChildPrice { get; set; }
        public int FromPax { get; set; } = 0;
        public int ToPax { get; set; } = 0;
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class ActivitiesSellingPrice
    {
        [Key]
        public int SellingId { get; set; }
        public int ActivityId { get; set; }
        public int SlabId { get; set; } = 0;
        public string Type { get; set; }
        public int OptionId { get; set; } = 0;
        public int TransferId { get; set; } = 0;
        public decimal AdultMarkup { get; set; } = 0;
        public decimal ChildMarkup { get; set; } = 0;
        public int FromPax { get; set; } = 0;
        public int ToPax { get; set; } = 0;
        public string MarkupType { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class ActivitiesType
    {
        [Key]
        public int ActivityTypeId { get; set; }
        public string ActivityTypeName { get; set; }
        public string ImagePath { get; set; } = "";
        public string Slug { get; set; }
        public bool StatusFlag { get; set; }
        public string ImageLogoPath { get; set; } = "";
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class CartActivities
    {
        [Key]
        public int TourCartId { get; set; }
        public int CartId { get; set; }
        public int OptionId { get; set; }
        public string OptionName { get; set; }
        public int TransferId { get; set; }
        public string TransferType { get; set; }
        public string TransferName { get; set; }
        public decimal OptionAdultPrice { get; set; }
        public decimal OptionChildPrice { get; set; }
        public decimal FinalOptionAdultPrice { get; set; }
        public decimal FinalOptionChildPrice { get; set; }
        public decimal FinalOptionPrice { get; set; }
        public decimal TransferPrice { get; set; }
        public decimal FinalPrice { get; set; }
        public int NoOfAdult { get; set; }
        public int NoOfChild { get; set; }
        public DateTime TravelDate { get; set; }
        public int NoOfInfant { get; set; }
        public bool IsApi { get; set; }
        public string SupplierName { get; set; }
        public TimeSpan StartTime { get; set; }
        public int TimeSlotId { get; set; }
        public decimal SupplierAdultPrice { get; set; }
        public decimal SupplierChildPrice { get; set; }
        public decimal SupplierServiceTotal { get; set; }
        public string SupplierRef { get; set; }
    }
    public class ActivitiesCancellationPolicy
    {
        [Key]
        public int CancellationPolicyId { get; set; }
        public string CancellationPolicyName { get; set; }
        public string? CPDescription { get; set; }
        public string ImagePath { get; set; } = "";
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }

    }
    public class ActivitiesCity
    {
        [Key]
        public int CityId { get; set; }
        public string CityName { get; set; }
        public string Slug { get; set; }
        public int CountryId { get; set; }
        public int StateId { get; set; }
        public string? Type { get; set; }
        public bool StatusFlag { get; set; } = true;
        public string ImagePath { get; set; } = "";
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class ActivitiesIncludesType
    {
        [Key]
        public int IncludesTypeId { get; set; }
        public string IncludesTypeName { get; set; }
        public string IncludesImagePath { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }

    }
    public class ActivitiesStates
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
    public class ActivitiesTransfersMaster
    {
        [Key]
        public int TransferId { get; set; }
        public string TransferName { get; set; }
        public bool IsPriceAllowed { get; set; }
        public bool IsPaxAllowed { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class ActivitiesInclusionExclusion
    {
        [Key]
        public int InclusionExclusionId { get; set; }
        public int ActivityId { get; set; }
        public string? InclusionName { get; set; }
        public string? ExclusionName { get; set; }
        public bool Status { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

    public class ActivitiesOptions
    {
        [Key]
        public int OptionId { get; set; }
        public int ActivityId { get; set; }
        public int OptionsTypeId { get; set; } = 1;
        public string OptionName { get; set; }
        public string OptionDescription { get; set; } = "";
        public bool IsMultipleTimeSlot { get; set; }
        public TimeSpan? StartTime { get; set; }
        public string Duration { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class ActivitiesOperatingHours
    {
        [Key]
        public int OperatingHoursId { get; set; }
        public int OptionId { get; set; }
        public int ActivityId { get; set; }
        public int DayId { get; set; }
        public TimeSpan? OpenTime { get; set; }
        public TimeSpan? CloseTime { get; set; }
        public bool IsClosed { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

    public class ActivitiesTimeslot
    {
        [Key]
        public int TimeslotId { get; set; }
        public int OptionId { get; set; }
        public int ActivityId { get; set; }
        public bool Sunday { get; set; } = true;
        public bool Monday { get; set; } = true;
        public bool Tuesday { get; set; } = true;
        public bool Wednesday { get; set; } = true;
        public bool Thursday { get; set; } = true;
        public bool Friday { get; set; } = true;
        public bool Saturday { get; set; } = true;
        public TimeSpan StartTime { get; set; }
        public bool StatusFlag { get; set; }
    }
    public class ActivitiesOptionDays
    {
        [Key]
        public int ID { get; set; }
        public string DaysName { get; set; }
    }
    public class ActivitiesMapIncluded
    {
        [Key]
        public int Id { get; set; }
        public int ActivityId { get; set; }
        public int IncludesTypeId { get; set; }
        public bool IsActiveOnList { get; set; }
        public bool IsActiveOnDetails { get; set; }
        public bool StatusFlag { get; set; }
    }
    public class ActivitiesCartDetail
    {
        [Key]
        public int Id { get; set; }
        public int CartId { get; set; }
        public int ActivityId { get; set; }
        public int OptionId { get; set; }
        public int Adult { get; set; }
        public int? Child { get; set; }
        public int? Infant { get; set; }
        public int TransferId { get; set; }
        public DateTime TravelDate { get; set; }
        public TimeSpan? StartTime { get; set; }
    }
    public class ActivitiesDeals
    {
        [Key]
        public int Id { get; set; }
        public string? SelectedIds { get; set; }
        public int MappingPageId { get; set; }
        public bool StatusFlag { get; set; }
    }
    public class ActivitiesCountryCityDynamicPage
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
    }
    public class ActivitiesCountryCityDynamicPageBannerImages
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
    public class ActivitiesCountryCityDynamicPageRaating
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
    public class ActivitiesCountryCityDynamicPagePackage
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
    public class ActivitiesCountryCityDynamicPageHeading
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
    public class ActivitiesCountryCityDynamicPageFAQ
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
    public class FeaturedActivities
    {
        [Key]
        public int Id { get; set; }
        public string? ActivityIds { get; set; }
    }
    public class ThingsToDoActivityPage
    {
        [Key]
        public int Id { get; set; }
        public string? ThingsToDoIds { get; set; }
    }
    public class SmartActivityType
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string WebImage { get; set; }
        public string? MobileImage { get; set; } = "";
        public string AltText { get; set; }
        public bool IsActive { get; set; }
    }
    public class SmartActivityGroup
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string WebImage { get; set; }
        public string? MobileImage { get; set; } = "";
        public string AltText { get; set; }
        public bool IsActive { get; set; }
    }
    public class SmartActivityExperience
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
    }
    public class SmartActivityAddOn
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
    }
}