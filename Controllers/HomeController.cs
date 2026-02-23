using ClosedXML.Excel;
using DocumentFormat.OpenXml.InkML;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis.Options;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using Newtonsoft.Json;
using NHBackendMigration.Constant;
using NHBackendMigration.Interface;
using NHBackendMigration.Migrations;
using NHBackendMigration.Models;
using NHBackendMigration.Repository;
using NHBackendMigration.Services;
using NHBackendMigration.ViewModel;
using NuGet.Protocol.Core.Types;
using System;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.IO;
using System.IO.Packaging;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using static NHBackendMigration.Models.VisaService;

namespace NHBackendMigration.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly CommonDbContext _Dbcontext;
        public readonly IHttpContextAccessor _contextAccessor;
        private readonly IHomeRepository _repository;
        private readonly HolidayDbContext _holidayDbcontext;
        private readonly ActivitiesDbContext _ActivitiesDbContext;
        private readonly VisaDBContext _VisadbContext;
        private readonly StaycationDBContext _staycationDBContext;
        private readonly BlogDbContext _blogDBContext;
        private readonly CouponDbContext _couponDBContext;
        public List<SelectListItem> CountryEnumList;
        private readonly BlobStorageService _blobStorageService;
        private readonly string ImgBaseUrl = "https://blueberry.azureedge.net/";
        private readonly string SiteBaseUrl = "https://www.nextholidays.com";
        //private readonly string SitemapsPath = "C:\\New_Nextholidays\\SiteMap";
        //private readonly string SitemapsBackUpPath = "C:\\New_Nextholidays";
        private readonly string SitemapsBackUpPath = "E:\\nhMigration\\NextHolidaySiteMapXML";
        private readonly string SitemapsPath = "E:\\nhMigration\\NextHolidaySiteMapXML\\SiteMap";
        private readonly string _folderName = "nhmigration";

        public List<SelectListItem> SEOModuleEnumList;
        public HomeController(ILogger<HomeController> logger, IHttpContextAccessor contextAccessor, CommonDbContext context, IHomeRepository repository, HolidayDbContext holidayDbcontext, ActivitiesDbContext activitiesDbContext, VisaDBContext visadbContext, StaycationDBContext staycationDBContext, BlogDbContext _blogContext, CouponDbContext couponDBContext, BlobStorageService blobStorageService)
        {
            _logger = logger;
            _contextAccessor = contextAccessor;
            _Dbcontext = context;
            _repository = repository;
            _holidayDbcontext = holidayDbcontext;
            _ActivitiesDbContext = activitiesDbContext;
            _VisadbContext = visadbContext;
            _staycationDBContext = staycationDBContext;
            _blogDBContext = _blogContext;
            _couponDBContext = couponDBContext;
            _blobStorageService = blobStorageService;
            CountryEnumList = Enum.GetValues(typeof(CountryOriginEnum))
                              .Cast<CountryOriginEnum>()
                              .Select(e => new SelectListItem
                              {
                                  Value = ((int)e).ToString(),
                                  Text = e.ToString()
                              })
                              .ToList();
            SEOModuleEnumList = Enum.GetValues(typeof(SEOModuleEnum))
                              .Cast<SEOModuleEnum>()
                              .Select(e => new SelectListItem
                              {
                                  Value = ((int)e).ToString(),
                                  Text = e.ToString()
                              })
                              .ToList();
        }
        public ActionResult Index()
        {
            return View();
        }

        public List<TP_CountryMaster> GetCountryList()
        {
            return Commonbase.GetCountry();
        }
        public List<TP_CityMaster> GetCityList(int CountryId)
        {
            return Commonbase.GetCity(CountryId);
        }

        #region Home Pages Setup
        public IActionResult HomePage()
        {
            //var PageList = _Dbcontext.CountryCityDynamicPage
            //    .Select(c => new CountryCityDynamicPage
            //    {
            //        Id = c.Id,
            //        Name = c.Name ?? "",
            //    })
            //    .ToList();

            //ViewBag.PageList = PageList;

            var MediaTypeEnum = Enum.GetValues(typeof(MediaTypeEnum)).Cast<MediaTypeEnum>()
                      .Select(e => new SelectListItem
                      {
                          Value = ((int)e).ToString(),
                          Text = e.ToString()
                      }).ToList();
            ViewBag.MediaTypeEnum = MediaTypeEnum;

            ViewBag.CountryEnum = CountryEnumList;
            return View();
        }

        [HttpGet]
        public IActionResult GetTopBannerByPageId(int CountryEnum)
        {
            var dtoList = _repository.GetTopBannerByPageId(CountryEnum);
            return Json(new ResponseModel
            {
                Status = StatusEnums.success.ToString(),
                Data = dtoList,
                Message = dtoList.Count == 0 ? "No banner found" : "banner List found"
            });
        }

        [HttpPost]
        public async Task<IActionResult> SaveTopBannerList(string dtoList,
        [FromServices] BlobStorageService _blobStorageService)
        {
            try
            {
                const long maxFileSize = 200 * 1024;
                var banners = JsonConvert.DeserializeObject<List<HomePageTopBannerDTO>>(dtoList);

                if (banners == null || banners.Count == 0)
                {
                    return Json(new ResponseModel
                    {
                        Status = StatusEnums.error.ToString(),
                        Message = "Invalid payload received."
                    });
                }

                List<HomePageTopBannerDTO> entityList = new();
                int index = 1;

                foreach (var dto in banners)
                {
                    HomePageTopBannerDTO entity;

                    var webFile = Request.Form.Files[$"WebImageFile_{index}"];
                    var mobileFile = Request.Form.Files[$"MobileImageFile_{index}"];


                    // GET OLD IF UPDATE
                    if (dto.Id > 0)
                    {
                        entity = _repository.GetTopBannerByBannerId(dto.Id);
                        if (entity == null)
                        {
                            return Json(new ResponseModel
                            {
                                Status = StatusEnums.error.ToString(),
                                Message = "Banner data not found: " + dto.Id
                            });
                        }
                    }
                    else
                    {
                        if (webFile == null && mobileFile == null && dto.MediaType == 1)
                        {
                            index++;
                            continue;
                        }
                        entity = new HomePageTopBannerDTO { CountryEnum = dto.CountryEnum};
                    }

                    if (webFile != null && dto.MediaType == 1)
                    {
                        if (!webFile.ContentType.StartsWith("image/"))
                        {
                            return Json(new ResponseModel
                            {
                                Status = StatusEnums.error.ToString(),
                                Message = "Invalid file type. Only image files are allowed: " + dto.Id
                            });

                        }
                        if (webFile.Length > maxFileSize)
                        {
                            return Json(new ResponseModel
                            {
                                Status = StatusEnums.error.ToString(),
                                Message = "File size too large. Max allowed size is 200 KB: " + dto.Id
                            });
                        }
                        entity.WebImageUrl = await UploadBannerImage(webFile, entity.WebImageUrl, _blobStorageService, dto.CountryEnum);
                    }
                    if (mobileFile != null && dto.MediaType == 1)
                    {
                        if (!mobileFile.ContentType.StartsWith("image/"))
                        {
                            return Json(new ResponseModel
                            {
                                Status = StatusEnums.error.ToString(),
                                Message = "Invalid file type. Only image files are allowed: " + dto.Id
                            });
                        }
                        if (mobileFile.Length > maxFileSize)
                        {
                            return Json(new ResponseModel
                            {
                                Status = StatusEnums.error.ToString(),
                                Message = "File size too large. Max allowed size is 200 KB: " + dto.Id
                            });
                        }
                        entity.MobileImageUrl = await UploadBannerImage(mobileFile, entity.MobileImageUrl, _blobStorageService, dto.CountryEnum);
                    }


                    entity.MediaType = dto.MediaType;
                    if (dto.MediaType == 1)
                    {
                        entity.WebAltTag = dto.WebAltTag;
                        entity.MobileAltTag = dto.MobileAltTag;
                        entity.VideoIframe = "";
                        entity.MobileVideoIframe = "";
                        entity.CountryEnum = dto.CountryEnum;
                    }
                    else // VIDEO MODE
                    {
                        entity.VideoIframe = dto.VideoIframe;
                        entity.MobileVideoIframe = dto.MobileVideoIframe;
                        entity.WebImageUrl = "";
                        entity.MobileImageUrl = "";
                        entity.WebAltTag = "";
                        entity.MobileAltTag = "";
                        entity.CountryEnum = dto.CountryEnum;
                    }

                    entityList.Add(entity);
                    index++;
                }

                // CALL REPOSITORY
                var response = _repository.SaveTopBannerList(entityList);

                return Json(response);
            }
            catch (Exception ex)
            {
                return Json(new ResponseModel { Status = StatusEnums.error.ToString(), Message = ex.Message });
            }
        }
        private async Task<string> UploadBannerImage(IFormFile newFile,
        string existingPath, BlobStorageService blob, int CountryEnum)
        {
            if (newFile == null || newFile.Length == 0)
                return existingPath;

            string fileName = _folderName + $"/HomePage/Banner/{CountryEnum}_{Guid.NewGuid()}{Path.GetExtension(newFile.FileName)}";

            using var stream = newFile.OpenReadStream();
            await blob.UploadFileAsync(stream, fileName, newFile.ContentType);

            return $"https://blueberry.azureedge.net/{fileName}";
        }


        [HttpGet]
        public IActionResult GetHomePageHeading(int CountryEnum)
        {
            var exists = _Dbcontext.HomePageHeding.Where(x => x.StatusFlag && x.CountryEnum == CountryEnum).FirstOrDefault();
            return Ok(exists);
        }
        [HttpPost]
        public JsonResult HomePageHeading(HomePageHeding model)
        {
            return Json(_repository.HomePageHeading(model));
        }
		[HttpGet]
		public IActionResult GetHomePageBannerImage(int CountryEnum)
		{
			var banners = _Dbcontext.HomePageBannerImage
				.Where(x => x.StatusFlag && x.CountryEnum == CountryEnum)
				.Select(x => new
				{
					x.Id,
					x.Title,
					ImagePath = string.IsNullOrEmpty(x.ImagePath) ? "" : "https://blueberry.azureedge.net/" + x.ImagePath,
					MobileImagePath = string.IsNullOrEmpty(x.MobileImagePath) ? "" : "https://blueberry.azureedge.net/" + x.MobileImagePath,
					x.StatusFlag,
					x.RedirectUrl
				})
				.ToList();

			return Ok(banners);
		}
		[HttpPost]
		public IActionResult DeleteBanner(int id)
		{
			var banner = _Dbcontext.HomePageBannerImage.FirstOrDefault(x => x.Id == id);

			if (banner == null)
			{
				return Json(new { status = "error", message = "Banner not found" });
			}

			// Soft delete — keep history
			banner.StatusFlag = false;
			banner.UpdatedOn = DateTime.Now;

			_Dbcontext.SaveChanges();

			return Json(new { status = "success", message = "Banner deleted successfully" });
		}

		[HttpPost]
        public async Task<JsonResult> HomePageBannerImage(IFormFile Image, IFormFile MobileImagePath, HomePageBannerImage model, [FromServices] BlobStorageService _blobStorageService)
        {
            // Handle file upload
            if (Image != null)
            {
                if (!Image.ContentType.StartsWith("image/"))
                {
                    return Json(new { status = 0, message = "Invalid file type. Only images are allowed." });
                }

                var file = Image;
                if (file != null && file.Length > 0)
                {
                    string fileName = Path.Combine(_folderName + "/HolidayHomePageBannerImages", Guid.NewGuid().ToString() + Path.GetExtension(file.FileName)).Replace("\\", "/");

                    using var stream = file.OpenReadStream();
                    await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);
                    model.ImagePath =  fileName;
                }
            }

            if (MobileImagePath != null)
            {
                if (!MobileImagePath.ContentType.StartsWith("image/"))
                {
                    return Json(new { status = 0, message = "Invalid file type. Only images are allowed." });
                }

                var file = MobileImagePath;
                if (file != null && file.Length > 0)
                {
                    string fileName = Path.Combine(_folderName + "/HolidayHomePageBannerImages", Guid.NewGuid().ToString() + Path.GetExtension(file.FileName)).Replace("\\", "/");

                    using var stream = file.OpenReadStream();
                    await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);
                    model.MobileImagePath =  fileName;
                }
            }


            return Json(_repository.HomePageBannerImage(model));
        }
        [HttpGet]
        public ResponseModel GetSelectedModulesForPackage()
        {
            ResponseModel rm = new();
            try
            {
                var result = _holidayDbcontext.Package_Details.Where(x => x.StatusFlag)
                .Select(c => new CountryCityDynamicPage
                {
                    Id = c.PackageId,
                    Name = c.PackageName
                    + (c.IsIndia ? " (IN)" : "")
                    + (c.IsUAE ? " (UAE)" : "")
                })
                .ToList();

                rm.Data = result;

                rm.Status = StatusEnums.success.ToString();
            }
            catch (Exception ex)
            {
                rm.Message = ex.Message;
                rm.Status = StatusEnums.error.ToString();
            }
            return rm;
        }
        [HttpGet]
        public IActionResult GetHomePageDiscoverPackages(int CountryEnum)
        {
            var exists = _Dbcontext.HomePageDiscoverPackages.Where(x => x.StatusFlag && x.CountryEnum == CountryEnum).FirstOrDefault();
            return Ok(exists);
        }
        [HttpPost]
        public JsonResult HomePageDiscoverPackages(HomePageDiscoverPackages model)
        {
            return Json(_repository.HomePageDiscoverPackages(model));
        }
        public ResponseModel GetSelectedModulesForActivity()
        {
            ResponseModel rm = new();
            try
            {
                var result = _ActivitiesDbContext.ActivitiesDetails.Where(x => x.StatusFlag == true)
                .Select(c => new ActivitiesCountryCityDynamicPage
                {
                    Id = c.ActivityId,
                    Name = c.ActivityName ?? "",
                })
                .ToList();

                rm.Data = result;

                rm.Status = StatusEnums.success.ToString();
            }
            catch (Exception ex)
            {
                rm.Message = ex.Message;
                rm.Status = StatusEnums.error.ToString();
            }
            return rm;
        }
        [HttpGet]
        public IActionResult GetHomePageActivities(int CountryEnum)
        {
            var exists = _Dbcontext.HomePageActivities.Where(x => x.StatusFlag && x.CountryEnum == CountryEnum).FirstOrDefault();
            return Ok(exists);
        }
        [HttpPost]
        public JsonResult HomePageActivities(HomePageActivities model)
        {
            return Json(_repository.HomePageActivities(model));
        }
        public ResponseModel GetSelectedModulesForVisa()
        {
            ResponseModel rm = new();
            try
            {
                var result = _VisadbContext.VisaDetails.Where(x => x.StatusFlag == true)
                .Select(c => new ActivitiesCountryCityDynamicPage
                {
                    Id = c.VisaId,
                    Name = c.VisaName ?? "",
                })
                .ToList();

                rm.Data = result;

                rm.Status = StatusEnums.success.ToString();
            }
            catch (Exception ex)
            {
                rm.Message = ex.Message;
                rm.Status = StatusEnums.error.ToString();
            }
            return rm;
        }
        [HttpGet]
        public IActionResult GetHomePageVisaAssistance(int CountryEnum)
        {
            var exists = _Dbcontext.HomePageVisaAssistance.Where(x => x.StatusFlag && x.CountryEnum == CountryEnum).FirstOrDefault();
            return Ok(exists);
        }
        [HttpPost]
        public JsonResult HomePageVisaAssistance(HomePageVisaAssistance model)
        {
            return Json(_repository.HomePageVisaAssistance(model));
        }
        public ResponseModel GetSelectedModulesForStaycationsCityBreaks()
        {
            ResponseModel rm = new();
            try
            {
                var result = _staycationDBContext.Staycation_CityMaster.Where(x => x.StatusFlag == true)
                .Select(c => new ActivitiesCountryCityDynamicPage
                {
                    Id = c.CityId,
                    Name = c.CityName ?? "",
                })
                .ToList();

                rm.Data = result;

                rm.Status = StatusEnums.success.ToString();
            }
            catch (Exception ex)
            {
                rm.Message = ex.Message;
                rm.Status = StatusEnums.error.ToString();
            }
            return rm;
        }
        [HttpGet]
        public IActionResult GetHomePageStaycationsCityBreaks(int CountryEnum)
        {
            var exists = _Dbcontext.HomePageStaycationsCityBreaks.Where(x => x.StatusFlag && x.CountryEnum == CountryEnum).FirstOrDefault();
            return Ok(exists);
        }
        [HttpPost]
        public JsonResult HomePageStaycationsCityBreaks(HomePageStaycationsCityBreaks model)
        {
            return Json(_repository.HomePageStaycationsCityBreaks(model));
        }
        

        public ResponseModel GetSelectedModulesForTopFeaturedDestinations(int countryEnum, int destinationType)
        {
            ResponseModel rm = new();
            try
            {
                // Step 1: Get the country ID
                int targetCountryId = countryEnum switch
                {
                    1 => 101, // India
                    2 => 229, // UAE
                    _ => 0
                };

                if (targetCountryId == 0)
                {
                    rm.Status = StatusEnums.success.ToString();
                    rm.Data = new List<ActivitiesCountryCityDynamicPage>();
                    return rm;
                }

                // Step 2: Get PackageIds based on countryEnum
                var filteredPackageIds = _holidayDbcontext.Package_Details
                    .Where(p =>
                        (countryEnum == 1 && p.IsIndia) ||
                        (countryEnum == 2 && p.IsUAE))
                    .Select(p => p.PackageId)
                    .ToList();

                if (!filteredPackageIds.Any())
                {
                    rm.Status = StatusEnums.success.ToString();
                    rm.Data = new List<ActivitiesCountryCityDynamicPage>();
                    return rm;
                }

                // Step 3: Get valid city IDs from city map for filtered packages
                var validCityIds = _holidayDbcontext.Package_CityMap
                    .Where(p => p.StatusFlag && filteredPackageIds.Contains(p.PackageId))
                    .Select(p => p.CityId)
                    .Distinct()
                    .ToList();

                if (!validCityIds.Any())
                {
                    rm.Status = StatusEnums.success.ToString();
                    rm.Data = new List<ActivitiesCountryCityDynamicPage>();
                    return rm;
                }

                // Step 4: Get cities from Package_CityMaster based on country/destination type
                IQueryable<Package_CityMaster> query = _holidayDbcontext.Package_CityMaster
                    .Where(c => c.StatusFlag && validCityIds.Contains(c.CityId));

                //if (destinationType == (int)DestinationType.Domestic)
                //{
                //    query = query.Where(c => c.CountryId == targetCountryId);
                //}
                //else if (destinationType == (int)DestinationType.International)
                //{
                //    query = query.Where(c => c.CountryId != targetCountryId);
                //}

                //for India
                if (countryEnum != 2)
                {
                    if (destinationType == (int)DestinationType.Domestic)
                    {
                        query = query.Where(c => c.CountryId == targetCountryId);
                    }
                    else if (destinationType == (int)DestinationType.International)
                    {
                        query = query.Where(c => c.CountryId != targetCountryId);
                    }
                }

                // Step 5: Project to response DTO
                var result = query
                    .Select(c => new ActivitiesCountryCityDynamicPage
                    {
                        Id = c.CityId,
                        Name = c.CityName ?? ""
                    })
                    .ToList();

                rm.Status = StatusEnums.success.ToString();
                rm.Data = result;
            }
            catch (Exception ex)
            {
                rm.Status = StatusEnums.error.ToString();
                rm.Message = ex.Message;
            }

            return rm;
        }


        [HttpGet]
        public IActionResult GetHomePageTopFeaturedDestinations(int destinationtype, int CountryEnum)
        {
            if (destinationtype == 0)
            {
                var exists = _Dbcontext.HomePageTopFeaturedDestinations.Where(x => x.StatusFlag && x.CountryEnum == CountryEnum).FirstOrDefault();
                return Ok(exists);
            }
            else
            {
                var exists = _Dbcontext.HomePageTopFeaturedDestinations.Where(x => x.StatusFlag && x.DestinationType == destinationtype && x.CountryEnum == CountryEnum).FirstOrDefault();
                return Ok(exists);
            }
        }

        [HttpGet]
        public IActionResult GetHomePageTopFeaturedDestinationsCountry(int Destinationtype, int CountryEnum)
        {
            return Json(_repository.CountryListNew(Destinationtype, CountryEnum));
        }

        [HttpGet]
        public IActionResult GetHolidaysCountryData(string Prefix,int CountryEnum)
        {
            return Json(_repository.GetHolidaysCountryData(Prefix, CountryEnum));
        }

        [HttpPost]
        public JsonResult HomePageTopFeaturedDestinations(HomePageTopFeaturedDestinations model)
        {
            return Json(_repository.HomePageTopFeaturedDestinations(model));
        }
        #endregion


        public ActionResult BookingList()
        {
            return View();
        }

        public async Task<IActionResult> GetBookings(int datetype, DateTime fromdate, DateTime todate, string refno, string serviceName, int pageSize, int page)
        {

            var data = await _repository.GetBookings(datetype, fromdate, todate, refno, serviceName, pageSize, page);

            var pagedResult = data
                .OrderByDescending(b => b.BookingId)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            return Json(new { items = pagedResult, totalCount = data.Count() });
        }
        [HttpPost]
        public JsonResult ChangeBookingStatus(int bookingid, string status)
        {
            return Json(_repository.ChangeBookingStatus(bookingid, status));
        }
        [HttpPost]
        public IActionResult ExportBookingsToExcel(int DateType, DateTime FromDate, DateTime ToDate)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Bookings");
                List<BookingViewData> data = _repository.GetBookings(DateType, FromDate, ToDate, "", "", 10000000, 1).Result;
                // Add headers
                worksheet.Cell(1, 1).Value = "Booking Ref";
                worksheet.Cell(1, 2).Value = "Customer";
                worksheet.Cell(1, 3).Value = "Email";
                worksheet.Cell(1, 4).Value = "Customer Phone";
                worksheet.Cell(1, 5).Value = "Customer Country";
                worksheet.Cell(1, 6).Value = "Payment Method";
                worksheet.Cell(1, 7).Value = "Payment Reference";
                worksheet.Cell(1, 8).Value = "Type";
                worksheet.Cell(1, 9).Value = "Service Name";
                worksheet.Cell(1, 10).Value = "Booking Status";
                worksheet.Cell(1, 11).Value = "Travel Details";
                worksheet.Cell(1, 12).Value = "Adult";
                worksheet.Cell(1, 13).Value = "Child";
                worksheet.Cell(1, 14).Value = "OptionName";
                worksheet.Cell(1, 15).Value = "Total Cost";
                worksheet.Cell(1, 16).Value = "Discount";
                worksheet.Cell(1, 17).Value = "Total Selling";
                worksheet.Cell(1, 18).Value = "Booking Time";

                // Add data
                for (int i = 0; i < data.Count; i++)
                {
                    var item = data[i];
                    worksheet.Cell(i + 2, 1).Value = item.BookingRefId;
                    worksheet.Cell(i + 2, 2).Value = $"{item.FirstName} {item.LastName}";
                    worksheet.Cell(i + 2, 3).Value = item.CustomerEmail;
                    worksheet.Cell(i + 2, 4).Value = item.CountryCode + " " + item.CustomerMobileNumber;
                    worksheet.Cell(i + 2, 5).Value = item.CustomerCountry;
                    worksheet.Cell(i + 2, 6).Value = item.PaymentMethod;
                    worksheet.Cell(i + 2, 7).Value = item.PaymentId;
                    worksheet.Cell(i + 2, 8).Value = item.ModuleType;
                    worksheet.Cell(i + 2, 9).Value = item.ServiceName;
                    worksheet.Cell(i + 2, 10).Value = item.BookingStatus;
                    worksheet.Cell(i + 2, 11).Value = item.TravelDate;
                    worksheet.Cell(i + 2, 12).Value = item.NoOfAdult;
                    worksheet.Cell(i + 2, 13).Value = item.NoOfChild;
                    worksheet.Cell(i + 2, 14).Value = item.OptionName;
                    worksheet.Cell(i + 2, 15).Value = item.FinalOptionPrice;
                    worksheet.Cell(i + 2, 16).Value = item.Discount;
                    worksheet.Cell(i + 2, 17).Value = item.FinalPrice;
                    worksheet.Cell(i + 2, 18).Value = item.BookingTime;
                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    stream.Position = 0;
                    return File(stream.ToArray(),
                                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                "Bookings.xlsx");
                }
            }
        }

        #region  SEO Titles
        public IActionResult SEOTitles()
        {
            ViewBag.SEOModuleEnumList = SEOModuleEnumList;
            ViewBag.CountryEnum = CountryEnumList;
            return View();
        }

        [HttpGet]
        public JsonResult GetSEOTitles(int countryId = 0, int moduleType = 0, string title = "", string url = "")
        {
            var result = _repository.GetSEOTitles(countryId, moduleType, title, url);
            var list = result.Data as List<SEOTitle_List>;
            return Json(list);
        }
        //[HttpPost]
        //public async Task<IActionResult> SaveSEOTitles(StaycationFacility model)
        //{
        //    return Json(new { status = 0, message = "No files selected." });
        //    //return Json(_repository.AddOrUpdateSEOTitles(model));
        //}

        [HttpPost]
        public JsonResult SaveSEOTitles(SEOTitle model)
        {
            return Json(_repository.AddOrUpdateSEOTitles(model));
        }
        [HttpPost]
        public JsonResult UpdateSEOTitleStatus(int Id, bool NewStatus)
        {
            var response = _repository.UpdateSEOTitleStatus(Id, NewStatus);
            return Json(response);
        }
        [HttpGet]
        public IActionResult GetSEOTitleById(int id)
        {
            ResponseModel response = _repository.GetSEOTitleById(id);
            return Ok(response);
        }
        #endregion SEO Titles

        #region SitMap Editor
        public IActionResult Editor()
        {
            ViewBag.CountryEnum = CountryEnumList;
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GenerateAutoSitemapXML()
        {
            var responce = await _repository.GenerateAutoSitemapXML();
            return Json(responce.Status + " " + responce.Message);
        }

        [HttpPost]
        public async Task<IActionResult> GetSitemapXMLFileData(EditorEnt data)
        {
            ResponseModel res = new ResponseModel();
            EditorEnt editorEnt = data;
            string fileName = data.FileType;
            string countryCode = data.Country == 1 ? "IN" : "UAE";

            if (string.IsNullOrWhiteSpace(SitemapsPath) || !Directory.Exists(SitemapsPath))
            {
                res.Status = "error";
                res.Message = "Project path may have changed or SitemapsPath is not available.";
                return Json(res);
            }

            // Assuming the local folder path is same as in Upload method
            string folderPath = Path.Combine(SitemapsPath, countryCode);
            string filePath = Path.Combine(folderPath, fileName);

            if (!System.IO.File.Exists(filePath))
            {
                res.Status = "error";
                res.Message = "File path not found.";
                return Json(res);
            }

            try
            {
                string fileContents = await System.IO.File.ReadAllTextAsync(filePath);

                if (!string.IsNullOrWhiteSpace(fileContents))
                {
                    data.Content = fileContents;
                    res.Status = "success";
                    res.Message = "File content fetched from local storage.";
                    res.Data = data;
                }
                else
                {
                    res.Status = "success";
                    res.Message = "File is empty.";
                    res.Data = data;
                }
            }
            catch (Exception ex)
            {
                res.Status = "error";
                res.Message = $"Error reading file: {ex.Message}";
                res.Data = data;
            }

            return Json(res);
        }

        [HttpPost]
        public async Task<IActionResult> SaveSitemapXMLEditorData(EditorEnt data)
        {
            ResponseModel res = new ResponseModel();

            try
            {
                string countryCode = data.Country == 1 ? "IN" : "UAE";

                if (string.IsNullOrWhiteSpace(SitemapsPath) || !Directory.Exists(SitemapsPath))
                {
                    res.Status = "error";
                    res.Message = "Project path may have changed or SitemapsPath is not available.";
                    return Json(res);
                }

                string fileName = data.FileType;
                string folderPath = Path.Combine(SitemapsPath, countryCode);
                string filePath = Path.Combine(folderPath, fileName);

                string backupDirectory = Path.Combine(SitemapsBackUpPath, "BackUp_Sitemap", countryCode);
                Directory.CreateDirectory(backupDirectory);
                if (System.IO.File.Exists(filePath))
                {
                    string backupFileName = DateTime.Now.ToString("yyyyMMdd-HHmmss-ffff") + "-" + fileName;
                    string backupPath = Path.Combine(backupDirectory, backupFileName);
                    System.IO.File.Copy(filePath, backupPath, overwrite: true);
                }

                Directory.CreateDirectory(folderPath);
                await System.IO.File.WriteAllTextAsync(filePath, data.Content, Encoding.UTF8);

                res.Status = "success";
                res.Message = "File saved successfully.";
            }
            catch (Exception ex)
            {
                res.Status = "error";
                res.Message = $"Error saving file: {ex.Message}";
            }

            return Json(res);
        }
        

        #endregion SitMap Editor

        #region FirebasePushNotification

        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> SendNotification(NotificationRequest model)
        {
            var firebaseService = new FirebasePushService();
            var result = await firebaseService.SendPushNotificationAsync(
                model.FcmToken, model.Title, model.Body
            );

            return Ok(result);
        }


        #endregion FirebasePushNotification

    }
}
