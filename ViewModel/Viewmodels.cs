using DocumentFormat.OpenXml.Office2010.Excel;
using Humanizer;
using Newtonsoft.Json;
using NHBackendMigration.Constant;
using NHBackendMigration.Models;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace NHBackendMigration.ViewModel
{
    public class Viewmodels
    {
    }
    public class ResponseModel
    {
        public string Status { get; set; }

        public object Data { get; set; }

        public string Message { get; set; }
    }

    public class MessageStatus
    {
        public int Status { get; set; }
        public string Message { get; set; }
    }
    public class DailyTaskLogDTO
    {
        public int Module { get; set; }
        public string Status { get; set; } = "";
        public string ServiceId { get; set; } = "";
        public string Message { get; set; } = "";
    }

    public class NotificationRequest
    {
        public string FcmToken { get; set; } = "";
        public string Title { get; set; }
        public string Body { get; set; }
    }
    public class FeaturedDestinationResponse
    {
        public HomePageTopFeaturedDestinations Destination { get; set; }
        public List<Countryviewmodel> CountryList { get; set; }
    }

    #region Activities
    public class ActivitiesTransfersMasterDTO
    {
        public int TransferId { get; set; }
        public string TransferName { get; set; }
        public bool IsPriceAllowed { get; set; } = false;
        public bool IsPaxAllowed { get; set; } = false;
        public bool StatusFlag { get; set; }
    }

    public class ActivitiesTypeDTO
    {
        public int ActivityTypeId { get; set; }
        public string ActivityTypeName { get; set; }
        public string Slug { get; set; } = "";
        public string ImagePath { get; set; } = "";
        public string ImageLogoPath { get; set; } = "";
    }
    public class ActivitiesStatesDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Slug { get; set; } = "";
        public string? Type { get; set; } = "";
        public int CountryId { get; set; }
        public bool StatusFlag { get; set; } = true;
    }
    public class ActivitiesCancellationPolicyDTO
    {
        public int CancellationPolicyId { get; set; }
        public string CancellationPolicyName { get; set; }
        public string CPDescription { get; set; } = "";
        public string ImagePath { get; set; } = "";

    }
    public class ActivitiesIncludesTypeDTO
    {
        public int IncludesTypeId { get; set; }
        public string IncludesTypeName { get; set; }
        public bool StatusFlag { get; set; } = true;
        public string ImagePath { get; set; } = "";


    }
    public class ActivitiesCityDTO
    {
        public int CityId { get; set; }
        public string CityName { get; set; }
        public string Slug { get; set; } = "";
        public int CountryId { get; set; }
        public int StateId { get; set; } = 0;
        public string Type { get; set; } = "";
        public bool StatusFlag { get; set; } = true;
        public string ImagePath { get; set; } = "";

    }
    public class ActivitiesDetailDTO
    {
        public int ActivityId { get; set; }
        public string ActivityName { get; set; }
        public int CountryId { get; set; }
        public int StateId { get; set; }
        public int CityId { get; set; }
        //public int ActivityTypeId { get; set; } = 0;
        public string? Duration { get; set; } = "";
        public int CancellationPolicyId { get; set; } = 0;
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
    public class ActivitiesDetailsDTO
    {
        public int ActivityId { get; set; }
        public string ActivityName { get; set; }
        public string CountryName { get; set; }
        public string StateName { get; set; }
        public string CityName { get; set; }
        public string TourType { get; set; }
        public string Status { get; set; }
        public int CountryId { get; set; }

    }
    public class ActivitiesInclusionExclusionDTO
    {
        public int InclusionExclusionId { get; set; }
        public int ActivityId { get; set; }
        public string? InclusionName { get; set; }
        public string? ExclusionName { get; set; }
        public bool Status { get; set; }
    }
    public class ActivitiesImagesDTO
    {
        public int ImageId { get; set; }
        public int ActivityId { get; set; }
        public string ImagePath { get; set; }
        public bool StatusFlag { get; set; }
        public int IsFrontImage { get; set; }
        public bool IsHomeImage { get; set; } = false;
        public bool IsLandingPageImage { get; set; } = false;
        public string AlternateText { get; set; }
    }
    public class ActivitiesDescriptionsDTO
    {
        public int DescriptionId { get; set; } = 0;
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
        public bool StatusFlag { get; set; } = true;
    }
    public class ActivitiesOptionsDTO
    {
        public int OptionId { get; set; }
        public int ActivityId { get; set; }
        public int OptionsTypeId { get; set; } = 1;
        public string OptionName { get; set; }
        public string OptionDescription { get; set; } = "";
        public bool IsMultipleTimeSlot { get; set; }
        public TimeSpan? StartTime { get; set; } = new TimeSpan(09, 0, 0);   // 09:00:00
        public string Duration { get; set; }
        public bool StatusFlag { get; set; } = true;
    }
    public class ActivitiesOperatingHoursDTO
    {
        public int OperatingHoursId { get; set; }
        public int OptionId { get; set; }
        public int ActivityId { get; set; }
        public int DayId { get; set; }
        public string DayName { get; set; } = "";
        public TimeSpan? OpenTime { get; set; }
        public TimeSpan? CloseTime { get; set; }
        public bool IsClosed { get; set; }
        public bool StatusFlag { get; set; } = true;
    }
    public class ActivitiesTimeslotDTO
    {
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
        public TimeSpan StartTime { get; set; } = new TimeSpan(09, 0, 0);   // 09:00:00
        public bool StatusFlag { get; set; } = true;
    }
    public class ActivitiesBuyingPricesDTO
    {
        public int BuyingId { get; set; }
        public int ActivityId { get; set; }
        public int SlabId { get; set; } = 0;
        public int TransferId { get; set; } = 0;
        public bool IsPriceAllowed { get; set; } = false;
        public bool IsPaxAllowed { get; set; } = false;
        public decimal AdultPrice { get; set; }
        public decimal ChildPrice { get; set; }
        public int FromPax { get; set; } = 1;
        public int ToPax { get; set; } = 0;
        public int OptionId { get; set; } = 0;
        public string Type { get; set; }
        public string TransferName { get; set; } = "";
        public string OptionName { get; set; } = "";
    }
    public class ActivitiesSellingPricesDTO
    {
        public int SellingId { get; set; }
        public int ActivityId { get; set; }
        public int SlabId { get; set; } = 0;
        public string Type { get; set; }
        public int OptionId { get; set; } = 0;
        public string OptionName { get; set; } = "";
        public int TransferId { get; set; } = 0;
        public string TransferName { get; set; } = "";
        public decimal AdultPrice { get; set; }
        public decimal AdultMarkup { get; set; } = 0;
        public decimal ChildPrice { get; set; }
        public decimal ChildMarkup { get; set; } = 0;
        public int FromPax { get; set; } = 0;
        public int ToPax { get; set; } = 0;
        public bool IsPriceAllowed { get; set; } = false;
        public bool IsPaxAllowed { get; set; } = false;
        public string MarkupType { get; set; }
        public bool StatusFlag { get; set; }
    }
    public class ActivitiesTransfersDTO
    {
        public int ActivitiesTransfersId { get; set; }
        public int TransferId { get; set; }
        public int ActivityId { get; set; }
        public string TransferName { get; set; }
        public bool IsActive { get; set; }
        public bool StatusFlag { get; set; } = true;
    }
    public class ActivitiesSlabDTO
    {
        public int SlabId { get; set; }
        public int ActivityId { get; set; }
        public string SlabName { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public DateTime BookingFromDate { get; set; }
        public DateTime BookingToDate { get; set; }
        public bool StatusFlag { get; set; }
    }

    public class ActivitiesMapIncludedDTO
    {
        public int IncludesTypeId { get; set; }
        public string IncludeName { get; set; }
        public bool IsActiveOnList { get; set; } = false;
        public bool IsActiveOnDetails { get; set; } = false;
        public bool StatusFlage { get; set; }
        public int ActivityId { get; set; }
    }
    public class SearchActivityListDTO
    {
        public string SearchText { get; set; } = "";
        public int CountryId { get; set; }
        public int CityId { get; set; }
        public int StateId { get; set; } = 0;
        public int PackageType { get; set; }
        public int PageSize { get; set; } = 10;
        public int PackageStatus { get; set; } = 0;
        public int PageId { get; set; } = 1;
    }
    public class ActivityListItemDTO
    {
        public int PackageId { get; set; }
        public string PackageName { get; set; }
        public string CountryName { get; set; }
        public string CityName { get; set; }
        public string PackageTypeName { get; set; }
        public string AvailableMonths { get; set; }
        public string Status { get; set; }
        public string Slug { get; set; }
    }

    #endregion


    #region Common
    public class CouponDTO
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string DiscountType { get; set; }
        public decimal? Percentage { get; set; }
        public decimal? MaxDiscount { get; set; }
        public decimal? MinSpend { get; set; }
        public decimal? MaxSpend { get; set; }
        public int? UserId { get; set; }
        public string IsActive { get; set; }
        public decimal? Value { get; set; }
        public int? ForSingleEmail { get; set; }
        public string? ExpiryDateStr { get; set; }
        public string? AvailableFromStr { get; set; }
        public string? Hidden { get; set; }
        public int? ForIndividualUserOnly { get; set; }
    }

    public class CouponEnt
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string CouponSlug { get; set; } = "";
        public string Code { get; set; } = "";
        public string Description { get; set; } = "";
        public string DiscountCategory { get; set; } = "Normal";//"Normal" or "PerPerson"
        public string DiscountType { get; set; } = "Percentage"; //"Percentage" and "Fixed/Amount"

        //Normal
        public decimal Percentage { get; set; } = 0;//Percentage_Amount
        public decimal MaxDiscount { get; set; } = 0;
        public decimal MinSpend { get; set; } = 0;
        public decimal MaxSpend { get; set; } = 0;


        //PerPerson
        public decimal PerAdultPercentage_Amount { get; set; } = 0;
        public decimal PerAdultMaxDiscount { get; set; } = 0;
        public decimal PerAdultMinSpend { get; set; } = 0;

        public decimal PerChildPercentage_Amount { get; set; } = 0;
        public decimal PerChildMaxDiscount { get; set; } = 0;
        public decimal PerChildMinSpend { get; set; } = 0;



        public decimal? Value { get; set; }
        public int IsActive { get; set; } = 0;
        public string Offer_Heading { get; set; } = "";
        public string Offer_Description { get; set; } = "";
        public string Offer_Button_URL { get; set; } = "";
        public DateTime? ExpiryDate { get; set; }
        public DateTime? AvailableFrom { get; set; }
        public string CategoryId { get; set; } = "";
        public string? Module { get; set; } // comma sepreted
        public string? HolidayIds { get; set; }    // comma-separated Holiday IDs
        public string? ActivityIds { get; set; }   // comma-separated Activity IDs
        public string? StaycationIds { get; set; } // comma-separated Staycation IDs
        public string? VisaIds { get; set; }       // comma-separated Visa IDs
        public string? HotelIds { get; set; }      // comma-separated Hotel IDs
        public string? ImagePath { get; set; }
        public string? BannerImagePath { get; set; }
        public string? MobileImagePath { get; set; }
        public string? MobileBannerImagePath { get; set; }
        public string? ModuleDetailIds { get; set; } //have to remove
        public string? UserIds { get; set; }
        public int CountryEnum { get; set; } = 1;
        public int ApplicableOn { get; set; } //0 for All, 1 for Web, and 2 for Mobile
        public bool ShowTimer { get; set; } = false;
        public bool Hidden { get; set; } = false;
        public bool IsAutoApply { get; set; } = false;
        public bool IsSpecialCoupon { get; set; } = false;
    }

    public class CouponImgEnt
    {
        public string ImagePath { get; set; } = "";
        public string BannerImagePath { get; set; } = "";
        public string MobileImagePath { get; set; } = "";
        public string MobileBannerImagePath { get; set; } = "";
    }

    public class SCouponList
    {
        public string SearchText { get; set; } = "";
        public int CountryOrigin { get; set; } = 0;
        public int CategoriesType { get; set; } = 0;
        public int ModuleType { get; set; } = 0;
        public int PageSize { get; set; } = 10;
        public int PageId { get; set; } = 1;
        public int CouponStatus { get; set; } = 0;
        public int CouponFilter { get; set; } = 0;
    }

    public class CouponListItem
    {
        public int CouponId { get; set; }
        public string CouponName { get; set; }
        public string CountryOrigin { get; set; }
        public string DiscountCategory { get; set; }
        public string ModuleType { get; set; }// comma sepretred 
        public string Status { get; set; }
        public string ExpiryDate { get; set; }
        public string CouponSlug { get; set; }
        public int IsExpire { get; set; } = 0;
    }

    public class CategoryEnt
    {
        public int Id { get; set; } = 0;    
        public string? Name { get; set; }
        public int? IsActive { get; set; }
    }
    public class CouponDetailEnt
    {
        public int Id { get; set; }
        public int CouponId { get; set; }
        public string FieldName { get; set; } = "";
        public string FieldValue { get; set; } = "";
    }
    public class CouponDescriptionSaveModel
    {
        public int CouponId { get; set; }
        public List<CouponDetailEnt> Data { get; set; }
    }

    
    public class Countryviewmodel
    {
        public int ID { get; set; }
        public string Name { get; set; }
    }

    public class ModuleSearchDto
    {
        public int Id { get; set; }
        public string Name { get; set; }  // Standard field used in frontend
    }
    public class SeasonalDealPageFAQEnt
    {
        public List<SeasonalDealPageFAQ> data { get; set; }
    }
    public class TopLandmarkDetail
    {
        public int TopLandmarkID { get; set; }
        public string Title { get; set; }
        public string SubTitle { get; set; }
        public List<TopLandmarkDetailData> Landmarkdata { get; set; }
    }
    public class TopLandmarkDetailData
    {
        public int Id { get; set; }
        public int TopLandmarkID { get; set; }
        public string ImagePath { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string URL { get; set; }
        public string Alt { get; set; }
        public string Status { get; set; }
    }
    public class ExploreBeyondDetail
    {
        public int ExploreBeyondID { get; set; }
        public string Title { get; set; }
        public string SubTitle { get; set; }
        public List<ExploreBeyondDetailData> ExploreBeyonddata { get; set; }
    }
    public class ExploreBeyondDetailData
    {
        public int Id { get; set; }
        public int ExploreBeyondID { get; set; }
        public string ImagePath { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string URL { get; set; }
        public string Alt { get; set; }
        public string Status { get; set; }
    }
    public class BookingViewData
    {
        public int BookingId { get; set; }
        public int UserId { get; set; }
        public string TempId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public string CustomerEmail { get; set; }
        public string CustomerCountry { get; set; }
        public string CountryCode { get; set; }
        public string CustomerMobileNumber { get; set; }
        public string BookingStatus { get; set; }
        public string IpAddress { get; set; }
        public string BookingTime { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentId { get; set; }
        public string BookingRefId { get; set; }
        public int BookingDetailsId { get; set; }
        public string ModuleType { get; set; }
        public int ServiceId { get; set; }
        public string ServiceName { get; set; }
        public int OptionId { get; set; }
        public string? OptionName { get; set; }
        public decimal? OptionAdultPrice { get; set; }
        public decimal? OptionChildPrice { get; set; }
        public decimal? FinalOptionAdultPrice { get; set; }
        public decimal? FinalOptionChildPrice { get; set; }
        public decimal? FinalOptionPrice { get; set; }
        public decimal? FinalPrice { get; set; }
        public int? NoOfAdult { get; set; }
        public int? NoOfChild { get; set; }
        public string? TravelDate { get; set; }
        public string? CreatedDate { get; set; }
        public string? CartId { get; set; }
        public decimal? Tax { get; set; }
        public decimal? Discount { get; set; }
        public string BookingUrl { get; set; }
    }
    public class BookingSearchPayload
    {
        public string Customer { get; set; }
        public int IsTravelDate { get; set; }
        public string StartDate { get; set; } // or DateTime if you're parsing it
        public string EndDate { get; set; }   // or DateTime
        public string RefNo { get; set; }
        public int PageNo { get; set; }
        public int RowCountPerPage { get; set; }
        public string ServiceName { get; set; }
    }
    public class SEOTitle_List
    {
        public int PageId { get; set; }
        public string URL { get; set; }
        public string? Title { get; set; }
        public string? Titleseo { get; set; }
        public string? MetaDescription { get; set; }
        public string? RedirectURL { get; set; }
        public int CountryOrigin { get; set; }
        public int ModuleType { get; set; }
        public string Status { get; set; }
    }
    #endregion

    public class ServiceSlugDto
    {
        public int Id { get; set; }
        public string Text { get; set; }
    }

    

    public class VisaSaveResult
    {
        public string Message { get; set; }
        public int VisaId { get; set; }
        public bool IsSuccess { get; set; }
    }


    #region Package
    public class SPackageList
    {
        public string SearchText { get; set; } = "";
        public int CountryId { get; set; }
        public int CityId { get; set; }
        public int StateId { get; set; } = 0;
        public int PackageType { get; set; }
        public int PageSize { get; set; } = 10;
        public int PackageStatus { get; set; } = 0;
        public int PackageFilter { get; set; } = 0;
        public int PageId { get; set; } = 1;
        public int CountryOrigin { get; set; } = 0;
    }

    public class Cityviewmodel
    {
        public int ID { get; set; }
        public string Name { get; set; }
    }

    public class PackageTypeEnt
    {
        public int PackageTypeId { get; set; }
        public string PackageTypeName { get; set; }
        public IFormFile? Icon { get; set; }
        public string Slug { get; set; }
    }

    public class PackageCancellationEnt
    {
        public int CancellationId { get; set; }
        public string CancellationName { get; set; }
    }
    public class PackageAccommodationTypesEnt
    {
        public int AccommodationTypesId { get; set; }
        public string AccommodationTypesName { get; set; }
    }


    public class PackageDetailEnt
    {
        public int PackageId { get; set; } = 0;
        public string PackageName { get; set; } = "";
        public string Slug { get; set; } = "";
        //public int TypeId { get; set; } = 0;
        public string? TypeIdList { get; set; }

        public int CancellationPolicyId { get; set; } = 0;
        public bool IsDynamicPackage { get; set; } = false;
        public int Nights { get; set; } = 0;
        public bool IsFlightIncluded { get; set; } = false;
        public bool IsHotelIncluded { get; set; } = false;
        public bool IsTransferIncluded { get; set; } = false;
        public bool IsMealsIncluded { get; set; } = false;
        public bool IsActivityIncluded { get; set; } = false;
        public bool IsVisaIncluded { get; set; } = false;
        public string ShortDescription { get; set; } = "";
        public string Tnc { get; set; } = "";
        public string CancellationPolicy { get; set; } = "";
        public string Notes { get; set; } = "";
        public string ConfirmationPolicy { get; set; } = "";
        public string InclusionPdf { get; set; } = "";
        public string AvailableMonths { get; set; } = "";
        public bool StatusFlag { get; set; } = true;
        public bool IsSoldOut { get; set; }
        public decimal CutPrice { get; set; }
        public bool IsCountdownShow { get; set; } = false;
        public DateTime? CountdownDate { get; set; }
        public string TagOnThumbnail { get; set; } = "";
        public string Tag2 { get; set; } = "";

        public string CountryEnum { get; set; } = "";
        public string? FeatureIds { get; set; } = "";
        public string? GrandTotalTag { get; set; } = "";
        public string? DiscountTag { get; set; } = "";
        public string? CouponTag { get; set; } = "";
        public string? SeatsLeftTag { get; set; } = "";
        public string? SmartExperience { get; set; }
        public string? SmartInterest { get; set; }
        public string? SmartTripType { get; set; }
        public string? CountdownTag { get; set; }
    }
    public class PackageHotelsEnt
    {
        public int HotelMapId { get; set; } = 0;
        public int CityMapId { get; set; } = 0;
        public int SlabId { get; set; } = 0;
        public int AccommodationTypesId { get; set; } = 0;
        public int PackageId { get; set; }
        public string HotelName { get; set; } = "";
        public string HotelNote { get; set; } = "";
        public string CheckInTime { get; set; } = "";
        public string CheckOutTime { get; set; } = "";
        public string ForDays { get; set; } = "";
        public string TransferTypeId { get; set; } = "";
        public string MealsTypeId { get; set; } = "";
        public decimal Rating { get; set; } = 1;
        public bool StatusFlag { get; set; }
    }


    public class PackageHotelsEnt2
    {
        public int HotelMapId { get; set; } = 0;
        public int CityMapId { get; set; } = 0;
        public string CityNightName { get; set; } = "";
        public int AccommodationTypesId { get; set; } = 0;
        public string AccommodationName { get; set; } = "";
        public int PackageId { get; set; }
        public int SlabId { get; set; }
        public string HotelName { get; set; } = "";
        public string HotelNote { get; set; } = "";
        public string CheckInTime { get; set; } = "";
        public string CheckOutTime { get; set; } = "";
        public string ForDays { get; set; } = "";
        public string TransferTypeId { get; set; } = "";
        public string MealsTypeId { get; set; } = "";
        public decimal Rating { get; set; } = 1;
        public bool StatusFlag { get; set; }
    }

    public class PackageHotelsImageEnt
    {
        public int PackageHotelsImageId { get; set; } = 0;
        public int HotelMapId { get; set; }
        public int PackageId { get; set; }
        public string ImagePath { get; set; } = "";
        public string AlternateText { get; set; } = "";
        public bool StatusFlag { get; set; }

    }

    public class PackageCityMapEnt
    {
        public string CityName { get; set; }
        public int Nights { get; set; }
        public int CityId { get; set; }
        public int PackageId { get; set; }
        public int CityMapId { get; set; }

    }
    public class CityCountryPrefixEnt
    {
        public string CityName { get; set; }
        public string CountryName { get; set; }
        public string StateName { get; set; } = "";
        public int StateId { get; set; } = 0;
        public int CityId { get; set; }
        public int CountryId { get; set; }
    }

    public class PackageItineraryImageEnt
    {
        public int PackageItineraryImageId { get; set; }
        public int PackageId { get; set; }
        public int ItineraryId { get; set; }
        public string? ImagePath { get; set; }
        public string? AlternateText { get; set; }
        public bool StatusFlag { get; set; }
    }
    public class PackageItineraryActivityImageEnt
    {
        public int PackageItineraryActivityImageId { get; set; }
        public int PackageId { get; set; }
        public int ItineraryId { get; set; }
        public string? ImagePath { get; set; }
        public string? AlternateText { get; set; }
        public bool StatusFlag { get; set; }
    }
    public class StaycationRoomImageEnt
    {
        public int StaycationRoomImageId { get; set; }
        public int StaycationId { get; set; }
        public int RoomId { get; set; }
        public string? ImagePath { get; set; }
        public string? AlternateText { get; set; }
        public bool Status { get; set; }
        public string? Description { get; set; }
    }
    public class PackageImageEnt
    {
        public int ImageId { get; set; }
        public int PackageId { get; set; }
        public string Path { get; set; }
        public bool StatusFlag { get; set; }
        public int IsFrontImage { get; set; }
        public string AlternateText { get; set; }
    }
    public class StaycationImageEnt
    {
        public int ImageId { get; set; }
        public int StaycationId { get; set; }
        public string Path { get; set; }
        public bool StatusFlag { get; set; }
        public int IsFrontImage { get; set; }
        public string AlternateText { get; set; }
        public bool IsLandingPageImage { get; set; } = false;
    }
    public class StaycationPropertyImageEnt
    {
        public int PropertyImageId { get; set; }
        public int StaycationId { get; set; }
        public string Path { get; set; }
        public bool StatusFlag { get; set; }
        public int IsFrontImage { get; set; }
        public string AlternateText { get; set; }
    }
    public class PackagePriceRootEnt
    {
        public PackageSettingsEnt Setting { get; set; }
        public List<PackagePriceEnt> Price { get; set; }
        public List<PackageOccupancyEnt> Occupancy { get; set; }
        public bool IsDynamicPackage { get; set; }
        public int SlabId { get; set; }
    }
    public class PackageSettingsEnt
    {
        public int Child1From { get; set; } = 2;
        public int Child1To { get; set; } = 5;
        public int Child2From { get; set; } = 6;
        public int Child2To { get; set; } = 11;
        public int InfantFrom { get; set; } = 0;
        public int InfantTo { get; set; } = 1;
        public int PackageId { get; set; }
        public int SettingId { get; set; } = 0;

        public string Child1Name { get; set; } = "";
        public string Child2Name { get; set; } = "";
        public string InfantName { get; set; } = "";
        public decimal Child1Price { get; set; }
        public decimal Child2Price { get; set; }
        public decimal InfantPrice { get; set; }
    }

    public class PackagePriceEnt
    {
        public int PriceId { get; set; }
        public string OptionName { get; set; }
        public int FromAdult { get; set; }
        public int ToAdult { get; set; }
        public decimal Price { get; set; }
    }

    public class PackageOccupancyEnt
    {
        public int OccupancyId { get; set; }
        public int Adult { get; set; }
        public int Child1 { get; set; }
        public int Child2 { get; set; }
        public int Infant { get; set; }
        public int MaxPax { get; set; }
    }


    public class PackageDynamicSlabEnt
    {
        public int SlabId { get; set; }
        public string SlabName { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int PackageId { get; set; }
    }


    public class PackageDateEnt
    {
        public DateTime Date { get; set; }
        public int DateId { get; set; }
        public int PackageId { get; set; }
        public bool StatusFlag { get; set; }
        public string PropertyName { get; set; }
    }

    public class PackageListItem
    {
        public int PackageId { get; set; }
        public string PackageName { get; set; }
        public string CountryName { get; set; }
        public string CountryOrigin { get; set; }
        public string CityName { get; set; }
        public string PackageTypeName { get; set; }
        public string AvailableMonths { get; set; }
        public string Status { get; set; }
        public string InclusionPdf { get; set; }
        public bool IsSoldOut { get; set; }
        public bool CityNotAdded { get; set; }
        public string Slug { get; set; }
        public int IsExpire { get; set; } = 0;
    }
    public class PackageDescriptionEnt
    {
        public int PackageId { get; set; }
        public List<PackageCustomDescription> data { get; set; }
    }

    public class PackageCustomDescription
    {
        public int DescriptionId { get; set; }
        public string Description { get; set; }
        public string DescriptionName { get; set; }
    }

    public class PackageItineraryEnt
    {
        public int Day { get; set; }
        public string Description { get; set; }
        public int ItineraryId { get; set; }
        public int PackageId { get; set; }
        public string Title { get; set; }
        public string TransferTypeId { get; set; } = "";
        public string MealsTypeId { get; set; } = "";
        public bool IsFlightIncluded { get; set; } = false;
        public string? FlightText { get; set; } = "";
        public string? TransferText { get; set; } = "";
        public string? HotelStayText { get; set; } = "";
        public string? ActivityText { get; set; } = "";
        public int? NoOfItineraryImages { get; set; } = 0;
        public int? NoOfItineraryActivityImages { get; set; } = 0;
    }
    public class PackageSightseeingEnt
    {
        public int SightseeingId { get; set; }
        public int Day { get; set; }
        public string Description { get; set; }
        public int PackageId { get; set; }
        public string Title { get; set; }
        public string TransferTypeId { get; set; } = "";
        public string MealsTypeId { get; set; } = "";

    }

    public class PackageSightseeingImageEnt
    {
        public int PackageSightseeingImageId { get; set; }
        public int PackageId { get; set; }
        public int SightseeingId { get; set; }
        public string? ImagePath { get; set; }
        public string? AlternateText { get; set; }
        public bool StatusFlag { get; set; }
    }

    public class PackageInclusionExclusionEnt
    {
        public int InclusionId { get; set; } = 0;
        public string InclusionName { get; set; }
        public string ExclusionName { get; set; }
    }

    public class PackageInclusionExclusionRequestEnt
    {
        public int PackageId { get; set; }
        public List<PackageInclusionExclusionEnt> Data { get; set; }
    }


    public class PackageTransfersMapEnt
    {
        public int Day { get; set; }
        public string Description { get; set; }
        public int TransfersMapId { get; set; }
        public int PackageId { get; set; }
        public string Title { get; set; }
        public string TransferTypeId { get; set; } = "";

    }

    public class PackageMealsTypeEnt
    {
        public int PackageMealId { get; set; }
        public string PackageMealName { get; set; }
    }
    public class PackageTransferTypesEnt
    {
        public int TransferTypesId { get; set; }
        public string TransferTypesName { get; set; }
        bool IsChecked { get; set; } = false;
    }
    public class PackageStatesEnt
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Slug { get; set; }
        public string? Type { get; set; }
        public int CountryId { get; set; }
        public bool StatusFlag { get; set; } = true;
    }


    public class CountryMasterEnt
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string CountryCode { get; set; }
        public string Nationality { get; set; }
        public int MobileCode { get; set; }
        public string Slug { get; set; }
    }


    public class PackageCityMasterEnt
    {
        public int CityId { get; set; }
        public string CityName { get; set; }
        public string? Slug { get; set; }
        public string? SlugPackage { get; set; }
        public string? Alttag { get; set; }
        public string? ImageURL { get; set; }
        public int CountryId { get; set; }
        public int? StateId { get; set; } = 0;
        public string? Type { get; set; }
        public bool StatusFlag { get; set; } = true;
        public bool Isedit { get; set; } = false;
    }
    public class PackageFeatureList
    {
        public int FeatureId { get; set; }
        public string FeatureName { get; set; }
        public string? Icon { get; set; }
        public string Status { get; set; }
    }


    #endregion Package

    #region Staycation
    public class Staycation_TypeList
    {
        public int StaycationTypeId { get; set; }
        public string StaycationTypeName { get; set; }
        public int StaycationTypCode { get; set; }
        public string Status { get; set; }
        public string? Icon { get; set; }
    }
    public class RoomMasterList
    {
        public int RoomId { get; set; }
        public string RoomName { get; set; }
        public string? RoomCode { get; set; }
        public string Status { get; set; }
    }
    public class StaycationFacility_Ent
    {
        public int FacilityId { get; set; }
        public string? FacilityCode { get; set; }
        public string FacilityName { get; set; }
        public string? FacilityDesc { get; set; }
        public IFormFile IconName { get; set; }
        public string? Icon { get; set; }
        public bool Status { get; set; }
    }
    public class StaycationFacilityList
    {
        public int FacilityId { get; set; }
        public string? FacilityCode { get; set; }
        public string FacilityName { get; set; }
        public string? FacilityDesc { get; set; }
        public string? Icon { get; set; }
        public string Status { get; set; }
    }
    public class StaycationFeatureList
    {
        public int FeatureId { get; set; }
        public string FeatureName { get; set; }
        public string? Icon { get; set; }
        public string Status { get; set; }
    }
    public class VisaFacilityList
    {
        public int FacilityId { get; set; }
        public string? FacilityCode { get; set; }
        public string FacilityName { get; set; }
        public string? FacilityDesc { get; set; }
        public string? Icon { get; set; }
        public string Status { get; set; }
    }
    public class RoomFacilityList
    {
        public int FacilityId { get; set; }
        public string? FacilityCode { get; set; }
        public string FacilityName { get; set; }
        public string? FacilityDesc { get; set; }
        public string? Icon { get; set; }
        public string IsExtraGuestPolicy { get; set; }
        public string Status { get; set; }
    }
    public class SStaycationList
    {
        public string SearchText { get; set; } = "";
        public int CountryId { get; set; }
        public int CityId { get; set; }
        public int StateId { get; set; } = 0;
        public int StaycationType { get; set; }
        public int PageSize { get; set; } = 10;
        public int PageId { get; set; } = 1;
        public int StaycationStatus { get; set; } = 0;
        
    }
    public class StaycationListModel
    {
        public int StaycationId { get; set; }
        public string StaycationName { get; set; }
        public string CountryName { get; set; }
        public string CityName { get; set; }
        public string StaycationTypeName { get; set; }
        public string Status { get; set; }
        public string SupplierName { get; set; }
        public string Slug { get; set; }
        public int IsExpire { get; set; } = 0;
    }
    public class StaycationListResponse
    {
        public List<StaycationListModel> Staycations { get; set; } = new List<StaycationListModel>();
        public int TotalPage { get; set; }
        public int TotalStaycations { get; set; }
    }
    public class SaveRoomOptionRequest
    {

        public List<RoomOption> RoomOptions { get; set; }

    }
    public class SaveMealMapRequest
    {

        public List<MealMap> MealMap { get; set; }

    }
    public class BindMealMap
    {
        public int MapId { get; set; }
        public int MealId { get; set; }
        public string MealName { get; set; }
        public bool Status { get; set; }

    }
    public class SaveFacilityMapRequest
    {

        public List<FacilityMap> FacilityMap { get; set; }

    }
    public class SaveVisaFacilityMapRequest
    {

        public List<VisaService.FacilityMap> FacilityMap { get; set; }

    }
    public class BindFacilityMap
    {
        public int MapId { get; set; }
        public int FacilityId { get; set; }
        public string FacilityName { get; set; }
        public bool Status { get; set; }
        public bool ShowOnStaycationListing { get; set; }
    }
    public class SaveRoomFacilityMapRequest
    {
        public List<FacilityMapRoom> FacilityMap { get; set; }
    }
    public class SaveBuyingPriceRequest
    {
        public List<StaycationsBuyingPrice> BuyingPrice { get; set; }
    }
    public class SaveSellingPriceRequest
    {
        public List<StaycationsSellingPrice> SellingPrice { get; set; }
    }
    public class BindRoomFacilityMap
    {
        public int MapId { get; set; }
        public int RoomId { get; set; }
        public int FacilityId { get; set; }
        public string FacilityName { get; set; }
        public bool Status { get; set; }

    }
    public class StaycationDescriptionEnt
    {
        public List<Staycation_DescriptionEnt> data { get; set; }
    }
    public class StaycationStatesEnt
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Slug { get; set; }
        public string? Type { get; set; }
        public int CountryId { get; set; }
        public bool StatusFlag { get; set; } = true;
    }


    public class StaycationCountryMasterEnt
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public string CountryCode { get; set; }
        public string Nationality { get; set; }
        public int MobileCode { get; set; }
        public string Slug { get; set; }
    }


    public class StaycationCityMasterEnt
    {
        public int CityId { get; set; }
        public string CityName { get; set; }
        public string? Slug { get; set; }
        public string? SlugStaycation { get; set; }
        public string? ImageURL { get; set; }
        public int CountryId { get; set; }
        public int? StateId { get; set; } = 0;
        public string? Type { get; set; }
        public bool StatusFlag { get; set; } = true;
        public IFormFile? ImageName { get; set; }
    }
    public class StaycationCityMapEnt
    {
        public string CityName { get; set; }
        public int Nights { get; set; }
        public int CityId { get; set; }
        public int StaycationId { get; set; }
        public int CityMapId { get; set; }

    }
    #endregion Staycation

    #region Blog
    public class BlogCategoryMasterDTO
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string CategoryImage { get; set; }
        public bool StatusFlag { get; set; }
        public string Slug { get; set; }
        public string Tags { get; set; }
        public string BannerImagePath { get; set; }
        public string BannerAlt { get; set; }
    }

    public class BlogImgDTO
    {
        public int BlogId { get; set; }
        public string Thumbnail { get; set; }
        public string BannerImage { get; set; }
    }
    public class BlogRegionMasterDTO
    {
        public int RegionId { get; set; }

        public string RegionName { get; set; }

        public bool StatusFlag { get; set; }

        public string Slug { get; set; }
    }
    public class BlogDetailDTO
    {
        public int BlogId { get; set; } // The primary key for the blog
        public int AuthorId { get; set; } // The primary key for the blog
        public string Title { get; set; } // Title of the blog
        public string Regions { get; set; }
        public string Categories { get; set; }
        public string ShortDescription { get; set; } // Short description for preview
        public string Description { get; set; } // Full description of the blog
        public string BannerImage { get; set; } // URL or path to the banner image
        public string Thumbnail { get; set; } // URL or path to the thumbnail image
        public string BannerAltText { get; set; } //  banner image alt
        public string ThumbnailAltText { get; set; } //  thumbnail image alt
        public string Slug { get; set; } // URL-friendly version of the title
        public bool IsPublished { get; set; } // 1 if published, 0 if not
        public bool StatusFlag { get; set; } = true;
        public int? Views { get; set; } // Number of views the blog has
        public DateTime LastPublishedDate { get; set; }  // Published Date
        public int? TimeToRead { get; set; } // Time to read
        public string BlogModuleIds { get; set; } // Time to read
        public string MonthIds { get; set; } // Time to read
        public int CountryId { get; set; }
        public string CityIds { get; set; }
        public string Tags { get; set; }
        public string Author { get; set; } = "";
        public string BlogCategoryTags { get; set; }
        public string CountryEnum { get; set; }

    }
    public class BlogSubDescriptionDTO
    {
        public int SubDescriptionId { get; set; }
        public int BlogId { get; set; }
        public string SubDescriptionTitle { get; set; }
        public string SubDescription { get; set; }
        public bool StatusFlag { get; set; }
        public string Slug { get; set; }
    }
    public class BlogCommentDTO
    {
        public int CommentId { get; set; }
        public int BlogId { get; set; }
        public string UserName { get; set; }
        public string EmailId { get; set; }
        public string Comment { get; set; }
        public string PageUrl { get; set; }
        public bool IsPublished { get; set; }  // 1 if published, 0 if not
        public DateTime CreateDate { get; set; }  // Published Date
        public bool StatusFlag { get; set; }
    }
    public class BlogFaqDTO
    {
        public int FaqId { get; set; }
        public int BlogId { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
        public bool StatusFlag { get; set; }

    }
    public class TravelGuideDTO
    {
        public int TravelGuideId { get; set; }
        public string Title { get; set; }
        public string ShortDescription { get; set; }
        public string BannerImage { get; set; }
        public string BannerAltText { get; set; }
        public string ThumbnailImage { get; set; }
        public string ThumbnailAltText { get; set; }
        public string Slug { get; set; }
        public bool IsPublished { get; set; }
        public DateTime LastPublishedDate { get; set; }
        public int? TimeToRead { get; set; }
        public int? CityId { get; set; }
        public int? StateId { get; set; }
        public int? CountryId { get; set; }

        public bool StatusFlag { get; set; } = true;
        public string Tags { get; set; }
        public string CountryEnum { get; set; }


    }
    public class TravelGuideDescriptionDTO
    {
        public int DescriptionId { get; set; }
        public int TravelGuideId { get; set; }
        public string DescriptionTitle { get; set; }
        public string DescriptionDetail { get; set; }
        public string Slug { get; set; }
        public bool StatusFlag { get; set; } = true;
        public string ButtonText { get; set; }
        public string ButtonLink { get; set; }
    }
    public class TravelGuideDescListDTO
    {
        public int ListId { get; set; }
        public int DescriptionId { get; set; }
        public string ImagePath { get; set; }
        public string ImageAltText { get; set; }
        public string ListDetail { get; set; }
        public string Slug { get; set; }
        public IFormFile? Image { get; set; }
        public bool StatusFlag { get; set; } = true;
    }

    #endregion


    public class ActivityMappInclude
    {
        public int Id { get; set; }
        public string IncludeName { get; set; }
        public bool Active { get; set; }
        public bool StatusFlage { get; set; }
        public int ActivityId { get; set; }
    }



    public class VisaCountryImageViewModel
    {
        public int id { get; set; }
        public int CountryId { get; set; }
        public string ImagePath { get; set; }
        public string CountryName { get; set; }
    }
    public class PackageCountryImageViewModel
    {
        public int id { get; set; }
        public int CountryId { get; set; }
        public string ImagePath { get; set; }
        public string CountryName { get; set; }
    }

    public class CartReminderVM
    {
        public int UserId { get; set; }
        public int CartId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EmailId { get; set; }
    }
    public class ThingsToDoActivityVM
    {
        public string Title { get; set; }
        public string Highlights { get; set; }
        public decimal? Rating { get; set; }
        public long? NoOfReviews { get; set; }
        public string ReviewRemark { get; set; }
        public string Description { get; set; }
        public string Duration { get; set; }
        public string TimeFrom { get; set; }
        public string TimeTo { get; set; }
    }
    public class AccessMasterVM
    {
        public int Id { get; set; }
        public string? AccessName { get; set; }
        public bool isChecked { get; set; }
        public List<AccessMasterVM> Children { get; set; }

    }
    public class AccessMenuVM
    {
        public int Id { get; set; }
        public string AccessName { get; set; }
        public string MenuIconClass { get; set; }
        public string MenuLink { get; set; }
        public int ParenttId { get; set; }
        public List<AccessMenuVM> Children { get; set; }

    }

    public class FooterHeadingLinksVM
    {
        public int userId { get; set; }
        public List<FooterHeadingLinks> data { get; set; }
    }

    public class EditorEnt
    {
        public int Country { get; set; }
        public string FileType { get; set; }
        public string Content { get; set; }
    }
    public class VisaBannerList
    {
        public int BannerId { get; set; }
        public string ImagePath { get; set; }
        public string MobileImagePath { get; set; }

        public string Alt { get; set; }
        public string Link { get; set; }
        public string Status { get; set; }
    }
    public class SeasonalDealPagePart2DetailEnt
    {
        public int PageId { get; set; } = 0;
        public string PageName { get; set; } = "";
        public string CountryEnum { get; set; } = "";
        public string Module { get; set; } = "";
        public string WebPageThumbnail { get; set; } = "";
        public string WebPageThumbnailAlt { get; set; } = "";
        public string AppPageThumbnail { get; set; } = "";
        public string AppPageThumbnailAlt { get; set; } = "";
        public bool IsComingSoon { get; set; } = false;
        public bool IsExpire { get; set; } = false;
        public bool StatusFlag { get; set; } = false;
        public string BannerImage { get; set; } = "";
        public string BannerAlt { get; set; } = "";
        public string MobileBannerImage { get; set; } = "";
        public string MobileBannerAlt { get; set; } = "";
        public int Priority { get; set; } = 0;
        public bool FooterHeading { get; set; } = true;

    }

    public class SSeasonalDealPart2List
    {
        public string SearchText { get; set; } = "";
        public int PageSize { get; set; } = 10;
        public int PageStatus { get; set; } = 0;
        public int PageId { get; set; } = 1;
        public int CountryOrigin { get; set; } = 0;
        public int Module { get; set; } = 0;
    }
    public class SeasonalDealPart2ListItem
    {
        public int PageId { get; set; }
        public string PageName { get; set; }
        public string CountryEnum { get; set; }
        public string Module { get; set; }
        public string WebPageThumbnail { get; set; }
        public string WebPageThumbnailAlt { get; set; }
        public string AppPageThumbnail { get; set; }
        public string AppPageThumbnailAlt { get; set; }
        public string BannerImage { get; set; }
        public string BannerAlt { get; set; }
        public string MobileBannerImage { get; set; }
        public string MobileBannerAlt { get; set; }
        public string ComingSoon { get; set; }
        public string Expire { get; set; }
        public string Status { get; set; }
    }
    public class SeasonalDealSubCategoryFAQEnt
    {
        public List<SeasonalDealPageSubCategoryFAQ> data { get; set; }
    }
    public class AuthorProfileDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    public class StatementDetailDTO
    {
        public int Id { get; set; } = 0;
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public bool IsActive { get; set; }=false;
    }
    public class SmartActivityTypeVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string AltText { get; set; }
        public IFormFile? WebImageFile { get; set; }
        public IFormFile? MobileImageFile { get; set; }
    }

    public class SmartActivityGroupVM
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string AltText { get; set; }
        public IFormFile? WebImageFile { get; set; }
        public IFormFile? MobileImageFile { get; set; }
    }
    public class SmartSearchViewModel
    {
        public IEnumerable<SmartActivityType> Types { get; set; } = Enumerable.Empty<SmartActivityType>();
        public IEnumerable<SmartActivityGroup> Groups { get; set; } = Enumerable.Empty<SmartActivityGroup>();
        public IEnumerable<SmartActivityExperience> Experiences { get; set; } = Enumerable.Empty<SmartActivityExperience>();
        public IEnumerable<SmartActivityAddOn> AddOns { get; set; } = Enumerable.Empty<SmartActivityAddOn>();
    }

    public class CommonCountryCityDynamicPageDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Slug { get; set; }
        public bool StatusFlag { get; set; }
        public bool FooterHeading { get; set; } = true;
        public int CountryEnum { get; set; }
        public int PageType { get; set; }
        public int Module { get; set; }
    }
    public class CountryCityPageTopBannerDTO
    {
        public int Id { get; set; }
        public int PageId { get; set; }
        public int MediaType { get; set; } = 1; // 1 = Image, 2 = Video
        public string WebImageUrl { get; set; } = "";
        public string WebAltTag { get; set; } = "";
        public string MobileImageUrl { get; set; } = "";
        public string MobileAltTag { get; set; } = "";
        // Video
        public string VideoIframe { get; set; } = "";
        public string MobileVideoIframe { get; set; } = "";
        public bool StatusFlag { get; set; }=true;
    }

    public class CountryCityPageMidBannerDTO
    {
        public int Id { get; set; }
        public int PageId { get; set; }
        public string WebImageUrl { get; set; } = "";
        public string WebAltTag { get; set; } = "";
        public string WebRedirectUrl { get; set; } = "";
        public string MobileImageUrl { get; set; } = "";
        public string MobileAltTag { get; set; } = "";
        public string MobileRedirectRoute { get; set; } = "";
        public bool StatusFlag { get; set; }
    }
    public class CountryCityPageServiceDTO
    {
        public int Id { get; set; }
        public int PageId { get; set; }
        public int Position { get; set; }     // New 1–5 slot
        public string TitleFirst { get; set; } = "";
        public string TitleLast { get; set; } = "";
        public string IconUrl { get; set; } = "";
        public string Description { get; set; } = "";
        public string Data { get; set; } = "";
        public bool StatusFlag { get; set; }
    }
    public class CountryCityPageHeadingDTO
    {
        public int Id { get; set; }
        public int PageId { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
    }
    public class CountryCityPageRatingDTO
    {
        public int Id { get; set; }
        public int PageId { get; set; }
        public string TripAdvisorRating { get; set; }
        public string TrustpilotRating { get; set; }
        public string GoogleRating { get; set; }
        public string ReviewsRating { get; set; }
        public bool StatusFlag { get; set; }
    }
    public class CountryCityPagePopularDestinationsDTO
    {
        public int Id { get; set; }
        public int PageId { get; set; }
        public string ImageUrl { get; set; } = "";
        public string AltTag { get; set; } = "";
        public string WebRedirectUrl { get; set; } = "";
        public string MobileRedirectRoute { get; set; } = "";
        public string Name { get; set; } = "";
        public string SubName { get; set; } = "";
        public bool StatusFlag { get; set; }
    }

    public class HomePageTopBannerDTO
    {
        public int Id { get; set; }
        public int CountryEnum { get; set; }
        public int MediaType { get; set; } = 1; // 1 = Image, 2 = Video
        public string WebImageUrl { get; set; } = "";
        public string WebAltTag { get; set; } = "";
        public string MobileImageUrl { get; set; } = "";
        public string MobileAltTag { get; set; } = "";
        // Video
        public string VideoIframe { get; set; } = "";
        public string MobileVideoIframe { get; set; } = "";
        public bool StatusFlag { get; set; } = true;
    }

}