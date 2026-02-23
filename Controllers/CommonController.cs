using DocumentFormat.OpenXml.InkML;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using NHBackendAPIMigration.Services;
using NHBackendMigration.Constant;
using NHBackendMigration.Interface;
using NHBackendMigration.Migrations;
using NHBackendMigration.Migrations.ActivitiesDb;
using NHBackendMigration.Migrations.CouponDb;
using NHBackendMigration.Models;
using NHBackendMigration.Repository;
using NHBackendMigration.Services;
using NHBackendMigration.ViewModel;
using NuGet.Protocol.Core.Types;
using System.Diagnostics;
using System.Dynamic;
using System.Linq;
using System.Reflection;
using static NHBackendMigration.Models.VisaService;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NHBackendMigration.Controllers
{
    public class CommonController : Controller
    {
        private readonly string _folderName1 = "nhmigration/Common";
        private readonly ImageUploadService _imageUploadService;
        private readonly ICommonRepository commonRepository;
        public readonly IHttpContextAccessor _contextAccessor;
        public List<SelectListItem> CountryEnumList;
        private readonly HolidayDbContext _Dbcontext;
        private readonly ActivitiesDbContext _activityDBContext;
        private readonly StaycationDBContext _staycationDBContext;
        private readonly VisaDBContext _visaDBContext;
        private readonly HotelDbContext _hotelDBcontext;
        private readonly CommonDbContext _commonDBContext;
        private readonly BlogDbContext _blogDBContext;
        private readonly string _folderName = "nhmigration";
        private readonly BlobStorageService _blobService;

        public CommonController(ICommonRepository common, CommonDbContext _context, IHttpContextAccessor contextAccessor, HolidayDbContext context,
            ActivitiesDbContext _activityContext, StaycationDBContext _staycationContext, VisaDBContext _visaContext, ImageUploadService imageUploadService,
            BlogDbContext blogDBContext, HotelDbContext hoteldbcontext, BlobStorageService blobService)
        {
            this.commonRepository = common;
            _Dbcontext = context;
            _activityDBContext = _activityContext;
            _staycationDBContext = _staycationContext;
            _visaDBContext = _visaContext;
            _commonDBContext = _context;
            _contextAccessor = contextAccessor;
            _imageUploadService = imageUploadService;
            _hotelDBcontext = hoteldbcontext;
            CountryEnumList = Enum.GetValues(typeof(CountryOriginEnum))
                              .Cast<CountryOriginEnum>()
                              .Select(e => new SelectListItem
                              {
                                  Value = ((int)e).ToString(),
                                  Text = e.ToString()
                              })
                              .ToList();
            _blogDBContext = blogDBContext;
            _blobService = blobService;
        }

        [HttpGet]
        public async Task<IActionResult> GetBannerImages()
        {
            var bannerImages = await commonRepository.GetAllBannerImages(); // This now includes all IsActive states
            return View(bannerImages); // Pass to view
        }

        // GET: Add or Edit Banner Image form
        [HttpGet]
        public async Task<IActionResult> AddBannerImage(int? id)
        {
            ViewBag.BannerTypes = Enum.GetValues(typeof(BannerType))
                                .Cast<BannerType>()
                                .Select(e => new SelectListItem
                                {
                                    Value = ((int)e).ToString(),
                                    Text = e.ToString()
                                })
                                .ToList();

            ViewBag.CountryEnum = CountryEnumList; // Assuming you have this

            if (id == null) // Add case
            {
                return View(new BannerImage());
            }
            else // Edit case
            {
                var bannerImage = await commonRepository.GetBannerImagesById(id);
                if (bannerImage == null)
                {
                    return NotFound();
                }
                return View(bannerImage);
            }
        }

       

        [HttpPost]
        public async Task<IActionResult> AddBannerImage([FromServices] BlobStorageService _blobStorageService)
        {
            var bannerImage = new BannerImage();

            // Retrieve form values
            var form = Request.Form;
            bannerImage.BannerImageId = Convert.ToInt32(form["BannerImageId"]);
            bannerImage.BannerType = Enum.TryParse(form["BannerType"], out BannerType bannerType) ? bannerType : BannerType.Default;
            bannerImage.CountryEnum = Enum.TryParse(form["CountryEnum"], out CountryOriginEnum CountryEnum) ? CountryEnum : CountryOriginEnum.UAE;
            bannerImage.RedirectionURL = form["RedirectionURL"];
            bannerImage.IsActive = Convert.ToBoolean(form["IsActive"]);

            var empId = _contextAccessor?.HttpContext?.Session.GetString("EmployeeId");
            if (bannerImage.BannerImageId == 0)
                bannerImage.CreatedBy = Convert.ToInt32(empId);
            else
                bannerImage.UpdatedBy = Convert.ToInt32(empId);

            // Handle file upload
            //var file = Request.Form.Files.FirstOrDefault();
            //if (file != null && file.Length > 0)
            //{
            //    string fileName = Path.Combine("BannerImages", Guid.NewGuid().ToString() + Path.GetExtension(file.FileName)).Replace("\\", "/");

            //    using var stream = file.OpenReadStream();
            //    bannerImage.BannerImageURL = await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);
            //}

            // Handle Banner Image File
            var bannerImageFile = Request.Form.Files["BannerImageFile"];
            if (bannerImageFile != null && bannerImageFile.Length > 0)
            {
                string desktopFileName = Path.Combine("BannerImages", Guid.NewGuid().ToString() + Path.GetExtension(bannerImageFile.FileName)).Replace("\\", "/");
                using var stream = bannerImageFile.OpenReadStream();
                bannerImage.BannerImageURL = await _blobStorageService.UploadFileAsync(stream, desktopFileName, bannerImageFile.ContentType);
            }

            // Handle Mobile Banner Image File
            var bannerMobileImageFile = Request.Form.Files["BannerMobileImageFile"];
            if (bannerMobileImageFile != null && bannerMobileImageFile.Length > 0)
            {
                string mobileFileName = Path.Combine("BannerImages", Guid.NewGuid().ToString() + Path.GetExtension(bannerMobileImageFile.FileName)).Replace("\\", "/");
                using var stream = bannerMobileImageFile.OpenReadStream();
                bannerImage.BannerMobileImageURL = await _blobStorageService.UploadFileAsync(stream, mobileFileName, bannerMobileImageFile.ContentType);
            }



            // Save in the database using repository
            ResponseModel model = await commonRepository.AddOrUpdateBannerImage(bannerImage, _blobStorageService, bannerImage.BannerImageId == 0);

            if (model.Status == StatusEnums.success.ToString())
            {
                return RedirectToAction("GetBannerImages");
            }

            ViewBag.BannerTypes = Enum.GetValues(typeof(BannerType))
                                      .Cast<BannerType>()
                                      .Select(e => new SelectListItem
                                      {
                                          Value = ((int)e).ToString(),
                                          Text = e.ToString()
                                      })
                                      .ToList();
            ViewBag.CountryEnum = CountryEnumList;

            return View(bannerImage);
        }

        public async Task<IActionResult> ReviewList(int countryEnum = 0, int moduleType = 0, string serviceSlug = "", int status=0)
        {
            var reviews = await commonRepository.ReviewList();

            if (countryEnum != 0)
                reviews = reviews.Where(r => (int)r.CountryEnum == countryEnum).ToList();

            if (moduleType != 0)
                reviews = reviews.Where(r => (int)r.ReviewSectionType == moduleType).ToList();
            if (!string.IsNullOrEmpty(serviceSlug))
            {
                // Get matching service slugs
                var matchingSlugs = await commonRepository.GetServiceSlugsAsync(serviceSlug, moduleType, countryEnum);

                if (matchingSlugs != null && matchingSlugs.Any())
                {
                    var slugValues = matchingSlugs.Select(s => s.Id).ToList();
                    reviews = reviews.Where(r => r.ServiceId != null && slugValues.Contains(r.ServiceId)).ToList();
                }
                else
                {
                    // No matching service slug, return empty list
                    reviews = new List<Review>();
                }
            }

            if(status==1)
            {
                reviews = reviews.Where(r => r.StatusFlag == true).ToList();
            }
            else if (status == 2)
            {
                reviews = reviews.Where(r => r.StatusFlag == false).ToList();
            }
            else if (status == 3)
            {
                reviews = reviews.Where(r => r.IsPublish == true).ToList();
            }
            else if (status == 4)
            {
                reviews = reviews.Where(r => r.IsPublish == false).ToList();
            }

            // Pass current filters to ViewBag so UI can keep selected values
            ViewBag.SelectedCountry = countryEnum;
            ViewBag.SelectedModule = moduleType;
            ViewBag.SelectedServiceSlug = serviceSlug;
            ViewBag.TotalCount = reviews.Count();
            ViewBag.Status = status;
            // Fill dropdowns
            ViewBag.CountryEnum = CountryEnumList; // your method for country list
            ViewBag.ReviewSectionModule = Enum.GetValues(typeof(ReviewSectionModule)).Cast<ReviewSectionModule>()
                             .Select(e => new SelectListItem
                             {
                                 Value = ((int)e).ToString(),
                                 Text = e.ToString()
                             }).ToList();

            return View(reviews);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateReviewStatus(int reviewId)
        {
            var empIdString = _contextAccessor?.HttpContext?.Session.GetString("EmployeeId");
            int empId = 0;

            if (!string.IsNullOrEmpty(empIdString))
            {
                int.TryParse(empIdString, out empId);
            }
            await commonRepository.UpdateReviewStatus(reviewId, (int)empId);
            return RedirectToAction("ReviewList");
        }

        public async Task<IActionResult> CreateOrEditReview(int id = 0)
        {
            ViewBag.ReviewSectionModule = Enum.GetValues(typeof(ReviewSectionModule)).Cast<ReviewSectionModule>()
                             .Select(e => new SelectListItem
                             {
                                 Value = ((int)e).ToString(),
                                 Text = e.ToString()
                             }).ToList();
            ViewBag.CountryEnum = CountryEnumList;

            if (id == 0)
            {

                return View(new ReviewDTO());
            }
            else
            {
                // Edit Mode
                var review = await commonRepository.GETByIdReview(id);
                if (review == null)
                {
                    return View(new ReviewDTO());
                }

                return View(review);
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateOrEditReview(int id, ReviewDTO review, List<IFormFile> files, IFormFile userImage, string ExistingUserImageUrl, [FromForm] List<string> ExistingReviewimageImageUrl, [FromServices] BlobStorageService _blobStorageService)
        {

            ViewBag.ReviewSectionModule = Enum.GetValues(typeof(ReviewSectionModule))
                             .Cast<ReviewSectionModule>()
                             .Select(e => new SelectListItem
                             {
                                 Value = ((int)e).ToString(),
                                 Text = e.ToString()
                             })
                             .ToList();
           
            ViewBag.CountryEnum = CountryEnumList;
            if (review == null)
            {
                TempData["SuccessMessageR"] = "The review data could not be found. Please verify and try again."; ;
                return View(review);
            }

            review.ReviewedOn = DateTime.Now;
            var empId = _contextAccessor?.HttpContext?.Session.GetString("EmployeeId");
            if (review.ReviewId == 0)
                review.CreatedBy = Convert.ToInt32(empId);
            else
                review.UpdatedBy = Convert.ToInt32(empId);

            review.ReviewSectionType = (ReviewSectionModule)(int)review.ReviewSectionType;



            // Initialize ReviewImages list
            review.ReviewImages = ExistingReviewimageImageUrl ?? new List<string>();

            // Upload new files
            if (files?.Count > 0)
            {
                foreach (var file in files)
                {
                    var folderName = _folderName+"/ReviewImages";
                    var fileName = Path.Combine(folderName, Path.GetRandomFileName() + Path.GetExtension(file.FileName))
                        .Replace("\\", "/");

                    using var stream = file.OpenReadStream();
                    var fileUrl = await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);
                    review.ReviewImages.Add("https://blueberry.azureedge.net/" + fileName);
                }
            }

            // Upload/retain user profile image
            if (userImage != null && userImage.Length > 0)
            {
                var folderName = _folderName +"/ReviewImages";
                var fileName = Path.Combine(folderName, Path.GetRandomFileName() + Path.GetExtension(userImage.FileName))
                    .Replace("\\", "/");

                using var stream = userImage.OpenReadStream();
                var fileUrl = await _blobStorageService.UploadFileAsync(stream, fileName, userImage.ContentType);
                review.UserImageUrl = "https://blueberry.azureedge.net/" + fileName;
            }
            else if (!string.IsNullOrEmpty(ExistingUserImageUrl))
            {
                review.UserImageUrl = ExistingUserImageUrl;
            }
            else
            {
                review.UserImageUrl = "";
            }


            bool anySuccess = false;
            var errorMessages = new List<string>();
            var notFoundSlugs = new List<string>();
            if (!string.IsNullOrEmpty(review.ServiceSlug))
            {
                var slugList = review.ServiceSlug
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(slug => slug.Trim())
                    .Where(slug => !string.IsNullOrEmpty(slug))
                    .ToList();

                foreach (var slug in slugList)
                {
                    var data = await commonRepository.GetServiceSlugsIdAsync(slug, (int)review.ReviewSectionType, (int)review.CountryEnum);

                    if (data != null)
                    {
                        review.ServiceId = data.Id;
                        var res = await commonRepository.AddorEditReview(review);

                        if (res.Status == "success")
                        {
                            anySuccess = true;
                        }
                        else
                        {
                            errorMessages.Add($"Slug '{slug}': {res.Message}");
                        }
                    }
                    else
                    {
                        notFoundSlugs.Add(slug);
                    }
                }
            }
            else
            {
                review.ServiceId = 0;
                var res = await commonRepository.AddorEditReview(review);
                if (res.Status == "success")
                {
                    anySuccess = true;
                }
                else
                {
                    errorMessages.Add($"{res.Message}");
                }
            }

            
            var finalMessages = new List<string>();
            if (anySuccess)
                finalMessages.Add("Review(s) saved successfully.");

            if (notFoundSlugs.Any())
                finalMessages.Add($"{notFoundSlugs.Count} slug(s) not found or Inactive: {string.Join(", ", notFoundSlugs)}.");

            if (errorMessages.Any())
                finalMessages.Add($"{errorMessages.Count} review(s) failed: {string.Join("; ", errorMessages)}.");

            TempData["SuccessMessageR"] = string.Join(" || ", finalMessages);


            if (anySuccess)
                return RedirectToAction("ReviewList");
            else
                return View(review);

        }

        public async Task<IActionResult> MissionstatementtList()
        {
            var missions = await commonRepository.MissionstatementtList();

            return View(missions);

        }

        public async Task<IActionResult> CreateOrEditMissionStatement(int id = 0)
        {
            ViewBag.ReviewSectionModule = Enum.GetValues(typeof(ReviewSectionModule))
                             .Cast<ReviewSectionModule>()
                             .Select(e => new SelectListItem
                             {
                                 Value = ((int)e).ToString(),
                                 Text = e.ToString()
                             })
                             .ToList();
            ViewBag.CountryEnum = CountryEnumList;
            if (id == 0)
            {

                return View(new MissionStatement());
            }

            // Edit Mode
            var mission = await commonRepository.GETByIdmissionstatement(id);
            if (mission == null) return NotFound();

            return View(mission);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateOrEditMissionStatement(int id, MissionStatement mission)
        {
            if (ModelState.IsValid)
            {
                var empId = _contextAccessor?.HttpContext?.Session.GetString("EmployeeId");
                if (mission.Id == 0)
                    mission.CreatedBy = Convert.ToInt32(empId);
                else
                    mission.UpdatedBy = Convert.ToInt32(empId);

                await commonRepository.CreateOrEditMissionStatement(mission);
                return RedirectToAction("MissionstatementtList");
            }
            ViewBag.CountryEnum = CountryEnumList;
            ViewBag.ReviewSectionModule = Enum.GetValues(typeof(ReviewSectionModule))
                             .Cast<ReviewSectionModule>()
                             .Select(e => new SelectListItem
                             {
                                 Value = ((int)e).ToString(),
                                 Text = e.ToString()
                             })
                             .ToList();
            return View(mission);
        }

        //Deals Module Starts
        public IActionResult Deals()
        {
            GetDealsData();
            ViewBag.CountryEnum = CountryEnumList;
            return View();
        }
        [HttpGet]
        public IActionResult GetDealsData()
        {
            try
            {
                var deals = _commonDBContext.Deals
            .Where(x => x.StatusFlag == true)
            .Include(d => d.ListFAQ.Where(f => f.StatusFlag == true))
            .OrderBy(d => d.Id)
            .ToList();

                return Json(new
                {
                    success = true,
                    data = deals.Select(d => new
                    {
                        d.Id,
                        d.PageName,
                        countryName = (d.countryEnum == 1 ? CountryOriginEnum.India.ToString() : (d.countryEnum == 2 ? CountryOriginEnum.UAE.ToString() : "")) ?? "",
                        d.countryEnum,
                        d.Type,
                        d.PageSlug,
                        ExpirationDate = d.ExpirationDate.ToString("yyyy-MM-dd"),
                        ListFAQ = d.ListFAQ.Select(f => new
                        {
                            f.Id,
                            f.Question,
                            f.Answer,
                            f.StatusFlag,
                            f.DealsId
                        }),
                        d.ImagePath,
                        d.ImageText,
                        d.ImageUrl,
                        d.AlternateText,
                        d.HeadingDetail,
                        d.HeadingText
                    })
                });
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }
        public ResponseModel SearchModuleData(string module)
        {
            return commonRepository.SearchModuleData(module);
        }
        [HttpPost]
        public ResponseModel AddEditDeal([FromForm] int Id,
    [FromForm] string PageName,
    [FromForm] string Type,
    [FromForm] int CountryEnum,
    [FromForm] string ExpirationDate,
    [FromForm] string PageSlug)
        {
            return commonRepository.AddEditDeal(Id, PageName, Type, ExpirationDate, PageSlug, CountryEnum);
        }
        [HttpPost]
        public ResponseModel AddEditDealDetails([FromForm] string Type,
            [FromForm] bool StatusFlag,
            [FromForm] string SelectedIds,
            [FromForm] int MappingPageId,
            [FromForm] int Id)
        {
            return commonRepository.AddEditDealDetails(Type, StatusFlag, SelectedIds, MappingPageId, Id);
        }
        [HttpPost]
        public ResponseModel SaveDeal([FromForm] Deals deal, [FromForm] string listFAQ = null)
        {
            return commonRepository.SaveDeal(deal, listFAQ);
        }
        [HttpPost]
        public async Task<IActionResult> UploadImage(IFormFile file, [FromServices] BlobStorageService _blobStorageService)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (file == null || file.Length == 0)
                {
                    responseModel.Message = "No file uploaded";
                    responseModel.Status = StatusEnums.error.ToString();
                    return Json(responseModel);
                }
                const long maxFileSize = 200 * 1024;
                if (!file.ContentType.StartsWith("image/"))
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Invalid file type. Only images are allowed.";
                    return Json(responseModel);
                }
                if (file.Length > maxFileSize)
                {
                    responseModel.Status = StatusEnums.error.ToString(); responseModel.Message = "File size exceeds 200 KB limit.";
                    return Json(responseModel);
                }

                string fileName = Path.Combine(_folderName, "Deals", Path.GetRandomFileName() + Path.GetExtension(file.FileName))
                                  .Replace("\\", "/");

                using var stream = file.OpenReadStream();
                var fileUrl = await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Data = fileName;
            }
            catch (Exception ex)
            {
                responseModel.Message = ex.Message;
                responseModel.Status = StatusEnums.error.ToString();
            }
            return Json(responseModel);
        }
        [HttpPost]
        public ResponseModel RemoveDeal(int id)
        {
            return commonRepository.RemoveDeal(id);
        }
        public ResponseModel GetSelectedIdFromModule(string Type, int id)
        {
            return commonRepository.GetSelectedIdFromModule(Type, id);
        }
        //Deals Module Ends

        #region Seasonal Deals Pages
        public IActionResult SeasonalDealPage()
        {
            var PageList = _commonDBContext.SeasonalDealPage
                .Select(c => new SeasonalDealPage
                {
                    Id = c.Id,
                    Title = c.Title + (c.CountryEnum == 1 ? " (" + CountryOriginEnum.India.ToString() + ")" : (c.CountryEnum == 2 ? " (" + CountryOriginEnum.UAE.ToString() + ")" : "")) ?? "",
                })
                .ToList();
            ViewBag.Module = Enum.GetValues(typeof(ProjectModule))
                             .Cast<ProjectModule>()
                             .Select(e => new SelectListItem
                             {
                                 Value = ((int)e).ToString(),
                                 Text = e.ToString()
                             })
                             .ToList();
            ViewBag.CountryEnum = CountryEnumList;
            ViewBag.PageList = PageList;
            return View();
        }
        [HttpPost]
        public async Task<JsonResult> SaveSeasonalDealPage(IFormFile Thumbnail, IFormFile AppThumbnailFile, SeasonalDealPage model, [FromServices] BlobStorageService _blobStorageService)
        {
            // Handle file upload
            if (Thumbnail != null)
            {
                if (!Thumbnail.ContentType.StartsWith("image/"))
                {
                    return Json(new { status = 0, message = "Invalid file type. Only images are allowed." });
                }

                var file = Thumbnail;
                if (file != null && file.Length > 0)
                {
                    string fileName = Path.Combine(_folderName + "/CommonSeasonalDealPageThumbnail", Guid.NewGuid().ToString() + Path.GetExtension(file.FileName)).Replace("\\", "/");

                    using var stream = file.OpenReadStream();
                    await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);
                    model.PageThumbnal = "adminpanel/" + fileName;
                }
            }
            // Handle file upload
            if (AppThumbnailFile != null)
            {
                if (!AppThumbnailFile.ContentType.StartsWith("image/"))
                {
                    return Json(new { status = 0, message = "Invalid file type. Only images are allowed." });
                }

                var file = AppThumbnailFile;
                if (file != null && file.Length > 0)
                {
                    string fileName = Path.Combine(_folderName + "/CommonSeasonalDealPageAppThumbnail", Guid.NewGuid().ToString() + Path.GetExtension(file.FileName)).Replace("\\", "/");

                    using var stream = file.OpenReadStream();
                    await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);
                    model.AppPageThumbnal = "adminpanel/" + fileName;
                }
            }
            return Json(commonRepository.SaveSeasonalDealPage(model));
        }
        [HttpPost]
        public async Task<JsonResult> SeasonalDealPageBannerImages(IFormFile BackgroundImage, SeasonalDealPageBannerImage model, [FromServices] BlobStorageService _blobStorageService)
        {
            // Handle file upload
            model.BackgroundImage = null;
            if (BackgroundImage != null)
            {
                if (!BackgroundImage.ContentType.StartsWith("image/"))
                {
                    return Json(new { status = 0, message = "Invalid file type. Only images are allowed." });
                }

                var file = BackgroundImage;
                if (file != null && file.Length > 0)
                {
                    string fileName = Path.Combine(_folderName + "/CommonSeasonalDealPageBannerImages", Guid.NewGuid().ToString() + Path.GetExtension(file.FileName)).Replace("\\", "/");

                    using var stream = file.OpenReadStream();
                    var path = await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);
                    model.BackgroundImage = "adminpanel/" + fileName;
                }
            }

            return Json(commonRepository.SeasonalDealPageBannerImages(model));
        }
        //[HttpPost]
        //public JsonResult SeasonalDealPageFAQ(SeasonalDealPageFAQ model)
        //{

        //    return Json(commonRepository.SeasonalDealPageFAQ(model));
        //}
        [HttpPost]
        public JsonResult SeasonalDealPageFAQlist(SeasonalDealPageFAQEnt formData)
        {

            return Json(commonRepository.SeasonalDealPageFAQlist(formData));
        }
        [HttpPost]
        public JsonResult SeasonalDealPageHeading(SeasonalDealPageHeading model)
        {
            return Json(commonRepository.SeasonalDealPageHeading(model));
        }
        [HttpPost]
        public JsonResult SeasonalDealPagePackage(SeasonalDealPagePackage model)
        {
            return Json(commonRepository.SeasonalDealPagePackage(model));
        }
        [HttpGet]
        public IActionResult GetSeasonalDealPageHeading(int PageId)
        {
            var exists = _commonDBContext.SeasonalDealPageHeading.Where(x => x.PageId == PageId).FirstOrDefault();
            return Ok(exists);
        }
        //[HttpGet]
        //public IActionResult GetSeasonalDealPageFAQ(int PageId)
        //{
        //    var exists = _commonDBContext.SeasonalDealPageFAQ.Where(x => x.PageId == PageId).FirstOrDefault();
        //    return Ok(exists);
        //}
        [HttpGet]
        public IActionResult GetSeasonalDealPageBanner(int PageId)
        {
            var exists = _commonDBContext.SeasonalDealPageBannerImage.Where(x => x.PageId == PageId).Select(x => new
            {
                x.Id,
                x.PageId,
                x.Title,
                x.Subtitle,
                x.SubtitleRemark,
                BackgroundImage = "https://blueberrydatastorage.blob.core.windows.net/" + x.BackgroundImage,
                x.BackgroundImageAlt,
                x.StatusFlag
            }).FirstOrDefault();
            return Ok(exists);
        }
        [HttpGet]
        public ResponseModel GetPackageByModeul()
        {
            ResponseModel rm = new();
            try
            {

                //var result = _Dbcontext.Package_Details.Where(x => x.StatusFlag == true).Select().ToList();
                //rm.Data = result;

                var result = _Dbcontext.Package_Details.Where(x => x.StatusFlag == true)
                .Select(c => new CountryCityDynamicPage
                {
                    Id = c.PackageId,
                    Name = c.PackageName ?? "",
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
        public ResponseModel SearchModuleDataByModule(string module)
        {
            return commonRepository.SearchModuleDataByModule(module);
        }
        [HttpGet]
        public IActionResult GetSeasonalDealPagePackage(int PageId, string type)
        {
            var exists = _commonDBContext.SeasonalDealPagePackage.Where(x => x.PageId == PageId && x.Type == type).FirstOrDefault();
            return Ok(exists);
        }
        [HttpGet]
        public ResponseModel GetSeasonalDealPageById(int id)
        {
            ResponseModel rm = new();
            try
            {
                rm.Data = _commonDBContext.SeasonalDealPage.Where(x => x.StatusFlag == true && x.Id == id).FirstOrDefault();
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
        public JsonResult GetSeasonalDealPageFAQByPageId(int PageId)
        {
            var exists = _commonDBContext.SeasonalDealPageFAQ.Where(x => x.PageId == PageId && x.StatusFlag).ToList();
            return Json(exists);
        }
        #endregion


        public async Task<IActionResult> UserList()
        {
            var missions = await commonRepository.UserList();
            return View(missions);
        }
        [HttpPost]
        public ResponseModel UpdateUserStatus(int UserId, bool NewStatus)
        {
            return commonRepository.UpdateUserStatus(UserId, NewStatus);
        }
        #region Things To Do Pages
        public IActionResult ThingsToDoPage()
        {
            var PageList = _commonDBContext.ThingsToDoPage
                .Select(c => new ThingsToDoPage
                {
                    Id = c.Id,
                    Name = c.Name + (c.CountryEnum == 1 ? " (" + CountryOriginEnum.India.ToString() + ")" : (c.CountryEnum == 2 ? " (" + CountryOriginEnum.UAE.ToString() + ")" : "")) ?? "",
                })
                .ToList();

            ViewBag.PageList = PageList;

            var countryList = _commonDBContext.TP_CountryMaster
                .Select(c => new CountryMasterEnt
                {
                    ID = c.ID,
                    Name = c.Name ?? ""
                }).OrderBy(x => x.Name)
                .ToList();
            ViewBag.CountryList = countryList;
            ViewBag.CountryEnum = CountryEnumList;
            return View();
        }
        [HttpGet]
        public IActionResult GetThingsToDoPageImagesList(int pageid)
        {
            var exists = _commonDBContext.ThingsToDoPageImages.Where(x => x.ThingsToDoPageId == pageid).Select(c => new
            {
                c.Id,
                c.Title,
                c.Slug,
                ImagePath = string.IsNullOrEmpty(c.ImagePath) ? "" : "https://blueberrydatastorage.blob.core.windows.net/" + c.ImagePath,
                c.ImageLoction,
                Status = c.StatusFlag == true ? "Active" : "InActive",
                c.Alt
            }).ToList();
            return Ok(exists);
        }
        [HttpGet]
        public IActionResult GetThingsToDoPageWhatToDo(int pageid)
        {
            var exists = _commonDBContext.ThingsToDoPageWhatToDo.Where(x => x.ThingsToDoPageId == pageid).Select(y => new
            {
                y.Id,
                y.Title,
                y.Description,
                y.ThingsToDoPageId,
                Status = y.StatusFlag == true ? "Active" : "InActive",
            }).ToList();
            return Ok(exists);
        }
        [HttpGet]
        public IActionResult GetThingsToDoPageActivity(int pageid)
        {
            var result = commonRepository.GetThingsToDoPageActivityByPageId(pageid);
            //var exists = _commonDBContext.ThingsToDoPageActivity.Where(x => x.ThingsToDoPageId == pageid && x.StatusFlag).ToList();
            return Ok(result.Data);
        }
        [HttpGet]
        public IActionResult GetThingsToDoPageTrendingTourPackages(int pageid)
        {
            var exists = _commonDBContext.ThingsToDoPageTrendingTourPackages.Where(x => x.ThingsToDoPageId == pageid).Select(y => new
            {
                y.Id,
                y.Title,
                y.SubTitle,
                y.ViewAllLink,
                y.Data,
                y.ThingsToDoPageId,
                Status = y.StatusFlag == true ? "Active" : "InActive",
            }).ToList();
            return Ok(exists);
        }
        [HttpGet]
        public IActionResult GetThingsToDoPageTopLandmarks(int pageid)
        {
            var result = _commonDBContext.ThingsToDoPageTopLandmarks
                        .Where(c => c.ThingsToDoPageId == pageid)
                        .GroupJoin(
                            _commonDBContext.ThingsToDoPageTopLandmarkData,
                            landmark => landmark.Id,
                            data => data.TopLandmarkID,
                            (landmark, dataGroup) => new TopLandmarkDetail
                            {
                                TopLandmarkID = landmark.Id,
                                Title = landmark.Title ?? "",
                                SubTitle = landmark.SubTitle ?? "",
                                Landmarkdata = dataGroup.Select(d => new TopLandmarkDetailData
                                {
                                    Id = d.Id,
                                    TopLandmarkID = d.TopLandmarkID,
                                    ImagePath = string.IsNullOrEmpty(d.ImagePath) ? "" : "https://blueberrydatastorage.blob.core.windows.net/" + d.ImagePath,
                                    Name = d.Name,
                                    Description = d.Description,
                                    URL = d.URL,
                                    Alt = d.Alt,
                                    Status = d.StatusFlag == true ? "Active" : "InActive"
                                }).ToList()
                            })
                        .FirstOrDefault();
            return Ok(result);
        }
        [HttpGet]
        public IActionResult GetThingsToDoPageNearby(int pageid)
        {
            var exists = _commonDBContext.ThingsToDoPageNearby.Where(x => x.ThingsToDoPageId == pageid).Select(y => new
            {
                y.Id,
                y.Title,
                y.SubTitle,
                y.Data,
                y.ThingsToDoPageId,
                Status = y.StatusFlag == true ? "Active" : "InActive",
            }).ToList();
            return Ok(exists);
        }
        [HttpGet]
        public IActionResult GetThingsToDoPageExploreBeyond(int pageid)
        {
            var result = _commonDBContext.ThingsToDoPageExploreBeyond
                       .Where(c => c.ThingsToDoPageId == pageid)
                       .GroupJoin(
                           _commonDBContext.ThingsToDoPageExploreBeyondData,
                           landmark => landmark.Id,
                           data => data.ExploreBeyondId,
                           (landmark, dataGroup) => new ExploreBeyondDetail
                           {
                               ExploreBeyondID = landmark.Id,
                               Title = landmark.Title ?? "",
                               SubTitle = landmark.SubTitle ?? "",
                               ExploreBeyonddata = dataGroup.Select(d => new ExploreBeyondDetailData
                               {
                                   Id = d.Id,
                                   ExploreBeyondID = d.ExploreBeyondId,
                                   ImagePath = string.IsNullOrEmpty(d.ImagePath) ? "" : "https://blueberrydatastorage.blob.core.windows.net/" + d.ImagePath,
                                   Name = d.Name,
                                   Description = d.Description,
                                   URL = d.URL,
                                   Alt = d.Alt,
                                   Status = d.StatusFlag == true ? "Active" : "InActive"
                               }).ToList()
                           })
                       .FirstOrDefault();
            return Ok(result);
        }
        [HttpGet]
        public IActionResult GetThingsToDoPageFAQ(int pageid)
        {
            var exists = _commonDBContext.ThingsToDoPageFAQ.Where(x => x.ThingsToDoPageId == pageid).Select(y => new
            {
                y.Id,
                y.Question,
                y.Answor,
                y.ThingsToDoPageId,
                Status = y.StatusFlag == true ? "Active" : "InActive",
            }).ToList();
            return Ok(exists);
        }
        [HttpPost]
        public async Task<JsonResult> ThingsToDoPageImages(IFormFile ImagePath, ThingsToDoPageImages model, [FromServices] BlobStorageService _blobStorageService)
        {
            // Validation
            if (model == null)
            {
                return Json(new { status = 0, message = "Data is null." });
            }
            if (model.ThingsToDoPageId == 0)
            {
                return Json(new { status = 0, message = "Please select things to do page ." });
            }

            //if (model.CountryId == 0)
            //{
            //    return Json(new { status = 0, message = "Please select country." });
            //}
            // Handle file upload
            model.ImagePath = null;
            if (ImagePath != null)
            {
                if (!ImagePath.ContentType.StartsWith("image/"))
                {
                    return Json(new { status = 0, message = "Invalid file type. Only images are allowed." });
                }

                var file = ImagePath;
                if (file != null && file.Length > 0)
                {
                    string fileName = Path.Combine(_folderName + "/ThingsToDoPageImages", Guid.NewGuid().ToString() + Path.GetExtension(file.FileName)).Replace("\\", "/");

                    using var stream = file.OpenReadStream();
                    var path = await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);
                    model.ImagePath = "adminpanel/" + fileName;
                }
            }
            return Json(commonRepository.ThingsToDoPageImages(model));
        }
        [HttpGet]
        public IActionResult GetThingsToDoPageImageById(int id)
        {
            var exists = _commonDBContext.ThingsToDoPageImages.Where(x => x.Id == id).Select(c => new
            {
                c.Id,
                c.Title,
                c.Slug,
                ImagePath = string.IsNullOrEmpty(c.ImagePath) ? "" : "https://blueberrydatastorage.blob.core.windows.net/" + c.ImagePath,
                c.ImageLoction,
                //c.CountryEnum,
                //c.CountryId,
                //c.CityId,
                c.StatusFlag,
                c.Alt
            }).FirstOrDefault();
            return Ok(exists);
        }
        [HttpPost]
        public JsonResult ThingsToDoPageWhatToDo(ThingsToDoPageWhatToDo model)
        {
            // Validation
            if (model == null)
            {
                return Json(new { status = 0, message = "Data is null." });
            }
            //if (model.CountryEnum == 0)
            //{
            //    return Json(new { status = 0, message = "Please select country origin." });
            //}

            //if (model.CountryId == 0)
            //{
            //    return Json(new { status = 0, message = "Please select country." });
            //}
            if (model.ThingsToDoPageId == 0)
            {
                return Json(new { status = 0, message = "Please select things to do page ." });
            }
            return Json(commonRepository.ThingsToDoPageWhatToDo(model));
        }
        [HttpGet]
        public IActionResult GetThingsToDoPageWhatToDoById(int id)
        {
            var exists = _commonDBContext.ThingsToDoPageWhatToDo.Where(x => x.Id == id).FirstOrDefault();
            return Ok(exists);
        }
        [HttpPost]
        public JsonResult ThingsToDoPageActivity(ThingsToDoPageActivity model)
        {
            // Validation
            if (model == null)
            {
                return Json(new { status = 0, message = "Data is null." });
            }
            //if (model.CountryEnum == 0)
            //{
            //    return Json(new { status = 0, message = "Please select country origin." });
            //}

            //if (model.CountryId == 0)
            //{
            //    return Json(new { status = 0, message = "Please select country." });
            //}
            if (model.ThingsToDoPageId == 0)
            {
                return Json(new { status = 0, message = "Please select things to do page ." });
            }
            return Json(commonRepository.ThingsToDoPageActivity(model));
        }
        [HttpGet]
        public IActionResult GetThingsToDoPageActivityById(int thingsToDoPageId)
        {
            var exists = _commonDBContext.ThingsToDoPageActivity.Where(x => x.ThingsToDoPageId == thingsToDoPageId && x.StatusFlag).FirstOrDefault();
            return Ok(exists);
        }
        [HttpPost]
        public JsonResult ThingsToDoPageTrendingTourPackages(ThingsToDoPageTrendingTourPackages model)
        {
            // Validation
            if (model == null)
            {
                return Json(new { status = 0, message = "Data is null." });
            }
            //if (model.CountryEnum == 0)
            //{
            //    return Json(new { status = 0, message = "Please select country origin." });
            //}

            //if (model.CountryId == 0)
            //{
            //    return Json(new { status = 0, message = "Please select country." });
            //}
            if (model.ThingsToDoPageId == 0)
            {
                return Json(new { status = 0, message = "Please select things to do page ." });
            }
            return Json(commonRepository.ThingsToDoPageTrendingTourPackages(model));
        }
        [HttpGet]
        public IActionResult GetThingsToDoPageTrendingTourPackagesById(int id)
        {
            var exists = _commonDBContext.ThingsToDoPageTrendingTourPackages.Where(x => x.Id == id).FirstOrDefault();
            return Ok(exists);
        }
        [HttpPost]
        public JsonResult ThingsToDoPageFAQ(ThingsToDoPageFAQ model)
        {
            // Validation
            if (model == null)
            {
                return Json(new { status = 0, message = "Data is null." });
            }
            //if (model.CountryEnum == 0)
            //{
            //    return Json(new { status = 0, message = "Please select country origin." });
            //}

            //if (model.CountryId == 0)
            //{
            //    return Json(new { status = 0, message = "Please select country." });
            //}
            if (model.ThingsToDoPageId == 0)
            {
                return Json(new { status = 0, message = "Please select things to do page ." });
            }
            return Json(commonRepository.ThingsToDoPageFAQ(model));
        }
        [HttpGet]
        public IActionResult GetThingsToDoPageFAQById(int id)
        {
            var exists = _commonDBContext.ThingsToDoPageFAQ.Where(x => x.Id == id).FirstOrDefault();
            return Ok(exists);
        }
        [HttpPost]
        public JsonResult ThingsToDoPageTopLandmarks(ThingsToDoPageTopLandmarks model)
        {
            // Validation
            if (model == null)
            {
                return Json(new { status = 0, message = "Data is null." });
            }
            //if (model.CountryEnum == 0)
            //{
            //    return Json(new { status = 0, message = "Please select country origin." });
            //}

            //if (model.CountryId == 0)
            //{
            //    return Json(new { status = 0, message = "Please select country." });
            //}
            if (model.ThingsToDoPageId == 0)
            {
                return Json(new { status = 0, message = "Please select things to do page ." });
            }
            return Json(commonRepository.ThingsToDoPageTopLandmarks(model));
        }
        [HttpPost]
        public async Task<JsonResult> ThingsToDoPageTopLandmarkData(IFormFile ImagePath, ThingsToDoPageTopLandmarkData model, [FromServices] BlobStorageService _blobStorageService)
        {
            // Validation
            if (model == null)
            {
                return Json(new { status = 0, message = "Data is null." });
            }
            // Handle file upload
            model.ImagePath = null;
            if (ImagePath != null)
            {
                if (!ImagePath.ContentType.StartsWith("image/"))
                {
                    return Json(new { status = 0, message = "Invalid file type. Only images are allowed." });
                }

                var file = ImagePath;
                if (file != null && file.Length > 0)
                {
                    string fileName = Path.Combine(_folderName + "/ThingsToDoPageTopLandmark", Guid.NewGuid().ToString() + Path.GetExtension(file.FileName)).Replace("\\", "/");

                    using var stream = file.OpenReadStream();
                    var path = await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);
                    model.ImagePath = "adminpanel/" + fileName;
                }
            }
            return Json(commonRepository.ThingsToDoPageTopLandmarkData(model));
        }
        [HttpGet]
        public IActionResult GetThingsToDoPageTopLandmarkDataById(int id)
        {
            var exists = _commonDBContext.ThingsToDoPageTopLandmarkData.Where(x => x.Id == id).Select(c => new
            {
                c.Id,
                c.TopLandmarkID,
                c.Name,
                ImagePath = string.IsNullOrEmpty(c.ImagePath) ? "" : "https://blueberrydatastorage.blob.core.windows.net/" + c.ImagePath,
                c.Description,
                c.StatusFlag,
                c.URL,
                c.Alt
            }).FirstOrDefault();
            return Ok(exists);
        }
        public ResponseModel GetSelectedModulesForNearBy()
        {
            ResponseModel rm = new();
            try
            {
                var result = _commonDBContext.ThingsToDoPage.Where(x => x.StatusFlag)
                .Select(c => new ActivitiesCountryCityDynamicPage
                {
                    Id = c.Id,
                    Name = c.Name ?? "",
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
        public IActionResult GetThingsToDoPageNearbyById(int id)
        {
            var exists = _commonDBContext.ThingsToDoPageNearby.Where(x => x.Id == id).FirstOrDefault();
            return Ok(exists);
        }
        [HttpPost]
        public JsonResult ThingsToDoPageNearby(ThingsToDoPageNearby model)
        {
            // Validation
            if (model == null)
            {
                return Json(new { status = 0, message = "Data is null." });
            }
            //if (model.CountryEnum == 0)
            //{
            //    return Json(new { status = 0, message = "Please select country origin." });
            //}

            //if (model.CountryId == 0)
            //{
            //    return Json(new { status = 0, message = "Please select country." });
            //}
            if (model.ThingsToDoPageId == 0)
            {
                return Json(new { status = 0, message = "Please select things to do page ." });
            }
            return Json(commonRepository.ThingsToDoPageNearby(model));
        }
        public ResponseModel GetSelectedModulesForExploreBeyond()
        {
            ResponseModel rm = new();
            try
            {
                var result = _commonDBContext.TP_CountryMaster
                .Select(c => new ActivitiesCountryCityDynamicPage
                {
                    Id = c.ID,
                    Name = c.Name ?? "",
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
        public IActionResult GetThingsToDoPageExploreBeyondDataById(int id)
        {
            var exists = _commonDBContext.ThingsToDoPageExploreBeyondData.Where(x => x.Id == id).Select(c => new
            {
                c.Id,
                c.ExploreBeyondId,
                c.Name,
                ImagePath = string.IsNullOrEmpty(c.ImagePath) ? "" : "https://blueberrydatastorage.blob.core.windows.net/" + c.ImagePath,
                c.Description,
                c.URL,
                c.Alt,
                c.StatusFlag
            }).FirstOrDefault();
            return Ok(exists);
        }
        [HttpPost]
        public JsonResult ThingsToDoPageExploreBeyond(ThingsToDoPageExploreBeyond model)
        {
            // Validation
            if (model == null)
            {
                return Json(new { status = 0, message = "Data is null." });
            }
            //if (model.CountryEnum == 0)
            //{
            //    return Json(new { status = 0, message = "Please select country origin." });
            //}

            //if (model.CountryId == 0)
            //{
            //    return Json(new { status = 0, message = "Please select country." });
            //}
            if (model.ThingsToDoPageId == 0)
            {
                return Json(new { status = 0, message = "Please select things to do page ." });
            }
            return Json(commonRepository.ThingsToDoPageExploreBeyond(model));
        }
        [HttpPost]
        public async Task<JsonResult> ThingsToDoPageExploreBeyondData(IFormFile ImagePath, ThingsToDoPageExploreBeyondData model, [FromServices] BlobStorageService _blobStorageService)
        {
            // Validation
            if (model == null)
            {
                return Json(new { status = 0, message = "Data is null." });
            }
            // Handle file upload
            model.ImagePath = null;
            if (ImagePath != null)
            {
                if (!ImagePath.ContentType.StartsWith("image/"))
                {
                    return Json(new { status = 0, message = "Invalid file type. Only images are allowed." });
                }

                var file = ImagePath;
                if (file != null && file.Length > 0)
                {
                    string fileName = Path.Combine(_folderName + "/ThingsToDoPageExploreBeyond", Guid.NewGuid().ToString() + Path.GetExtension(file.FileName)).Replace("\\", "/");

                    using var stream = file.OpenReadStream();
                    var path = await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);
                    model.ImagePath = "adminpanel/" + fileName;
                }
            }
            return Json(commonRepository.ThingsToDoPageExploreBeyondData(model));
        }
        #endregion
        [HttpGet]
        public ResponseModel GetCitiesByCountryId(int countryId)
        {
            return commonRepository.GetCitiesByCountryId(countryId);

        }

        public async Task<IActionResult> EnquiryList()
        {
            var data = await commonRepository.EnquiryList();
            return View(data);
        }
        [HttpPost]
        public async Task<IActionResult> UploadToCloud(IFormFile file, [FromServices] BlobStorageService _blobStorageService)
        {
            if (file == null || file.Length == 0)
                return Json(new { status = "error", message = "No file uploaded." });

            if (!file.ContentType.StartsWith("image/"))
                return Json(new { status = "error", message = "Invalid file type. Only images allowed." });

            if (file.Length > 200 * 1024)
                return Json(new { status = "error", message = "File exceeds 200KB size limit." });

            // Generate unique filename
            string fileName = Path.Combine(_folderName, "Blog", "SummernoteEditorCommon", Path.GetRandomFileName() + Path.GetExtension(file.FileName))
                              .Replace("\\", "/");

            using var stream = file.OpenReadStream();
            string imageUrl = await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);
            string ImageURLs = "https://blueberry.azureedge.net/" + fileName;
            return Json(new { status = "success", ImageURLs });
        }

        public IActionResult CommonImageUpload()
        {
            var images = _commonDBContext.CommonImage.OrderDescending().ToList();
            return View(images);
        }

        [HttpPost]
        public async Task<IActionResult> CommonImageUpload(CommonImagesDTO model)
        {
            if (model.File != null && model.File.Length > 0)
            {
                string extension = Path.GetExtension(model.File.FileName);
                string fileName = $"{_folderName1}/{Guid.NewGuid()}{extension}";
                string filePath;

                using (var stream = model.File.OpenReadStream())
                {
                    string contentType = model.File.ContentType;
                    filePath = await _imageUploadService.UploadFileAsync(stream, fileName, contentType);
                }

                var imageEntity = new CommonImages
                {
                    Name = model.Name,
                    ImagePath = filePath
                };

                _commonDBContext.CommonImage.Add(imageEntity);
                await _commonDBContext.SaveChangesAsync();
            }

            return RedirectToAction(nameof(CommonImageUpload));
        }
        public async Task<IActionResult> UserDetails()
        {

            var result = await (
                from user in _commonDBContext.AccountMaster
                join cart in _commonDBContext.Cart
                    .Where(c => c.IsUser == true)
                    on user.UserId equals cart.UserId into cartGroup
                from cart in cartGroup.DefaultIfEmpty()
                select new AccountMasterWithModule
                {
                    Account = user,
                    Module = cart != null ? cart.Module : null,
                    CartId = cart != null ? cart.Id : (int?)null
                }
            )
            .GroupBy(x => x.Account.UserId)
            .Select(g => g.First())
            .ToListAsync();


            var allCountries = await _commonDBContext.TP_CountryMaster.ToDictionaryAsync(c => c.ID, c => c.Name);
            var allCities = await _commonDBContext.TP_CityMaster.ToDictionaryAsync(c => c.Id, c => new { c.Name, c.CountryID });


            foreach (var item in result)
            {
                var countryId = item.Account?.CountryId;
                var cityId = item.Account?.CityId;

                if (countryId.HasValue && allCountries.TryGetValue(countryId.Value, out var countryName))
                {
                    item.CountryName = string.IsNullOrWhiteSpace(countryName) ? "N.A" : countryName;
                }
                else
                {

                    item.CountryName = "N.A";
                }

                if (cityId.HasValue && allCities.TryGetValue(cityId.Value, out var cityData)
                    && cityData.CountryID == countryId)
                {
                    item.CityName = string.IsNullOrWhiteSpace(cityData.Name) ? "N.A" : cityData.Name;
                }
                else
                {
                    item.CityName = "N.A";
                }
            }


            return View("UserDetail", result);
        }

        [HttpGet]
        public IActionResult ShowMoreDetailForCart(int CartId, string ModuleName)
        {
            if (string.IsNullOrEmpty(ModuleName))
            {
                return BadRequest("Module name is required.");
            }

            switch (ModuleName.ToLower())
            {
                case "visa":
                    using (var visaDb = _visaDBContext)
                    {
                        var cartDetail = visaDb.VisaCartDetail
                                               .Where(c => c.CartId == CartId)
                                               .FirstOrDefault();

                        if (cartDetail == null) return NotFound();

                        var visaDetail = visaDb.VisaDetails
                                               .FirstOrDefault(v => v.VisaId == cartDetail.VisaId);

                        var images = visaDb.Visa_image
                                           .Where(i => i.VisaId == cartDetail.VisaId && i.IsActive == true && i.IsFrontImage == 1)
                                           .ToList();



                        ViewBag.CartDetail = cartDetail;
                        ViewBag.VisaDetail = visaDetail;
                        ViewBag.Images = images;

                        return View("MoredetailVisaModule");
                    }

                case "activity":
                    using (var db = _activityDBContext)
                    {
                        var cartDetail = db.ActivitiesCartDetail
                                           .Where(c => c.CartId == CartId)
                                           .OrderBy(c => c.Id)
                                           .FirstOrDefault();

                        if (cartDetail == null) return NotFound();

                        var activity = db.ActivitiesDetails
                                         .FirstOrDefault(a => a.ActivityId == cartDetail.ActivityId);

                        var images = db.ActivitiesImages
                                       .Where(i => i.ActivityId == cartDetail.ActivityId && i.StatusFlag == true && i.IsFrontImage == 1)
                                       .ToList();

                        ViewBag.CartDetail = cartDetail;
                        ViewBag.ActivityDetail = activity;
                        ViewBag.Images = images;

                        return View("Moredetail");
                    }

                case "holiday":
                    using (var holidayDb = _Dbcontext)
                    {
                        var cartDetail = holidayDb.HolidayCartDetail
                                                  .FirstOrDefault(c => c.CartId == CartId && c.PackageId > 0);

                        if (cartDetail == null) return NotFound();

                        var package = holidayDb.Package_Details
                                               .FirstOrDefault(p => p.PackageId == cartDetail.PackageId);

                        var images = holidayDb.Package_Image
                                              .Where(i => i.PackageId == cartDetail.PackageId && i.StatusFlag == true && i.IsFrontImage == 1)
                                              .ToList();

                        ViewBag.CartDetail = cartDetail;
                        ViewBag.PackageDetail = package;
                        ViewBag.Images = images;

                        return View("MoredetailHolidayModule");
                    }

                case "staycation":
                    using (var staycationDb = _staycationDBContext)
                    {
                        var cartDetail = staycationDb.StaycationCartDetail
                                                     .Where(c => c.CartId == CartId)
                                                     .FirstOrDefault();

                        if (cartDetail == null) return NotFound();

                        var staycation = staycationDb.Staycations
                                                     .FirstOrDefault(s => s.StaycationId == cartDetail.StaycationId);

                        var images = staycationDb.Staycation_Image
                                                 .Where(i => i.StaycationId == cartDetail.StaycationId && i.StatusFlag == true && i.IsFrontImage == 1)
                                                 .ToList();

                        ViewBag.CartDetail = cartDetail;
                        ViewBag.StaycationDetail = staycation;
                        ViewBag.Images = images;

                        return View("MoredetailStaycationModule");
                    }

                default:
                    return BadRequest("Invalid Module Name.");
            }
        }

        public async Task<IActionResult> ShowUserBookings(int userId)
        {
            var data = await (
                from booking in _commonDBContext.Bookings
                join user in _commonDBContext.AccountMaster
                    on booking.UserId equals user.UserId
                where user.UserId == userId
                select new
                {
                    booking.BookingId,
                    booking.UserId,
                    booking.TempId,
                    booking.BookingStatus,
                    booking.BookingTime,
                    booking.IpAddress,
                    booking.PaymentMethod,
                    booking.PaymentId,
                    booking.BookingRefId
                }
            ).ToListAsync();

            var result = data.Select(item =>
            {
                dynamic obj = new ExpandoObject();
                obj.BookingId = item.BookingId;
                obj.UserId = item.UserId;
                obj.TempId = item.TempId;
                obj.BookingStatus = item.BookingStatus;
                obj.BookingTime = item.BookingTime;
                obj.IpAddress = item.IpAddress;
                obj.PaymentMethod = item.PaymentMethod;
                obj.PaymentId = item.PaymentId;
                obj.BookingRefId = item.BookingRefId;
                return obj;
            }).ToList();

            return View("Bookings", result);
        }
        public async Task<IActionResult> ShowUserBookingDetails(int BookingId)
        {
            var data = await (
                from bd in _commonDBContext.BookingDetails
                where bd.BookingId == BookingId
                select new
                {
                    bd.BookingDetailsId,
                    bd.ModuleType,
                    bd.ServiceId,
                    bd.ServiceName,
                    bd.OptionId,
                    bd.OptionName,
                    bd.OptionAdultPrice,
                    bd.OptionChildPrice,
                    bd.FinalOptionAdultPrice,
                    bd.FinalOptionChildPrice,
                    bd.FinalOptionPrice,
                    bd.FinalPrice,
                    bd.NoOfAdult,
                    bd.NoOfChild,
                    bd.TravelDate,
                    bd.BookingStatus,
                    bd.CreatedDate,
                    bd.CartId,
                    bd.Tax,
                    bd.Discount
                }
            ).ToListAsync();

            var result = data.Select(item =>
            {
                dynamic obj = new ExpandoObject();
                obj.BookingDetailsId = item.BookingDetailsId;
                obj.ModuleType = item.ModuleType;
                obj.ServiceId = item.ServiceId;
                obj.ServiceName = item.ServiceName;
                obj.OptionId = item.OptionId;
                obj.OptionName = item.OptionName;
                obj.OptionAdultPrice = item.OptionAdultPrice;
                obj.OptionChildPrice = item.OptionChildPrice;
                obj.FinalOptionAdultPrice = item.FinalOptionAdultPrice;
                obj.FinalOptionChildPrice = item.FinalOptionChildPrice;
                obj.FinalOptionPrice = item.FinalOptionPrice;
                obj.FinalPrice = item.FinalPrice;
                obj.NoOfAdult = item.NoOfAdult;
                obj.NoOfChild = item.NoOfChild;
                obj.TravelDate = item.TravelDate;
                obj.BookingStatus = item.BookingStatus;
                obj.CreatedDate = item.CreatedDate;
                obj.CartId = item.CartId;
                obj.Tax = item.Tax;
                obj.Discount = item.Discount;
                return obj;
            }).ToList();

            return View("BookingDetails", result);
        }

        public IActionResult BirthdayReminders()
        {
            var data = commonRepository.BirthdayRemindersList();
            return View(data);
        }

        public IActionResult CartReminders()
        {
            var data = commonRepository.CartRemindersList();
            return View(data);
        }
        [HttpGet]
        public ResponseModel GetThingsToDoPageById(int id)
        {
            ResponseModel rm = new();
            try
            {
                rm.Data = _commonDBContext.ThingsToDoPage.Where(x => x.Id == id).FirstOrDefault();
                rm.Status = StatusEnums.success.ToString();
            }
            catch (Exception ex)
            {
                rm.Message = ex.Message;
                rm.Status = StatusEnums.error.ToString();
            }
            return rm;
        }
        //[HttpGet]
        //public JsonResult GetBlogTags()
        //{
        //    var list = _blogDBContext.BlogRegionMaster.Where(x => x.StatusFlag)
        //        .Select(y => new
        //        {
        //            y.RegionId,
        //            y.RegionName
        //        }).OrderBy(z => z.RegionName).ToList();
        //    return Json(list);
        //}
        [HttpPost]
        public async Task<JsonResult> SaveThingsToDoPage(IFormFile Thumbnail, ThingsToDoPage model, [FromServices] BlobStorageService _blobStorageService)
        {
            // Handle file upload
            if (Thumbnail != null)
            {
                if (!Thumbnail.ContentType.StartsWith("image/"))
                {
                    return Json(new { status = 0, message = "Invalid file type. Only images are allowed." });
                }

                var file = Thumbnail;
                if (file != null && file.Length > 0)
                {
                    string fileName = Path.Combine(_folderName + "/CommonThingToDoPageThumbnail", Guid.NewGuid().ToString() + Path.GetExtension(file.FileName)).Replace("\\", "/");

                    using var stream = file.OpenReadStream();
                    await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);
                    model.Thumbnail = "adminpanel/" + fileName;
                }
            }

            return Json(commonRepository.SaveThingsToDoPage(model));
        }
        public ResponseModel GetSelectedModulesForActivity()
        {
            ResponseModel rm = new();
            try
            {
                var result = _activityDBContext.ActivitiesDetails.Where(x => x.StatusFlag == true)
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
        public IActionResult AccessRoleMapping()
        {
            var RoleList = _commonDBContext.RoleMaster.Where(x => x.IsActive && x.RoleName.ToUpper() != "ADMIN" && x.RoleId != 1).ToList();
            var AccessMaster = _commonDBContext.AccessMaster.Where(x => x.IsMainMenu).Select(x => new AccessMasterVM
            {
                Id = x.Id,
                AccessName = x.AccessName,
                isChecked = false,
                Children = _commonDBContext.AccessMaster.Where(y => !y.IsMainMenu && y.ParenttId == x.Id).Select(x => new AccessMasterVM
                {
                    Id = x.Id,
                    AccessName = x.AccessName,
                    isChecked = false
                }).ToList()
            }).ToList();
            ViewBag.RoleList = RoleList;
            ViewBag.AccessMaster = AccessMaster;
            return View();
        }
        [HttpGet]
        public IActionResult GetPermissionsByRole(int roleId)
        {
            var allAccess = _commonDBContext.AccessMaster.ToList();
            var assigned = _commonDBContext.AccessRoleMapping
                .Where(r => r.RoleId == roleId)
                .Select(r => r.AccessId)
                .ToList();

            var treeData = allAccess.Select(a => new
            {
                id = a.Id.ToString(),
                parent = a.ParenttId == 0 ? "#" : a.ParenttId.ToString(),
                text = a.AccessName,
                state = new { selected = assigned.Contains(a.Id) }
            });
            return Json(treeData);
        }

        #region RoleMaster
        public IActionResult AddEditRole(int id = 0)
        {
            RoleMaster? masterdata = null;
            if (id > 0)
            {
                masterdata = commonRepository.GetRoleMasterById(id);
            }
            ViewBag.masterData = masterdata ?? new RoleMaster();
            ViewBag.id = id;
            return View();
        }

        [HttpGet]
        public JsonResult GetRoleMasterData()
        {
            var data = commonRepository.GetRoleMasterList();
            return Json(data);
        }

        [HttpPost]
        public JsonResult SaveRoleMasterData(RoleMaster model)
        {
            return Json(commonRepository.SaveRoleMasterData(model));
        }

        [HttpPost]
        public JsonResult UpdateRoleMasterStatus(int Id, bool NewStatus)
        {
            var response = commonRepository.UpdateRoleMasterStatus(Id, NewStatus);
            return Json(response);
        }
        #endregion

        #region Employee Master
        public IActionResult AddEditEmployee(int id = 0)
        {
            Employees? masterdata = null;
            if (id > 0)
            {
                masterdata = commonRepository.GetEmployeeMasterById(id);
            }
            ViewBag.masterData = masterdata ?? new Employees();
            ViewBag.id = id;
            ViewBag.Roles = commonRepository.GetRoleMasterList().Where(x => x.IsActive).ToList();
            ;
            return View();
        }

        [HttpGet]
        public JsonResult GetEmployeeMasterData()
        {
            var data = commonRepository.GetEmployeeMasterList();
            return Json(data);
        }

        [HttpPost]
        public JsonResult SaveEmployeeMasterData(Employees model)
        {
            return Json(commonRepository.SaveEmployeeMasterData(model));
        }

        [HttpPost]
        public JsonResult UpdateEmployeeMasterStatus(int Id, bool NewStatus)
        {
            var response = commonRepository.UpdateEmployeeMasterStatus(Id, NewStatus);
            return Json(response);
        }
        #endregion


        public JsonResult SaveMappings(int roleId, List<int> accessidList)
        {
            var response = commonRepository.SaveMappings(roleId, accessidList);
            return Json(response);
        }
        [HttpGet]
        public IActionResult GetMappingsByRole(int roleId)
        {
            var accessIds = _commonDBContext.AccessRoleMapping
                .Where(x => x.RoleId == roleId)
                .Select(x => x.AccessId)
                .ToList();

            return Json(accessIds);
        }

        #region FooterLinks
        public IActionResult FooterHeadings()
        {
            var PageList = _commonDBContext.FooterHeading
                .Select(c => new FooterHeading
                {
                    Id = c.Id,
                    Title = c.Title + (c.CountryEnum == 1 ? " (" + CountryOriginEnum.India.ToString() + ")" : (c.CountryEnum == 2 ? " (" + CountryOriginEnum.UAE.ToString() + ")" : "")) ?? "",
                })
                .ToList();
            ViewBag.CountryEnum = CountryEnumList;
            ViewBag.PageList = PageList;
            return View();
        }
        [HttpGet]
        public ResponseModel GetHeadingByCountryId(int id)
        {
            ResponseModel rm = new();
            try
            {
                var PageList = _commonDBContext.FooterHeading
                    .Where(x => x.StatusFlag == true && x.CountryEnum == id)
                .Select(c => new FooterHeading
                {
                    Id = c.Id,
                    //Name = c.Name ?? "",
                    Title = c.Title + (c.CountryEnum == 1 ? " (" + CountryOriginEnum.India.ToString() + ")" : (c.CountryEnum == 2 ? " (" + CountryOriginEnum.UAE.ToString() + ")" : "")) ?? "",
                })
                .ToList();
                rm.Data = PageList;
                rm.Status = StatusEnums.success.ToString();
            }
            catch (Exception ex)
            {
                rm.Message = ex.Message;
                rm.Status = StatusEnums.error.ToString();
            }
            return rm;
        }

        [HttpPost]
        public JsonResult SaveFooterHeadings(FooterHeading model)
        {
            var empId = _contextAccessor?.HttpContext?.Session.GetString("EmployeeId");
            if (model.Id == 0)
                model.CreatedBy = Convert.ToInt32(empId);
            else
                model.UpdatedBy = Convert.ToInt32(empId);
            return Json(commonRepository.SaveFooterHeadings(model));
        }

        [HttpGet]
        public ResponseModel GetFooterHeadingById(int id)
        {
            ResponseModel rm = new();
            try
            {
                rm.Data = _commonDBContext.FooterHeading.FirstOrDefault(x => x.StatusFlag && x.Id == id);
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
        public JsonResult GetFooterHeadingLinksByHeadingId(int headingId)
        {
            var exists = _commonDBContext.FooterHeadingLinks.Where(x => x.HeadingId == headingId && x.StatusFlag).ToList();
            return Json(exists);
        }
        [HttpPost]
        public JsonResult SaveFooterHeadingLinks(FooterHeadingLinksVM formData)
        {
            var empId = _contextAccessor?.HttpContext?.Session.GetString("EmployeeId");
            formData.userId = Convert.ToInt32(empId);

            return Json(commonRepository.SaveFooterHeadingLinks(formData));
        }
        #endregion

        #region Seasonal Deal Part 2
        public IActionResult SeasonalDealPagePart2()
        {
            return View();
        }
        public async Task<IActionResult> SeasonalDealPagePart2Create(int PageId = 0)
        {
            ViewBag.PageId = PageId;
            ViewBag.CountryEnum = CountryEnumList;
            ViewBag.Module = Enum.GetValues(typeof(ProjectModule))
                        .Cast<ProjectModule>()
                        .Select(e => new SelectListItem
                        {
                            Value = ((int)e).ToString(),
                            Text = e.ToString()
                        })
                        .ToList();

            SeasonalDealPagePart2DetailEnt? Data = null;

            if (PageId > 0)
            {
                Data = await commonRepository.GetSeasonalDealPagePart2DetailByIdAsync(PageId);
            }

            var model = Data ?? new SeasonalDealPagePart2DetailEnt(); // Always send a non-null model
            ViewBag.PriorityList = new SelectList(new[]
                {
                    new { Value = 0, Text = "Normal" },
                    new { Value = 1, Text = "Medium" },
                     new { Value = 2, Text = "High" }
                }, "Value", "Text", model.Priority);

            return View(model); // Pass via model, NOT ViewBag
        }
        [HttpPost]
        public async Task<JsonResult> CreateOrUpdateSeasonalDealPart2(IFormFile Thumbnail, IFormFile AppThumbnailFile, IFormFile Banner, IFormFile MobileBanner, SeasonalDealPagePart2DetailEnt model, [FromServices] BlobStorageService _blobStorageService)
        {
            // Handle file upload
            if (Thumbnail != null)
            {
                if (!Thumbnail.ContentType.StartsWith("image/"))
                {
                    return Json(new { status = 0, message = "Invalid file type. Only images are allowed." });
                }

                var file = Thumbnail;
                if (file != null && file.Length > 0)
                {
                    string fileName = Path.Combine(_folderName + "/CommonSeasonalDealCategoryWebThumbnail", Guid.NewGuid().ToString() + Path.GetExtension(file.FileName)).Replace("\\", "/");

                    using var stream = file.OpenReadStream();
                    await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);
                    model.WebPageThumbnail = "adminpanel/" + fileName;
                }
            }
            // Handle file upload
            if (AppThumbnailFile != null)
            {
                if (!AppThumbnailFile.ContentType.StartsWith("image/"))
                {
                    return Json(new { status = 0, message = "Invalid file type. Only images are allowed." });
                }

                var file = AppThumbnailFile;
                if (file != null && file.Length > 0)
                {
                    string fileName = Path.Combine(_folderName + "/CommonSeasonalDealCategoryAppThumbnail", Guid.NewGuid().ToString() + Path.GetExtension(file.FileName)).Replace("\\", "/");

                    using var stream = file.OpenReadStream();
                    await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);
                    model.AppPageThumbnail = "adminpanel/" + fileName;
                }
            }
            // Handle file upload
            if (Banner != null)
            {
                if (!Banner.ContentType.StartsWith("image/"))
                {
                    return Json(new { status = 0, message = "Invalid file type. Only images are allowed." });
                }

                var file = Banner;
                if (file != null && file.Length > 0)
                {
                    string fileName = Path.Combine(_folderName + "/CommonSeasonalDealCategoryBanner", Guid.NewGuid().ToString() + Path.GetExtension(file.FileName)).Replace("\\", "/");

                    using var stream = file.OpenReadStream();
                    await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);
                    model.BannerImage = "adminpanel/" + fileName;
                }
            }
            // Handle file upload
            if (MobileBanner != null)
            {
                if (!MobileBanner.ContentType.StartsWith("image/"))
                {
                    return Json(new { status = 0, message = "Invalid file type. Only images are allowed." });
                }

                var file = MobileBanner;
                if (file != null && file.Length > 0)
                {
                    string fileName = Path.Combine(_folderName + "/CommonSeasonalDealCategoryMobileBanner", Guid.NewGuid().ToString() + Path.GetExtension(file.FileName)).Replace("\\", "/");

                    using var stream = file.OpenReadStream();
                    await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);
                    model.MobileBannerImage = "adminpanel/" + fileName;
                }
            }
            return Json(commonRepository.CreateOrUpdateSeasonalDealPart2(model));
        }
        [HttpPost]
        public ActionResult<(List<SeasonalDealPart2ListItem> PageList, int TotalPage)> GetSeasonalDealPagePart2List([FromBody] SSeasonalDealPart2List data)
        {
            try
            {
                var (packages, totalPage) = commonRepository.GetSeasonalDealPagePart2List(data).Result;
                int itemsPerPage = data.PageSize;
                int currentPage = data.PageId;
                int index = (currentPage - 1) * itemsPerPage + 1;
                return Ok(new { packages, totalPage, index });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }
        [HttpPost]
        public JsonResult UpdateSeasonalDealPagePart2Status(int PageId, bool NewStatus)
        {
            var response = commonRepository.UpdateSeasonalDealPagePart2Status(PageId, NewStatus);
            return Json(response);
        }
        //public async Task<IActionResult> SeasonalDealPagePart2Banner(int PageId = 0)
        //{
        //    ViewBag.PageId = PageId;

        //    List<SeasonalDealPagePart2BannerImage?> Data = null;

        //    if (PageId > 0)
        //    {
        //        Data = _commonDBContext.SeasonalDealPagePart2BannerImage.Where(x => x.PageId == PageId).ToList();
        //    }

        //    ViewBag.BannerList = Data ?? new List<SeasonalDealPagePart2BannerImage?>(); // Always send a non-null model

        //    return View(); // Pass via model, NOT ViewBag
        //}
        //public async Task<IActionResult> SeasonalDealPagePart2Heading(int PageId = 0)
        //{
        //    ViewBag.PageId = PageId;
        //    List<SeasonalDealPagePart2Heading?> Data = null;

        //    if (PageId > 0)
        //    {
        //        Data = _commonDBContext.SeasonalDealPagePart2Heading.Where(x => x.PageId == PageId).ToList();
        //    }

        //    ViewBag.HeadingList = Data ?? new List<SeasonalDealPagePart2Heading>(); // Always send a non-null model

        //    return View(); // Pass via model, NOT ViewBag
        //}
        //public async Task<IActionResult> SeasonalDealPagePart2FAQ(int PageId = 0)
        //{
        //    ViewBag.PageId = PageId;

        //    List<SeasonalDealPagePart2FAQ?> Data = null;

        //    if (PageId > 0)
        //    {
        //        Data = _commonDBContext.SeasonalDealPagePart2FAQ.Where(x => x.PageId == PageId).ToList();
        //    }

        //    ViewBag.FAQList = Data ?? new List<SeasonalDealPagePart2FAQ?>(); // Always send a non-null model

        //    return View(); // Pass via model, NOT ViewBag
        //}
        public async Task<IActionResult> SeasonalDealPagePart2Data()
        {
            //ViewBag.PageId = PageId;
            ViewBag.Module = Enum.GetValues(typeof(ProjectModule))
                        .Cast<ProjectModule>()
                        .Select(e => new SelectListItem
                        {
                            Value = ((int)e).ToString(),
                            Text = e.ToString()
                        })
                        .ToList();
            ViewBag.CategoryList = _commonDBContext.SeasonalDealPageCategory
                .Where(r => r.StatusFlag)
                .Select(e => new SelectListItem
                {
                    Value = (e.Id).ToString(),
                    Text = e.PageName + (e.CountryEnum == 1 ? "(India)" : (e.CountryEnum == 2 ? "(UAE)" : "")),
                })
                .ToList();
            List<SeasonalDealPageSubCategory?> Data = null;

            //if (PageId > 0)
            //{
            Data = commonRepository.SeasonalDealPageSubCategoryList();
            //}

            ViewBag.DataList = Data ?? new List<SeasonalDealPageSubCategory?>(); // Always send a non-null model

            return View(); // Pass via model, NOT ViewBag
        }
        [HttpGet]
        public IActionResult GetSeasonalDealSubCategoryPackage(int Id)
        {
            var exists = _commonDBContext.SeasonalDealPageSubCategory.Where(x => x.Id == Id).FirstOrDefault();
            return Ok(exists);
        }
        [HttpPost]
        public IActionResult SaveSeasonalDealSubCategory([FromForm] SeasonalDealPageSubCategory model)
        {
            if (model == null || model.CategoryId == 0 || model.Module == 0)
            {
                TempData["Message"] = "Something went wrong!";
                return RedirectToAction("SeasonalDealPagePart2");

            }
            var result = commonRepository.SaveSeasonalDealSubCategory(model);

            return Ok(result);

        }
        [HttpPost]
        public JsonResult UpdateSeasonalDealPageSubCategoryStatus(int Id, bool NewStatus)
        {
            var response = commonRepository.UpdateSeasonalDealPageSubCategoryStatus(Id, NewStatus);
            return Json(response);
        }
        [HttpGet]
        public IActionResult GetSeasonalDealSubCategoryByID(int id)
        {
            var exists = _commonDBContext.SeasonalDealPageSubCategory.Where(x => x.Id == id).FirstOrDefault();
            return Ok(exists);
        }

        [HttpGet]
        public JsonResult GetSeasonalDealSubCategoryFAQ(int SubCategoryId)
        {
            var exists = _commonDBContext.SeasonalDealPageSubCategoryFAQ.Where(x => x.SubCategoryId == SubCategoryId && x.StatusFlag).ToList();
            return Json(exists);
        }
        [HttpPost]
        public JsonResult SeasonalDealSubCategoryFAQList(SeasonalDealSubCategoryFAQEnt formData)
        {
            return Json(commonRepository.SeasonalDealSubCategoryFAQList(formData));
        }
        #endregion

        #region App Banners
        [HttpGet]
        public ResponseModel GetCitiesByCountryIdAndModule(int countryId, int module)
        {
            return commonRepository.GetCitiesByCountryIdAndModule(countryId, module);
        }
        [HttpGet]
        public async Task<IActionResult> GetBannerImagesApp()
        {
            var bannerImages = await commonRepository.GetAllBannerImagesApp();
            return View(bannerImages); // Pass to view
        }

        // GET: Add or Edit Banner Image form
        [HttpGet]
        public async Task<IActionResult> AddBannerImageApp(int? id)
        {
            //ViewBag.BannerTypes = Enum.GetValues(typeof(BannerType))
            //                    .Cast<BannerType>()
            //                    .Select(e => new SelectListItem
            //                    {
            //                        Value = ((int)e).ToString(),
            //                        Text = e.ToString()
            //                    })
            //                    .ToList();

            ViewBag.CountryEnum = CountryEnumList;
            var countryList = _commonDBContext.TP_CountryMaster
                .Select(c => new CountryMasterEnt
                {
                    ID = c.ID,
                    Name = c.Name ?? ""
                }).OrderBy(x => x.Name)
                .ToList();
            ViewBag.CountryList = countryList;

            if (id == null) // Add case
            {
                return View(new BannerImageApp());
            }
            else // Edit case
            {
                var bannerImage = await commonRepository.GetBannerImagesAppById(id);
                if (bannerImage == null)
                {
                    return NotFound();
                }
                return View(bannerImage);
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddBannerImageApp(BannerImageApp model, [FromServices] BlobStorageService _blobStorageService)
        {
            // Handle Banner Image File
            var bannerImageFile = Request.Form.Files["BannerImageFile"];
            if (bannerImageFile != null && bannerImageFile.Length > 0)
            {
                string desktopFileName = Path.Combine("BannerImagesApp", Guid.NewGuid().ToString() + Path.GetExtension(bannerImageFile.FileName)).Replace("\\", "/");
                using var stream = bannerImageFile.OpenReadStream();
                await _blobStorageService.UploadFileAsync(stream, desktopFileName, bannerImageFile.ContentType);
                model.BannerImageURL = "adminpanel/" + desktopFileName;
            }

            // Save in the database using repository
            ResponseModel resp = await commonRepository.AddOrUpdateBannerImageApp(model, _blobStorageService, model.Id == 0);

            if (resp.Status == StatusEnums.success.ToString())
            {
                return RedirectToAction("GetBannerImagesApp");
            }

            ViewBag.CountryEnum = CountryEnumList;
            var countryList = _commonDBContext.TP_CountryMaster
                .Select(c => new CountryMasterEnt
                {
                    ID = c.ID,
                    Name = c.Name ?? ""
                }).OrderBy(x => x.Name)
                .ToList();
            ViewBag.CountryList = countryList;

            return View(model);
        }


        #endregion

        public async Task<IActionResult> ExitPageEnquiryList()
        {
            var data = await commonRepository.ExitPageEnquiryList();
            return View(data);
        }


        #region Country/City wise Pages
        public IActionResult CountryCityPage()
        {
            var PageList = _commonDBContext.CommonCountryCityDynamicPage
                .Select(c => new CommonCountryCityDynamicPage
                {
                    Id = c.Id,
                    //Name = c.Name ?? "",
                    Name = c.Name + (c.CountryEnum == 1 ? " (" + CountryOriginEnum.India.ToString() + ")" : (c.CountryEnum == 2 ? " (" + CountryOriginEnum.UAE.ToString() + ")" : "")) ?? "",
                })
                .ToList();
            ViewBag.CountryEnum = CountryEnumList;
            var ModuleEnum = Enum.GetValues(typeof(ProjectModule))
                      .Cast<ProjectModule>()
                      .Select(e => new SelectListItem
                      {
                          Value = ((int)e).ToString(),
                          Text = e.ToString()
                      })
                      .ToList();
            ViewBag.ModuleEnum = ModuleEnum == null ? null : ModuleEnum.Where(x => x.Value != "4");

            var CountryCityPageModuleEnum = Enum.GetValues(typeof(CountryCityPageModule))
                      .Cast<CountryCityPageModule>()
                      .Select(e => new SelectListItem
                      {
                          Value = ((int)e).ToString(),
                          Text = e.ToString()
                      })
                      .ToList();



            ViewBag.PageList = PageList;
            ViewBag.CountryCityPageModuleEnum = CountryCityPageModuleEnum;
            return View();
        }

        [HttpPost]
        public JsonResult SavePage(CommonCountryCityDynamicPageDTO model)
        {
            return Json(commonRepository.SaveCountryCityPagePage(model));
        }
        
        [HttpPost]
        public async Task<JsonResult> CountryCityDynamicPageBannerImages(IFormFile Image, CommonCountryCityDynamicPageBannerImages model, [FromServices] BlobStorageService _blobStorageService)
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
                    string fileName = Path.Combine(_folderName, "CountryCityPage", "CountryCityPageBannerImages", Guid.NewGuid().ToString() + Path.GetExtension(file.FileName)).Replace("\\", "/");

                    using var stream = file.OpenReadStream();
                    var status = await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);
                    model.imageURL = fileName;
                }
            }
            return Json(commonRepository.CountryCityDynamicPageBannerImages(model));
        }
        [HttpPost]
        public JsonResult CountryCityDynamicPageRaating(CommonCountryCityDynamicPageRaating model)
        {

            return Json(commonRepository.CountryCityDynamicPageRaating(model));
        }
        
        [HttpPost]
        public JsonResult CountryCityDynamicPagePackage(CommonCountryCityDynamicPagePackage model)
        {
            return Json(commonRepository.CountryCityDynamicPagePackage(model));
        }
        [HttpGet]
        public IActionResult GetCountryCityPageHeading(int PageId)
        {
            var exists = _commonDBContext.CommonCountryCityDynamicPageHeading.Where(x => x.PageId == PageId).FirstOrDefault();
            return Ok(exists);
        }
        [HttpGet]
        public IActionResult GetCountryCityPageRating(int PageId)
        {
            var exists = _commonDBContext.CommonCountryCityDynamicPageRaating.Where(x => x.PageId == PageId).FirstOrDefault();
            return Ok(exists);
        }
        [HttpGet]
        public IActionResult GetCountryCityPageFAQ(int PageId)
        {
            var exists = _commonDBContext.CommonCountryCityDynamicPageFAQ.Where(x => x.PageId == PageId).FirstOrDefault();
            return Ok(exists);
        }
        [HttpGet]
        public JsonResult GetPageFAQs(int pageId)
        {
            if (pageId <= 0)
            {
                return Json("Invalid Page ID");
            }
            List<CommonCountryCityDynamicPageFAQ> faqs = new List<CommonCountryCityDynamicPageFAQ>();
            faqs = commonRepository.GetPageFAQs(pageId);
            if (faqs == null || !faqs.Any())
            {
                return Json("No FAQs found for the given Page ID.");
            }

            return Json(faqs);
        }
        [HttpPost]
        public JsonResult SaveFAQs([FromBody] List<CommonCountryCityDynamicPageFAQ> faqs)
        {
            return Json(commonRepository.SaveFAQs(faqs));
            //try
            //{
            //    var result = _repository.SaveFAQs(faqs);
            //    return Json(new { success = result.Success, message = result.Message });
            //}
            //catch (Exception ex)
            //{
            //    return Json(new { success = false, message = ex.Message });
            //}
        }
        [HttpGet]
        public IActionResult GetCountryCityPageBanner(int PageId, int bannertype)
        {
            if (bannertype == 1)// 1 Mean TOP Banner 
            {
                var exists = _commonDBContext.CommonCountryCityDynamicPageBannerImages.Where(x => x.PageId == PageId && x.BannerType == 1).FirstOrDefault();
                return Ok(exists);
            }
            else if (bannertype == 2)// 2 Mean Mid Banner 
            {
                if (_commonDBContext.CommonCountryCityDynamicPageBannerImages.Where(x => x.PageId == PageId).Count() > 1)
                {
                    var exists = _commonDBContext.CommonCountryCityDynamicPageBannerImages.Where(x => x.PageId == PageId && x.BannerType == 2).OrderByDescending(t => t.Id).FirstOrDefault();
                    return Ok(exists);
                }
            }
            return Ok(null);
        }
        public ResponseModel GetSelectedModulesForPackage(int module, int CountryEnum)
        {
            ResponseModel rm = new();
            try
            {
                if (module == (int)ProjectModule.Holiday) //holiday
                {
                    bool isindia = false;
                    bool isUAE = false;
                    if (CountryEnum == (int)CountryOriginEnum.India)
                        isindia = true;
                    else if (CountryEnum == (int)CountryOriginEnum.UAE)
                        isUAE = true;
                    var result = _Dbcontext.Package_Details.Where(x => x.StatusFlag == true && x.IsIndia == isindia && x.IsUAE == isUAE)
                    .Select(c => new CommonCountryCityDynamicPage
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
                else if (module == (int)ProjectModule.Activity)//Activity
                {
                    var result = _activityDBContext.ActivitiesDetails.Where(x => x.StatusFlag == true)
                   .Select(c => new ActivitiesCountryCityDynamicPage
                   {
                       Id = c.ActivityId,
                       Name = c.ActivityName ?? "",
                   })
                   .ToList();

                    rm.Data = result;

                    rm.Status = StatusEnums.success.ToString();
                }
                else if (module == (int)ProjectModule.Staycation)//staycation
                {
                    var result = _staycationDBContext.Staycations.Where(x => x.Status == true)
                    .Select(c => new StaycationCountryCityDynamicPage
                    {
                        Id = c.StaycationId,
                        Name = c.StaycationName ?? "",
                    })
                    .ToList();

                    rm.Data = result;

                    rm.Status = StatusEnums.success.ToString();
                }
                else if (module == (int)ProjectModule.Hotel)
                {
                    var result = _hotelDBcontext.Hotels.Where(x => x.isDeals)
                        .Select(c => new HotelCountryCityDynamicPage { Id = c.Hid, Name = c.Name }).ToList();
                    rm.Data = result;

                    rm.Status = StatusEnums.success.ToString();
                }
            }
            catch (Exception ex)
            {
                rm.Message = ex.Message;
                rm.Status = StatusEnums.error.ToString();
            }
            return rm;
        }
        [HttpGet]
        public IActionResult GetCountryCityPagePackage(int PageId)
        {
            var exists = _commonDBContext.CommonCountryCityDynamicPagePackage.Where(x => x.PageId == PageId).FirstOrDefault();
            return Ok(exists);
        }
        [HttpGet]
        public ResponseModel GetPageByCountryId(int id, int CountryEnum, int PageType)
        {
            ResponseModel rm = new();
            try
            {
                var PageList = _commonDBContext.CommonCountryCityDynamicPage
                    .Where(x =>x.Module == id)
                    //.Where(x => x.StatusFlag == true && x.Module == id)
                .Select(c => new CommonCountryCityDynamicPage
                {
                    Id = c.Id,
                    CountryEnum = c.CountryEnum,
                    PageType = c.PageType,
                    Name = c.Name + (c.CountryEnum == 1 ? " (" + CountryOriginEnum.India.ToString() + ")" : (c.CountryEnum == 2 ? " (" + CountryOriginEnum.UAE.ToString() + ")" : "")) ?? "",
                    StatusFlag=c.StatusFlag,
                })
                .OrderBy(x => x.Name)
                .ToList();
                if (id == (int)ProjectModule.Holiday)
                {
                    PageList = PageList.Where(x => x.CountryEnum == CountryEnum).ToList();
                }
                rm.Data = PageList;
                rm.Status = StatusEnums.success.ToString();
            }
            catch (Exception ex)
            {
                rm.Message = ex.Message;
                rm.Status = StatusEnums.error.ToString();
            }
            return rm;
        }
        //
        [HttpGet]
        public ResponseModel GetCountryCityPageById(int id)
        {
            ResponseModel rm = new();
            try
            {
                rm.Data = _commonDBContext.CommonCountryCityDynamicPage.Where(x =>x.Id == id).OrderBy(x=> x.Name).FirstOrDefault();
                //rm.Data = _commonDBContext.CommonCountryCityDynamicPage.Where(x => x.StatusFlag == true && x.Id == id).FirstOrDefault();
                rm.Status = StatusEnums.success.ToString();
            }
            catch (Exception ex)
            {
                rm.Message = ex.Message;
                rm.Status = StatusEnums.error.ToString();
            }
            return rm;
        }
        #endregion


        #region Country/City wise Pages New

        public IActionResult CountryCityPageNew()
        {
            ViewBag.CountryEnum = CountryEnumList;
            var ModuleEnum = Enum.GetValues(typeof(ProjectModule)).Cast<ProjectModule>()
                      .Select(e => new SelectListItem
                      {
                          Value = ((int)e).ToString(),
                          Text = e.ToString()
                      }).ToList();
            ViewBag.ModuleEnum = ModuleEnum;

            var MediaTypeEnum = Enum.GetValues(typeof(MediaTypeEnum)).Cast<MediaTypeEnum>()
                      .Select(e => new SelectListItem
                      {
                          Value = ((int)e).ToString(),
                          Text = e.ToString()
                      }).ToList();
            ViewBag.MediaTypeEnum = MediaTypeEnum;

            var CountryCityPageModuleEnum = Enum.GetValues(typeof(CountryCityPageModule)).Cast<CountryCityPageModule>()
                      .Select(e => new SelectListItem
                      {
                          Value = ((int)e).ToString(),
                          Text = e.ToString()
                      }).ToList();
            ViewBag.PageList = null;
            ViewBag.CountryCityPageModuleEnum = CountryCityPageModuleEnum;
            return View();
        }

        [HttpGet]
        public IActionResult GetCountryCityPagesList(int moduleId, int countryEnum)
        {
            var result = commonRepository.GetCountryCityPagesList(moduleId, countryEnum);

            return Json(new
            {
                status = result.Status,
                message = result.Message,
                data = result.Data
            });
        }

        [HttpGet]
        public IActionResult GetCountryCityPageByPageId(int id)
        {
            var result = commonRepository.GetCountryCityPageByPageId(id);

            return Json(new
            {
                status = result.Status,
                message = result.Message,
                data = result.Data
            });
        }

        [HttpPost]
        public JsonResult SaveCountryCityPagePage(CommonCountryCityDynamicPageDTO model)
        {
            return Json(commonRepository.SaveCountryCityPagePage(model));
        }

        [HttpGet]
        public IActionResult GetTopBannerByPageId(int pageId)
        {
            var dtoList = commonRepository.GetTopBannerByPageId(pageId);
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
                var banners = JsonConvert.DeserializeObject<List<CountryCityPageTopBannerDTO>>(dtoList);

                if (banners == null || banners.Count == 0)
                {
                    return Json(new ResponseModel
                    {
                        Status = StatusEnums.error.ToString(),
                        Message = "Invalid payload received."
                    });
                }

                List<CountryCityPageTopBannerDTO> entityList = new();
                int index = 1;

                foreach (var dto in banners)
                {
                    CountryCityPageTopBannerDTO entity;

                    var webFile = Request.Form.Files[$"WebImageFile_{index}"];
                    var mobileFile = Request.Form.Files[$"MobileImageFile_{index}"];
                    
                    
                    // GET OLD IF UPDATE
                    if (dto.Id > 0)
                    {
                        entity = commonRepository.GetTopBannerByBannerId(dto.Id);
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
                        entity = new CountryCityPageTopBannerDTO { PageId = dto.PageId };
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
                        entity.WebImageUrl = await UploadBannerImage(webFile, entity.WebImageUrl, _blobStorageService, dto.PageId);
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
                        entity.MobileImageUrl = await UploadBannerImage(mobileFile, entity.MobileImageUrl, _blobStorageService, dto.PageId);
                    }


                    entity.MediaType = dto.MediaType;
                    if (dto.MediaType == 1)
                    {
                        entity.WebAltTag = dto.WebAltTag;
                        entity.MobileAltTag = dto.MobileAltTag;
                        entity.VideoIframe = "";
                        entity.MobileVideoIframe = "";
                    }
                    else // VIDEO MODE
                    {
                        entity.VideoIframe = dto.VideoIframe;
                        entity.MobileVideoIframe = dto.MobileVideoIframe;
                        entity.WebImageUrl = "";
                        entity.MobileImageUrl = "";
                        entity.WebAltTag = "";
                        entity.MobileAltTag = "";
                    }

                    entityList.Add(entity);
                    index++;
                }

                // CALL REPOSITORY
                var response = commonRepository.SaveTopBannerList(entityList);

                return Json(response);
            }
            catch (Exception ex)
            {
                return Json(new ResponseModel { Status = StatusEnums.error.ToString(), Message = ex.Message });
            }
        }
        private async Task<string> UploadBannerImage(IFormFile newFile, 
        string existingPath, BlobStorageService blob,int pageId)
        {
            if (newFile == null || newFile.Length == 0)
                return existingPath;

            string fileName = _folderName + $"/CountryCityPage/Banner/{pageId}_{Guid.NewGuid()}{Path.GetExtension(newFile.FileName)}";

            using var stream = newFile.OpenReadStream();
            await blob.UploadFileAsync(stream, fileName, newFile.ContentType);

            return $"https://blueberry.azureedge.net/{fileName}";
        }

        [HttpGet]
        public IActionResult GetMidBannerByPageId(int pageId)
        {
            var dtoList = commonRepository.GetMidBannerByPageId(pageId);

            return Json(new ResponseModel
            {
                Status = StatusEnums.success.ToString(),
                Data = dtoList,
                Message = dtoList.Count == 0 ? "No Mid banner found" : "Mid banner List found"
            });
        }

        [HttpPost]
        public async Task<IActionResult> SaveMidBannerList(string dtoList,
        [FromServices] BlobStorageService _blobStorageService)
        {
            try
            {
                const long maxFileSize = 200 * 1024;
                var banners = JsonConvert.DeserializeObject<List<CountryCityPageMidBannerDTO>>(dtoList);

                if (banners == null || banners.Count == 0)
                {
                    return Json(new ResponseModel
                    {
                        Status = StatusEnums.error.ToString(),
                        Message = "Invalid payload received."
                    });
                }

                List<CountryCityPageMidBannerDTO> finalList = new();
                int index = 1;

                foreach (var dto in banners)
                {
                    CountryCityPageMidBannerDTO entity;

                    var webFile = Request.Form.Files[$"MidWebImageFile_{index}"];
                    var mobileFile = Request.Form.Files[$"MidMobileImageFile_{index}"];

                    

                    // GET OLD IF UPDATE
                    if (dto.Id > 0)
                    {
                        entity = commonRepository.GetMidBannerByBannerId(dto.Id);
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
                        if (webFile == null && mobileFile == null)
                        {
                            index++;
                            continue;
                        }
                        entity = new CountryCityPageMidBannerDTO { PageId = dto.PageId };
                    }


                    if (webFile != null)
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

                        entity.WebImageUrl = await UploadBannerImage(webFile, entity.WebImageUrl, _blobStorageService, dto.PageId);
                    }
                    if (mobileFile != null)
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
                        entity.MobileImageUrl = await UploadBannerImage(mobileFile, entity.MobileImageUrl, _blobStorageService, dto.PageId);
                    }

                    entity.WebAltTag = dto.WebAltTag;
                    entity.WebRedirectUrl = dto.WebRedirectUrl;
                    entity.MobileAltTag = dto.MobileAltTag;
                    entity.MobileRedirectRoute = dto.MobileRedirectRoute;
                    entity.StatusFlag = true;
                    

                    finalList.Add(entity);
                    index++;
                }

                var response = commonRepository.SaveMidBannerList(finalList);

                return Json(new ResponseModel
                {
                    Status = response.Status,
                    Message = response.Message
                });
            }
            catch (Exception ex)
            {
                return Json(new ResponseModel { Status = "error", Message = ex.Message });
            }
        }

        [HttpGet]
        public IActionResult GetServiceListByPageId(int pageId)
        {
            var result = commonRepository.GetServiceListByPageId(pageId);

            return Json(new ResponseModel
            {
                Status = StatusEnums.success.ToString(),
                Data = result,
                Message = ""
            });
        }


        [HttpPost]
        public async Task<IActionResult> SaveServiceList(string dtoList,
        [FromServices] BlobStorageService _blobStorageService)
        {
            try
            {
                const long maxFileSize = 200 * 1024;
                var services = JsonConvert.DeserializeObject<List<CountryCityPageServiceDTO>>(dtoList);

                if (services == null || services.Count == 0)
                {
                    return Json(new ResponseModel {
                        Status = StatusEnums.error.ToString(),
                        Message = "Invalid payload" 
                    });
                }

                List<CountryCityPageServiceDTO> finalList = new();
                int index = 1;

                foreach (var dto in services)
                {
                    var file = Request.Form.Files[$"IconFile_{index}"];
                    string? iconUrl = dto.IconUrl;

                    if (file != null &&(!dto.Data.IsNullOrEmpty()))
                    {
                        if (!file.ContentType.StartsWith("image/"))
                        {
                            return Json(new ResponseModel
                            {
                                Status = StatusEnums.error.ToString(),
                                Message = "Invalid file type. Only image files are allowed: " + dto.Position
                            });

                        }
                        if (file.Length > maxFileSize)
                        {
                            return Json(new ResponseModel
                            {
                                Status = StatusEnums.error.ToString(),
                                Message = "File size too large. Max allowed size is 200 KB: " + dto.Position
                            });
                        }
                        iconUrl = await UploadServiceIcon(file, dto.PageId, _blobStorageService);
                    }

                    dto.IconUrl = iconUrl;
                    if(!dto.Data.IsNullOrEmpty())
                    {
                        finalList.Add(dto);
                    }
                    index++;
                }

                var response = commonRepository.SaveServiceList(finalList);

                return Json(response);
            }
            catch (Exception ex)
            {
                return Json(new ResponseModel { Status = "error", Message = ex.Message });
            }
        }

        private async Task<string> UploadServiceIcon(IFormFile newFile,
        int pageId, BlobStorageService blob)
        {
            string fileName = _folderName + $"/CountryCityPage/Service/{pageId}_{Guid.NewGuid()}{Path.GetExtension(newFile.FileName)}";

            using var stream = newFile.OpenReadStream();
            await blob.UploadFileAsync(stream, fileName, newFile.ContentType);

            return $"https://blueberry.azureedge.net/{fileName}";
        }

        [HttpGet]
        public IActionResult GetCountryCityPageHeadingData(int pageId)
        {
            var heading = commonRepository.GetCountryCityPageHeadingData(pageId);

            return Json(new ResponseModel
            {
                Status = StatusEnums.success.ToString(),
                Data = heading
            });
        }

        [HttpPost]
        public JsonResult CountryCityDynamicPageHeadingNew(CommonCountryCityDynamicPageHeading model)
        {
            return Json(commonRepository.CountryCityDynamicPageHeadingNew(model));
        }

        [HttpGet]
        public IActionResult GetCountryCityPageRatingNew(int pageId)
        {
            var data = commonRepository.GetCountryCityPageRatingNew(pageId);

            return Json(new ResponseModel
            {
                Status = StatusEnums.success.ToString(),
                Data = data
            });
        }
        [HttpPost]
        public JsonResult CountryCityDynamicPageRatingNew(CommonCountryCityDynamicPageRaating model)
        {

            return Json(commonRepository.CountryCityDynamicPageRatingNew(model));
        }

        [HttpGet]
        public JsonResult GetPageFAQsNew(int pageId)
        {
            if (pageId <= 0)
            {
                return Json(new ResponseModel
                {
                    Status = StatusEnums.error.ToString(),
                    Message = "Invalid Page ID.",
                    Data = null
                });
            }

            var faqs = commonRepository.GetPageFAQsNew(pageId);

            return Json(new ResponseModel
            {
                Status = StatusEnums.success.ToString(),
                Data = faqs,
                Message = faqs == null || !faqs.Any() ? "No FAQs found." : ""
            });
        }

        [HttpPost]
        public JsonResult SaveFAQsNew([FromBody] List<CommonCountryCityDynamicPageFAQ> faqs)
        {
            var result = commonRepository.SaveFAQsNew(faqs);
            return Json(result);
        }

        [HttpGet]
        public IActionResult GetPopularDestinationList(int pageId)
        {
            var list = commonRepository.GetPopularDestinationList(pageId);

            return Json(new ResponseModel
            {
                Status = StatusEnums.success.ToString(),
                Data = list
            });
        }

        [HttpGet]
        public IActionResult GetPopularDestinationById(int id)
        {
            var dto = commonRepository.GetPopularDestinationById(id);

            if (dto == null)
            {
                return Json(new ResponseModel
                {
                    Status = StatusEnums.error.ToString(),
                    Message = "Record not found"
                });
            }

            return Json(new ResponseModel 
            {
                Status =StatusEnums.success.ToString(),
                Data = dto 
            });
        }


        [HttpPost]
        public async Task<IActionResult> SavePopularDestination(string dto,
        [FromServices] BlobStorageService _blobStorageService)
        {
            try
            {
                const long maxFileSize = 200 * 1024;

                var model = JsonConvert.DeserializeObject<CountryCityPagePopularDestinationsDTO>(dto);

                if (model == null)
                {
                    return Json(new ResponseModel
                    {
                        Status = StatusEnums.error.ToString(),
                        Message = "Invalid payload"
                    });
                }

                CountryCityPagePopularDestinationsDTO existing = model;

                if (model.Id > 0)
                {
                    existing = commonRepository.GetPopularDestinationById(model.Id);
                    if (existing == null)
                    {
                        return Json(new ResponseModel
                        {
                            Status = StatusEnums.error.ToString(),
                            Message = "Data not found."
                        });
                    }
                }

                var file = Request.Form.Files["PopularImageFile"];

                if (file != null)
                {
                    if (!file.ContentType.StartsWith("image/"))
                    {
                        return Json(new ResponseModel
                        {
                            Status = StatusEnums.error.ToString(),
                            Message = "Invalid file type. Only image files allowed."
                        });
                    }
                    if (file.Length > maxFileSize)
                    {
                        return Json(new ResponseModel
                        {
                            Status = StatusEnums.error.ToString(),
                            Message = "File too large. Max allowed 200 KB."
                        });
                    }
                    existing.ImageUrl = await UploadPopularImage(file,_blobStorageService, model.PageId);
                }

                // Assign incoming fields
                existing.AltTag = model.AltTag;
                existing.WebRedirectUrl = model.WebRedirectUrl;
                existing.MobileRedirectRoute = model.MobileRedirectRoute;
                existing.Name = model.Name;
                existing.SubName = model.SubName;
                existing.PageId = model.PageId;
                existing.StatusFlag = true;

                // Save to database
                var result = commonRepository.SavePopularDestination(existing);

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new ResponseModel
                {
                    Status = StatusEnums.error.ToString(),
                    Message = ex.Message
                });
            }
        }


        private async Task<string> UploadPopularImage(
        IFormFile newFile, BlobStorageService blob, int pageId)
        {
            string fileName = _folderName + $"/CountryCityPage/Popular/{pageId}_{Guid.NewGuid()}{Path.GetExtension(newFile.FileName)}";

            using var stream = newFile.OpenReadStream();
            await blob.UploadFileAsync(stream, fileName, newFile.ContentType);

            return $"https://blueberry.azureedge.net/{fileName}";
        }



        [HttpPost]
        public IActionResult DeletePopularDestination(int id)
        {
            var result = commonRepository.DeletePopularDestination(id);
            return Json(result);
        }

        #endregion


        public async Task<IActionResult> AppDevloper()
        {
            var (iOSVersion, androidVersion, googleApiStatus) = await commonRepository.GetVersionAndSettings();

            ViewBag.IOSVersion = iOSVersion?.IOSVersion;
            ViewBag.IOSPublishDate = iOSVersion?.IOSPublishDate;
            ViewBag.IOSVersionDescription = iOSVersion?.Description;

            ViewBag.AndroidVersion = androidVersion?.AndroidVersion;
            ViewBag.AndroidPublishDate = androidVersion?.AndroidPublishDate;
            ViewBag.AndroidVersionDescription = androidVersion?.Description;

            ViewBag.LiveStatus = googleApiStatus?.LiveStatus ?? false;
            ViewBag.UpdatedAt = googleApiStatus?.UpdatedAt;

            return View();
        }

        [HttpPost]
        public async Task<JsonResult> PublishNewVersion(string version, string description, string deviceType, string secretKey)
        {
            var res = await commonRepository.PublishNewVersionAsync(version, description, deviceType, secretKey);
            return Json(res);
        }

        [HttpPost]
        public async Task<JsonResult> PublishNewGoogleAPILiveStatus(bool liveStatus, string secretKey)
        {
            var res = await commonRepository.PublishNewGoogleAPILiveStatusAsync(liveStatus, secretKey);
            return Json(res);
        }
		#region referal
		[HttpGet]
		public async Task<IActionResult> ReferalTop()
		{
			var response = new ResponseModel();
			try
			{
				var data = await commonRepository.GetAllAsync();

				response.Status = data.Status;
				response.Data = data.Data;
				response.Message = data.Message;
			}
			catch (Exception ex)
			{
				response.Status = "Error";
				response.Message = ex.Message;
			}

			return View(response.Data as IEnumerable<ReferalTopEarners>);
		}


        [HttpGet]
        public async Task<IActionResult> CreateOrEdit(int? id)
        {
            ViewBag.CountryEnum = CountryEnumList;
            try
            {
                if (id == null)
                {
                    return PartialView("_CreateOrEdit", new ReferalTopEarners());
                }

                var apiResponse = await commonRepository.GetByIdAsync(id.Value);

                if (apiResponse.Status == "Success")
                {
                    var model = apiResponse.Data as ReferalTopEarners;
                    return PartialView("_CreateOrEdit", model);
                }
                else
                {
                    return PartialView("_CreateOrEdit", new ReferalTopEarners());
                }
            }
            catch (Exception ex)
            {
                return PartialView("_CreateOrEdit", new ReferalTopEarners());
            }
        }


        [HttpPost]
        public async Task<ResponseModel> Save(ReferalTopEarners model)
        {
            var response = new ResponseModel();

            try
            {
                ResponseModel result = await commonRepository.SaveAsync(model);

                if (result.Status == "Success")
                {
                    response.Status = "Success";
                    response.Message = model.Id == 0 ? "New Earner Created Successfully!" : "Earner Updated Successfully!";
                }
                else
                {
                    response.Status = "Error";
                    response.Message = "Failed to save data!";
                }
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = ex.Message;
            }

            return response;
        }

        [HttpPost]
        public async Task<ResponseModel> Delete(int id)
        {
            var response = new ResponseModel();

            try
            {
                bool status = true;

                ResponseModel result = await commonRepository.DeleteAsync(id);
                if (result.Status == "Success")
                {
                    status = true;
                        
                }
                else
                {
                    status = false;
                }

                response.Status = status ? "Success" : "Error";
                response.Message = status ? "Record deleted successfully" : "Delete failed!";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = ex.Message;
            }

            return response;
        }

        [HttpPost]
        public async Task<ResponseModel> ToggleStatus(int id)
        {
            var response = new ResponseModel();

            try
            {
                bool status = true;
                ResponseModel result = await commonRepository.ToggleStatusAsync(id);
                if (result.Status == "Success")
                {
                    status = true;

                }
                else
                {
                    status = false;
                }
                response.Status = status ? "Success" : "Error";
                response.Message = status ? "Status updated successfully" : "Failed to update status!";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = ex.Message;
            }

            return response;
        }

        #endregion
        #region CaptureMoments

        [HttpGet]
        public async Task<IActionResult> CaptureMomentsList(ProjectModule? module)
        {
            ResponseModel res;

            if (module.HasValue)
            {
                res = await commonRepository.CaptureGetByModuleAsync(module.Value);
                ViewBag.SelectedModule = module.Value;
            }
            else
            {
                res = await commonRepository.CaptureGetAllAsync();
                ViewBag.SelectedModule = null;
            }

            return View(res.Data as IEnumerable<CaptureMoments>);
        }

        [HttpGet]
        public async Task<IActionResult> CaptureMomentsCreateOrEdit(int? id)
        {
            ViewBag.CountryEnum = CountryEnumList;
            if (id == null)
                return PartialView("_CaptureMomentsForm", new CaptureMoments());

            var res = await commonRepository.CaptureGetByIdAsync(id.Value);
            return PartialView("_CaptureMomentsForm", res.Data as CaptureMoments);
        }

        [HttpPost]
        public async Task<ResponseModel> SaveCaptureMoments(ProjectModule Module,CountryOriginEnum countryOrigin ,List<IFormFile> ImageFiles)
        {
            var response = new ResponseModel();
            try
            {
                if (ImageFiles == null || ImageFiles.Count == 0)
                {
                    return new ResponseModel
                    {
                        Status = "Error",
                        Message = "No image selected."
                    };
                }

                foreach (var file in ImageFiles)
                {
                    using var stream = file.OpenReadStream();
                    string extension = Path.GetExtension(file.FileName);
                    string fileName = _folderName + $"/common/capturemoment-{Guid.NewGuid()}{extension}";
                    string uploadedUrl = await _blobService.UploadFileAsync(stream, fileName, file.ContentType);

                    if (!string.IsNullOrEmpty(uploadedUrl))
                    {
                        var newMoment = new CaptureMoments
                        {
                            ImagePath = uploadedUrl,
                            Module = Module,   // Selected module applies to all images
                            CountryEnum = countryOrigin,
                            StatusFlag = true
                        };

                        await commonRepository.CaptureSaveAsync(newMoment);
                    }
                }

                response.Status = "Success";
                response.Message = "Images uploaded successfully!";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = ex.Message;
            }

            return response;
        }



        [HttpPost]
        public async Task<ResponseModel> ToggleStatusCaptureMoment(int id)
        {
            return await commonRepository.CaptureToggleStatusAsync(id);
        }

        [HttpPost]
        public async Task<ResponseModel> DeleteCaptureMoment(int id)
        {
            return await commonRepository.CaptureDeleteAsync(id);
        }

        #endregion
        #region Customer Experience

        [HttpGet]
        public async Task<IActionResult> CustomerExperienceList()
        {
            var res = await commonRepository.GetAllExperiencesAsync();
            return View(res.Data as IEnumerable<CustomerExperience>);
        }

        [HttpPost]
        public async Task<ResponseModel> UpdateExperienceStatus(int id, int status)
        {
            return await commonRepository.UpdateExperienceStatusAsync(id, status);
        }

        [HttpGet]
        public async Task<IActionResult> GetExperienceMedia(int id)
        {
            var res = await commonRepository.GetExperienceMediaByIdAsync(id);
            return PartialView("_ExperienceMediaModal", res.Data);
        }
        [HttpGet]
        public async Task<IActionResult> CreateOrEditExperience(int? id)
        {
            ViewBag.CountryEnum = CountryEnumList;
            if (id == null)
                return PartialView("_ExperienceForm", new CustomerExperience());

            var res = await commonRepository.GetExperienceByIdAsync(id.Value);
            return PartialView("_ExperienceForm", res.Data);
        }

        [HttpPost]
        public async Task<ResponseModel> SaveExperience(CustomerExperience model, List<IFormFile> mediaFiles)
        {
            var response = await commonRepository.SaveExperienceAsync(model);

            if (mediaFiles != null && mediaFiles.Any())
            {
                List<ExperienceMedia> mediaModel = new();
                foreach (var file in mediaFiles)
                {
                    using var stream = file.OpenReadStream();

                    string extension = Path.GetExtension(file.FileName);
                    string fileName = _folderName + $"/common/experience/media-{Guid.NewGuid()}{extension}";
                    string uploadedUrl = await _blobService.UploadFileAsync(stream, fileName, file.ContentType);

                    mediaModel.Add(new ExperienceMedia
                    {
                        ExperienceId = model.Id,
                        FilePath = uploadedUrl,
                        Type = (file.ContentType.Contains("video") ? 2 : 0),
                        StatusFlag = true
                    });
                }

                await commonRepository.SaveExperienceMediaAsync(mediaModel);
            }

            return response;
        }


        #endregion
        [HttpGet]
        public async Task<IActionResult> EngageList(string search = "", EngageModule? moduleType = null, int page = 1, int pageSize = 10)
        {
            var res = await commonRepository.EngageGetPagedAsync(search, moduleType, page, pageSize);

            ViewBag.Search = search;
            ViewBag.ModuleType = moduleType;

            return View(res.Data);
        }


        [HttpGet]
        public async Task<IActionResult> EngageCreateEdit(int? id)
        {
            ViewBag.CountryEnum = CountryEnumList;
            EngagePopup model = new EngagePopup();

            if (id.HasValue && id.Value > 0)
            {
                var res = await commonRepository.EngageGetByIdAsync(id.Value);
                if (res.Status == "Success" && res.Data != null)
                    model = res.Data as EngagePopup;
            }

            return PartialView("_EngageForm", model);
        }


        [HttpPost]
        public async Task<ResponseModel> SaveEngage(EngagePopup model, IFormFile ThumbnailFile)
        {
            EngagePopup entity;
            ResponseModel response = new ResponseModel();
            try
            {
                if (model.RedirectionLink == null) model.RedirectionLink = "";

                if (model.Id > 0)
                {
                    var res = await commonRepository.EngageGetByIdAsync(model.Id);
                    entity = res.Data as EngagePopup;

                    if (entity == null)
                        return new ResponseModel { Status = "Error", Message = "Data not found!" };

                    // Update Existing Fields
                    entity.Title = model.Title;
                    entity.Description = model.Description;
                    entity.RedirectionLink = model.RedirectionLink;
                    entity.Minutes = model.Minutes;
                    entity.CountryEnum = model.CountryEnum;
                    entity.ModuleType = model.ModuleType;
                }
                else
                {
                    entity = new EngagePopup
                    {
                        Title = model.Title,
                        Description = model.Description,
                        RedirectionLink = model.RedirectionLink,
                        Minutes = model.Minutes,
                        CountryEnum = model.CountryEnum,
                        ModuleType = model.ModuleType,
                        StatusFlag = true
                    };
                }

                // Blob upload only if new file provided
                if (ThumbnailFile != null)
                {
                    using var stream = ThumbnailFile.OpenReadStream();
                    string fileName = $"engage/{Guid.NewGuid()}{Path.GetExtension(ThumbnailFile.FileName)}";
                    entity.Thumbnail = await _blobService.UploadFileAsync(stream, fileName, ThumbnailFile.ContentType);
                }

                return await commonRepository.EngageSaveAsync(entity);
            }
            catch(Exception ex)
            {
                response.Status = "Error";
                response.Message = ex.Message.ToString();

                return response;
               
            }
        }



        [HttpPost]
        public async Task<ResponseModel> ToggleEngage(int id)
        {
            return await commonRepository.EngageToggleStatusAsync(id);
        }

        [HttpPost]
        public async Task<ResponseModel> DeleteEngage(int id)
        {
            return await commonRepository.EngageDeleteAsync(id);
        }



    }
}
