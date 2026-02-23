using Microsoft.AspNetCore.Mvc;

using NHBackendMigration.Models;
using NHBackendMigration.Repositories;
using static NHBackendMigration.Models.VisaService;
using System.IO;
using NuGet.Packaging.Signing;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using NHBackendMigration.Services;
using NHBackendMigration.ViewModel;
using NuGet.Protocol.Core.Types;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using NHBackendMigration.Constant;
using NHBackendAPIMigration.Services;
using System.Linq.Expressions;
using ClosedXML.Excel;

namespace NHBackendMigration.Controllers
{
    public class VisaController : Controller
    {
        private readonly string _folderName1 = "nhmigration/Visa";
        private readonly ImageUploadService _imageUploadService;
        private readonly VisaDBContext _VisadbContext;
        private readonly CommonDbContext _context;
        private readonly IVisaRepository _visaRepository;
        private readonly string _containerName = "adminpanel";
        private readonly string _folderName = "nhmigration";
        public VisaController(IVisaRepository visaRepository, VisaDBContext context, ImageUploadService imageUploadService, CommonDbContext Commoncontext)
        {
            _visaRepository = visaRepository;
            _VisadbContext = context;
            _imageUploadService = imageUploadService;
            _context = Commoncontext;


        }
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult FAQ(string visaid)
        {

            if (string.IsNullOrEmpty(visaid))
            {
                return BadRequest("VisaId is required.");
            }

            ViewBag.VisaId = visaid;
            return View();
        }
        public IActionResult Create(string visaid)
        {


            TempData["Visaid"] = visaid;

            if (!string.IsNullOrEmpty(visaid))
            {

                var editdata = EditVisa(visaid);

                return View("Edit", editdata);
            }
            else
            {
                return View();
            }

        }
        public IActionResult Update()
        {
            TempData["viewname"] = "update";
            return View();
        }
        public IActionResult List()
        {
            return View("");
        }
        public IActionResult Visalist()
        {
            return View("VisaLIST");
        }
        public IActionResult Description(string visaid)
        {
            if (string.IsNullOrEmpty(visaid))
            {
                return BadRequest("VisaId is required.");
            }

            ViewBag.VisaId = visaid;
            return View();
        }
        public IActionResult Image(string visaid)
        {
            if (string.IsNullOrEmpty(visaid))
            {
                return BadRequest("VisaId is required.");
            }

            ViewBag.VisaId = visaid;
            return View();
        }
        public IActionResult Options(string visaid)
        {
            if (string.IsNullOrEmpty(visaid))
            {
                return BadRequest("VisaId is required.");
            }

            ViewBag.VisaId = visaid;
            return View();
        }
        public IActionResult Price(string visaid)
        {
            if (string.IsNullOrEmpty(visaid))
            {
                return BadRequest("VisaId is required.");
            }

            ViewBag.VisaId = visaid;
            return View();
        }
        public JsonResult GetCountries(int? continentId)
        {
            var countries = _visaRepository.GetCountryMasters(continentId);
            return Json(countries);
        }
        public JsonResult getContinents()
        {
            var Continents = _visaRepository.GetContinentMasters();
            return Json(Continents);
        }
        public JsonResult GetCountryContinent(int countryId)
        {
            var continentId = _visaRepository.GetContinentByCountryId(countryId);
            return Json(continentId);
        }


        public JsonResult GetNationalitiesAndResidencies()
        {
            var result = _visaRepository.GetNationalitiesAndResidencies();
            return Json(result);
        }

        public JsonResult GetVisaDetailsList()
        {
            var result = _visaRepository.GetVisaDetails();
            return Json(result);
        }
        [HttpPost]
        public IActionResult ExportVisa(string SearchText, int CountryId)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("VisaList");
                //SStaycationList sStaycationList = new SStaycationList();
                List<Listofvisa> obj_RS = _visaRepository.ExportVisaDetails(SearchText, CountryId);
                //ResponseModel obj_RS = _repository.StaycationList(sStaycationList);
                //StaycationListResponse data = (StaycationListResponse)obj_RS.Data;
                //List<BookingViewData> data = _repository.GetBookings(0, FromDate, ToDate, "", "", 10000000, 1).Result;
                // Add headers
                worksheet.Cell(1, 1).Value = "Visa Id";
                worksheet.Cell(1, 2).Value = "Visa Name";
                worksheet.Cell(1, 3).Value = "Slug";
                worksheet.Cell(1, 4).Value = "Status Flag";
                worksheet.Cell(1, 5).Value = "Country";
                worksheet.Cell(1, 6).Value = "Processing Time";

                // Add data
                for (int i = 0; i < obj_RS.Count; i++)
                {
                    var item = obj_RS[i];
                    worksheet.Cell(i + 2, 1).Value = item.VisaId;
                    worksheet.Cell(i + 2, 2).Value = item.VisaName;
                    worksheet.Cell(i + 2, 3).Value = item.Slug;
                    worksheet.Cell(i + 2, 4).Value = item.StatusFlag;
                    worksheet.Cell(i + 2, 5).Value = item.Country;
                    worksheet.Cell(i + 2, 6).Value = item.Processingtime;
                    //worksheet.Cell(i + 2, 7).Value = item.Status;

                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    stream.Position = 0;
                    return File(stream.ToArray(),
                                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                "VisaList.xlsx");
                }
            }
            //var result = _visaRepository.GetVisaDetails();
            //return Json(result);
        }

        [HttpPost]
        public IActionResult CreateVisaDetails([FromBody] SVisaDetailsEnt model) //n
        {
            if (model == null)
            {
                return BadRequest("Invalid data received");
            }
            var createdVisa = _visaRepository.SaveVisaDetails(model);

            // return Ok(new { message = createdVisa });;
            return Ok(createdVisa);

        }

        public IActionResult EditVisaDetails([FromBody] SVisaDetailsEnt model)
        {
            if (model == null)
            {
                return BadRequest("Invalid data received");
            }

            var Result = _visaRepository.EditVisaDetails(model);

            // var Result= _visaRepository.EditVisaDetails(model);
            if (Result.Message == "Visa details saved successfully!")
            {
                return Ok(Result);
            }
            else if (Result.Message.Contains("Internal server error"))
            {
                return StatusCode(500, "Internal server error: " + Result.Message);
            }

            return Json(Result);
        }
        public VisaViewModel EditVisa(string visaid)
        {
            VisaViewModel visaViewModel = new VisaViewModel();
            visaViewModel = _visaRepository.EditVisa(visaid);

            return visaViewModel;
        }


        [HttpPost]
        public JsonResult SaveVisaDescription(Descriptiomodel model)
        {
            string Result = string.Empty;
            if (model == null || model.VisaId <= 0)
            {
                return Json(new { Status = 0, Message = "Invalid Data!" });
            }
            Result = _visaRepository.SaveVisaDescription(model);
            if (Result == "Visa description updated successfully!")
            {
                return Json(new { Status = 1, Message = Result });
            }
            else if (Result.Contains("Error"))
            {
                return Json(new { Status = 0, Message = Result });
            }
            return Json(Result);

        }

        [HttpGet]
        public JsonResult GetVisaFAQs(int visaId)
        {
            if (visaId <= 0)
            {
                return Json("Invalid Visa ID");
            }
            List<FAQ> faqs = new List<FAQ>();
            faqs = _visaRepository.GetVisaFAQs(visaId);
            if (faqs == null || !faqs.Any())
            {
                return Json("No FAQs found for the given Visa ID.");
            }

            return Json(faqs);
        }
        [HttpGet]
        public IActionResult GetVisaDescription(int visaId)
        {
            if (visaId <= 0)
            {
                return BadRequest("Invalid Visa ID");
            }

            try
            {
                var result = _visaRepository.GetVisaDescriptionAsync(visaId);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public IActionResult GetVisaOptions(int visaId)
        {
            if (visaId <= 0)
            {
                return BadRequest("Invalid Visa ID");
            }

            try
            {
                var visaOptionDetails = _visaRepository.GetVisaOptions(visaId);
                return Ok(new { visaOptionDetails });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public IActionResult GetimageOptions(int visaId)
        {
            if (visaId <= 0)
            {
                return BadRequest("Invalid Visa ID");
            }

            try
            {
                var visaimageDetails = _visaRepository.GetimageOptions(visaId);
                return Ok(new { visaimageDetails });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }


        }


        public async Task<IActionResult> UploadFilesAsync(IFormCollection form)
        {
            try
            {
                var result = await _visaRepository.UploadFilesAsync(form);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Error occurred: " + ex.Message);
            }
        }



        [HttpPost]
        public JsonResult ImageAction(int ImageId, string Action, string visaid)
        {
            try
            {
                int visaIdInt = Convert.ToInt32(visaid);
                var result = _visaRepository.PerformImageAction(ImageId, Action, visaIdInt);
                return Json(new { success = result.Success, message = result.Message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }


        [HttpPost]
        public JsonResult SaveVisaOptions(int VisaId, [FromBody] List<VisaOptionEnt> visaOptions)
        {
            try
            {
                var result = _visaRepository.SaveVisaOptions(VisaId, visaOptions);
                return Json(new { Status = result.Success ? 1 : 0, Message = result.Message });
            }
            catch (Exception ex)
            {
                return Json(new { Status = 0, Message = "Error: " + ex.Message });
            }
        }


        [HttpGet]
        public JsonResult GetVisaBuying(int VisaId)
        {
            try
            {
                var visaBuyingData = _visaRepository.GetVisaBuying(VisaId);

                if (visaBuyingData == null || !visaBuyingData.Any())
                {
                    return Json(new { Status = 0, Message = "No buying price data found." });
                }

                return Json(visaBuyingData);
            }
            catch (Exception ex)
            {
                return Json(new { Status = 0, Message = "Error: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult SaveVisaBuying(int VisaId, List<VisaBuyingEnt> data)
        {
            try
            {
                var result = _visaRepository.SaveVisaBuying(VisaId, data);
                return Json(new { Status = result.Success ? 1 : 0, Message = result.Message });
            }
            catch (Exception ex)
            {
                return Json(new { Status = 0, Message = "Error: " + ex.Message });
            }
        }

        [HttpPost]
        public JsonResult SaveFAQs([FromBody] List<FAQ> faqs)
        {
            try
            {
                var result = _visaRepository.SaveFAQs(faqs);
                return Json(new { success = result.Success, message = result.Message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        [HttpPost]
        public JsonResult DeleteVisaOption(int VisaOptionId)
        {
            try
            {
                var result = _visaRepository.DeleteVisaOption(VisaOptionId);
                return Json(new { success = result.Success, message = result.Message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }


        [HttpPost]
        public JsonResult UpdateFAQ([FromBody] FAQ updatedFaq)
        {
            var result = _visaRepository.UpdateFAQ(updatedFaq);
            return Json(new { success = result.Success, message = result.Message });
        }

        [HttpPost]
        public JsonResult DeleteFAQ([FromBody] int id)
        {
            var result = _visaRepository.DeleteFAQ(id);
            return Json(new { success = result.Success, message = result.Message });
        }

        [HttpPost]
        public IActionResult UpdateAlternateText([FromBody] UpdateAlternateTextModel model)
        {
            var result = _visaRepository.UpdateAlternateText(model);
            return Json(new { success = result.Success, message = result.Message });
        }

        [HttpPost]
        public JsonResult DeleteDescription(int id)
        {
            var result = _visaRepository.DeleteDescription(id);
            return Json(new { Status = result.Success ? 1 : 0, Message = result.Message });
        }

        [HttpPost]
        public JsonResult UpdateVisaStatus(int visaId, int status)
        {
            try
            {
                using (var db = _VisadbContext)
                {
                    var visa = db.VisaDetails.FirstOrDefault(v => v.VisaId == visaId);
                    if (visa != null)
                    {
                        visa.StatusFlag = status == 1 ? true : false;
                        db.SaveChanges();
                        return Json(new { success = true, message = "Status updated successfully!" });
                    }
                    else
                    {
                        return Json(new { success = false, message = "Visa not found!" });
                    }
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        #region Visa Facilities
        public IActionResult VisaFacilities()
        {
            return View();
        }
        public JsonResult GetVisaFacilities()
        {
            ResponseModel data = _visaRepository.GetVisaFacilities();
            List<VisaFacilityList> res = new List<VisaFacilityList>();
            res = (List<VisaFacilityList>)data.Data;
            return Json(res);
        }
        //[HttpPost]
        //public async Task<IActionResult> SaveVisaFacilities(VisaFacility model)
        //{
        //    return Json(new { status = 0, message = "No files selected." });
        //    //return Json(_repository.AddOrUpdateVisaFacilities(model));
        //}
        public async Task<IActionResult> SaveVisaFacilities(IFormFile? icon, string? facilityName, string? facilityDesc, int facilityId, [FromServices] BlobStorageService _blobStorageService)
        {
            ResponseModel responseModel = new ResponseModel();
            const long maxFileSize = 200 * 1024;
            string fileName = string.Empty;
            try
            {
                if (icon != null)
                {
                    if (!icon.ContentType.StartsWith("image/"))
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Invalid file type. Only images are allowed.";
                        return Json(responseModel);
                    }
                }
                //if (file.Length > maxFileSize)
                //{
                //    responseModel.Status = StatusEnums.error.ToString();
                //    responseModel.Message = "File size exceeds 200 KB limit.";
                //    return Json(responseModel);
                //}
                // Generate a unique file name
                if (icon != null)
                {
                    if (facilityId == 0)
                    {
                        fileName = Path.Combine(_folderName, "VisaFacilityIcons", "@ID", Path.GetRandomFileName() + Path.GetExtension(icon.FileName))
                                         .Replace("\\", "/");
                    }
                    else
                    {
                        fileName = Path.Combine(_folderName, "VisaFacilityIcons", Convert.ToString(facilityId), Path.GetRandomFileName() + Path.GetExtension(icon.FileName))
                                         .Replace("\\", "/");
                    }

                }
                VisaFacility model = new VisaFacility()
                {
                    FacilityId = facilityId,
                    FacilityName = facilityName,
                    FacilityDesc = facilityDesc,
                    Icon = fileName
                };
                //responseModel = SaveCategory(categoryName, fileName, categoryId);
                responseModel = _visaRepository.AddOrUpdateVisaFacilities(model);
                if (responseModel.Status.ToLower() != "success")
                {
                    return Json(responseModel);
                }
                fileName = responseModel.Data.ToString();



                if (icon != null)
                {
                    using var stream = icon.OpenReadStream();
                    var fileUrl = await _blobStorageService.UploadFileAsync(stream, fileName, icon.ContentType);
                }

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "Visa Facilities added successfully.";
                return Json(responseModel);
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = $"Error: {ex.Message}";
                return Json(responseModel);
            }
        }
        [HttpPost]
        public JsonResult UpdateVisaFacilityStatus(int Id, bool NewStatus)
        {
            var response = _visaRepository.UpdateVisaFacilityStatus(Id, NewStatus);
            return Json(response);
        }
        [HttpGet]
        public IActionResult GetVisaFacilityById(int id)
        {
            ResponseModel response = _visaRepository.GetVisaFacilityById(id);
            return Ok(response);
        }
        #endregion Visa Facilities
        #region FacilityMap Methods

        public IActionResult VisaFacilityMap(int VisaId = 0)
        {
            if (VisaId <= 0 || !_VisadbContext.VisaDetails.Any(p => p.VisaId == VisaId))
            {
                return RedirectToAction("VisaList");
            }
            var Facilities = (from facility in _VisadbContext.VisaFacilities
                              join facilitymap in _VisadbContext.FacilityMaps
                                         on new { facility.FacilityId, VisaId = VisaId }
                                         equals new { facilitymap.FacilityId, facilitymap.VisaId }
                                         into mealGroup
                              from mealMap in mealGroup.DefaultIfEmpty() // Left Join
                              where facility.Status == true // Applying T1.Status = 1
                              select new BindFacilityMap
                              {
                                  MapId = mealMap != null ? mealMap.MapId : 0, // Handling NULL with 0
                                  FacilityId = facility.FacilityId,
                                  FacilityName = facility.FacilityName,
                                  Status = mealMap != null ? mealMap.Status : false // Handling NULL with false
                              }).ToList();
            //var MealList= Meals.ToList();
            //var Meals = _Dbcontext.Meals.Where(r => r.Status == true).ToList();
            if (Facilities is List<BindFacilityMap> Facility)
            {
                ViewBag.Facility = Facility;
            }
            else
            {
                ViewBag.Meals = new List<BindFacilityMap>(); // Assign empty list if there's an error
            }
            ViewBag.VisaId = VisaId;
            return View();
        }
        [HttpPost]
        public IActionResult AddOrUpdateFacilityMap(SaveVisaFacilityMapRequest map)
        {
            ResponseModel response = _visaRepository.AddOrUpdateFacilityMap(map);
            return Ok(response);
        }

        [HttpGet]
        public IActionResult GetAllFacilityMaps()
        {
            ResponseModel response = _visaRepository.GetAllFacilityMaps();
            return Ok(response);
        }

        [HttpGet]
        public IActionResult GetFacilityMapById(int id)
        {
            ResponseModel response = _visaRepository.GetFacilityMapById(id);
            return Ok(response);
        }

        [HttpPost]
        public IActionResult DeleteFacilityMap(int id)
        {
            ResponseModel response = _visaRepository.DeleteFacilityMap(id);
            return Ok(response);
        }

        #endregion

        public IActionResult ManageVisaCountryImages()
        {
            var countryList = _context.TP_CountryMaster.ToList();
            var visaImages = _VisadbContext.VisaCountryImage.ToList();

            var images = visaImages
                .Select(v => new VisaCountryImageViewModel
                {
                    id = v.id,
                    CountryId = v.CountryId,
                    ImagePath = v.ImagePath,
                    CountryName = countryList.FirstOrDefault(c => c.ID == v.CountryId)?.Name ?? "Unknown"
                })
                .ToList();

            ViewBag.Countries = countryList;
            return View(images);
        }

        [HttpPost]
        public async Task<IActionResult> ManageVisaCountryImages(int? id, int CountryId, IFormFile File)
        {
            if (File != null && File.Length > 0)
            {
                // Restrict: only one image per country when adding (not editing)
                bool alreadyExists = false;
                if (!id.HasValue)
                {
                    alreadyExists = _VisadbContext.VisaCountryImage.Any(x => x.CountryId == CountryId);

                }

                string extension = Path.GetExtension(File.FileName);
                string fileName = $"{_folderName1}/visacountry_{Guid.NewGuid()}{extension}";
                using var stream = File.OpenReadStream();
                string filePath = await _imageUploadService.UploadFileAsync(stream, fileName, File.ContentType);

                VisaCountryImage entity;

                if (alreadyExists)
                {
                    entity = await _VisadbContext.VisaCountryImage
    .FirstOrDefaultAsync(x => x.CountryId == CountryId);

                    if (entity != null)
                    {
                        entity.CountryId = CountryId;
                        entity.ImagePath = filePath;
                        _VisadbContext.VisaCountryImage.Update(entity);
                    }
                }
                else
                {
                    entity = new VisaCountryImage
                    {
                        CountryId = CountryId,
                        ImagePath = filePath
                    };
                    _VisadbContext.VisaCountryImage.Add(entity);
                }

                await _VisadbContext.SaveChangesAsync();
            }

            return RedirectToAction("ManageVisaCountryImages");
        }

        #region Visa Banners
        public IActionResult VisaBanners()
        {
            return View();
        }
        public JsonResult GetVisaBanners()
        {
            ResponseModel data = _visaRepository.GetVisaBannres();
            List<VisaBannerList> res = new List<VisaBannerList>();
            res = (List<VisaBannerList>)data.Data;
            return Json(res);
        }
		//[HttpPost]
		//public async Task<IActionResult> SaveVisaFacilities(VisaFacility model)
		//{
		//    return Json(new { status = 0, message = "No files selected." });
		//    //return Json(_repository.AddOrUpdateVisaFacilities(model));
		//}
		[HttpPost]
		public async Task<IActionResult> SaveVisaBanners(IFormFile? image, IFormFile? mobileImage, string Alt,string link,int BannerId,string? imagePath, string? mobileImagePath, [FromServices] BlobStorageService _blobStorageService)
		{
            ResponseModel responseModel = new ResponseModel();
            string fileName = string.Empty;
            string mobileFileName = string.Empty;

            bool isImageValid = true;
            bool isMobileImageValid = true;

            try
            {
                // 1. Validate both
                if (image != null && !image.ContentType.StartsWith("image/"))
                {
                    isImageValid = false;
                }

                if (mobileImage != null && !mobileImage.ContentType.StartsWith("image/"))
                {
                    isMobileImageValid = false;
                }

                // 2. If both invalid → return
                if (!isImageValid && !isMobileImageValid)
                {
                    return Json(new ResponseModel
                    {
                        Status = StatusEnums.error.ToString(),
                        Message = "Both images are invalid. Only image files are allowed."
                    });
                }

                // 3. Upload only valid files
                if (isImageValid && image != null)
                {
                    fileName = Path.Combine(_folderName, "VisaBannerImage", Path.GetRandomFileName() + Path.GetExtension(image.FileName)).Replace("\\", "/");
                    using var stream = image.OpenReadStream();
                    await _blobStorageService.UploadFileAsync(stream, fileName, image.ContentType);
                }

                if (isMobileImageValid && mobileImage != null)
                {
                    mobileFileName = Path.Combine(_folderName, "VisaBannerImage", Path.GetRandomFileName() + Path.GetExtension(mobileImage.FileName)).Replace("\\", "/");
                    using var stream1 = mobileImage.OpenReadStream();
                    await _blobStorageService.UploadFileAsync(stream1, mobileFileName, mobileImage.ContentType);
                }

                // 4. Use new or fallback to old paths
                string finalImagePath = !string.IsNullOrEmpty(fileName) ? fileName : (imagePath ?? "");
                string finalMobileImagePath = !string.IsNullOrEmpty(mobileFileName) ? mobileFileName : (mobileImagePath ?? "");

                // 5. Save to DB
                VisaBanner model = new VisaBanner
                {
                    Id = BannerId,
                    ImagePath = finalImagePath,
                    MobileImagePath = finalMobileImagePath,
                    Alt = Alt,
                    Link = link
                };

                responseModel = _visaRepository.AddOrUpdateVisaBanners(model);
                if (responseModel.Status.ToLower() != "success")
                    return Json(responseModel);

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "Visa Banner saved successfully.";
                return Json(responseModel);
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = $"Error: {ex.Message}";
                return Json(responseModel);
            }
        }

		[HttpPost]
        public JsonResult UpdateVisaBannersStatus(int Id, bool NewStatus)
        {
            var response = _visaRepository.UpdateVisaBannerStatus(Id, NewStatus);
            return Json(response);
        }
        [HttpGet]
        public IActionResult GetVisaBannersById(int id)
        {
            ResponseModel response = _visaRepository.GetVisaBannerById(id);
            return Ok(response);
        }
        #endregion

    }


}


