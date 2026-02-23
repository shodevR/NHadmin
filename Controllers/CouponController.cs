using ClosedXML.Excel;
using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages.Infrastructure;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.IdentityModel.Tokens;
using NHBackendMigration.Constant;
using NHBackendMigration.Interface;
using NHBackendMigration.Migrations;
using NHBackendMigration.Models;
using NHBackendMigration.Services;
using NHBackendMigration.ViewModel;
using System.Collections.Generic;
using System.IO.Packaging;
using System.Reflection;

namespace NHBackendMigration.Controllers
{
    public class CouponController : Controller
    {
        private readonly ICouponRepository _repository;
        public readonly IHttpContextAccessor _contextAccessor;
        private readonly CouponDbContext _CouponDbcontext;
        private readonly string _folderName = "nhmigration";
        public List<SelectListItem> CountryEnumList;
        public CouponController(ICouponRepository repository, CouponDbContext _context, IHttpContextAccessor contextAccessor)
        {
            _repository = repository;
            _contextAccessor = contextAccessor;
            _CouponDbcontext = _context;
            CountryEnumList = Enum.GetValues(typeof(CountryOriginEnum))
                            .Cast<CountryOriginEnum>()
                            .Select(e => new SelectListItem
                            {
                                Value = ((int)e).ToString(),
                                Text = e.ToString()
                            })
                            .ToList();
        }

        #region Coupon
        
        public async Task<IActionResult> Create(int CouponId = 0)
        {
            if (CouponId > 0 && (!_repository.IsCouponAvalable(CouponId)))
            {
                return RedirectToAction("index");
            }

            ViewBag.CouponId = CouponId;
            ViewBag.CountryEnum = CountryEnumList;
            var categories = _repository.GetCategoryById().Where(c => c.IsActive == 1).ToList();
            ViewBag.Categories = categories;


            var UserList= await _repository.GetUserListAsync();
            ViewBag.UserList = UserList;

            

            var data = _repository.GetCouponById(CouponId) ?? new CouponEnt();

            int country = data.CountryEnum;

            var Holidays = await _repository.GetHolidayListAsync(country);
            ViewBag.HolidaysList = Holidays;


            var ModuleList = Enum.GetValues(typeof(CouponsModuls))
                     .Cast<CouponsModuls>()
                     .Select(e => new SelectListItem
                     {
                         Value = ((int)e).ToString(),
                         Text = e.ToString()
                     }).ToList();
            ViewBag.ModuleList = ModuleList;


            var Activity = await _repository.GetActivityListAsync();
            ViewBag.ActivityList = Activity;


            var Staycations = await _repository.GetStaycationListAsync();
            ViewBag.StaycationsList = Staycations;

            var Visa = await _repository.GetVisaListAsync();
            ViewBag.VisaList = Visa;

            

            return View(data);
        }

        [HttpGet]
        [Route("Coupon/GetHolidayListAsync")]
        public async Task<IActionResult> GetHolidayListAsync(int CountryEnum = 1)
        {
            try
            {
                var result = await _repository.GetHolidayListAsync(CountryEnum);

                return Ok(new
                {
                    Status = "success",
                    Message = "Holiday list fetched successfully.",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Status = "error",
                    Message = ex.Message
                });
            }
        }

        [HttpGet]
        [Route("Coupon/GetActivityListAsync")]
        public async Task<IActionResult> GetActivityListAsync()
        {
            try
            {
                var result = await _repository.GetActivityListAsync();

                return Ok(new
                {
                    Status = "success",
                    Message = "Activity list fetched successfully.",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Status = "error",
                    Message = ex.Message
                });
            }
        }

        [HttpGet]
        [Route("Coupon/GetStaycationListAsync")]
        public async Task<IActionResult> GetStaycationListAsync()
        {
            try
            {
                var result = await _repository.GetStaycationListAsync();

                return Ok(new
                {
                    Status = "success",
                    Message = "Staycation list fetched successfully.",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Status = "error",
                    Message = ex.Message
                });
            }
        }
        [HttpGet]
        [Route("Coupon/GetVisaListAsync")]
        public async Task<IActionResult> GetVisaListAsync()
        {
            try
            {
                var result = await _repository.GetVisaListAsync();

                return Ok(new
                {
                    Status = "success",
                    Message = "Visa list fetched successfully.",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    Status = "error",
                    Message = ex.Message
                });
            }
        }


        [HttpPost]
        public async Task<IActionResult> CreateOrUpdateCoupon(
        CouponEnt couponEnt,
        IFormFile? ImagePathFile, IFormFile? BannerImagePathFile,
        IFormFile? MobileImagePathFile, IFormFile? MobileBannerImagePathFile,
        [FromServices] BlobStorageService _blobStorageService)
        {
            const long maxFileSize = 200 * 1024;
            string fileErrorMsg = "Invalid file type or file size exceeds 200 KB limit.";

            if (couponEnt.Id > 0)
            {
                var existing = _repository.GetCouponImageById(couponEnt.Id);

                // Retain existing images by default
                couponEnt.ImagePath = existing?.ImagePath;
                couponEnt.BannerImagePath = existing?.BannerImagePath;
                couponEnt.MobileImagePath = existing?.MobileImagePath;
                couponEnt.MobileBannerImagePath = existing?.MobileBannerImagePath;

                // Upload if new file provided
                couponEnt.ImagePath = await ValidateAndUpload(ImagePathFile, couponEnt.ImagePath, _blobStorageService, couponEnt.Id, "Web Card Image");
                if (couponEnt.ImagePath == null) return Json(new ResponseModel { Status = "error", Message = fileErrorMsg + "Web Card Image" });

                couponEnt.BannerImagePath = await ValidateAndUpload(BannerImagePathFile, couponEnt.BannerImagePath, _blobStorageService, couponEnt.Id, "Web Banner Image");
                if (couponEnt.BannerImagePath == null) return Json(new ResponseModel { Status = "error", Message = fileErrorMsg + "Web Banner Image" });

                couponEnt.MobileImagePath = await ValidateAndUpload(MobileImagePathFile, couponEnt.MobileImagePath, _blobStorageService, couponEnt.Id, "Mobile Card Image");
                if (couponEnt.MobileImagePath == null) return Json(new ResponseModel { Status = "error", Message = fileErrorMsg + "Mobile Card Image" });

                couponEnt.MobileBannerImagePath = await ValidateAndUpload(MobileBannerImagePathFile, couponEnt.MobileBannerImagePath, _blobStorageService, couponEnt.Id, "Mobile Banner Image");
                if (couponEnt.MobileBannerImagePath == null) return Json(new ResponseModel { Status = "error", Message = fileErrorMsg + "Mobile Banner Image" });
            }
            else
            {
                couponEnt.ImagePath = "";
                couponEnt.BannerImagePath = "";
                couponEnt.MobileImagePath = "";
                couponEnt.MobileBannerImagePath = "";
            }

            var saveResponse = _repository.CreateOrUpdateCoupon(couponEnt);

            return Json(new ResponseModel
            {
                Status = saveResponse.Status,
                Message = saveResponse.Message,
                Data = saveResponse.Data
            });
        }
        private async Task<string?> ValidateAndUpload(
        IFormFile? newFile,
        string? existingPath,
        BlobStorageService blob,
        int id,
        string imageType)
        {
            const long maxFileSize = 200 * 1024; // 200 KB

            if (newFile == null || newFile.Length == 0)
                return existingPath; // Keep existing

            if (!newFile.ContentType.StartsWith("image/") || newFile.Length > maxFileSize)
                return null; // Return error recognition

            string fileName = _folderName + $"/Coupon/{id}_{Guid.NewGuid()}{Path.GetExtension(newFile.FileName)}";

            using var stream = newFile.OpenReadStream();
            await blob.UploadFileAsync(stream, fileName, newFile.ContentType);

            return $"https://blueberry.azureedge.net/{fileName}";
        }


        private async Task<string?> UploadOrRetain(string? oldPath, IFormFile? newFile, BlobStorageService blob, int Id)
        {
            if (newFile == null || newFile.Length == 0)
                return oldPath;

            // validate 200kb + image only
            if (!newFile.ContentType.StartsWith("image/") || newFile.Length > 200 * 1024)
                return oldPath;

            string fileName = Path.Combine(_folderName, "Coupon", +Id + Path.GetRandomFileName() + Path.GetExtension(newFile.FileName)).Replace("\\", "/");

            using var stream = newFile.OpenReadStream();
            var fileUrl = await blob.UploadFileAsync(stream, fileName, newFile.ContentType);
            string finalpath= "https://blueberry.azureedge.net/" + fileName;
            return finalpath;
        }


        public IActionResult Index()
        {

            var ModuleList = Enum.GetValues(typeof(CouponsModuls))
                     .Cast<CouponsModuls>()
                     .Select(e => new SelectListItem
                     {
                         Value = ((int)e).ToString(),
                         Text = e.ToString()
                     }).ToList();
            ViewBag.ModuleList = ModuleList;

            var categories = _repository.GetCategoryById().Where(c => c.IsActive == 1).ToList();
            ViewBag.Categories = categories;
            ViewBag.CountryEnum = CountryEnumList;

            return View();
        }


        [HttpPost]
        public ActionResult GetCouponList([FromBody] SCouponList data)
        {
            try
            {
                var (CouponList, TotalPage, TotalCoupon) = _repository.GetCouponList(data);

                int itemsPerPage = data.PageSize;
                int currentPage = data.PageId;
                int index = (currentPage - 1) * itemsPerPage + 1;

                return Ok(new
                {
                    CouponList,
                    TotalPage,
                    TotalCoupon,
                    index
                });
            }
            catch (Exception ex)
            {
                // Log the exception (optional)
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        [HttpPost]
        public JsonResult UpdateCouponStatus(int couponId, int newStatus)
        {
            var result = _repository.UpdateCouponStatus(couponId, newStatus);
            return Json(result);
        }

        [HttpPost]
        public ActionResult ExportCouponList([FromBody] SCouponList data)
        {
            try
            {
                data.PageSize = 1000000; // Fetch all records for export

                var (couponList, totalPage, totalCount) = _repository.GetCouponList(data);

                var fileBytes = ExcelExporter.GenerateExcel(couponList); // existing exporter

                return File(
                    fileBytes,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "Coupons.xlsx"
                );
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error exporting coupon list: " + ex.Message);
            }
        }

        public IActionResult CategoryMaster()
        {
            ViewBag.Categories = _repository.GetCategoryById(0);
            return View();
        }


        [HttpGet]
        public IActionResult GetCategory(int CategoryId)
        {
            try
            {
                var result = _repository.GetCategoryById(CategoryId);

                // If no record returned
                if (result == null || result.Count == 0)
                {
                    return Json(new ResponseModel
                    {
                        Status = StatusEnums.error.ToString(),
                        Message = "Category not found.",
                        Data = null
                    });
                }

                // Return the first item (since repo returns list)
                return Json(new ResponseModel
                {
                    Status = StatusEnums.success.ToString(),
                    Message = "Category fetched successfully.",
                    Data = result.FirstOrDefault()
                });
            }
            catch (Exception ex)
            {
                return Json(new ResponseModel
                {
                    Status = StatusEnums.error.ToString(),
                    Message = ex.Message,
                    Data = null
                });
            }
        }


        [HttpPost]
        public IActionResult SaveCategory([FromBody] CategoryEnt ent)
        {
            if (ent == null)
                return BadRequest("Invalid request.");

            var result = _repository.SaveCategory(ent);
            return Json(result);
        }


        public IActionResult CouponDescription(int CouponId=0)
        {
            if(CouponId==0)
            {
                return RedirectToAction("index");
            }

            if (CouponId > 0 && (!_repository.IsCouponAvalable(CouponId)))
            {
                return RedirectToAction("index");
            }

            ViewBag.CouponId=CouponId;
            return View();
        }


        [HttpGet]
        public IActionResult GetCouponDescriptionByCouponId(int couponId)
        {
            try
            {
                var list = _repository.GetCouponDescriptionByCouponId(couponId);

                // If no data found → return default empty object
                if (list == null || list.Count == 0)
                {
                    list = new List<CouponDetailEnt>
                    {
                        new CouponDetailEnt
                        {
                            Id = 0,
                            CouponId = couponId,
                            FieldName = "",
                            FieldValue = ""
                        }
                    };
                }

                return Json(new ResponseModel
                {
                    Status = StatusEnums.success.ToString(),
                    Message = "Coupon Description fetched successfully.",
                    Data = list
                });
            }
            catch (Exception ex)
            {
                return Json(new ResponseModel
                {
                    Status = StatusEnums.error.ToString(),
                    Message = ex.Message,
                    Data = null
                });
            }
        }

        [HttpPost]
        public IActionResult SaveCouponDescription([FromBody] CouponDescriptionSaveModel model)
        {
            try
            {
                var res = _repository.SaveCouponDescription(model);
                return Json(res);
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


        public IActionResult CouponStatement()
        {
            var data = _repository.GetStatementDetail();
            ViewBag.CouponStatement = data;
            return View();
        }

        [HttpPost]
        public IActionResult SaveCouponStatement([FromBody] StatementDetailDTO model)
        {
            try
            {
                var result = _repository.SaveCouponStatement(model);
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

        #endregion


    }
}