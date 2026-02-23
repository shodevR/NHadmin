using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NHBackendMigration.Models
{
    public class VisaService
    {

        public class VisaDetailsEnt
        {
            [Key]
            public int VisaId { get; set; }
            public string VisaName { get; set; }

            public string ShortDescription { get; set; }
            [Precision(18, 4)]
            public decimal CutPrice { get; set; }
            public string offers { get; set; }
            public string Slug { get; set; }
            public bool IsEVIsa { get; set; }
            public bool IsOnArrival { get; set; }
            public int CountryId { get; set; }
            public int Continentid { get; set; }
            public bool StatusFlag { get; set; }

            public string? Processingtime { get; set; }
            public int CreatedBy { get; set; }
            public int UpdatedBy { get; set; }
            public DateTime CreatedOn { get; set; }
            public DateTime UpdatedOn { get; set; }
            public string? TagOnThumbnail { get; set; } = "";
            public string? Tag2OfCard { get; set; }
            public string? GrandTotalTag { get; set; }
            public string? DiscountTag { get; set; }
            public string? CouponTag { get; set; }
            public string? SeatsLeftTag { get; set; }

        }

        public class Nationality
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int MapId { get; set; }

            public int CountryId { get; set; }

            public int VisaId { get; set; }
            public bool StatusFlag { get; set; }
        }

        public class Residency
        {
            [Key]
            [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
            public int MapId { get; set; }

            public int CountryId { get; set; }

            public int VisaId { get; set; }
            public bool StatusFlag { get; set; }
        }

        [Keyless]
        public class Listofvisa
        {
            public int VisaId { get; set; }
            public string VisaName { get; set; }
            public string Slug { get; set; }
            public bool StatusFlag { get; set; }
            public string Country { get; set; }
            public string? Processingtime { get; set; }

        }

        [Keyless]
        public class SVisaDetailsEnt
        {
            public int VisaId { get; set; }
            public string VisaName { get; set; }
            public bool StatusFlag { get; set; }
            public string ShortDescription { get; set; }

            public string? Slug { get; set; }
            public int CountryId { get; set; }

            public int Continentid { get; set; }
            [Precision(18, 4)]
            public decimal CutPrice { get; set; } = 0;
            public string? offers { get; set; }
            public bool IsEVIsa { get; set; }
            public bool IsOnArrival { get; set; }
            public List<SelectedResidencynatioanlity> Nationalities { get; set; } = new();
            public List<SelectedResidencynatioanlity> Residency { get; set; } = new();
            public string? Processingtime { get; set; }
            public string? TagOnThumbnail { get; set; } = "";
            public string? Tag2OfCard { get; set; }
            public string? GrandTotalTag { get; set; }
            public string? DiscountTag { get; set; }
            public string? CouponTag { get; set; }
            public string? SeatsLeftTag { get; set; }

        }
        [Keyless]
        public class EDITVisaDetailsEnt
        {
            public int VisaId { get; set; }

            public string VisaName { get; set; }
            public bool StatusFlag { get; set; }
            public string ShortDescription { get; set; }

            public string Slug { get; set; }
            public int CountryId { get; set; }

            [Column(TypeName = "decimal(18,2)")]
            public decimal CutPrice { get; set; }
            public string offers { get; set; }
            public bool IsEVIsa { get; set; }
            public bool IsOnArrival { get; set; }

            public List<SelectedResidencynatioanlity> Nationalities { get; set; }
            public List<SelectedResidencynatioanlity> Residency { get; set; }
            public string? TagOnThumbnail { get; set; } = "";
            public string? GrandTotalTag { get; set; }
            public string? Tag2OfCard { get; set; }
            public string? DiscountTag { get; set; }
            public string? CouponTag { get; set; }
            public string? SeatsLeftTag { get; set; }

        }

        [Keyless]

        public class SelectedResidencynatioanlity
        {
            public int? Id { get; set; }
            public string CountryId { get; set; }

        }


        [Keyless]
        public class CountryDto
        {
            public int? Id { get; set; }
            public string Name { get; set; }
            public string Nationality { get; set; }
        }
        [Keyless]
        public class CotinentDto
        {
            public int? Id { get; set; }
            public string Name { get; set; }

        }
        public class VisaTempBookingDetail
        {
            [Key]
            public int Id { get; set; }
            public int CartId { get; set; }
            public int BuyingId { get; set; }
            public int VisaId { get; set; }
            public int OptionId { get; set; }
            public int Adult { get; set; }
            public int? Child { get; set; }
            public int? Infant { get; set; }
            public DateTime TravelDate { get; set; }
        }
        [Keyless]
        public class CountryResponseDto
        {
            public List<CountryDto> Nationalities { get; set; }
            public List<CountryDto> Residencies { get; set; }
        }
        public class ExtraDescriptionEnt
        {
            [Key]
            public int id { get; set; }
            public string DescriptionName { get; set; }
            public string Description { get; set; }

            public int DescriptionId { get; set; }
            public int DescriptionEntVisaId { get; set; }
            public bool StatusFlag { get; set; }
            public int CreatedBy { get; set; }
            public int UpdatedBy { get; set; }
            public DateTime CreatedOn { get; set; }
            public DateTime UpdatedOn { get; set; }
        }

        public class DescriptionEnt
        {
            [Key]
            public int DescriptionID { get; set; }
            public int VisaId { get; set; }
            public string FullDescription { get; set; }

            public string Eligiblitytext { get; set; }
            public string TermsConditions { get; set; }
            public string Visadocs { get; set; }
            public string specialnotes { get; set; }
            public string Holidayassit { get; set; }
            public int CreatedBy { get; set; }
            public int UpdatedBy { get; set; }
            public DateTime CreatedOn { get; set; }
            public DateTime UpdatedOn { get; set; }

        }
        [Keyless]
        public class Descriptiomodel
        {
            public int DescriptionID { get; set; }
            public int VisaId { get; set; }
            public string FullDescription { get; set; }

            public string Eligiblitytext { get; set; }
            public string TermsConditions { get; set; }
            public string Visadocs { get; set; }
            public string specialnotes { get; set; }
            public string Holidayassit { get; set; }
            public List<ExtraDescriptionEnt> data { get; set; }

        }


        public class FAQ
        {
            [Key]
            public int id { get; set; }
            public int Visaid { get; set; }
            public string Question { get; set; }
            public string Answer { get; set; }
            public bool StatusFlag { get; set; }
            public int CreatedBy { get; set; }
            public int UpdatedBy { get; set; }
            public DateTime CreatedOn { get; set; }
            public DateTime UpdatedOn { get; set; }

        }

        public class VisaOptionEnt
        {
            [Key]
            public int VisaOptionId { get; set; }
            public int VisaId { get; set; }
            public string VisaOptionName { get; set; }
            public string VisaOptionDescription { get; set; }
            //[Column(TypeName = "decimal(18,2)")]
            //public decimal CutPrice { get; set; }
            public string StayPeriod { get; set; }
            public string Validity { get; set; }
            public string Entrymode { get; set; }
            public bool StatusFlag { get; set; }
            public int CreatedBy { get; set; }
            public int UpdatedBy { get; set; }
            public DateTime CreatedOn { get; set; }
            public DateTime UpdatedOn { get; set; }

        }
        [Keyless]
        public class VisaOption
        {
            public int VisaId { get; set; }
            public int VisaOptionId { get; set; }
            public string VisaOptionName { get; set; }
            public string VisaOptionDescription { get; set; }

            public string Validity { get; set; }
            //[Column(TypeName = "decimal(18,2)")]
            //public decimal CutPrice { get; set; }
            public string StayPeriod { get; set; }
            public string Entrymode { get; set; }
            public bool StatusFlag { get; set; }
        }
        public class Visaimage
        {
            [Key]
            public int VisaimageId { get; set; }
            public int VisaId { get; set; }
            public int IsFrontImage { get; set; }
            public string? imagepath { get; set; }
            public bool IsActive { get; set; }
            public string? AlternateText { get; set; }
            public int CreatedBy { get; set; }
            public int UpdatedBy { get; set; }
            public DateTime CreatedOn { get; set; }
            public DateTime UpdatedOn { get; set; }

        }

        public class SVisaOptionEnt
        {
            [Key]
            public int VisaId { get; set; }
            public List<VisaOptionEnt> data { get; set; }
        }
        public class VisaBuyingEnt
        {
            [Key]
            public int VisaBuyingId { get; set; }
            public int VisaOptionId { get; set; }
            public string Type { get; set; }

            [Column(TypeName = "decimal(18,2)")]
            public decimal BuyingPrice { get; set; }
            public string VisaOptionName { get; set; }
            public bool StatusFlag { get; set; }

        }
        public class VisaCartDetail
        {
            [Key]
            public int Id { get; set; }
            public int? CartId { get; set; }
            public int? VisaId { get; set; }
            public int? BuyingId { get; set; }
            public int? OptionId { get; set; }
            public int? Adult { get; set; }
            public int? Child { get; set; }
            public int? Infant { get; set; }
            public DateTime TravelDate { get; set; }
        }
        public class VisaDeals
        {
            [Key]
            public int Id { get; set; }
            public string? SelectedIds { get; set; }
            public int MappingPageId { get; set; }
            public bool StatusFlag { get; set; }
        }
        [Keyless]
        public class VisaViewModel
        {
            public int VisaId { get; set; }
            public string VisaName { get; set; }
            public int CountryId { get; set; }
            public int Continentid { get; set; }
            public string Slug { get; set; }
            public bool IsEVIsa { get; set; }
            public bool IsOnArrival { get; set; }
            public string? Processingtime { get; set; }
            public bool StatusFlag { get; set; }
            public string ShortDescription { get; set; }

            public List<int> Nationalities { get; set; }
            public List<int> Residencies { get; set; }
            [Precision(18, 4)]
            public decimal CutPrice { get; set; }
            public string offers { get; set; }
            public string? TagOnThumbnail { get; set; } = "";
            public string? GrandTotalTag { get; set; }
            public string? Tag2OfCard { get; set; }
            public string? DiscountTag { get; set; }
            public string? CouponTag { get; set; }
            public string? SeatsLeftTag { get; set; }
        }
        [Keyless]
        public class UpdateAlternateTextModel
        {
            public int VisaImageId { get; set; }
            public string AlternateText { get; set; }
        }

        [Keyless]
        public class VisaDescriptionResult
        {
            public DescriptionEnt VisaDetails { get; set; }
            public List<ExtraDescriptionEnt> ExtraDescriptions { get; set; }
        }
        public class VisaFacility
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
        public class FacilityMap
        {
            [Key]
            public int MapId { get; set; }
            public int FacilityId { get; set; }
            public int VisaId { get; set; }
            public bool Status { get; set; }
        }
        public class VisaCountryImage
        {
            [Key]
            public int id { get; set; }
            public int CountryId { get; set; }
            public string ImagePath { get; set; }

        }
        public class VisaCountryImageDTO
        {

            public int? id { get; set; }
            public int CountryId { get; set; }
            public string ImagePath { get; set; }

        }
        public class VisaBanner
        {
            [Key]
            public int Id { get; set; }
            public string ImagePath { get; set; }
            public string MobileImagePath { get; set; }
            public string Alt { get; set; }
            public string Link { get; set; }
            public bool StatusFlag { get; set; }
            public int CreatedBy { get; set; }
            public int UpdatedBy { get; set; }
            public DateTime CreatedOn { get; set; }
            public DateTime UpdatedOn { get; set; }
        }
    }
}
