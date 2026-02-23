using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NHBackendMigration.Models
{
    public class Coupon
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? CouponSlug { get; set; }
        public string? Code { get; set; } //CouponCode
        public string? Description { get; set; }
        public string DiscountCategory { get; set; } = "Normal";//"Normal" or "PerPerson"
        public string? DiscountType { get; set; } //"Percentage" and "Fixed/Amount"

        //Normal
        public decimal? Percentage { get; set; }//Percentage_Amount in Normal DiscountCategory will use 
        public decimal? MaxDiscount { get; set; } // in Normal DiscountCategory will use and alwase come Amount 
        public decimal? MinSpend { get; set; } // in Normal DiscountCategory will use and alwase come Amount 
        public decimal? MaxSpend { get; set; }  //have to remove


        //PerPerson
        public decimal? PerAdultPercentage_Amount { get; set; } = 0; // in PerPerson DiscountCategory will use and  Amount  or Percentage come based on DiscountType
        public decimal? PerAdultMaxDiscount { get; set; } = 0; // in PerPerson DiscountCategory will use and alwase come Amount 
        public decimal? PerAdultMinSpend { get; set; } = 0; // in PerPerson DiscountCategory will use and alwase come Amount 

        public decimal? PerChildPercentage_Amount { get; set; } = 0; // in PerPerson DiscountCategory will use and  Amount  or Percentage come based on DiscountType
        public decimal? PerChildMaxDiscount { get; set; } = 0; // in PerPerson DiscountCategory will use and alwase come Amount 
        public decimal? PerChildMinSpend { get; set; } = 0; // in PerPerson DiscountCategory will use and alwase come Amount 


        public int? IsActive { get; set; }
        public string? Offer_Heading { get; set; }
        public string? Offer_Description { get; set; }
        public string? Offer_Button_URL { get; set; }
        public decimal? Value { get; set; } //have to remove
        public DateTime? ExpiryDate { get; set; }
        public DateTime? AvailableFrom { get; set; }
        public string? CategoryId { get; set; } // comma sepreted
        public string? Module { get; set; }// comma sepreted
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
        public int CountryEnum { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public int ApplicableOn { get; set; } //0 for All, 1 for Web, and 2 for Mobile
        public bool ShowTimer { get; set; } = false;
        public bool Hidden { get; set; } = false;
        public bool IsAutoApply { get; set; } = false;
        public bool IsSpecialCoupon { get; set; } = false;
    }
    public class Category
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
        public int? IsActive { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class CouponDetail
    {
        [Key]
        public int Id { get; set; }
        public int CouponId { get; set; }
        public string? FieldName { get; set; }
        public string? FieldValue { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

    public class StatementDetail
    {
        [Key]
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }

    public class AppliedCoupon
    {
        [Key]
        public int AppliedId { get; set; }
        public int CouponId { get; set; }
        public int UserId { get; set; } = 0; //If user logged in → store UserId and If guest → store 0
        public required string Email { get; set; }
        public int BookingId { get; set; }
        public DateTime AppliedDate { get; set; } = DateTime.Now;
        public bool IsApplied { get; set; } = false;
    }

    public class SpecialCouponMap
    {
        [Key]
        public int Id { get; set; }
        public int CouponId { get; set; }
        public string Email { get; set; } = string.Empty;
        public DateTime AssignedDate { get; set; } = DateTime.Now;
        public DateTime? ExpiryDate { get; set; }
    }

}
