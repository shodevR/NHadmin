using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Policy;

namespace NHBackendMigration.Models
{
    public class StayCationModel
    {
    }
    public class Staycation_TypeEntDTO
    {
        [Key]
        public int StaycationTypeId { get; set; }
        public string StaycationTypeName { get; set; }
        public int StaycationTypCode { get; set; }
        public bool Status { get; set; }
        public IFormFile? Icon { get; set; }
    }
    public class Staycation_TypeEnt
    {
        [Key]
        public int StaycationTypeId { get; set; }
        public string StaycationTypeName { get; set; }
        public int StaycationTypCode { get; set; }
        public bool Status { get; set; }
        public string? Icon { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class Staycations_Ent
    {
        [Key]
        public int StaycationId { get; set; }
        public string StaycationName { get; set; }
        public int? CountryId { get; set; }
        public int? StateId { get; set; }
        public int? CityId { get; set; }
        public string? Location { get; set; }
        public string? MidTagline { get; set; }//TagOnThumbnail
        public int? StaycationTypeId { get; set; }
        public string? TermsNConditions { get; set; }
        public string? ShortDescription { get; set; }
        public bool? IsRecommended { get; set; }
        public string? Duration { get; set; }
        public string? CancellationPolicyId { get; set; }
        public string? Slug { get; set; }
        public bool? IsBestSeller { get; set; } = false;
        public string? TagOnPrice { get; set; }//Tag2OfCard
        public bool? IsFamilySpecial { get; set; } = false;
        public bool? IsBestPricingGuranteed { get; set; } = false;
        public string? PropertyType { get; set; }
        public bool? Status { get; set; }
        public string? WhatsNearBy { get; set; }
        public string? TopAttractions { get; set; }
        public string? PublicTransport { get; set; }
        public string? RestaurantsAndCafes { get; set; }
        public string? ClosestAirports { get; set; }
        public string? BeachesNearby {  get; set; } 
        public int? HotelCategory { get; set; }
        public bool? IsFeatured { get; set; }
        public bool? IsGuestLove { get; set; }
        public decimal? Rating { get; set; }
        public int? NoOfReviews { get; set; }
        public string? ReviewRemark {  get; set; }
        public string? Locality { get; set; }
        public decimal? CutPrice { get; set; }//CutPricePercent
        public string? FeatureIds { get; set; }
        public string? CheckIn { get; set; }
        public string? CheckOut { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public bool IsCountdownShow { get; set; } = false;
        public DateTime? CountdownDate { get; set; }
        public string? GrandTotalTag { get; set; }
        public string? DiscountTag { get; set; }
        public string? CouponTag { get; set; }
        public string? SeatsLeftTag { get; set; }
        public string? StaycationAddress { get; set; }
        public string? SmartGroup { get; set; }
        public string? SmarPrefferedHotel { get; set; }
        public string? SmartInclusion { get; set; }
        public string? SmartExperience { get; set; }
        public string? CountdownTag { get; set; }
        //MidTagline-> TagOnThumbnail
        //TagOnPrice -> Tag2OfCard
        //CutPrice-> CutPricePercent
    }
    public class PropertyType
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
    }
   
    public class Staycation_DescriptionEnt
    {
        [Key]
        public int DescriptionId { get; set; }
        public int StaycationId { get; set; }
     
        //public string? TermsNCondition { get; set; }
        //public string? ShortDescription { get; set; }
        //public string? FullDescription { get; set; }
       // public List<ActivityCustomDescription> data { get; set; }
        public string? DescriptionName { get; set; } 
        public string? Description { get; set; }
        public bool? Status { get; set; } = true;
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class Staycations_TimeEnt
    {
        [Key]
        public int OptionId { get; set; }
        public string OptionName { get; set; }
        public string OptionDescription { get; set; }
        public int MinAdult { get; set; }
        public int MaxAdult { get; set; }
        public int MinChild { get; set; }
        public int MaxChild { get; set; }
    }
    //public class SStaycationsTimeEnt
    //{
    //    [Key]
    //    public int StaycationId { get; set; }
    //    public List<Staycations_TimeEnt> data { get; set; }
    //}
    public class StaycationMealEnt
    {
        [Key]
        public int MealId { get; set; }
        public string MealName { get; set; }
        public bool IsActive { get; set; }
    }
    public class SaveStaycationMealEnt
    {
        [Key]
        public int StaycationId { get; set; }
        public string Meals { get; set; }
    }
    public class StaycationsBuyingPrice
    {
        public int StaycationId { get; set; }
        public int SlabId { get; set; }
        public string Type { get; set; }
        public int OptionId { get; set; } = 0;
        public int MealId { get; set; } = 0;
        public decimal? AdultPrice { get; set; } = 0;
        public decimal? ChildPrice { get; set; } = 0;
        public int? FromPax { get; set; } = 0;
        public int? ToPax { get; set; } = 0;
        public string? MealName { get; set; }
        public string? OptionName { get; set; }
        [Key]
        public int BuyingId { get; set; }
        public bool? Status { get; set; }
        public int RoomOptionId { get; set; } = 0;
        public string? Description { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    [Keyless]
    public class SStaycationsBuyingPrice
    {
        [NotMapped]
        public List<StaycationsBuyingPrice> Meals { get; set; }

        [NotMapped]
        public List<StaycationsBuyingPrice> Options { get; set; }

        public int StaycationId { get; set; }
        public int SlabId { get; set; }
    }
    public class StaycationsSellingPrice
    {
        [Key]
        public int SellingId { get; set; }
        public int StaycationId { get; set; }
        public int SlabId { get; set; }
        public string Type { get; set; }
        public int OptionId { get; set; }
        public int MealId { get; set; }
        public decimal? AdultPrice { get; set; }
        public decimal? ChildPrice { get; set; }
        public int? FromPax { get; set; }
        public int? ToPax { get; set; }
        public string? MealName { get; set; }
        public string? OptionName { get; set; }
        public int? BuyingId { get; set; }
        public decimal? AdultMarkup { get; set; }
        public decimal? ChildMarkup { get; set; }
        public string? MarkupType { get; set; }
        public bool? Status { get; set; }
        public int RoomOptionId { get; set; } = 0;
        public string? Description { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    [Keyless]
    public class SStaycationsSellingPrice
    {
        [NotMapped]
        public List<StaycationsSellingPrice> Meals { get; set; }

        [NotMapped]
        public List<StaycationsSellingPrice> Options { get; set; }

        public int StaycationId { get; set; }
        public int SlabId { get; set; }
    }

    public class Slab
    {
        [Key]
        public int SlabId { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string SlabName { get; set; }
        public int StaycationId { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    //public class SStaycationList
    //{
    //    public string SearchText { get; set; }
    //    public int CountryId { get; set; }
    //    public int CityId { get; set; }
    //    public int StaycationType { get; set; }
    //    public int PageSize { get; set; }
    //    public int PageId { get; set; }
    //}

    //public class SStaycationType
    //{
    //    [Key]
    //    public int StaycationTypeId { get; set; }
    //    public string StaycationTypeName { get; set; }

    //}
    public class StaycationFacility
    {
        [Key]
        public int FacilityId { get; set; }
        public string? FacilityCode { get; set; }
        public string FacilityName { get; set; }
        public string? FacilityDesc { get; set; }
        public string? Icon { get; set; }
        public bool Status { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class StaycationFeature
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
    public class FacilityMap
    {
        [Key]
        public int MapId { get; set; }
        public int FacilityId { get; set; }
        public int StaycationId { get; set; }
        public bool Status { get; set; }
        public bool ShowOnStaycationListing { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }


    public class RoomFacility
    {
        [Key]
        public int FacilityId { get; set; }
        public string? FacilityCode { get; set; }
        public string FacilityName { get; set; }
        public string? FacilityDesc { get; set; }
        public string? Icon { get; set; }
        public bool IsExtraGuestPolicy { get; set; }
        public bool Status { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class StaycationTempBookingDetail
    {
        [Key]
        public int Id { get; set; }
        public int CartId { get; set; }
        public int StaycationId { get; set; }
        public int RoomOptionId { get; set; } //roomOptionId
        public int SlabId { get; set; } //SlabId
        public int Adult { get; set; }
        public int? Child { get; set; }
        public int? Infant { get; set; }
        public DateTime TravelDate { get; set; }
    }
    public class FacilityMapRoom
    {
        [Key]
        public int MapId { get; set; }
        public int StaycationId { get; set; }
        public int RoomId { get; set; }
        public int FacilityId { get; set; }
        public bool Status { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

    public class RoomMaster
    {
        [Key]
        public int RoomId { get; set; }
        public string RoomName { get; set; }
        public string? RoomCode { get; set; }
        public bool Status { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }


    public class RoomOption
    {
        [Key]
        public int RoomOptionId { get; set; }

        public int RoomId { get; set; }
        public int StaycationId { get; set; }
        public string? Description { get; set; }
        public int? MinAdult { get; set; }
        public int? MaxAdult { get; set; }
        public int? MinChild { get; set; }
        public int? MaxChild { get; set; }
        public bool? Status { get; set; } = true;
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class Meal
    {
        [Key]
        public int MealId { get; set; }
        public string MealName { get; set; }
        public bool Status { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class MealMap
    {
        [Key]
        public int MapId { get; set; }
        public int MealId { get; set; }
        public int StaycationId { get; set; }
        public bool Status { get; set; }

    }
    public class Staycation_Image
    {
        [Key]
        public int StaycationImageId { get; set; }
        public int StaycationId { get; set; }
        public string? ImagePath { get; set; }
        public int IsFrontImage { get; set; }
        public bool StatusFlag { get; set; }
        public string? AlternateText { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public bool IsLandingPageImage { get; set; }=false;

    }
    public class Staycation_PropertyImage
    {
        [Key]
        public int StaycationPropertyImageId { get; set; }
        public int StaycationId { get; set; }
        public string? ImagePath { get; set; }
        public int IsFrontImage { get; set; }
        public bool StatusFlag { get; set; }
        public string? AlternateText { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class HouseRule
    {
        [Key]
        public int HouseRuleId { get; set; }
        public int StaycationId { get; set; }
        public string? CheckIn { get; set; }
        public string? CheckOut { get; set; }
        public string? CancellationPolicy { get; set; }
        public string? RefundableDeposit { get; set; }
        public string? ChildrenBeds { get; set; }
        public string? AgeRestriction { get; set; }
        public string? PetsAllowed { get; set; }
        public bool? Status { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class Image
    {
        public int StaycationImageId { get; set; }
        public string ImagePath { get; set; }
        public int IsFrontImage { get; set; }
        public string AlternateText { get; set; }       
    }
    public class Staycation_ReviewEnt
    {
        [Key]
        public int ReviewId { get; set; }
        public string Name { get; set; }
        public int StaycationId { get; set; }
        public string EmailId { get; set; }
        public string Rating { get; set; }
        public string Review { get; set; }
        public bool Status { get; set; }
    }
    //public class Staycation_States
    //{
    //    [Key]
    //    public int Id { get; set; }
    //    public string Name { get; set; }
    //    public string Slug { get; set; }
    //    public string? Type { get; set; }
    //    public int CountryId { get; set; }
    //    public bool StatusFlag { get; set; }
    //}

    public class Staycation_CityMaster
    {
        [Key]
        public int CityId { get; set; }
        public string CityName { get; set; }
        public int CountryId { get; set; }
        public int? StateId { get; set; } = 0;
        public int? StateName { get; set; } 
        public string? Type { get; set; }
        public string? Slug { get; set; }
        public string? SlugStaycation { get; set; }
        public string? ImageURL { get; set; }
        public bool StatusFlag { get; set; } = true;
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

    public class Staycation_Room_Image
    {
        [Key]
        public int StaycationRoomImageId { get; set; }
        public int StaycationId { get; set; }
        public int RoomId { get; set; }
        public string? ImagePath { get; set; }
        public string? AlternateText { get; set; }
        public bool Status { get; set; }
        public string? Description { get; set; } = "";
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }

    //public class Staycation_CityMap
    //{
    //    [Key]
    //    public int CityMapId { get; set; }
    //    public int StaycationId { get; set; }
    //    public int CityId { get; set; }
    //    public int Nights { get; set; }
    //    public bool StatusFlag { get; set; }
    //}
    public class StaycationCartDetail
    {
        [Key]
        public int Id { get; set; }
        public int CartId { get; set; }
        public int StaycationId { get; set; }
        public int RoomOptionId { get; set; } //roomOptionId
        public int SlabId { get; set; } //SlabIds
        public int Adult { get; set; }
        public int? Child { get; set; }
        public int? Infant { get; set; }
        public DateTime TravelDate { get; set; }
    }
    public class StaycationDeals
    {
        [Key]
        public int Id { get; set; }
        public string? SelectedIds { get; set; }
        public int MappingPageId { get; set; }
        public bool StatusFlag { get; set; }
    }
    public class StaycationCountryCityDynamicPage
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
    public class StaycationCountryCityDynamicPageBannerImages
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
    public class StaycationCountryCityDynamicPageRaating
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
    public class StaycationCountryCityDynamicPagePackage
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
    public class StaycationCountryCityDynamicPageHeading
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
    public class StaycationCountryCityDynamicPageFAQ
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
    public class SmartStaycationGroup
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string WebImage { get; set; }
        public string? MobileImage { get; set; } = "";
        public string AltText { get; set; }
        public bool IsActive { get; set; }
    }
    public class SmartStaycationPrefferedHotel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
    }
    public class SmartStaycationInclusion
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
    }
    public class  SmartStaycationExperience
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
    }
}