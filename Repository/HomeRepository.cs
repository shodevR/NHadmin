using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NHBackendMigration.Constant;
using NHBackendMigration.Interface;
using NHBackendMigration.Migrations.StaycationDB;
using NHBackendMigration.Models;
using NHBackendMigration.Services;
using NHBackendMigration.ViewModel;
using System.Data.Common;
using System.Reflection.Metadata;
using System.Text;
using System.Text.RegularExpressions;
using static NHBackendMigration.Models.VisaService;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NHBackendMigration.Repository
{
    public class HomeRepository : IHomeRepository
    {
        private readonly CommonDbContext _context;
        private readonly HolidayDbContext _Holidaycontext;
        private readonly ActivitiesDbContext _activityDBContext;
        private readonly StaycationDBContext _staycationDBContext;
        private readonly VisaDBContext _visaDBContext;
        private readonly BlogDbContext _blogDBContext;
        private readonly CouponDbContext _couponDBContext;
        public readonly IConfiguration _configuration;
        public readonly IHttpContextAccessor _contextAccessor;
        public List<SelectListItem> CountryEnumList;
        private readonly string ImgBaseUrl = "https://blueberry.azureedge.net/";
        private readonly string SiteBaseUrl = "https://www.nextholidays.com";
        //private readonly string SitemapsPath = "C:\\New_Nextholidays\\SiteMap";
        //private readonly string SitemapsBackUpPath = "C:\\New_Nextholidays";
        private readonly string SitemapsBackUpPath = "E:\\nhMigration\\NextHolidaySiteMapXML";
        private readonly string SitemapsPath = "E:\\nhMigration\\NextHolidaySiteMapXML\\SiteMap";
        public HomeRepository(CommonDbContext commonDb, IConfiguration configuration, HolidayDbContext _Holiday, IHttpContextAccessor contextAccessor,
             ActivitiesDbContext _activityContext, StaycationDBContext _staycationContext, VisaDBContext _visaContext, BlogDbContext _blogContext, CouponDbContext _couponContext)
        {
            _context = commonDb;
            _Holidaycontext = _Holiday;
            _configuration = configuration;
            _contextAccessor = contextAccessor;
            _activityDBContext = _activityContext;
            _staycationDBContext = _staycationContext;
            _visaDBContext = _visaContext;
            _blogDBContext = _blogContext;
            _couponDBContext = _couponContext;

            CountryEnumList = Enum.GetValues(typeof(CountryOriginEnum))
                              .Cast<CountryOriginEnum>()
                              .Select(e => new SelectListItem
                              {
                                  Value = ((int)e).ToString(),
                                  Text = e.ToString()
                              })
                              .ToList();
        }
        public List<HomePageTopBannerDTO> GetTopBannerByPageId(int CountryEnum)
        {
            return _context.HomePageTopBanner
                .Where(x =>  x.StatusFlag && x.CountryEnum==CountryEnum)
                .Select(x => new HomePageTopBannerDTO
                {
                    Id = x.Id,
                    MediaType = x.MediaType,
                    WebImageUrl = x.WebImageUrl,
                    WebAltTag = x.WebAltTag,
                    MobileImageUrl = x.MobileImageUrl,
                    MobileAltTag = x.MobileAltTag,
                    VideoIframe = x.VideoIframe,
                    MobileVideoIframe = x.MobileVideoIframe,
                    StatusFlag = x.StatusFlag
                })
                .ToList();
        }

        public HomePageTopBannerDTO GetTopBannerByBannerId(int id)
        {
            return _context.HomePageTopBanner
                .Where(x => x.Id == id && x.StatusFlag)
                .Select(x => new HomePageTopBannerDTO
                {
                    Id = x.Id,
                    MediaType = x.MediaType,
                    WebImageUrl = x.WebImageUrl,
                    WebAltTag = x.WebAltTag,
                    MobileImageUrl = x.MobileImageUrl,
                    MobileAltTag = x.MobileAltTag,
                    VideoIframe = x.VideoIframe,
                    MobileVideoIframe = x.MobileVideoIframe,
                    StatusFlag = x.StatusFlag
                })
                .FirstOrDefault() ?? new HomePageTopBannerDTO();
        }


        public ResponseModel SaveTopBannerList(List<HomePageTopBannerDTO> list)
        {
            try
            {
                if (list == null || list.Count == 0)
                {
                    return new ResponseModel
                    {
                        Status = StatusEnums.error.ToString(),
                        Message = "No banners data received."
                    };
                }

                int userId = GetCurrentUserId();

                int countryEnum = list.First().CountryEnum;

                // Fetch all existing banners for this PageId
                var existingList = _context.HomePageTopBanner.Where(x => x.StatusFlag && x.CountryEnum== countryEnum).ToList();

                HashSet<int> incomingIds = list.Where(x => x.Id > 0).Select(x => x.Id).ToHashSet();

                foreach (var old in existingList)
                {
                    if (!incomingIds.Contains(old.Id))
                    {
                        old.StatusFlag = false;
                        old.UpdatedBy = userId;
                        old.UpdatedOn = DateTime.Now;
                    }
                }
                _context.SaveChanges();

                foreach (var dto in list)
                {
                    HomePageTopBanner entity;

                    if (dto.Id > 0)
                    {
                        entity = existingList.First(x => x.Id == dto.Id);

                        entity.MediaType = dto.MediaType;
                        entity.WebImageUrl = dto.WebImageUrl;
                        entity.WebAltTag = dto.WebAltTag;
                        entity.MobileImageUrl = dto.MobileImageUrl;
                        entity.MobileAltTag = dto.MobileAltTag;
                        entity.VideoIframe = dto.VideoIframe;
                        entity.MobileVideoIframe = dto.MobileVideoIframe;
                        entity.StatusFlag = true;

                        entity.UpdatedBy = userId;
                        entity.UpdatedOn = DateTime.Now;
                    }
                    else
                    {
                        // INSERT RECORD
                        entity = new HomePageTopBanner
                        {
                            CountryEnum=dto.CountryEnum,
                            MediaType = dto.MediaType,
                            WebImageUrl = dto.WebImageUrl,
                            WebAltTag = dto.WebAltTag,
                            MobileImageUrl = dto.MobileImageUrl,
                            MobileAltTag = dto.MobileAltTag,
                            VideoIframe = dto.VideoIframe,
                            MobileVideoIframe = dto.MobileVideoIframe,
                            StatusFlag = true,
                            CreatedBy = userId,
                            CreatedOn = DateTime.Now
                        };

                        _context.HomePageTopBanner.Add(entity);
                    }
                }

                // SAVE
                _context.SaveChanges();

                return new ResponseModel
                {
                    Status = StatusEnums.success.ToString(),
                    Message = "Top banner saved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseModel { Status = StatusEnums.error.ToString(), Message = ex.Message };
            }
        }


        public int GetCurrentUserId()
        {
            return Convert.ToInt32(_contextAccessor?.HttpContext?.Session.GetString("EmployeeId"));
        }

        public ResponseModel HomePageHeading(HomePageHeding model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.Id == 0) // Add Mode
                {
                    var newHeadingPage = new HomePageHeding
                    {
                        Title = model.Title,
                        Description = model.Description,
                        CountryEnum = model.CountryEnum,
                        StatusFlag = true,
                        CreatedBy = GetCurrentUserId(),
                        CreatedOn = DateTime.Now
                    };

                    _context.HomePageHeding.Add(newHeadingPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _context.HomePageHeding
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Heading not found";
                        return responseModel;
                    }

                    existingPackageCity.Title = model.Title;
                    existingPackageCity.Description = model.Description;
                    existingPackageCity.UpdatedBy = GetCurrentUserId();
                    existingPackageCity.UpdatedOn = DateTime.Now;
                }

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.Id == 0 ? "Heading Added successfully" : "Heading Updated successfully";
                }
                catch (Exception dbEx)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Database error: " + dbEx.Message;
                    return responseModel;
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Unexpected error: " + ex.Message;
            }

            return responseModel;
        }
        public ResponseModel HomePageBannerImage(HomePageBannerImage model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.Id == 0) // Add Mode
                {
                    var newbannerPage = new HomePageBannerImage
                    {
                        Title = model.Title,
                        ImagePath = model.ImagePath,
                        MobileImagePath = model.MobileImagePath,
                        CountryEnum = model.CountryEnum,
                        RedirectUrl = model.RedirectUrl,
                        StatusFlag = true,
                        CreatedBy = GetCurrentUserId(),
                        CreatedOn = DateTime.Now
                    };

                    _context.HomePageBannerImage.Add(newbannerPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _context.HomePageBannerImage
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Banner not found";
                        return responseModel;
                    }

                    existingPackageCity.Title = model.Title;
                    existingPackageCity.RedirectUrl = model.RedirectUrl;
                    existingPackageCity.ImagePath = string.IsNullOrEmpty(model.ImagePath) ? existingPackageCity.ImagePath : model.ImagePath;
                    existingPackageCity.MobileImagePath = string.IsNullOrEmpty(model.MobileImagePath) ? existingPackageCity.MobileImagePath : model.MobileImagePath;
                    existingPackageCity.UpdatedBy = GetCurrentUserId();
                    existingPackageCity.UpdatedOn = DateTime.Now;
                }

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.Id == 0 ? "Banner Added successfully" : "Banner Updated successfully";
                }
                catch (Exception dbEx)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Database error: " + dbEx.Message;
                    return responseModel;
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Unexpected error: " + ex.Message;
            }

            return responseModel;
        }
        public ResponseModel HomePageDiscoverPackages(HomePageDiscoverPackages model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.Id == 0) // Add Mode
                {
                    var newPakage = new HomePageDiscoverPackages
                    {
                        Title = model.Title,
                        SubTitle = model.SubTitle,
                        Data = model.Data,
                        ViewAllLink = model.ViewAllLink,
                        CountryEnum = model.CountryEnum,
                        StatusFlag = true,
                        CreatedBy = GetCurrentUserId(),
                        CreatedOn = DateTime.Now,
                        ExpiryDate = model.ExpiryDate
                    };

                    _context.HomePageDiscoverPackages.Add(newPakage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _context.HomePageDiscoverPackages
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Package not found";
                        return responseModel;
                    }

                    existingPackageCity.Title = model.Title;
                    existingPackageCity.SubTitle = model.SubTitle;
                    existingPackageCity.Data = model.Data;
                    existingPackageCity.ViewAllLink = model.ViewAllLink;
                    existingPackageCity.UpdatedBy = GetCurrentUserId();
                    existingPackageCity.UpdatedOn = DateTime.Now;
                    existingPackageCity.ExpiryDate = model.ExpiryDate;
                }

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.Id == 0 ? "Package Added successfully" : "Package Updated successfully";
                }
                catch (Exception dbEx)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Database error: " + dbEx.Message;
                    return responseModel;
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Unexpected error: " + ex.Message;
            }

            return responseModel;
        }
        public ResponseModel HomePageActivities(HomePageActivities model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.Id == 0) // Add Mode
                {
                    var newPakage = new HomePageActivities
                    {
                        Title = model.Title,
                        SubTitle = model.SubTitle,
                        Data = model.Data,
                        CountryEnum = model.CountryEnum,
                        StatusFlag = true,
                        CreatedBy = GetCurrentUserId(),
                        CreatedOn = DateTime.Now
                    };

                    _context.HomePageActivities.Add(newPakage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _context.HomePageActivities
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Activity not found";
                        return responseModel;
                    }

                    existingPackageCity.Title = model.Title;
                    existingPackageCity.SubTitle = model.SubTitle;
                    existingPackageCity.Data = model.Data;
                    existingPackageCity.UpdatedBy = GetCurrentUserId();
                    existingPackageCity.UpdatedOn = DateTime.Now;
                }

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.Id == 0 ? "Activity Added successfully" : "Activity Updated successfully";
                }
                catch (Exception dbEx)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Database error: " + dbEx.Message;
                    return responseModel;
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Unexpected error: " + ex.Message;
            }

            return responseModel;
        }
        public ResponseModel HomePageVisaAssistance(HomePageVisaAssistance model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.Id == 0) // Add Mode
                {
                    var newPakage = new HomePageVisaAssistance
                    {
                        Title = model.Title,
                        SubTitle = model.SubTitle,
                        Data = model.Data,
                        ViewAllLink = model.ViewAllLink,
                        CountryEnum = model.CountryEnum,
                        StatusFlag = true,
                        CreatedBy = GetCurrentUserId(),
                        CreatedOn = DateTime.Now
                    };

                    _context.HomePageVisaAssistance.Add(newPakage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _context.HomePageVisaAssistance
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Visa not found";
                        return responseModel;
                    }

                    existingPackageCity.Title = model.Title;
                    existingPackageCity.SubTitle = model.SubTitle;
                    existingPackageCity.Data = model.Data;
                    existingPackageCity.ViewAllLink = model.ViewAllLink;
                    existingPackageCity.UpdatedBy = GetCurrentUserId();
                    existingPackageCity.UpdatedOn = DateTime.Now;
                }

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.Id == 0 ? "Visa Added successfully" : "Visa Updated successfully";
                }
                catch (Exception dbEx)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Database error: " + dbEx.Message;
                    return responseModel;
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Unexpected error: " + ex.Message;
            }

            return responseModel;
        }
        public ResponseModel HomePageStaycationsCityBreaks(HomePageStaycationsCityBreaks model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.Id == 0) // Add Mode
                {
                    var newPakage = new HomePageStaycationsCityBreaks
                    {
                        Title = model.Title,
                        SubTitle = model.SubTitle,
                        Data = model.Data,
                        ViewAllLink = model.ViewAllLink,
                        CountryEnum = model.CountryEnum,
                        StatusFlag = true,
                        CreatedBy = GetCurrentUserId(),
                        CreatedOn = DateTime.Now
                    };

                    _context.HomePageStaycationsCityBreaks.Add(newPakage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _context.HomePageStaycationsCityBreaks
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Staycations City Breaks not found";
                        return responseModel;
                    }

                    existingPackageCity.Title = model.Title;
                    existingPackageCity.SubTitle = model.SubTitle;
                    existingPackageCity.Data = model.Data;
                    existingPackageCity.ViewAllLink = model.ViewAllLink;
                    existingPackageCity.UpdatedBy = GetCurrentUserId();
                    existingPackageCity.UpdatedOn = DateTime.Now;
                }

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.Id == 0 ? "Staycations City Breaks Added successfully" : "Staycations City Breaks Updated successfully";
                }
                catch (Exception dbEx)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Database error: " + dbEx.Message;
                    return responseModel;
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Unexpected error: " + ex.Message;
            }

            return responseModel;
        }
        public List<Countryviewmodel> CountryListNew(int destinationtype, int CountryEnum)
        {
            try
            {
                // Get the first matching CountryData string
                var id = _context.HomePageTopFeaturedDestinations
                    .Where(x => x.StatusFlag && x.DestinationType == destinationtype && x.CountryEnum == CountryEnum)
                    .Select(x => x.CountryData)
                    .FirstOrDefault();

                if (string.IsNullOrWhiteSpace(id))
                    return new List<Countryviewmodel>();

                // Split, clean and convert to integers
                var ids = id.Split(',')
                            .Where(x => !string.IsNullOrWhiteSpace(x))
                            .Select(x => int.TryParse(x.Trim(), out var val) ? val : (int?)null)
                            .Where(x => x.HasValue)
                            .Select(x => x.Value)
                            .ToList();

                if (!ids.Any())
                    return new List<Countryviewmodel>();

                // Fetch and return matching countries
                return _context.TP_CountryMaster
                    .Where(x => ids.Contains(x.ID))
                    .Select(x => new Countryviewmodel
                    {
                        ID = x.ID,
                        Name = x.Name
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                // Log exception if logging is in place
                // e.g., _logger.LogError(ex, "Error in CountryListNew");

                return new List<Countryviewmodel>(); // Fail gracefully
            }
        }

        public List<Countryviewmodel> GetHolidaysCountryData(string Prefix, int CountryEnum)
        {
            // Step 1: Get all active packages matching CountryEnum
            var validPackageIds = _Holidaycontext.Package_Details
                .Where(p => p.StatusFlag &&
                           ((CountryEnum == 1 && p.IsIndia) || (CountryEnum == 2 && p.IsUAE)))
                .Select(p => p.PackageId)
                .ToList();

            if (!validPackageIds.Any())
                return new List<Countryviewmodel>();

            // Step 2: Get all CityIds from Package_CityMap that are linked to valid packages
            var cityIds = _Holidaycontext.Package_CityMap
                .Where(m => m.StatusFlag && validPackageIds.Contains(m.PackageId))
                .Select(m => m.CityId)
                .Distinct()
                .ToList();

            if (!cityIds.Any())
                return new List<Countryviewmodel>();

            // Step 3: Get CountryIds from CityMaster based on CityIds
            var countryIds = _Holidaycontext.Package_CityMaster
                .Where(c => c.StatusFlag && cityIds.Contains(c.CityId))
                .Select(c => c.CountryId)
                .Distinct()
                .ToList();

            if (!countryIds.Any())
                return new List<Countryviewmodel>();

            // Step 4: Get countries from TP_CountryMaster based on countryIds and prefix
            var result = _context.TP_CountryMaster
                .Where(c => countryIds.Contains(c.ID) &&
                            c.Name.StartsWith(Prefix) &&
                            !string.IsNullOrEmpty(c.Name))
                .Select(c => new Countryviewmodel
                {
                    ID = c.ID,
                    Name = c.Name
                })
                .ToList();

            return result;
        }

        public ResponseModel HomePageTopFeaturedDestinations(HomePageTopFeaturedDestinations model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.Id == 0) // Add Mode
                {
                    var newPakage = new HomePageTopFeaturedDestinations
                    {
                        Title = model.Title,
                        SubTitle = model.SubTitle,
                        Data = model.Data ?? "",
                        CountryData = model.CountryData ?? "",
                        DestinationType = model.DestinationType,
                        CountryEnum = model.CountryEnum,
                        StatusFlag = true,
                        CreatedBy = GetCurrentUserId(),
                        CreatedOn = DateTime.Now
                    };

                    _context.HomePageTopFeaturedDestinations.Add(newPakage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _context.HomePageTopFeaturedDestinations
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Staycations City Breaks not found";
                        return responseModel;
                    }

                    existingPackageCity.Title = model.Title;
                    existingPackageCity.SubTitle = model.SubTitle;
                    existingPackageCity.Data = model.Data ?? "";
                    existingPackageCity.CountryData = model.CountryData ?? "";
                    //existingPackageCity.DestinationType = model.DestinationType;
                    existingPackageCity.UpdatedBy = GetCurrentUserId();
                    existingPackageCity.UpdatedOn = DateTime.Now;
                }

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.Id == 0 ? "Featured Destinations Added successfully" : "Featured Destinations Updated successfully";
                }
                catch (Exception dbEx)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Database error: " + dbEx.Message;
                    return responseModel;
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Unexpected error: " + ex.Message;
            }

            return responseModel;
        }
        //public async Task<List<BookingViewData>> GetBookings(int datetype, DateTime fromdate, DateTime todate, string refno, string serviceName, int pageSize, int page)
        //{
        //    var query = await (from b in _context.Bookings
        //                       join bd in _context.BookingDetails on b.BookingId equals bd.BookingId
        //                       join cust in _context.AccountMaster on b.UserId equals cust.UserId
        //                       //from state in stateJoin.DefaultIfEmpty()
        //                       where (b.BookingRefId == "" || b.BookingRefId == null || b.BookingRefId == refno)
        //                       || (bd.ServiceName == "" || bd.ServiceName == null || bd.ServiceName == serviceName)
        //                       || (datetype == 0 && b.BookingTime >= fromdate && b.BookingTime <= todate)
        //                       || (datetype == 1 && bd.TravelDate >= fromdate && bd.TravelDate <= todate)
        //                       select new BookingViewData
        //                       {
        //                           BookingId = b.BookingId,
        //                           UserId = b.UserId ?? 0,
        //                           TempId = b.TempId ?? "",
        //                           FirstName = cust.FirstName ?? "",
        //                           LastName = cust.LastName ?? "",
        //                           Gender = cust.Gender ?? "",
        //                           CustomerEmail = cust.EmailId ?? "",
        //                           CountryCode = cust.CountryCode ?? "",
        //                           CustomerCountry = _context.TP_CountryMaster.Where(p => p.ID == (cust.CountryId ?? 0)).Select(p => p.Name)
        //                                       .FirstOrDefault() ?? "",
        //                           CustomerMobileNumber = cust.MobileNumber ?? "",
        //                           BookingStatus = b.BookingStatus ?? "",
        //                           IpAddress = b.IpAddress ?? "",
        //                           BookingTime = b.BookingTime == null ? "" : b.BookingTime.ToString(),
        //                           PaymentMethod = b.PaymentMethod ?? "",
        //                           PaymentId = b.PaymentId ?? "",
        //                           BookingRefId = b.BookingRefId ?? "",
        //                           BookingDetailsId = bd.BookingDetailsId,
        //                           ModuleType = bd.ModuleType ?? "",
        //                           ServiceId = bd.ServiceId,
        //                           ServiceName = bd.ServiceName ?? "",
        //                           OptionId = bd.OptionId,
        //                           OptionName = bd.OptionName ?? "",
        //                           OptionAdultPrice = bd.OptionAdultPrice,
        //                           OptionChildPrice = bd.OptionChildPrice,
        //                           FinalOptionAdultPrice = bd.FinalOptionAdultPrice,
        //                           FinalOptionChildPrice = bd.FinalOptionChildPrice,
        //                           FinalOptionPrice = bd.FinalOptionPrice,
        //                           FinalPrice = bd.FinalPrice,
        //                           NoOfAdult = bd.NoOfAdult,
        //                           NoOfChild = bd.NoOfChild,
        //                           TravelDate = bd.TravelDate.ToString("dd-MMM-yyyy"),
        //                           CreatedDate = bd.CreatedDate.ToString("dd-MMM-yyyy hh:mm:ss"),
        //                           CartId = bd.CartId,
        //                           Tax = bd.Tax,
        //                           Discount = bd.Discount,
        //                           BookingUrl = ""
        //                       }).ToListAsync();
        //    return query;
        //}
        public async Task<List<BookingViewData>> GetBookings(int datetype, DateTime fromdate, DateTime todate, string refno, string serviceName, int pageSize, int page)
        {
            var query = from b in _context.Bookings
                        join bd in _context.BookingDetails on b.BookingId equals bd.BookingId
                        join cust in _context.AccountMaster on b.UserId equals cust.UserId
                        where
                            (string.IsNullOrEmpty(refno) || b.BookingRefId == refno) &&
                            (string.IsNullOrEmpty(serviceName) || bd.ServiceName == serviceName) &&
                            (
                                (datetype == 0 && b.BookingTime >= fromdate && b.BookingTime <= todate) ||
                                (datetype == 1 && bd.TravelDate >= fromdate && bd.TravelDate <= todate)
                            )
                        select new BookingViewData
                        {
                            BookingId = b.BookingId,
                            UserId = b.UserId ?? 0,
                            TempId = b.TempId ?? "",
                            FirstName = cust.FirstName ?? "",
                            LastName = cust.LastName ?? "",
                            Gender = cust.Gender ?? "",
                            CustomerEmail = cust.EmailId ?? "",
                            CountryCode = cust.CountryCode ?? "",
                            CustomerCountry = _context.TP_CountryMaster
                                .Where(p => p.ID == (cust.CountryId ?? 0))
                                .Select(p => p.Name).FirstOrDefault() ?? "",
                            CustomerMobileNumber = cust.MobileNumber ?? "",
                            BookingStatus = b.BookingStatus ?? "",
                            IpAddress = b.IpAddress ?? "",
                            BookingTime = b.BookingTime == null ? "" : b.BookingTime.ToString(),
                            PaymentMethod = b.PaymentMethod ?? "",
                            PaymentId = b.PaymentId ?? "",
                            BookingRefId = b.BookingRefId ?? "",
                            BookingDetailsId = bd.BookingDetailsId,
                            ModuleType = bd.ModuleType ?? "",
                            ServiceId = bd.ServiceId,
                            ServiceName = bd.ServiceName ?? "",
                            OptionId = bd.OptionId,
                            OptionName = bd.OptionName ?? "",
                            OptionAdultPrice = bd.OptionAdultPrice,
                            OptionChildPrice = bd.OptionChildPrice,
                            FinalOptionAdultPrice = bd.FinalOptionAdultPrice,
                            FinalOptionChildPrice = bd.FinalOptionChildPrice,
                            FinalOptionPrice = bd.FinalOptionPrice,
                            FinalPrice = bd.FinalPrice,
                            NoOfAdult = bd.NoOfAdult,
                            NoOfChild = bd.NoOfChild,
                            TravelDate = bd.TravelDate.ToString("dd-MMM-yyyy"),
                            CreatedDate = bd.CreatedDate.ToString("dd-MMM-yyyy hh:mm:ss"),
                            CartId = bd.CartId,
                            Tax = bd.Tax,
                            Discount = bd.Discount,
                            BookingUrl = ""
                        };


            return query.ToList();
        }

        public ResponseModel ChangeBookingStatus(int bookingid, string status)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {

                var existing = _context.Bookings
                    .FirstOrDefault(p => p.BookingId == bookingid);

                if (existing == null)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Bookings not found";
                    return responseModel;
                }
                var existingdetails = _context.BookingDetails
                    .FirstOrDefault(p => p.BookingId == bookingid);

                if (existingdetails == null)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Booking Details not found";
                    return responseModel;
                }
                existing.BookingStatus = status;
                existingdetails.BookingStatus = status;

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Booking Status Updated successfully";
                }
                catch (Exception dbEx)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Database error: " + dbEx.Message;
                    return responseModel;
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Unexpected error: " + ex.Message;
            }

            return responseModel;
        }

        #region SEO Titles

        public ResponseModel AddOrUpdateSEOTitles(SEOTitle SEOTitles)
        {
            var response = new ResponseModel();
            try
            {
                SEOTitles.URL = SEOTitles.URL.Trim();
                SEOTitles.Title = SEOTitles.Title?.Trim();
                SEOTitles.Titleseo = SEOTitles.Titleseo?.Trim();
                SEOTitles.Description = SEOTitles.Description?.Trim();
                SEOTitles.MetaDescription = SEOTitles.MetaDescription?.Trim();
                SEOTitles.RedirectURL = SEOTitles.RedirectURL?.Trim();
                SEOTitles.Status = true;


                if (string.IsNullOrWhiteSpace(SEOTitles.URL) || !SEOTitles.URL.StartsWith("/"))
                {
                    response.Status = StatusEnums.error.ToString();
                    response.Message = "URL must start with '/'.";
                    return response;
                }

                if (!string.IsNullOrWhiteSpace(SEOTitles.RedirectURL) && !SEOTitles.RedirectURL.StartsWith("/"))
                {
                    response.Status = StatusEnums.error.ToString();
                    response.Message = "Redirect URL must start with '/'.";
                    return response;
                }


                //if (SEOTitles.ModuleType == 0)
                //{
                //    response.Status = StatusEnums.error.ToString();
                //    response.Message = "Please select a valid Module Type.";
                //    return response;
                //}

                bool isDuplicate = _context.SEOTitles.Any(p =>
                    p.URL == SEOTitles.URL &&
                    p.CountryOrigin == SEOTitles.CountryOrigin &&
                    //p.ModuleType == SEOTitles.ModuleType &&
                    p.PageId != SEOTitles.PageId &&
                    p.Status);

                if (isDuplicate)
                {
                    response.Status = StatusEnums.error.ToString();
                    response.Message = "This SEO URL already exists for the same Module Type and Country.";
                    return response;
                }

                
                if (SEOTitles.PageId == 0)
                {
                    SEOTitles.CreatedBy = GetCurrentUserId();
                    SEOTitles.CreatedOn = DateTime.Now;
                    SEOTitles.UpdatedBy = GetCurrentUserId();
                    SEOTitles.UpdatedOn = DateTime.Now;

                    _context.SEOTitles.Add(SEOTitles);
                    _context.SaveChanges();

                    response.Status = StatusEnums.success.ToString();
                    response.Message = "SEO Title created successfully.";
                }
                else
                {
                    var existing = _context.SEOTitles.FirstOrDefault(x => x.PageId == SEOTitles.PageId);
                    if (existing == null)
                    {
                        response.Status = StatusEnums.error.ToString();
                        response.Message = "SEO Title not found for update.";
                        return response;
                    }

                    existing.URL = SEOTitles.URL;
                    existing.Title = SEOTitles.Title;
                    existing.Titleseo = SEOTitles.Titleseo;
                    existing.Description = SEOTitles.Description;
                    existing.MetaDescription = SEOTitles.MetaDescription;
                    existing.RedirectURL = SEOTitles.RedirectURL;
                    existing.CountryOrigin = SEOTitles.CountryOrigin;
                    //existing.ModuleType = SEOTitles.ModuleType;

                    existing.UpdatedBy = GetCurrentUserId();
                    existing.UpdatedOn = DateTime.Now;

                    _context.SaveChanges();

                    response.Status = StatusEnums.success.ToString();
                    response.Message = "SEO Title updated successfully.";
                }
            }
            catch (Exception ex)
            {
                response.Status = StatusEnums.error.ToString();
                response.Message = "An error occurred while adding/updating the SEO Title: " + ex.Message;
            }
            return response;
        }
        public ResponseModel GetSEOTitles(int countryId, int moduleType, string title, string url)
        {
            var response = new ResponseModel();
            try
            {
                var query = _context.SEOTitles.AsQueryable();

                if (countryId != 0)
                    query = query.Where(x => x.CountryOrigin == countryId);

                //if (moduleType != 0)
                //    query = query.Where(x => x.ModuleType == moduleType);

                if (!string.IsNullOrEmpty(title))
                    query = query.Where(x => x.Title != null && x.Title.ToLower().Contains(title.ToLower()));

                if (!string.IsNullOrEmpty(url))
                    query = query.Where(x => x.URL != null && x.URL.ToLower()==url.ToLower());

                var list = query.Select(st => new SEOTitle_List
                {
                    PageId = st.PageId,
                    URL = st.URL,
                    Title = st.Title ?? "",
                    Titleseo = st.Titleseo ?? "",
                    RedirectURL = st.RedirectURL ?? "",
                    MetaDescription = st.MetaDescription ?? "",
                    Status = st.Status ? "Active" : "In-Active",
                    CountryOrigin = st.CountryOrigin,
                    //ModuleType = st.ModuleType
                }).ToList();

                response.Status = StatusEnums.success.ToString();
                response.Data = list;
                response.Message = "SEO Titles retrieved successfully.";
            }
            catch (Exception ex)
            {
                response.Status = StatusEnums.error.ToString();
                response.Message = "An error occurred while retrieving the SEO Titles: " + ex.Message;
            }

            return response;
        }

        public ResponseModel DeleteSEOTitles(int id)
        {
            var response = new ResponseModel();
            try
            {
                // Find the staycation type by its ID
                var SEOTitles = _context.SEOTitles.FirstOrDefault(st => st.PageId == id);
                if (SEOTitles == null)
                {
                    response.Status = StatusEnums.error.ToString();
                    response.Message = "SEO not found.";
                    return response;
                }
                SEOTitles.Status = false;

                _context.SaveChanges();

                response.Status = StatusEnums.success.ToString();
                response.Message = "SEO Title In-Active successfully.";
            }
            catch (Exception ex)
            {
                response.Status = StatusEnums.error.ToString();
                response.Message = "An error occurred while In-Active the SEO Title: " + ex.Message;
            }

            return response;
        }
        
        public ResponseModel UpdateSEOTitleStatus(int Id, bool NewStatus)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var seoTitle = _context.SEOTitles.Find(Id);
                if (seoTitle == null)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Title not found.";
                    return responseModel;
                }

                seoTitle.Status = NewStatus;
                seoTitle.UpdatedBy = GetCurrentUserId();
                seoTitle.UpdatedOn = DateTime.Now;

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Title status changed successfully.";
                }
                catch (Exception ex)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Database error: " + ex.Message;
                    // Consider logging: _logger.LogError(ex, "Error updating package status");
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Unexpected error: " + ex.Message;
            }

            return responseModel;
        }
        public ResponseModel GetSEOTitleById(int id)
        {
            var response = new ResponseModel();
            try
            {
                var facility = _context.SEOTitles.FirstOrDefault(f => f.PageId == id);
                if (facility == null)
                {
                    response.Status = StatusEnums.error.ToString();
                    response.Data = null;
                    response.Message = "SEO Title not found.";
                }
                else
                {
                    response.Status = StatusEnums.success.ToString();
                    response.Data = facility;
                    response.Message = "SEO Title retrieved successfully.";
                }
            }
            catch (Exception ex)
            {
                response.Status = StatusEnums.error.ToString();
                response.Data = null;
                response.Message = "Error retrieving Title: " + ex.Message;
            }
            return response;
        }


        public async Task<ResponseModel> GenerateAutoSitemapXML()
        {
            var response = new ResponseModel();
            try
            {
                foreach (var type in CountryEnumList)
                {
                    int countryEnumValue = int.Parse(type.Value);
                    string countryCode = (countryEnumValue == 1) ? "IN" : "UAE";
                    string countryPrefix = (countryEnumValue == 1) ? "/in" : "";
                    string now = DateTimeOffset.Now.ToString("yyyy-MM-ddTHH:mm:sszzz");

                    string FormatUrl(string url) => $"<url><loc>{url}</loc><lastmod>{now}</lastmod><priority>0.50</priority></url>";
                    
                    async Task UploadSitemapAsync(string fileName, IEnumerable<string> urls)
                    {
                        var sitemap = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\r\n" +
                                      "<urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\">\r\n" +
                                      string.Join("\r\n", urls) +
                                      "\r\n</urlset>";

                        //on local folder
                        // Validate path
                        if (string.IsNullOrEmpty(SitemapsPath) || !Directory.Exists(SitemapsPath))
                        {
                            throw new DirectoryNotFoundException("Project path may have changed or SitemapsPath is not available.");
                        }
                        string folderPath = Path.Combine(SitemapsPath, countryCode);
                        Directory.CreateDirectory(folderPath);
                        string filePath = Path.Combine(folderPath, fileName);

                        // Backup before overwrite
                        BackupSitemapFile(filePath, fileName, countryCode);

                        await System.IO.File.WriteAllTextAsync(filePath, sitemap, Encoding.UTF8);
                    }

                    async Task DeleteSitemapAsync(string fileName)
                    {
                        // Validate path
                        if (string.IsNullOrEmpty(SitemapsPath) || !Directory.Exists(SitemapsPath))
                        {
                            throw new DirectoryNotFoundException("Project path may have changed or SitemapsPath is not available.");
                        }

                        string folderPath = Path.Combine(SitemapsPath, countryCode);
                        string filePath = Path.Combine(folderPath, fileName);

                        if (System.IO.File.Exists(filePath))
                        {
                            // Backup before delete
                            BackupSitemapFile(filePath, fileName, countryCode);

                            await Task.Run(() => System.IO.File.Delete(filePath));
                        }
                    }


                    string FormatImageUrl(string url, List<string> imageUrls)
                    {
                        var imagesXml = string.Join("\n", imageUrls.Select(img =>
                            $"    <image:image>\n      <image:loc>{System.Security.SecurityElement.Escape(img)}</image:loc>\n    </image:image>"));

                        return $"  <url>\n    <loc>{System.Security.SecurityElement.Escape(url)}</loc>\n{imagesXml}\n  </url>";
                    }

                    async Task UploadSitemapImagesAsync(string fileName, IEnumerable<string> urls)
                    {
                        var sitemap = "<?xml version=\"1.0\" encoding=\"UTF-8\"?>\r\n" +
                          "<urlset xmlns=\"http://www.sitemaps.org/schemas/sitemap/0.9\"\r\n" +
                          "        xmlns:image=\"http://www.google.com/schemas/sitemap-image/1.1\">\r\n" +
                          string.Join("\r\n", urls) +
                          "\r\n</urlset>";

                        //on local folder
                        // Validate path
                        if (string.IsNullOrEmpty(SitemapsPath) || !Directory.Exists(SitemapsPath))
                        {
                            throw new DirectoryNotFoundException("Project path may have changed or SitemapsPath is not available.");
                        }
                        string folderPath = Path.Combine(SitemapsPath, countryCode);
                        Directory.CreateDirectory(folderPath);
                        string filePath = Path.Combine(folderPath, fileName);

                        // Backup before overwrite
                        BackupSitemapFile(filePath, fileName, countryCode);

                        await System.IO.File.WriteAllTextAsync(filePath, sitemap, Encoding.UTF8);
                    }

                    


                    //UAE only
                    if (countryEnumValue == 2)
                    {
                        //Activity
                        var activitySlugs = _activityDBContext.ActivitiesDetails.Where(a => a.StatusFlag).Select(a => a.Slug).ToList();
                        if (activitySlugs.Any())
                        {
                            var urls = activitySlugs.Select(slug => FormatUrl($"{SiteBaseUrl}/activity/{slug}"));
                            await UploadSitemapAsync("activity_sitemap.xml", urls);
                        }
                        else
                        {
                            await DeleteSitemapAsync("activity_sitemap.xml");
                        }


                        //Staycation
                        var staycationSlugs = _staycationDBContext.Staycations.Where(s => s.Status == true).Select(s => s.Slug).ToList();
                        if (staycationSlugs.Any())
                        {
                            var staycationUrls = staycationSlugs.Select(slug => FormatUrl($"{SiteBaseUrl}/staycations/{slug}"));
                            await UploadSitemapAsync("staycations_sitemap.xml", staycationUrls);
                        }
                        else
                        {
                            await DeleteSitemapAsync("staycations_sitemap.xml");
                        }


                        //Visa
                        var visaSlugs = _visaDBContext.VisaDetails.Where(v => v.StatusFlag).Select(v => v.Slug).ToList();
                        if (visaSlugs.Any())
                        {
                            var visaUrls = visaSlugs.Select(slug => FormatUrl($"{SiteBaseUrl}/visas/{slug}"));
                            await UploadSitemapAsync("visas_sitemap.xml", visaUrls);
                        }
                        else
                        {
                            await DeleteSitemapAsync("visas_sitemap.xml");
                        }

                    }

                    // Holiday
                    var holidaySlugs = _Holidaycontext.Package_Details.Where(a => a.StatusFlag && ((countryEnumValue == 1 && a.IsIndia) || (countryEnumValue == 2 && a.IsUAE))).Select(a => a.Slug).ToList();
                    if (holidaySlugs.Any())
                    {
                        var holidayUrls = holidaySlugs.Select(slug => FormatUrl($"{SiteBaseUrl}{countryPrefix}/holiday/{slug}"));
                        await UploadSitemapAsync("holiday_sitemap.xml", holidayUrls);
                    }
                    else
                    {
                        await DeleteSitemapAsync("holiday_sitemap.xml");
                    }

                    // Blog
                    var blogSlugs = _blogDBContext.BlogDetail.Where(b => b.StatusFlag && b.CountryEnum == countryEnumValue && b.IsPublished).Select(b => b.Slug).ToList();
                    if (blogSlugs.Any())
                    {
                        var blogUrls = blogSlugs.Select(slug => FormatUrl($"{SiteBaseUrl}{countryPrefix}/blog/{slug}"));
                        await UploadSitemapAsync("blog_sitemap.xml", blogUrls);
                    }
                    else
                    {
                        await DeleteSitemapAsync("blog_sitemap.xml");
                    }



                    //travel-guide_sitemap
                    var travelGuideSlugs = _blogDBContext.TravelGuide.Where(t => t.StatusFlag && t.IsPublished && t.CountryEnum == countryEnumValue).Select(t => t.Slug).ToList();
                    if (travelGuideSlugs.Any())
                    {
                        var travelGuideUrls = travelGuideSlugs.Select(slug => FormatUrl($"{SiteBaseUrl}{countryPrefix}/travel-guide/{slug}"));
                        await UploadSitemapAsync("travel-guide_sitemap.xml", travelGuideUrls);
                    }
                    else
                    {
                        await DeleteSitemapAsync("travel-guide_sitemap.xml");
                    }

                    //things-to-do_sitemap
                    var thingsToDoSlugs = _context.ThingsToDoPage.Where(t => t.StatusFlag && t.CountryEnum == countryEnumValue).Select(t => t.Slug).ToList();
                    if (thingsToDoSlugs.Any())
                    {
                        var thingsToDoUrls = thingsToDoSlugs.Select(slug => FormatUrl($"{SiteBaseUrl}{countryPrefix}/place/{slug}"));
                        await UploadSitemapAsync("things-to-do_sitemap.xml", thingsToDoUrls);
                    }
                    else
                    {
                        await DeleteSitemapAsync("things-to-do_sitemap.xml");
                    }



                    //coupon_sitemap.xml
                    var couponSlugs = _couponDBContext.Coupon.Where(t => t.IsActive == 1 && t.CountryEnum == countryEnumValue).Select(t => t.CouponSlug).ToList();
                    if (couponSlugs.Any())
                    {
                        var couponDoUrls = couponSlugs.Select(slug => FormatUrl($"{SiteBaseUrl}{countryPrefix}/coupons/{slug}"));
                        await UploadSitemapAsync("coupon_sitemap.xml", couponDoUrls);
                    }
                    else
                    {
                        await DeleteSitemapAsync("coupon_sitemap.xml");
                    }



                    //deals_sitemap.xml
                    var dealsSlugs = new List<string>();
                    dealsSlugs.Add("");
                    var dealCategoryPageId = _context.SeasonalDealPageCategory.AsNoTracking().Where(d => d.StatusFlag && d.CountryEnum == countryEnumValue).Select(d => d.Id).ToList();

                    dealsSlugs.AddRange(_context.SeasonalDealPageSubCategory.Where(s => s.StatusFlag && dealCategoryPageId.Contains(s.CategoryId)).Select(s => s.Slug));
                    var dealsUrls = dealsSlugs.Select(slug => FormatUrl($"{SiteBaseUrl}{countryPrefix}/deals/{slug}"));
                    await UploadSitemapAsync("deals_sitemap.xml", dealsUrls);



                    // CountryCityDynamicPage
                    var pageSlug = _context.CommonCountryCityDynamicPage.Where(c => c.StatusFlag && c.CountryEnum == countryEnumValue).Select(c => c.Slug).ToList();
                    if (pageSlug.Any())
                    {
                        var pageUrls = pageSlug.Select(slug => FormatUrl($"{SiteBaseUrl}{countryPrefix}/page/{slug}"));
                        await UploadSitemapAsync("Page_sitemap.xml", pageUrls);
                    }
                    else
                    {
                        await DeleteSitemapAsync("Page_sitemap.xml");
                    }


                    continue;

                    #region Images

                    //blog,
                    //holiday,
                    //staycation
                    //activity,
                    //coupon


                    var combinedImages = new List<(string Url, string ImageUrl)>();

                    #region Package Images
                    string ValidPrefix = "https://blueberrydatastorage.blob.core.windows.net";
                    var packages = _Holidaycontext.Package_Details.AsNoTracking().Where(p => p.StatusFlag && p.IsIndia).ToList();
                    var packageId = packages.Select(p => p.PackageId).ToList();
                    //var packagetypeid = packages.Select(p => p.TypeId).Distinct().ToList();
                    var cityId = _Holidaycontext.Package_CityMap.AsNoTracking().Where(i => i.StatusFlag && packageId.Contains(i.PackageId)).Select(i => i.CityId).Distinct().ToList();

                    var countryCityPageId = _Holidaycontext.CountryCityDynamicPage.AsNoTracking().Where(p => p.StatusFlag && p.CountryEnum == countryEnumValue).Select(p => p.Id).Distinct().ToList();

                    var Package_CityMaster_Images = _Holidaycontext.Package_CityMaster
                                            .Where(a => a.StatusFlag == true && !string.IsNullOrEmpty(a.ImageURL) && cityId.Contains(a.CityId))
                                            .Select(a => new
                                            {
                                                Url = $"{SiteBaseUrl}{countryPrefix}/holidays",
                                                ImageUrl = a.ImageURL.StartsWith(ValidPrefix, StringComparison.OrdinalIgnoreCase)
                                                            ? a.ImageURL
                                                            : ImgBaseUrl + a.ImageURL
                                            })
                                            .ToList();

                    //var Package_Type_Images = _Holidaycontext.Package_Type
                    //                        .Where(a => a.StatusFlag == true && !string.IsNullOrEmpty(a.Icon) && packagetypeid.Contains(a.PackageTypeId))
                    //                        .Select(a => new
                    //                        {
                    //                            Url = $"{SiteBaseUrl}{countryPrefix}/holidays",
                    //                            ImageUrl = ImgBaseUrl + a.Icon
                    //                        }).ToList();

                    var Package_Itinerary_Image = _Holidaycontext.Package_Itinerary_Image
                                            .Where(a => a.StatusFlag == true && !string.IsNullOrEmpty(a.ImagePath) && packageId.Contains(a.PackageId))
                                            .Select(a => new
                                            {
                                                Url = $"{SiteBaseUrl}{countryPrefix}/holidays",
                                                ImageUrl = ImgBaseUrl + a.ImagePath
                                            }).ToList();

                    var Package_ItineraryActivity_Image = _Holidaycontext.Package_ItineraryActivity_Image
                                            .Where(a => a.StatusFlag == true && !string.IsNullOrEmpty(a.ImagePath) && packageId.Contains(a.PackageId))
                                            .Select(a => new
                                            {
                                                Url = $"{SiteBaseUrl}{countryPrefix}/holidays",
                                                ImageUrl = ImgBaseUrl + a.ImagePath
                                            }).ToList();

                    var HolidayMaster_Image = _Holidaycontext.HolidayMaster
                                            .Where(a => a.Statusflag == true && a.ImageURL != null)
                                            .Select(a => new
                                            {
                                                Url = $"{SiteBaseUrl}{countryPrefix}/holidays",
                                                ImageUrl = ImgBaseUrl + a.ImageURL
                                            }).ToList();

                    var Package_Image = _Holidaycontext.Package_Image
                                                .Where(a => a.StatusFlag == true && !string.IsNullOrEmpty(a.ImagePath) && packageId.Contains(a.PackageId))
                                                .Select(a => new
                                                {
                                                    Url = $"{SiteBaseUrl}{countryPrefix}/holidays",
                                                    ImageUrl = ImgBaseUrl + a.ImagePath
                                                }).ToList();

                    var Package_Hotels_Image = _Holidaycontext.Package_Hotels_Image
                                            .Where(a => a.StatusFlag == true && !string.IsNullOrEmpty(a.ImagePath) && packageId.Contains(a.PackageId))
                                            .Select(a => new
                                            {
                                                Url = $"{SiteBaseUrl}{countryPrefix}/holidays",
                                                ImageUrl = ImgBaseUrl + a.ImagePath
                                            }).ToList();

                    var CountryCityDynamicPageBannerImages = _Holidaycontext.CountryCityDynamicPageBannerImages
                                            .Where(a => a.statusflag == true && !string.IsNullOrEmpty(a.imageURL) && countryCityPageId.Contains(a.PageId))
                                            .Select(a => new
                                            {
                                                Url = $"{SiteBaseUrl}{countryPrefix}",
                                                ImageUrl = ImgBaseUrl + a.imageURL
                                            }).ToList();

                    var PackageFeature_Image = _Holidaycontext.PackageFeature
                                            .Where(a => a.Status == true && !string.IsNullOrEmpty(a.Icon))
                                            .Select(a => new
                                            {
                                                Url = $"{SiteBaseUrl}{countryPrefix}/holidays",
                                                ImageUrl = ImgBaseUrl + a.Icon
                                            }).ToList();

                    #endregion Package Images

                    #region Blog Images

                    var blogs = _blogDBContext.BlogDetail.AsNoTracking().Where(b => b.StatusFlag && b.IsPublished && b.CountryEnum == countryEnumValue).ToList();
                    var blogsId = blogs.Select(b => b.BlogId).ToList();

                    var blogTagsID = blogs
                                        .Where(b => !string.IsNullOrWhiteSpace(b.BlogCategoryTags))
                                        .SelectMany(b => b.BlogCategoryTags.Split(',', StringSplitOptions.RemoveEmptyEntries))
                                        .Select(id => int.Parse(id.Trim())).Distinct().ToList();


                    var BlogCategoryMaster_Images = _blogDBContext.BlogCategoryMaster
                                        .AsNoTracking()
                                        .Where(a => a.StatusFlag && !string.IsNullOrWhiteSpace(a.BannerImagePath)).ToList()
                                        .Where(a =>
                                            !string.IsNullOrWhiteSpace(a.Tags) &&
                                            a.Tags.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                                  .Select(t => int.Parse(t.Trim()))
                                                  .Intersect(blogTagsID).Any()
                                        )
                                        .Select(a => new
                                        {
                                            Url = $"{SiteBaseUrl}{countryPrefix}/blogs",
                                            ImageUrl = ImgBaseUrl + a.BannerImagePath
                                        })
                                        .ToList();



                    var BlogDetailBannerImage = _blogDBContext.BlogDetail
                                        .Where(a => a.StatusFlag == true && !string.IsNullOrWhiteSpace(a.BannerImage) && blogsId.Contains(a.BlogId))
                                        .Select(a => new
                                        {
                                            Url = $"{SiteBaseUrl}{countryPrefix}/blogs",
                                            ImageUrl = ImgBaseUrl + a.BannerImage
                                        }).ToList();

                    var BlogDetailThumbnail = _blogDBContext.BlogDetail
                                        .Where(a => a.StatusFlag == true && !string.IsNullOrWhiteSpace(a.Thumbnail) && blogsId.Contains(a.BlogId))
                                        .Select(a => new
                                        {
                                            Url = $"{SiteBaseUrl}{countryPrefix}/blogs",
                                            ImageUrl = ImgBaseUrl + a.Thumbnail
                                        }).ToList();

                    var TravelGuide_BannerImage = _blogDBContext.TravelGuide
                                        .Where(a => a.StatusFlag == true && !string.IsNullOrWhiteSpace(a.BannerImage))
                                        .Select(a => new
                                        {
                                            Url = $"{SiteBaseUrl}{countryPrefix}/blogs",
                                            ImageUrl = ImgBaseUrl + a.BannerImage
                                        }).ToList();

                    var TravelGuide_ThumbnailImage = _blogDBContext.TravelGuide
                                       .Where(a => a.StatusFlag == true && !string.IsNullOrWhiteSpace(a.ThumbnailImage))
                                       .Select(a => new
                                       {
                                           Url = $"{SiteBaseUrl}{countryPrefix}/blogs",
                                           ImageUrl = ImgBaseUrl + a.ThumbnailImage
                                       }).ToList();

                    var TravelGuideDescList_Images = _blogDBContext.TravelGuideDescList
                                        .Where(a => a.StatusFlag == true && !string.IsNullOrWhiteSpace(a.ImagePath))
                                        .Select(a => new
                                        {
                                            Url = $"{SiteBaseUrl}{countryPrefix}/blogs",
                                            ImageUrl = ImgBaseUrl + a.ImagePath
                                        }).ToList();
                    #endregion Blog Images

                    #region Common Images

                    var BannerImageWeb = _context.BannerImage
                                        .Where(a => a.IsActive == true && !string.IsNullOrEmpty(a.BannerImageURL) && (int)a.CountryEnum == countryEnumValue)
                                        .Select(a => new
                                        {
                                            Url = $"{SiteBaseUrl}{countryPrefix}",
                                            ImageUrl = a.BannerMobileImageURL.StartsWith(ValidPrefix, StringComparison.OrdinalIgnoreCase)
                                                           ? a.BannerMobileImageURL
                                                           : ImgBaseUrl + a.BannerMobileImageURL
                                        }).ToList();

                    var BannerImageMob = _context.BannerImage
                                        .Where(a => a.IsActive == true && !string.IsNullOrEmpty(a.BannerMobileImageURL) && (int)a.CountryEnum == countryEnumValue)
                                        .Select(a => new
                                        {
                                            Url = $"{SiteBaseUrl}{countryPrefix}",
                                            ImageUrl = a.BannerMobileImageURL.StartsWith(ValidPrefix, StringComparison.OrdinalIgnoreCase)
                                                           ? a.BannerMobileImageURL
                                                           : ImgBaseUrl + a.BannerMobileImageURL
                                        }).ToList();

                    var Review_Image = _context.Review
                                        .AsNoTracking()
                                        .AsEnumerable() // Switch to client-side LINQ here
                                        .Where(a => a.ReviewImages != null && a.ReviewImages.Any())
                                        .SelectMany(a => a.ReviewImages!
                                            .Where(img => !string.IsNullOrWhiteSpace(img))
                                            .Select(img => new
                                            {
                                                Url = $"{SiteBaseUrl}{countryPrefix}",
                                                ImageUrl = img.StartsWith(ValidPrefix, StringComparison.OrdinalIgnoreCase)
                                                            ? img
                                                            : ImgBaseUrl + img
                                            }))
                                        .ToList();





                    var Deals_Image = _context.Deals
                                           .Where(a => a.StatusFlag == true && a.Type == "Image" && !string.IsNullOrEmpty(a.ImagePath) && a.countryEnum == countryEnumValue)
                                           .Select(a => new
                                           {
                                               Url = $"{SiteBaseUrl}{countryPrefix}",
                                               ImageUrl = ImgBaseUrl + a.ImagePath
                                           }).ToList();

                    var seasonalDealPageId = _context.SeasonalDealPage.AsNoTracking().Where(a => a.CountryEnum == countryEnumValue && a.IsExpire == false && a.StatusFlag).Select(a => a.Id).ToList();
                    var SeasonalDealPage_Image = _context.SeasonalDealPage
                                      .Where(a => !string.IsNullOrEmpty(a.PageThumbnal) && seasonalDealPageId.Contains(a.Id))
                                      .Select(a => new
                                      {
                                          Url = $"{SiteBaseUrl}{countryPrefix}",
                                          ImageUrl = ImgBaseUrl + a.PageThumbnal
                                      }).ToList();

                    var SeasonalDealPageBannerImage = _context.SeasonalDealPageBannerImage
                                      .Where(a => a.StatusFlag == true && !string.IsNullOrEmpty(a.BackgroundImage) && seasonalDealPageId.Contains(a.PageId))
                                      .Select(a => new
                                      {
                                          Url = $"{SiteBaseUrl}{countryPrefix}",
                                          ImageUrl = ImgBaseUrl + a.BackgroundImage
                                      }).ToList();
                    var thingsToDoPageId = _context.ThingsToDoPage.AsNoTracking().Where(a => a.CountryEnum == countryEnumValue && a.StatusFlag).Select(a => a.Id).ToList();

                    var ThingsToDoPage_Image = _context.ThingsToDoPage
                                     .Where(a => thingsToDoPageId.Contains(a.Id) && !string.IsNullOrEmpty(a.Thumbnail))
                                     .Select(a => new
                                     {
                                         Url = $"{SiteBaseUrl}{countryPrefix}",
                                         ImageUrl = ImgBaseUrl + a.Thumbnail
                                     }).ToList();

                    var ThingsToDoPageImages = _context.ThingsToDoPageImages
                                   .Where(a => a.StatusFlag == true && !string.IsNullOrEmpty(a.ImagePath) && thingsToDoPageId.Contains(a.ThingsToDoPageId))
                                   .Select(a => new
                                   {
                                       Url = $"{SiteBaseUrl}{countryPrefix}",
                                       ImageUrl = ImgBaseUrl + a.ImagePath
                                   }).ToList();

                    var topLandmarkIds = _context.ThingsToDoPageTopLandmarks.AsNoTracking().Where(a => a.StatusFlag && thingsToDoPageId.Contains(a.ThingsToDoPageId)).Select(a => a.Id).ToList();


                    var topLandmarkDataWithImages = _context.ThingsToDoPageTopLandmarkData
                        .Where(a => a.StatusFlag == true && !string.IsNullOrEmpty(a.ImagePath) && topLandmarkIds.Contains(a.TopLandmarkID))
                        .Select(a => new
                        {
                            Url = $"{SiteBaseUrl}{countryPrefix}",
                            ImageUrl = ImgBaseUrl + a.ImagePath
                        })
                        .ToList();

                    var exploreBeyondIds = _context.ThingsToDoPageExploreBeyond.AsNoTracking().Where(a => a.StatusFlag && thingsToDoPageId.Contains(a.ThingsToDoPageId)).Select(a => a.Id).ToList();
                    var exploreBeyondDataWithImages = _context.ThingsToDoPageExploreBeyondData
                        .Where(a => a.StatusFlag == true && !string.IsNullOrEmpty(a.ImagePath) && exploreBeyondIds.Contains(a.ExploreBeyondId))
                        .Select(a => new
                        {
                            Url = $"{SiteBaseUrl}{countryPrefix}",
                            ImageUrl = ImgBaseUrl + a.ImagePath
                        })
                        .ToList();


                    var SeasonalDealPageCategory_Image = _context.SeasonalDealPageCategory
                                     .Where(a => a.StatusFlag == true && !string.IsNullOrEmpty(a.BannerImage) && a.CountryEnum == countryEnumValue)
                                     .Select(a => new
                                     {
                                         Url = $"{SiteBaseUrl}{countryPrefix}",
                                         ImageUrl = ImgBaseUrl + a.BannerImage
                                     }).ToList();

                    #endregion Common Images

                    #region Coupon Images
                    var Coupon_Image = _couponDBContext.Coupon
                        .Where(a => a.IsActive == 1 && !string.IsNullOrEmpty(a.ImagePath) && a.CountryEnum == countryEnumValue)
                        .Select(a => new
                        {
                            Url = $"{SiteBaseUrl}{countryPrefix}",
                            ImageUrl = a.ImagePath.StartsWith(ValidPrefix, StringComparison.OrdinalIgnoreCase)
                                        ? a.ImagePath
                                        : ImgBaseUrl + a.ImagePath
                        })
                        .ToList();

                    var Coupon_ImageBanner = _couponDBContext.Coupon
                        .Where(a => a.IsActive == 1 && !string.IsNullOrEmpty(a.BannerImagePath) && a.CountryEnum == countryEnumValue)
                        .Select(a => new
                        {
                            Url = $"{SiteBaseUrl}{countryPrefix}",
                            ImageUrl = a.BannerImagePath.StartsWith(ValidPrefix, StringComparison.OrdinalIgnoreCase)
                                        ? a.BannerImagePath
                                        : ImgBaseUrl + a.BannerImagePath
                        })
                        .ToList();


                    #endregion Coupon Images

                    #region Staycation Images
                    if (countryEnumValue == 2)
                    {
                        var StaycationTypes_Images = _staycationDBContext.StaycationTypes
                                               .Where(a => a.Status == true && !string.IsNullOrEmpty(a.Icon))
                                               .Select(a => new
                                               {
                                                   Url = $"{SiteBaseUrl}{countryPrefix}/staycation",
                                                   ImageUrl = ImgBaseUrl + a.Icon
                                               }).ToList();

                        var StaycationFacilities_Images = _staycationDBContext.StaycationFacilities
                                               .Where(a => a.Status == true && !string.IsNullOrEmpty(a.Icon))
                                               .Select(a => new
                                               {
                                                   Url = $"{SiteBaseUrl}{countryPrefix}/staycation",
                                                   ImageUrl = ImgBaseUrl + a.Icon
                                               }).ToList(); ;
                        var StaycationFeature_Image = _staycationDBContext.StaycationFeature
                                               .Where(a => a.Status == true && !string.IsNullOrEmpty(a.Icon))
                                               .Select(a => new
                                               {
                                                   Url = $"{SiteBaseUrl}{countryPrefix}/staycation",
                                                   ImageUrl = ImgBaseUrl + a.Icon
                                               }).ToList();

                        var RoomFacilities_Image = _staycationDBContext.RoomFacilities
                                              .Where(a => a.Status == true && !string.IsNullOrEmpty(a.Icon))
                                               .Select(a => new
                                               {
                                                   Url = $"{SiteBaseUrl}{countryPrefix}/staycation",
                                                   ImageUrl = ImgBaseUrl + a.Icon
                                               }).ToList();
                        var StaycationsIds = _staycationDBContext.Staycations.AsNoTracking().Where(a => a.Status == true).Select(a => a.StaycationId).ToList();
                        var Staycation_Image = _staycationDBContext.Staycation_Image
                                              .Where(a => a.StatusFlag == true && StaycationsIds.Contains(a.StaycationId) && !string.IsNullOrEmpty(a.ImagePath))
                                              .Select(a => new
                                              {
                                                  Url = $"{SiteBaseUrl}{countryPrefix}/staycation",
                                                  ImageUrl = ImgBaseUrl + a.ImagePath
                                              }).ToList();

                        var Staycation_PropertyImage = _staycationDBContext.Staycation_PropertyImage
                                             .Where(a => a.StatusFlag == true && StaycationsIds.Contains(a.StaycationId) && !string.IsNullOrEmpty(a.ImagePath))
                                              .Select(a => new
                                              {
                                                  Url = $"{SiteBaseUrl}{countryPrefix}/staycation",
                                                  ImageUrl = ImgBaseUrl + a.ImagePath
                                              }).ToList();


                        var StaycationFacilities_Image = _staycationDBContext.StaycationFacilities
                                             .Where(a => a.Status == true && string.IsNullOrEmpty(a.Icon))
                                             .Select(a => new
                                             {
                                                 Url = $"{SiteBaseUrl}{countryPrefix}/staycation",
                                                 ImageUrl = ImgBaseUrl + a.Icon
                                             }).ToList();

                        var Staycation_CityMaster_Image = _staycationDBContext.Staycation_CityMaster
                                             .Where(a => a.StatusFlag == true && !string.IsNullOrEmpty(a.ImageURL))
                                             .Select(a => new
                                             {
                                                 Url = $"{SiteBaseUrl}{countryPrefix}/staycation",
                                                 ImageUrl = ImgBaseUrl + a.ImageURL
                                             }).ToList();

                        var Staycation_Room_Image = _staycationDBContext.Staycation_Room_Image
                                             .Where(a => a.Status == true && !string.IsNullOrEmpty(a.ImagePath))
                                             .Select(a => new
                                             {
                                                 Url = $"{SiteBaseUrl}{countryPrefix}/staycation",
                                                 ImageUrl = ImgBaseUrl + a.ImagePath
                                             }).ToList();
                        var StaycationCountryCityDynamicPageBannerImages = _staycationDBContext.StaycationCountryCityDynamicPageBannerImages
                                             .Where(a => a.statusflag == true && !string.IsNullOrEmpty(a.imageURL))
                                             .Select(a => new
                                             {
                                                 Url = $"{SiteBaseUrl}{countryPrefix}/staycation",
                                                 ImageUrl = ImgBaseUrl + a.imageURL
                                             }).ToList();

                        combinedImages.AddRange(StaycationTypes_Images.Select(i => (i.Url, i.ImageUrl)));
                        combinedImages.AddRange(StaycationFacilities_Images.Select(i => (i.Url, i.ImageUrl)));
                        combinedImages.AddRange(StaycationFeature_Image.Select(i => (i.Url, i.ImageUrl)));
                        combinedImages.AddRange(RoomFacilities_Image.Select(i => (i.Url, i.ImageUrl)));
                        combinedImages.AddRange(Staycation_Image.Select(i => (i.Url, i.ImageUrl)));
                        combinedImages.AddRange(Staycation_PropertyImage.Select(i => (i.Url, i.ImageUrl)));
                        combinedImages.AddRange(Staycation_CityMaster_Image.Select(i => (i.Url, i.ImageUrl)));
                        combinedImages.AddRange(Staycation_Room_Image.Select(i => (i.Url, i.ImageUrl)));
                        combinedImages.AddRange(StaycationCountryCityDynamicPageBannerImages.Select(i => (i.Url, i.ImageUrl)));

                    }
                    #endregion

                    #region Activity Images

                    if (countryEnumValue == 2)
                    {
                        var ActivitiesType_Images = _activityDBContext.ActivitiesType
                                           .Where(a => a.StatusFlag == true && !string.IsNullOrEmpty(a.ImagePath))
                                           .Select(a => new
                                           {
                                               Url = $"{SiteBaseUrl}{countryPrefix}/activities",
                                               ImageUrl = ImgBaseUrl + a.ImagePath
                                           }).ToList();

                        var ActivitiesCancellationPolicy_Images = _activityDBContext.ActivitiesCancellationPolicy
                                               .Where(a => a.StatusFlag == true && !string.IsNullOrEmpty(a.ImagePath))
                                               .Select(a => new
                                               {
                                                   Url = $"{SiteBaseUrl}{countryPrefix}/activities",
                                                   ImageUrl = ImgBaseUrl + a.ImagePath
                                               }).ToList();


                        var ActivitiesIncludesType_Image = _activityDBContext.ActivitiesIncludesType
                                               .Where(a => a.StatusFlag == true && !string.IsNullOrEmpty(a.IncludesImagePath))
                                               .Select(a => new
                                               {
                                                   Url = $"{SiteBaseUrl}{countryPrefix}/activities",
                                                   ImageUrl = ImgBaseUrl + a.IncludesImagePath
                                               }).ToList();

                        var ActivitiesImages = _activityDBContext.ActivitiesImages
                                              .Where(a => a.StatusFlag == true && !string.IsNullOrEmpty(a.ImagePath))
                                               .Select(a => new
                                               {
                                                   Url = $"{SiteBaseUrl}{countryPrefix}/activities",
                                                   ImageUrl = ImgBaseUrl + a.ImagePath
                                               }).ToList();

                        // Activity
                        combinedImages.AddRange(ActivitiesType_Images.Select(i => (i.Url, i.ImageUrl)));
                        combinedImages.AddRange(ActivitiesCancellationPolicy_Images.Select(i => (i.Url, i.ImageUrl)));
                        combinedImages.AddRange(ActivitiesIncludesType_Image.Select(i => (i.Url, i.ImageUrl)));
                        combinedImages.AddRange(ActivitiesImages.Select(i => (i.Url, i.ImageUrl)));
                    }

                    #endregion

                    #region Visa Images
                    if (countryEnumValue == 2)
                    {
                        var Visa_image = _visaDBContext.Visa_image
                                        .Where(a => a.IsActive == true && !string.IsNullOrEmpty(a.imagepath))
                                        .Select(a => new
                                        {
                                            Url = $"{SiteBaseUrl}{countryPrefix}/visa",
                                            ImageUrl = ImgBaseUrl + a.imagepath
                                        }).ToList();
                        var VisaFacilities_image = _visaDBContext.VisaFacilities
                                            .Where(a => a.Status == true && !string.IsNullOrEmpty(a.Icon))
                                            .Select(a => new
                                            {
                                                Url = $"{SiteBaseUrl}{countryPrefix}/visa",
                                                ImageUrl = ImgBaseUrl + a.Icon
                                            }).ToList();
                        var VisaBanners_image = _visaDBContext.VisaBanners
                                            .Where(a => a.StatusFlag == true && !string.IsNullOrEmpty(a.ImagePath))
                                            .Select(a => new
                                            {
                                                Url = $"{SiteBaseUrl}{countryPrefix}/visa",
                                                ImageUrl = ImgBaseUrl + a.ImagePath
                                            }).ToList();
                        // Visa
                        combinedImages.AddRange(Visa_image.Select(i => (i.Url, i.ImageUrl)));
                        combinedImages.AddRange(VisaFacilities_image.Select(i => (i.Url, i.ImageUrl)));
                        combinedImages.AddRange(VisaBanners_image.Select(i => (i.Url, i.ImageUrl)));
                    }

                    #endregion


                    // Combine all image collections
                    combinedImages.AddRange(Package_CityMaster_Images.Select(i => (i.Url, i.ImageUrl)));
                    //combinedImages.AddRange(Package_Type_Images.Select(i => (i.Url, i.ImageUrl)));
                    combinedImages.AddRange(Package_Itinerary_Image.Select(i => (i.Url, i.ImageUrl)));
                    combinedImages.AddRange(Package_ItineraryActivity_Image.Select(i => (i.Url, i.ImageUrl)));
                    combinedImages.AddRange(HolidayMaster_Image.Select(i => (i.Url, i.ImageUrl)));
                    combinedImages.AddRange(Package_Image.Select(i => (i.Url, i.ImageUrl)));
                    combinedImages.AddRange(Package_Hotels_Image.Select(i => (i.Url, i.ImageUrl)));
                    combinedImages.AddRange(CountryCityDynamicPageBannerImages.Select(i => (i.Url, i.ImageUrl)));
                    combinedImages.AddRange(PackageFeature_Image.Select(i => (i.Url, i.ImageUrl)));

                    combinedImages.AddRange(BlogCategoryMaster_Images.Select(i => (i.Url, i.ImageUrl)));
                    combinedImages.AddRange(BlogDetailBannerImage.Select(i => (i.Url, i.ImageUrl)));
                    combinedImages.AddRange(BlogDetailThumbnail.Select(i => (i.Url, i.ImageUrl)));
                    combinedImages.AddRange(TravelGuide_ThumbnailImage.Select(i => (i.Url, i.ImageUrl)));
                    combinedImages.AddRange(TravelGuide_BannerImage.Select(i => (i.Url, i.ImageUrl)));
                    combinedImages.AddRange(TravelGuideDescList_Images.Select(i => (i.Url, i.ImageUrl)));

                    combinedImages.AddRange(BannerImageWeb.Select(i => (i.Url, i.ImageUrl)));
                    combinedImages.AddRange(BannerImageMob.Select(i => (i.Url, i.ImageUrl)));
                    combinedImages.AddRange(Review_Image.Select(i => (i.Url, i.ImageUrl)));
                    combinedImages.AddRange(Deals_Image.Select(i => (i.Url, i.ImageUrl)));
                    combinedImages.AddRange(SeasonalDealPage_Image.Select(i => (i.Url, i.ImageUrl)));
                    combinedImages.AddRange(SeasonalDealPageBannerImage.Select(i => (i.Url, i.ImageUrl)));
                    combinedImages.AddRange(ThingsToDoPageImages.Select(i => (i.Url, i.ImageUrl)));
                    combinedImages.AddRange(topLandmarkDataWithImages.Select(i => (i.Url, i.ImageUrl)));
                    combinedImages.AddRange(exploreBeyondDataWithImages.Select(i => (i.Url, i.ImageUrl)));
                    combinedImages.AddRange(ThingsToDoPage_Image.Select(i => (i.Url, i.ImageUrl)));
                    combinedImages.AddRange(SeasonalDealPageCategory_Image.Select(i => (i.Url, i.ImageUrl)));
                    combinedImages.AddRange(Coupon_Image.Select(i => (i.Url, i.ImageUrl)));
                    combinedImages.AddRange(Coupon_ImageBanner.Select(i => (i.Url, i.ImageUrl)));



                    // Group by URL
                    var groupedImageMap = combinedImages.GroupBy(i => i.Url)
                        .ToDictionary(
                            g => g.Key,
                            g => g.Select(x => x.ImageUrl).Distinct().ToList()
                        );

                    // Convert to XML entries
                    var sitemapEntries = groupedImageMap.Select(entry => FormatImageUrl(entry.Key, entry.Value)).ToList();

                    // Upload to blob
                    await UploadSitemapImagesAsync("Image_sitemap.xml", sitemapEntries);

                    #endregion Images


                }

                response.Status = StatusEnums.success.ToString();
                response.Message = "Sitemaps generated successfully.";
                return response;
            }
            catch (Exception ex)
            {
                response.Status = StatusEnums.error.ToString();
                response.Message = $"Error: {ex.Message}";
                return response;
            }

        }


        private void BackupSitemapFile(string filePath, string fileName, string countryCode)
        {
            if (System.IO.File.Exists(filePath))
            {
                string backupDirectory = Path.Combine(SitemapsBackUpPath, "BackUp_Sitemap", countryCode);
                Directory.CreateDirectory(backupDirectory);

                string backupFileName = DateTime.Now.ToString("yyyyMMdd-HHmmss-ffff") + "-" + fileName;
                string backupPath = Path.Combine(backupDirectory, backupFileName);

                System.IO.File.Copy(filePath, backupPath, overwrite: true);
            }
        }



        #endregion SEO Titles
    }
}
