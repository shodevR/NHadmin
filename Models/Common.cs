using Microsoft.EntityFrameworkCore;
using DocumentFormat.OpenXml.Office.CoverPageProps;
using NHBackendMigration.Constant;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NHBackendMigration.Models
{
    //public class SEO
    //{
    //    public int PageId { get; set; }
    //    public string URL { get; set; }
    //    public string Title { get; set; }
    //    public string MetaDescription { get; set; }
    //    public bool StatusFlag { get; set; }
    //    public string RedirectURL { get; set; }
    //}
    public class TP_CountryMaster
    {
        public int ID { get; set; }
        public string? Name { get; set; }
        public string? CountryCode { get; set; }
        public string? Nationality { get; set; }
        public int? MobileCode { get; set; }
        public string? Slug { get; set; }
        public bool IsIndia { get; set; }
        public bool IsDubai { get; set; }
        public int? ContinentId { get; set; }
    }

    public class TP_ContinentMaster
    {

        public int Id { get; set; }
        public string? Name { get; set; }
        public bool? Status { get; set; } = true;
    }
    public class TempBooking
    {
        [Key]
        public int Id { get; set; }
        public string? TempUserID { get; set; }
        public int? UserId { get; set; }
        public bool IsUser { get; set; }
        public string? Module { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? IsRemoved { get; set; }
        public int? IsBooked { get; set; }
        public int CountryEnum { get; set; }

    }
    public class TP_CityMaster
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int CountryID { get; set; }
        public string Slug { get; set; }
        public string Type { get; set; }
        public string? ISO3 { get; set; }

    }
    
    public class CurrencyRateOfExchange
    {
        public int CurrencyId { get; set; }
        public string CurrencyName { get; set; }
        public string CurrencyCode { get; set; }
        public decimal RateOfExchange { get; set; }
        public bool StatusFlag { get; set; }
    }
    public class Employees
    {
        [Key]
        public int EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public string EmailId { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public int AccessId { get; set; }
        public DateTime? LastLoggedIn { get; set; }
        public bool IsActive { get; set; }
        public string AccessName { get; set; }
    }


    public class BannerImage
    {

        [Key]

        public int BannerImageId { get; set; }

        public string BannerImageURL { get; set; }
        public string BannerMobileImageURL { get; set; }

        public BannerType BannerType { get; set; }
        public CountryOriginEnum CountryEnum { get; set; }

        public string? RedirectionURL { get; set; }

        public DateTime CreationDate { get; set; }
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }


        [NotMapped]
        public IFormFile? BannerImageFile { get; set; }
        [NotMapped]
        public IFormFile? BannerMobileImageFile { get; set; }

    }
    public class CommonDiscoverSection
    {
        [Key]
        public int CommonDiscoverSectionId { get; set; }

        public DiscoverSectionModule ModuleId { get; set; } // Use Enum

        public int CountryId { get; set; }
        public int CityId { get; set; }
        public int TypeId { get; set; }

        public string? ImageUrl { get; set; }
        public string Slug { get; set; }
        public DateTime CreationDate { get; set; }
        public bool IsActive { get; set; }

        [NotMapped]
        public IFormFile? ImageFile { get; set; }
    }

    public class DailyTaskLog
    {
        [Key]
        public int DailyTaskId { get; set; }
        public int Module { get; set; }
        public string Status { get; set; } = "";
        public string ServiceId { get; set; } = "";
        public string Message { get; set; } = "";
        public DateTime TaskRunDateTime { get; set; } = DateTime.Now;
    }
    public class ReviewDTO
    {
        public int ReviewId { get; set; } = 0;

        [Required]
        public string UserName { get; set; }

        public ReviewSectionModule ReviewSectionType { get; set; }
        public CountryOriginEnum CountryEnum { get; set; }
        public string? UserImageUrl { get; set; }

        [Required]
        public DateTime ReviewedOn { get; set; }

        [Range(0, 5)]
        public decimal Rating { get; set; } = 1;

        public string? ReviewText { get; set; }

        public List<string>? ReviewImages { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
        public int ServiceId { get; set; } = 0;
        public string ServiceSlug { get; set; } = "";
        public bool StatusFlag { get; set; } = true;
        public bool IsPublish { get; set; } = false;
    }
    public class Review
    {
        [Key]
        public int ReviewId { get; set; }

        [Required]
        public string UserName { get; set; }

        public ReviewSectionModule ReviewSectionType { get; set; }
        public CountryOriginEnum CountryEnum { get; set; }
        public string? UserImageUrl { get; set; }

        [Required]
        public DateTime ReviewedOn { get; set; }

        [Range(0, 5)]
        public decimal Rating { get; set; }

        public string? ReviewText { get; set; }

        public List<string>? ReviewImages { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedOn { get; set; }
        public int ServiceId { get; set; } = 0;
        public bool StatusFlag { get; set; } = true;
        public bool IsPublish { get; set; } = false;
    }

    public class MissionStatement
    {
        [Key]
        public int Id { get; set; }

        public string? Heading { get; set; }
        public ReviewSectionModule ReviewSectionType { get; set; }
        public CountryOriginEnum CountryEnum { get; set; }
        public string? Content { get; set; }
        public bool IsLandingStatemnt { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class EnquiryLeadForm
    {
        [Key]
        public int EnquiryId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? EmailId { get; set; }
        public string? CountryCode { get; set; }
        public string? MobileNumber { get; set; }
        public string? PageUrlName { get; set; }
        public DateTime? TravelDate { get; set; }
        public bool? FlightAvailability { get; set; }
        public int? Nights { get; set; }
        public int? Travelers { get; set; }
        public string? Message { get; set; }
        public string? EnquiryFromSource { get; set; }
        public DateTime SubmittedDate { get; set; }
        public string? CurrentPageUrl { get; set; }
        public int CountryEnum { get; set; }
    }

    public class AccountMaster
    {
        [Key]
        public int UserId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Gender { get; set; }
        public string? EmailId { get; set; }
        public string? CountryCode { get; set; }
        public string? MobileNumber { get; set; }
        public int? CountryId { get; set; }
        public int? CityId { get; set; }
        public string? Password { get; set; }
        public int? AttemptCount { get; set; }
        public DateTime? AttemptDate { get; set; }
        public bool IsActive { get; set; } = true;
        public bool? ForgetPassword { get; set; }
        public DateTime? DOB { get; set; }
        public bool IsB2b { get; set; } = false;
        public string? ProfileImage { get; set; }

        public string? LoginToken { get; set; }

        public bool IsUserVerified { get; set; } = false;
        public bool IsGoogle { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public string? WeborApp { get; set; } = "WEB";
        public bool IsPasswordReset { get; set; } = false;
    }

    [Keyless]
    public class AccountMasterWithModule
    {
        public AccountMaster Account { get; set; }
        public string? Module { get; set; }
        public int? CartId { get; set; }
        public string CountryName { get; set; }
        public string CityName { get; set; }
    }
    [Keyless]
    public class CartDetailsRequest
    {
        public int CartId { get; set; }
        public string ModuleName { get; set; }
    }


    public class OtpModel
    {
        [Key]
        public int Id { get; set; }
        public int UserId { get; set; }
        public string? Type { get; set; }
        public string? OTP { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool Active { get; set; }
    }
    public class Cart
    {
        [Key]
        public int Id { get; set; }
        public int? UserId { get; set; }
        public string? TempUserID { get; set; }
        public bool IsUser { get; set; }
        public string? Module { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? IsRemoved { get; set; }
        public int? IsBooked { get; set; }
        public int CountryEnum { get; set; }
    }
    public class Deals
    {
        [Key]
        public int Id { get; set; }
        public string? PageName { get; set; }
        public string? PageSlug { get; set; }
        public string? Type { get; set; }

        public string? ImagePath { get; set; }
        public string? ImageText { get; set; }
        public string? ImageUrl { get; set; }
        public string? AlternateText { get; set; }

        public string? HeadingText { get; set; }
        public string? HeadingDetail { get; set; }

        public DateTime ExpirationDate { get; set; }

        public List<DealsFAQ>? ListFAQ { get; set; }
        public bool StatusFlag { get; set; }
        public int countryEnum { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class DealsFAQ
    {
        public int Id { get; set; }
        public string? Question { get; set; }
        public string? Answer { get; set; }
        public bool StatusFlag { get; set; }

        [ForeignKey("Deals")]
        public int DealsId { get; set; }
        public Deals Deals { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

    public class State
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Slug { get; set; }

        public string? Type { get; set; }

        [Required]
        public int CountryId { get; set; }

        [Required]
        public bool StatusFlag { get; set; }
    }

    public class HomePagePopupEnquiry
    {
        [Key]
        public int Id { get; set; }
        public string? EmailOrPhone { get; set; }
        public string? FullName { get; set; }
        public string? CountryCode { get; set; }
        public string? Phone { get; set; }
        public string? TimeToCall { get; set; }
        public string? CurrentPageUrl { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public int CountryEnum { get; set; }
    }

    public class SeasonalDealPage
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string Slug { get; set; }
        public string PageThumbnal { get; set; }
        public bool IsCommingSoon { get; set; }
        public bool IsExpire { get; set; }
        public bool StatusFlag { get; set; }
        public string AppPageThumbnal { get; set; }
        public int CountryEnum { get; set; }
        public string PageThumbnailAlt { get; set; }
        public string AppPageThumbnailAlt { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public int Module { get; set; }
    }
    public class SeasonalDealPageBannerImage
    {
        [Key]
        public int Id { get; set; }
        public int PageId { get; set; }
        public string Title { get; set; }
        public string Subtitle { get; set; }
        public string SubtitleRemark { get; set; }
        public string BackgroundImage { get; set; }
        public string BackgroundImageAlt { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class SeasonalDealPagePackage
    {
        [Key]
        public int Id { get; set; }
        public int PageId { get; set; }
        public string Title { get; set; }
        public string Type { get; set; }
        public string Data { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class SeasonalDealPageHeading
    {
        [Key]
        public int Id { get; set; }
        public int PageId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class SeasonalDealPageFAQ
    {
        [Key]
        public int Id { get; set; }
        public int PageId { get; set; }
        public string Question { get; set; }
        public string Answor { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

    public class Booking
    {
        [Key]
        public int BookingId { get; set; }
        public int? UserId { get; set; }
        public string? TempId { get; set; }
        public string? BookingStatus { get; set; }
        public string? IpAddress { get; set; }
        public string? TaxType { get; set; }
        public DateTime? BookingTime { get; set; }
        public string? PaymentMethod { get; set; }
        public string? PaymentId { get; set; }
        public string? BookingRefId { get; set; }

        public virtual ICollection<PassengerDetail> PassengerDetails { get; set; }
        public virtual ContactDetail ContactDetail { get; set; }
        public virtual ICollection<BookingDetail> BookingDetails { get; set; }
        public string? ImagePath { get; set; }
        public string? DocumentPath { get; set; }
        public bool? IsGuestUser { get; set; } = false;
        public string? otherTaxes { get; set; }
        public string? feesOthers { get; set; }
    }
    public class PassengerDetail
    {
        [Key]
        public int PassengerId { get; set; }

        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateTime? DOB { get; set; }
        public string Gender { get; set; }
        public string Nationality { get; set; }
        public string? PassportNo { get; set; }
        public DateTime? PassportExpiryDate { get; set; }
        public string? PassportIssuingCountry { get; set; }

        public int BookingId { get; set; }
        [ForeignKey("BookingId")]
        public virtual Booking Booking { get; set; }
        public string? ImagePath { get; set; }
        public string? DocumentPath { get; set; }
        public string? Address { get; set; }
    }
    public class PassengerDetailDTO
    {
        public int PassengerId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateTime? DOB { get; set; }
        public string Gender { get; set; }
        public string Nationality { get; set; }
        public string? PassportNo { get; set; }
        public DateTime? PassportExpiryDate { get; set; }
        public string? PassportIssuingCountry { get; set; }
        public int BookingId { get; set; }
        public virtual Booking Booking { get; set; }
        public List<IFormFile>? Images { get; set; }
        public List<IFormFile>? Documents { get; set; }
    }
    public class ContactDetail
    {
        [Key]
        public int ContactDetailId { get; set; }
        public string? Name { get; set; }
        public string? Email { get; set; }
       
        public string? MobileCode { get; set; }
        public string? MobileNumber { get; set; }

        public int BookingId { get; set; }
        [ForeignKey("BookingId")]
        public virtual Booking Booking { get; set; }
        public string? Add { get; set; }
        public string? GstNo { get; set; }
        public string? CityName { get; set; }
        public string? StateId { get; set; }
        public string? PanNumber { get; set; }

        public string? LeagalName { get; set; }
    }
    public class BookingDetail
    {
        [Key]
        public int BookingDetailsId { get; set; }
        public int? CouponId { get; set; }
        public string? CouponName { get; set; }
        public int BookingId { get; set; }
        [ForeignKey("BookingId")]
        public virtual Booking Booking { get; set; }

        public string? ModuleType { get; set; }
        public int ServiceId { get; set; }
        public string? ServiceName { get; set; }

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
        public DateTime TravelDate { get; set; }
        public string? BookingStatus { get; set; }
        public DateTime CreatedDate { get; set; }

        public string? CartId { get; set; }
        public decimal? Tax { get; set; }
        public decimal? Discount { get; set; }
    }
    public class HomePageTopFeaturedDestinations
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string SubTitle { get; set; }
        public string? Data { get; set; }
        public string? CountryData { get; set; }
        public int DestinationType { get; set; }
        public bool StatusFlag { get; set; }
        public int CountryEnum { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class HomePageStaycationsCityBreaks
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string SubTitle { get; set; }
        public string Data { get; set; }
        public string ViewAllLink { get; set; }
        public bool StatusFlag { get; set; }
        public int CountryEnum { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class HomePageDiscoverPackages
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string SubTitle { get; set; }
        public string Data { get; set; }
        public string ViewAllLink { get; set; }
        public bool StatusFlag { get; set; }
        public int CountryEnum { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public DateTime? ExpiryDate { get; set; }
    }
    public class HomePageBannerImage
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string ImagePath { get; set; }
        public string MobileImagePath { get; set; }
        public bool StatusFlag { get; set; }
        public int CountryEnum { get; set; }
        public string RedirectUrl { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class HomePageActivities
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string SubTitle { get; set; }
        public string Data { get; set; }
        public bool StatusFlag { get; set; }
        public int CountryEnum { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class HomePageHeding
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool StatusFlag { get; set; }
        public int CountryEnum { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class HomePageVisaAssistance
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string SubTitle { get; set; }
        public string Data { get; set; }
        public string ViewAllLink { get; set; }
        public bool StatusFlag { get; set; }
        public int CountryEnum { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class ThingsToDoPageImages
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string Slug { get; set; }
        public string ImagePath { get; set; }
        public string ImageLoction { get; set; }
        //public int CountryEnum { get; set; }
        //public int CountryId { get; set; }
        //public int CityId { get; set; }
        public int ThingsToDoPageId { get; set; }
        public bool StatusFlag { get; set; }
        public string Alt { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class ThingsToDoPageWhatToDo
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        //public int CountryEnum { get; set; }
        //public int CountryId { get; set; }
        //public int CityId { get; set; }
        public int ThingsToDoPageId { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class ThingsToDoPageActivity
    {
        [Key]
        public int Id { get; set; }
        //public string Title { get; set; }
        //public string Highlights { get; set; }
        //public string Reviews { get; set; }
        //public string Description { get; set; }
        //public string Hour { get; set; }
        //public string TimeFrom { get; set; }
        //public string TimeTo { get; set; }
        //public int CountryEnum { get; set; }
        //public int CountryId { get; set; }
        //public int CityId { get; set; }
        public int ThingsToDoPageId { get; set; }
        public string ActivityIds { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class ThingsToDoPageTrendingTourPackages
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string SubTitle { get; set; }
        public string Data { get; set; }
        public string ViewAllLink { get; set; }
        //public int CountryEnum { get; set; }
        //public int CountryId { get; set; }
        //public int CityId { get; set; }
        public int ThingsToDoPageId { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class ThingsToDoPageTopLandmarks
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string SubTitle { get; set; }
        //public int CountryEnum { get; set; }
        //public int CountryId { get; set; }
        //public int CityId { get; set; }
        public int ThingsToDoPageId { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class ThingsToDoPageTopLandmarkData
    {
        [Key]
        public int Id { get; set; }
        public int TopLandmarkID { get; set; }
        public string ImagePath { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool StatusFlag { get; set; }
        public string URL { get; set; }
        public string Alt { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class ThingsToDoPageNearby
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string SubTitle { get; set; }
        public string Data { get; set; }
        //public int CountryEnum { get; set; }
        //public int CountryId { get; set; }
        //public int CityId { get; set; }
        public int ThingsToDoPageId { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class ThingsToDoPageExploreBeyond
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string SubTitle { get; set; }
        //public int CountryEnum { get; set; }
        //public int CountryId { get; set; }
        //public int CityId { get; set; }
        public int ThingsToDoPageId { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class ThingsToDoPageExploreBeyondData
    {
        [Key]
        public int Id { get; set; }
        public int ExploreBeyondId { get; set; }
        public string ImagePath { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string URL { get; set; }
        public bool StatusFlag { get; set; }
        public string Alt { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class ThingsToDoPageTravelInsights
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string SubTitle { get; set; }
        public string Data { get; set; }
        //public int CountryEnum { get; set; }
        //public int CountryId { get; set; }
        //public int CityId { get; set; }
        public int ThingsToDoPageId { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class ThingsToDoPageFAQ
    {
        [Key]
        public int Id { get; set; }
        //public int CountryEnum { get; set; }
        //public int CountryId { get; set; }
        //public int CityId { get; set; }
        public int ThingsToDoPageId { get; set; }
        public string Question { get; set; }
        public string Answor { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class ContactUs
    {
        [Key]
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? EnquiryType { get; set; }
        public string? Message { get; set; }
        public bool? IsMailSent { get; set; } = false;
        public string? FilePath { get; set; }
        public bool? IsVerified { get; set; }
        public bool? Status { get; set; }
        public string? CurrentPageUrl { get; set; }
        public string? CountryCode { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public int CountryEnum { get; set; }

    }
    public class ContactUsDTO
    {

        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string? EnquiryType { get; set; }
        public string? Message { get; set; }
        public IFormFile? File { get; set; }




    }
    public class CommonImages
    {
        [Key]
        public int id { get; set; }
        public string? Name { get; set; }
        public string? ImagePath { get; set; }

    }
    public class CommonImagesDTO
    {

        public string? Name { get; set; }
        public IFormFile File { get; set; }

    }

    public class CartReminder
    {
        [Key]
        public int Id { get; set; }
        public int UserId { get; set; }
        public int CartId { get; set; }
        public DateTime CreatedDate { get; set; }
    }

    public class BirthdayReminder
    {
        [Key]
        public int Id { get; set; }
        public int UserId { get; set; }
        public DateTime CreatedDate { get; set; }
    }
    public class ThingsToDoPage
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Tags { get; set; }
        public string Thumbnail { get; set; }
        public string Alt { get; set; }
        public string ShortDescription { get; set; }
        public int CountryEnum { get; set; }
        public int CountryId { get; set; }
        public int CityId { get; set; }
        public bool StatusFlag { get; set; }
        public string Slug { get; set; }
        public int? Views { get; set; }
        public DateTime CreatedDate { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }
        public string HolidaysLink { get; set; }
        public string ActivitiesLink { get; set; }
        public string StaycationsLink { get; set; }
        public string VisaLink { get; set; }
        public string DealLink { get; set; }
        public string TravelUpdateLink { get; set; }
    }

    public class RoleMaster
    {
        [Key]
        public int RoleId { get; set; }
        public string? RoleName { get; set; }
        public bool IsActive { get; set; }
    }

    public class AccessMaster
    {
        [Key]
        public int Id { get; set; }
        public string? AccessName { get; set; }
        public bool IsMainMenu { get; set; }
        public int ParenttId { get; set; }
        public string MenuIconClass { get; set; }
        public string MenuLink { get; set; }
    }

    public class AccessRoleMapping
    {
        [Key]
        public int Id { get; set; }
        public int AccessId { get; set; }
        public int RoleId { get; set; }

    }
    public class SEOTitle
    {
        [Key]
        public int PageId { get; set; }
        public string URL { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Titleseo { get; set; }
        public string? MetaDescription { get; set; }
        public string? RedirectURL { get; set; }
        public bool Status { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public int CountryOrigin { get; set; }
        
    }

    public class FooterHeading
    {
        [Key]
        public int Id { get; set; }
        public int CountryEnum { get; set; }
        public string Title { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

    public class FooterHeadingLinks
    {
        [Key]
        public int Id { get; set; }
        public int HeadingId { get; set; }
        public string Title { get; set; }
        public string Link { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class SeasonalDealPageCategory
    {
        [Key]
        public int Id { get; set; }
        public int CountryEnum { get; set; }
        public int Module { get; set; }
        public string PageName { get; set; }
        public string WebPageThumbnail { get; set; }
        public string WebPageThumbnailAlt { get; set; }
        public string AppPageThumbnail { get; set; }
        public string AppPageThumbnailAlt { get; set; }
        public bool IsComingSoon { get; set; }
        public bool IsExpire { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public string BannerImage { get; set; }
        public string BannerAlt { get; set; }
        public string MobileBannerImage { get; set; }
        public string MobileBannerAlt { get; set; }
        public int Priority { get; set; } = 0;
        public bool FooterHeading { get; set; } = true;
    }
    public class SeasonalDealPageSubCategory
    {
        [Key]
        public int Id { get; set; }
        public int CategoryId { get; set; }
        public string Slug { get; set; }
        public int Module { get; set; }
        public string Data { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public string HeadingTitle { get; set; }
        public string HeadingDescription { get; set; }
        public string Title { get; set; }
        public string SubTitle { get; set; }
        public string SubtitleRemark { get; set; }
        [NotMapped]
        public string CategoryName { get; set; }
    }
    public class SeasonalDealPageSubCategoryFAQ
    {
        [Key]
        public int Id { get; set; }
        public int SubCategoryId { get; set; }
        public string Question { get; set; }
        public string Answor { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

    public class ChatBotLeadForm
    {
        [Key]
        public int EnquiryId { get; set; }
        public string? CountryCode { get; set; }
        public string? MobileNumber { get; set; }
        public string? Email { get; set; }
        public string? Modul { get; set; } // Activity, Holiday, Staycation, Visa
        public string? HealpIn { get; set; } // New Booking, Booking Help
        public string? EnquiryFromSource { get; set; }  // Web, App
        public DateTime SubmittedDate { get; set; } = DateTime.UtcNow;

        // Common fields
        public string? CityOrCountry { get; set; }
        public string? TravelDate { get; set; } // Flexible string: exact date or "in 1–3 months"
        public int? NoOfNights { get; set; }
        public int? NoOfTravelar { get; set; }
        public string? Nationality { get; set; }
        public bool? HasBookedFlight { get; set; }

        // Visa-specific
        public string? FromCountry { get; set; }
        public string? ToCountry { get; set; }
        public string? TravelPlanType { get; set; } // "Exact date" or "Still deciding"
        public string? TypeOfVisa { get; set; } // Business / Tourist / Medical

        // Activity-specific
        public string? ActivityType { get; set; }
        public int CountryEnum { get; set; }
    }
    public class DeviceToken
    {
        [Key]
        public int Id { get; set; }
        public int? UserId { get; set; } = 0;
        public string DeviceTokenValue { get; set; }
        public string DeviceType { get; set; }
        public bool IsIndia { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
    public class SpinAndWin
    {
        [Key]
        public int Id { get; set; }
        public string FullName { get; set; }
        public string MobileCode { get; set; }
        public string MobileNo { get; set; }
        public string Email { get; set; }
        public bool IsSpin { get; set; }
        public bool IsMobile { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime WinningDate { get; set; }
        public bool IsMailSent { get; set; } = false;
    }
    public class BannerImageApp
    {
        [Key]
        public int Id { get; set; }
        public CountryOriginEnum CountryEnum { get; set; }
        public int Module { get; set; }
        public string? BannerImageURL { get; set; }
        public string? BannerImageAlt { get; set; }
        public int RedirectionModule { get; set; }
        public string? RedirectionTo { get; set; }
        public int TypeId { get; set; }
        public int CountryId { get; set; }
        public int CityId { get; set; }
        public string? Url { get; set; }
        public string? Slug { get; set; }
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime UpdatedDate { get; set; }

        [NotMapped]
        public IFormFile? BannerImageFile { get; set; }
    }
    public class StatesMaster
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Slug { get; set; } = string.Empty;

        public string? Type { get; set; }

        public int CountryId { get; set; }

        public bool StatusFlag { get; set; }

        public int CreatedBy { get; set; } = 0;

        public DateTime CreatedOn { get; set; } = DateTime.MinValue;

        public int UpdatedBy { get; set; } = 0;

        public DateTime UpdatedOn { get; set; } = DateTime.MinValue;
    }

    public class ExitPageEnquiry
    {
        [Key]
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string MobileCountryCode { get; set; }
        public string MobileNo { get; set; }
        public string Mode { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? CurrentPageUrl { get; set; }
        public int CountryEnum { get; set; }
    }
    public class ReviewEmailReminder
    {
        [Key]
        public int ReviewEmailReminderId { get; set; }
        public int? UserID { get; set; }
        public string? TempId { get; set; }
        public bool EmailSent { get; set; }
        public int BookingId { get; set; }
        public DateTime? EmailSentDate { get; set; }
        public string ModuleType { get; set; }
        [NotMapped]
        public string Email { get; set; }
        [NotMapped]
        public string FullName { get; set; }
        [NotMapped]
        public int CountryId { get; set; }
        [NotMapped]
        public int OptionId { get; set; }

    }
    public class CommonCountryCityDynamicPage
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Slug { get; set; }
        public bool StatusFlag { get; set; }
        public bool FooterHeading { get; set; } = true;
        public int CountryEnum { get; set; }
        public int PageType { get; set; }
        public int Module { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class CommonCountryCityDynamicPageBannerImages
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
        public int BannerType { get; set; }
    }
    public class CommonCountryCityDynamicPageRaating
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
    public class CommonCountryCityDynamicPagePackage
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
    public class CommonCountryCityDynamicPageHeading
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
    public class CommonCountryCityDynamicPageFAQ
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
    public class UserPersionalDetails
    {
        [Key]
        public int Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public DateTime? DOB { get; set; }
        public string? Gender { get; set; }
        public int UserId { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; } = null;
        public string? Address { get; set; }
        public string? Nationality { get; set; }
        public string? PassportNo { get; set; }
        public DateTime? PassportExpiryDate { get; set; }
        public string? PassportIssuingCountry { get; set; }
        public string? PanNumber { get; set; }
        public string? CountryCode { get; set; }
        public string? CityName { get; set;}
        public int? StateId { get; set; }
        public string? Pan { get; set;}

    }

    public class VersionControlIOS
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(50)]
        public string IOSVersion { get; set; }
        public DateTime IOSPublishDate { get; set; } = DateTime.Now;
        public string Description { get; set; } =  string.Empty;
        public bool StatusFlag { get; set; }
    }
    public class VersionControlAndroid
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(50)]
        public string AndroidVersion { get; set; }
        public DateTime AndroidPublishDate { get; set; } = DateTime.Now;
        public string Description { get; set; } = string.Empty;
        public bool StatusFlag { get; set; }
    }
    public class GoogleApiLiveStatus
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(50)]
        public bool LiveStatus { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
        public bool StatusFlag { get; set; }
    }

    public class EngagePopup
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Thumbnail { get; set; }
        public string? ThumbnailAlt { get; set; }
        public string Description { get; set; }
        public string RedirectionLink { get; set; } = "";
        public CountryOriginEnum CountryEnum { get; set; }
        public EngageModule ModuleType { get; set; }
        public int Minutes { get; set; }
        
        public bool StatusFlag { get; set; }
    }
    public class SmartAIEnquiry
    {
        [Key]
        public int Id { get; set; }
        public string Module { get; set; } = "";
        public string Location { get; set; } = "";
        public string Nights { get; set; } = "";
        public string Type { get; set; } = "";
        public string Interest { get; set; } = "";
        public string Experience { get; set; } = "";
        public string Budget { get; set; } = "";
        public string? Inclusion { get; set; }
        public string? Addon { get; set; }
        public string? TravelMonth { get; set; } = "";
        public string? Group { get; set; }
        public string Name { get; set; } = "";
        public string CountryCode { get; set; } = "";
        public string Mobile { get; set; } = "";
        public string Email { get; set; } = "";
        public int CountryEnum { get; set; }
        public DateTime SubmittedDate { get; set; }=DateTime.Now;
    }


    public class CountryCityPageTopBanner
    {
        [Key]
        public int Id { get; set; }
        public int PageId { get; set; }
        public int MediaType { get; set; } // 1 = Image, 2 = Video
        public string WebImageUrl { get; set; } = "";
        public string WebAltTag { get; set; } = "";
        public string MobileImageUrl { get; set; } = "";
        public string MobileAltTag { get; set; } = "";
        // Video
        public string VideoIframe { get; set; } = "";
        public string MobileVideoIframe { get; set; } = "";
        public bool StatusFlag { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }
    
    public class CountryCityPageMidBanner
    {
        [Key]
        public int Id { get; set; }
        public int PageId { get; set; }
        public string WebImageUrl { get; set; } = "";
        public string WebAltTag { get; set; } = "";
        public string WebRedirectUrl { get; set; } = "";
        public string MobileImageUrl { get; set; } = "";
        public string MobileAltTag { get; set; } = "";
        public string MobileRedirectRoute { get; set; } = "";
        public bool StatusFlag { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }
    public class CountryCityPagePopularDestinations
    {
        [Key]
        public int Id { get; set; }
        public int PageId { get; set; }
        public string ImageUrl { get; set; } = "";
        public string AltTag { get; set; } = "";
        public string WebRedirectUrl { get; set; } = "";
        public string MobileRedirectRoute { get; set; } = "";
        public string Name { get; set; } = "";
        public string SubName { get; set; } = "";        
        public bool StatusFlag { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }
    public class CountryCityPageService
    {
        [Key]
        public int Id { get; set; }
        public int PageId { get; set; }
        public int Position { get; set; }     // New 1–5 slot
        public string TitleFirst { get; set; } = "";
        public string TitleLast { get; set; } = "";
        public string IconUrl { get; set; } = "";
        public string Description { get; set; } = "";
        public string Data { get; set; } = "";
        public bool StatusFlag { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }

    public class HomePageTopBanner
    {
        [Key]
        public int Id { get; set; }
        public int CountryEnum { get; set; }
        public int MediaType { get; set; } // 1 = Image, 2 = Video
        public string WebImageUrl { get; set; } = "";
        public string WebAltTag { get; set; } = "";
        public string MobileImageUrl { get; set; } = "";
        public string MobileAltTag { get; set; } = "";
        // Video
        public string VideoIframe { get; set; } = "";
        public string MobileVideoIframe { get; set; } = "";
        public bool StatusFlag { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }

}