using System.ComponentModel.DataAnnotations;

namespace NHBackendMigration.Models
{
 
    public class Account_Master
    {
        [Key]
        public int UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public string EmailId { get; set; }
        public string CountryCode { get; set; }
        public string MobileNumber { get; set; }
        public int CountryId { get; set; }
        public int CityId { get; set; }
        public string Password { get; set; }
        public string OTP { get; set; }
        public int? AttemptCount { get; set; }
        public DateTime? AttemptDate { get; set; }
        public bool IsActive { get; set; }
        public string PasswordGUID { get; set; }
        public bool ForgetPassword { get; set; }
        public DateTime DOB { get; set; }
        public bool IsB2B { get; set; }
        public bool IsDeleted { get; set; }
        public string DeleteReason { get; set; }
        public string HearAboutUs { get; set; }
        public string ProfileImage { get; set; }
        public bool IsOldCustomer { get; set; }
    }
    public class Booking_Master
    {
        public int BookingId { get; set; }
        public string TempUserId { get; set; }
        public int? UserId { get; set; }
        public DateTime BookingTime { get; set; }
        public string IPAddress { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public string CountryCode { get; set; }
        public string MobileNumber { get; set; }
        public string Email { get; set; }
        public string Country { get; set; }
        public string PaymentMethod { get; set; }
        public string PaymentID { get; set; }
        public string BookingRef { get; set; }
        public decimal DiscountedAmount { get; set; }
        public string HearAboutUs { get; set; }
        public bool IsOfflineBooking { get; set; }
    }
    public class Booking_Detail
    {
        public int BookingDId { get; set; }
        public int BookingId { get; set; }
        public string Type { get; set; }
        public string ServiceName { get; set; }
        public int ServiceId { get; set; }
        public int OptionId { get; set; }
        public string OptionName { get; set; }
        public int? TransferId { get; set; }
        public string TransferName { get; set; }
        public string TransferType { get; set; }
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
        public string StartTime { get; set; }
        public int? TimeSlotId { get; set; }
        public decimal SupplierAdultPrice { get; set; }
        public decimal SupplierChildPrice { get; set; }
        public decimal SupplierServiceTotal { get; set; }
        public string SupplierRef { get; set; }
        public string BookingStatus { get; set; }
        public string SupplierResponse { get; set; }
        public bool IsDownloadRequired { get; set; }
        public string CancellationReason { get; set; }
        public bool ASynced { get; set; }
        public decimal OptionInfantPrice { get; set; }
        public decimal FinalInfantPrice { get; set; }
        public DateTime? CheckOutDate { get; set; }
        public int CartDId { get; set; }
    }
    public class Wishlist
    {
        [Key]
        public int WishListId { get; set; }

        public int UserId { get; set; }

        public int CountryId { get; set; }

        public int CityId { get; set; }

        public int TourTypeId { get; set; }

        public int ActivityId { get; set; }

        public bool IsRemoved { get; set; }

        public DateTime AddedTime { get; set; }

        public string Type { get; set; }
    }
    public class Booking_Cancellation
    {
    }
}
