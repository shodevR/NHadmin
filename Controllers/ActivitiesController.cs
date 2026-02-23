using Microsoft.AspNetCore.Mvc;
using NHBackendMigration.Constant;
using NHBackendMigration.Interface;
using NHBackendMigration.Models;
using NHBackendMigration.ViewModel;
using NHBackendMigration.Services;
using System.IO.Packaging;
using Newtonsoft.Json;
using NHBackendMigration.Migrations.HolidayDb;
using NuGet.Protocol.Core.Types;
using NuGet.Protocol;

namespace NHBackendMigration.Controllers
{
    public class ActivitiesController : Controller
    {
        private readonly IActivitiesRepository _repository;
        public readonly IHttpContextAccessor _contextAccessor;
        private readonly IActivitiesRepository _Activitiesrepository;
        private readonly CommonDbContext _CommonDbcontext;
        private readonly ActivitiesDbContext _ActivitiesDbContext;
        private readonly string _folderName = "nhmigration";
        private long maxFileSize = 200 * 1024;

        public ActivitiesController(IActivitiesRepository repository, IActivitiesRepository Activitiesrepository, CommonDbContext _context, IHttpContextAccessor contextAccessor, CommonDbContext Commoncontext, ActivitiesDbContext ActivitiesDbContext)
        {
            _repository = repository;
            _Activitiesrepository = Activitiesrepository;
            _contextAccessor = contextAccessor;
            _CommonDbcontext = Commoncontext;
            _ActivitiesDbContext = ActivitiesDbContext;


        }

        #region MasterActivityType
        public IActionResult MasterActivityType()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetMasterActivityType()
        {
            ResponseModel data = _repository.GetActivitiesType();
            List<ActivitiesTypeDTO> res = new List<ActivitiesTypeDTO>();
            res = (List<ActivitiesTypeDTO>)data.Data;
            return Json(res);
        }

        //[HttpPost]
        //public JsonResult SaveMasterActivityType(ActivitiesTypeDTO model)
        //{

        //    return Json(_repository.SaveActivitiesType(model));
        //}


        [HttpPost]
        public async Task<IActionResult> SaveMasterActivityTypeNew(IFormFile file, IFormFile fileLogo, ActivitiesTypeDTO model, [FromServices] BlobStorageService _blobStorageService)
        {
            ResponseModel responseModel = new ResponseModel();
            const long maxFileSize = 200 * 1024;
            try
            {
                if (file != null)
                {
                    if (!file.ContentType.StartsWith("image/"))
                    {
                        return Json(new { status = 0, message = "Invalid file type. Only images are allowed." });
                    }
                    if (file.Length > maxFileSize)
                    {
                        return Json(new { status = 0, message = "File size exceeds 200 KB limit." });
                    }

                    // Generate a unique file name
                    string fileName = Path.Combine(_folderName, "Activities", "ActivitiesType", Path.GetRandomFileName() + Path.GetExtension(file.FileName))
                                      .Replace("\\", "/");

                    using var stream = file.OpenReadStream();
                    var fileUrl = await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);
                    model.ImagePath = fileName;

                }

                if (fileLogo != null)
                {
                    if (!fileLogo.ContentType.StartsWith("image/"))
                    {
                        return Json(new { status = 0, message = "Invalid file Logo type. Only images are allowed." });
                    }
                    if (fileLogo.Length > maxFileSize)
                    {
                        return Json(new { status = 0, message = "File size exceeds 200 KB limit." });
                    }

                    // Generate a unique file name
                    string fileName = Path.Combine(_folderName, "Activities", "ActivitiesTypeLogo", Path.GetRandomFileName() + Path.GetExtension(fileLogo.FileName))
                                      .Replace("\\", "/");

                    using var stream = fileLogo.OpenReadStream();
                    var fileUrl = await _blobStorageService.UploadFileAsync(stream, fileName, fileLogo.ContentType);
                    model.ImageLogoPath = fileName;

                }


                responseModel = _repository.SaveActivitiesType(model);
                return Json(responseModel);
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = $"Error: {ex.Message}";
                return Json(responseModel);
            }
        }





        #endregion

        #region MasterCancellationPolicy
        public IActionResult MasterCancellationPolicy()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetMasterCancellationPolicy()
        {
            ResponseModel data = _repository.GetCancellationPolicy();
            List<ActivitiesCancellationPolicyDTO> res = new List<ActivitiesCancellationPolicyDTO>();
            res = (List<ActivitiesCancellationPolicyDTO>)data.Data;
            return Json(res);
        }

        [HttpPost]
        public async Task<IActionResult> SaveMasterCancellationPolicyNew(IFormFile file, ActivitiesCancellationPolicyDTO model, [FromServices] BlobStorageService _blobStorageService)
        {
            ResponseModel responseModel = new ResponseModel();
            const long maxFileSize = 200 * 1024;
            try
            {
                if (file != null)
                {
                    if (!file.ContentType.StartsWith("image/"))
                    {
                        return Json(new { status = 0, message = "Invalid file type. Only images are allowed." });
                    }
                    if (file.Length > maxFileSize)
                    {
                        return Json(new { status = 0, message = "File size exceeds 200 KB limit." });
                    }

                    // Generate a unique file name
                    string fileName = Path.Combine(_folderName, "Activities", "MasterCancellationPolicy", Path.GetRandomFileName() + Path.GetExtension(file.FileName))
                                      .Replace("\\", "/");

                    using var stream = file.OpenReadStream();
                    var fileUrl = await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);
                    model.ImagePath = fileName;

                }


                responseModel = _repository.SaveCancellationPolicy(model);
                return Json(responseModel);
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = $"Error: {ex.Message}";
                return Json(responseModel);
            }
        }


        #endregion

        #region MasterIncludes
        public IActionResult MasterIncludes()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetMasterIncludes()
        {
            ResponseModel data = _repository.GetIncludesType();
            List<ActivitiesIncludesTypeDTO> res = new List<ActivitiesIncludesTypeDTO>();
            res = (List<ActivitiesIncludesTypeDTO>)data.Data;
            return Json(res);
        }
        [HttpPost]
        public JsonResult ToggleIncludesStatus(int id, bool status)
        {
            ResponseModel data = _repository.ToggleIncludesStatus(id, status);
            return Json(data);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUpdateMasterIncludesType(ActivitiesIncludesTypeDTO model, IFormFile file, [FromServices] BlobStorageService _blobStorageService)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (file != null)
                {

                    if (!file.ContentType.StartsWith("image/"))
                    {
                        return Json(new { status = 0, message = "Invalid file type. Only images are allowed." });
                    }
                    if (file.Length > maxFileSize)
                    {
                        return Json(new { status = 0, message = "File size exceeds 200 KB limit." });
                    }

                    // Generate a unique file name
                    string fileName = Path.Combine(_folderName, "Activities", "IncludeImages", Path.GetRandomFileName() + Path.GetExtension(file.FileName)).Replace("\\", "/");

                    using var stream = file.OpenReadStream();
                    var fileUrl = await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);
                    model.ImagePath = fileName;
                }


                responseModel = _repository.SaveIncludesType(model);
                return Json(responseModel);
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = $"Error: {ex.Message}";
                return Json(responseModel);
            }
        }


        #endregion

        #region MasterTransfer
        public IActionResult MasterTransfer()
        {
            return View();
        }


        [HttpGet]
        public JsonResult GetMasterTransfer()
        {
            ResponseModel data = _repository.GetActivitiesTransfersMaster();
            List<ActivitiesTransfersMasterDTO> res = new List<ActivitiesTransfersMasterDTO>();
            res = (List<ActivitiesTransfersMasterDTO>)data.Data;
            return Json(res);
        }

        [HttpPost]
        public JsonResult SaveActivitiesTransfersMaster(ActivitiesTransfersMasterDTO model)
        {

            return Json(_repository.SaveActivitiesTransfersMaster(model));
        }


        #endregion

        #region MasterState / MasterCity
        public IActionResult MasterState()
        {
            var countryList = _repository.GetCountry();

            ViewBag.CountryList = countryList;
            return View();
        }
        [HttpGet]
        public JsonResult GetStatesListByCountryId(int CountryId)
        {
            ResponseModel ActivitiesState = _repository.GetActivitiesStates(CountryId);
            List<ActivitiesStatesDTO> res = new List<ActivitiesStatesDTO>();
            res = (List<ActivitiesStatesDTO>)ActivitiesState.Data;
            return Json(res);
        }
        [HttpPost]
        public JsonResult SaveActivitiesState(ActivitiesStatesDTO model)
        {
            return Json(_repository.SaveActivitiesState(model));
        }

        public IActionResult MasterCity()
        {
            var countryList = _repository.GetCountry();
            ViewBag.CountryList = countryList;

            return View();
        }

        [HttpGet]
        public JsonResult GetCitiesByCountryId(int countryId, int stateId = 0)
        {
            var cityList = _repository.getCityByStId(countryId, stateId);
            return Json(cityList);
        }

        [HttpPost]
        public async Task<IActionResult> CreateUpdateActivitiesCityMaster(IFormFile file, ActivitiesCityDTO model, [FromServices] BlobStorageService _blobStorageService)
        {
            ResponseModel responseModel = new ResponseModel();
            const long maxFileSize = 200 * 1024;
            try
            {
                if (file != null)
                {

                    if (!file.ContentType.StartsWith("image/"))
                    {
                        return Json(new { status = 0, message = "Invalid file type. Only images are allowed." });
                    }
                    if (file.Length > maxFileSize)
                    {
                        return Json(new { status = 0, message = "File size exceeds 200 KB limit." });
                    }

                    // Generate a unique file name
                    string fileName = Path.Combine(_folderName, "Activities", "CityImages", model.CountryId.ToString(), model.StateId.ToString(), Path.GetRandomFileName() + Path.GetExtension(file.FileName))
                                      .Replace("\\", "/");

                    using var stream = file.OpenReadStream();
                    var fileUrl = await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);
                    model.ImagePath = fileName;

                }


                responseModel = _repository.SaveActivitiesCityMaster(model);
                return Json(responseModel);
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = $"Error: {ex.Message}";
                return Json(responseModel);
            }
        }

        #endregion

        #region Activity:-Create / Update
        public async Task<IActionResult> ActivityCreate(int ActivityId = 0)
        {
            ViewBag.activityId = ActivityId;
            ViewBag.country = _repository.GetCountriesList();
            ViewBag.Cancellation = _repository.CancellationPolicies();
            ViewBag.ActivityType = _repository.ActivitiesType();
            ViewBag.SmartActivityType = await _repository.GetSmartActivityTypeAsync();
            ViewBag.SmartGroup = await _repository.GetSmartGroupAsync();
            ViewBag.SmartExperience = await _repository.GetSmartExperienceAsync();
            ViewBag.SmartAddOns = await _repository.GetSmartAddOnsAsync();

            ActivitiesDetailDTO activitieData = new ActivitiesDetailDTO();
            List<ActivitiesStatesDTO> states = new List<ActivitiesStatesDTO>();
            List<ActivitiesCityDTO> cities = new List<ActivitiesCityDTO>();
            if (ActivityId > 0)
            {
                if (!_repository.GetActivityAvalableOrnot(ActivityId))
                {
                    return RedirectToAction("Index");
                }
                activitieData = _repository.GetActivitiesById(ActivityId);
                if (activitieData != null)
                {
                    var activitiesState = _repository.GetActivitiesStates(activitieData.CountryId);
                    states = activitiesState.Data as List<ActivitiesStatesDTO> ?? new List<ActivitiesStatesDTO>();
                    cities = _repository.getCityByStId(activitieData.CountryId, activitieData.StateId);
                }
            }
            ViewBag.ActivitieData = activitieData;
            ViewBag.States = states;
            ViewBag.Cities = cities;
            var model = activitieData ?? new ActivitiesDetailDTO();
            return View(model);
        }

        [HttpGet]
        public JsonResult GetActivitiesStateListByCountryId(int CountryId)
        {
            ResponseModel ActivitiesState = _repository.GetActivitiesStates(CountryId);
            List<ActivitiesStatesDTO> res = new List<ActivitiesStatesDTO>();
            res = (List<ActivitiesStatesDTO>)ActivitiesState.Data;
            return Json(res);
        }
        [HttpGet]
        public JsonResult GetCitiesByCountryStateId(int countryId, int stateId = 0)
        {
            var cityList = _repository.getCityByStId(countryId, stateId);
            return Json(cityList);
        }

        [HttpPost]
        public JsonResult CreateOrUpdateActivity(ActivitiesDetailDTO detail)
        {
            return Json(_repository.CreateOrUpdateActivity(detail));
        }

        #endregion

        #region Activity Description 

        public IActionResult ActivityDescription(int ActivityId = 0)
        {
            if (ActivityId <= 0 || !_repository.GetActivityAvalableOrnot(ActivityId))
            {
                return RedirectToAction("Index");
            }
            ActivitiesDescriptionsDTO Descriptions = _repository.GetActivitiesDescription(ActivityId);
            ViewBag.ActivityId = ActivityId;
            ViewBag.ActivitiesDescription = Descriptions;
            return View();
        }

        [HttpPost]
        public JsonResult SaveActivityDescription(ActivitiesDescriptionsDTO description)
        {
            return Json(_repository.CreateOrUpdateDescription(description));
        }

        #endregion

        #region ActivityIncludes

        public IActionResult ActivityIncludes(int ActivityId = 0)
        {
            if (ActivityId <= 0 || !_repository.GetActivityAvalableOrnot(ActivityId))
            {
                return RedirectToAction("Index");
            }
            ViewBag.activityId = ActivityId;
            ViewBag.IncludesData = _repository.GetActivityIncludesMap(ActivityId); ;
            return View();
        }

        [HttpPost]
        public IActionResult SaveActivityIncludesMap([FromBody] List<ActivitiesMapIncludedDTO> activityMappIncludes)
        {
            return Json(_repository.SaveActivityIncludesMap(activityMappIncludes));
        }
        #endregion

        #region ActivityOptions

        public IActionResult ActivityOptions(int ActivityId = 0)
        {
            if (ActivityId <= 0 || !_repository.GetActivityAvalableOrnot(ActivityId))
            {
                return RedirectToAction("Index");
            }
            var ActivityOptions = _repository.GetActivitiesOptionList(ActivityId);
            ViewBag.ActivityId = ActivityId;
            ViewBag.ActivityOptions = ActivityOptions;
            return View();
        }

        [HttpPost]
        public ActionResult AddUpdateOptions([FromBody] List<ActivitiesOptionsDTO> options)
        {
            return Json(_repository.AddUpdateOptions(options));
        }

        [HttpGet]
        public JsonResult GetOptionOperatingHours(int ActivityId, int OptionId)
        {
            return Json(_repository.GetOptionOperatingHours(ActivityId, OptionId));
        }

        [HttpPost]
        public JsonResult SaveOptionOperatingHours([FromBody] List<ActivitiesOperatingHoursDTO> activitiesOperatingHours)
        {
            var response = _repository.SaveOptionOperatingHours(activitiesOperatingHours);
            return Json(response);
        }

        [HttpGet]
        public JsonResult GetOptionTimeSlots(int ActivityId, int OptionId)
        {
            return Json(_repository.GetOptionTimeSlots(ActivityId, OptionId));
        }

        [HttpPost]
        public JsonResult SaveOptionTimeSlots([FromBody] List<ActivitiesTimeslotDTO> timeslotData)
        {
            var response = _repository.SaveOptionTimeSlots(timeslotData);
            return Json(response);
        }

        #endregion

        #region ActivityTransfers
        public IActionResult ActivityTransfers(int ActivityId)
        {
            if (ActivityId <= 0 || !_repository.GetActivityAvalableOrnot(ActivityId))
            {
                return RedirectToAction("Index");
            }
            ViewBag.ActivityId = ActivityId;
            ViewBag.TransfersMapData = _repository.GetActivityTransfersMapList(ActivityId);
            return View();
        }

        [HttpPost]
        public IActionResult SaveActivityTransfersMap([FromBody] List<ActivitiesTransfersDTO> transfers)
        {
            var result = _repository.SaveActivityTransfersMap(transfers);
            return Json(result);
        }


        #endregion

        #region ActivityImages 
        public IActionResult ActivityImages(int ActivityId = 0)
        {
            if (ActivityId <= 0 || !_repository.GetActivityAvalableOrnot(ActivityId))
            {
                return RedirectToAction("Index");
            }

            ViewBag.ActivityId = ActivityId;
            ViewBag.ActivityImages = _repository.GetActivitiesImages(ActivityId);
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UploadActivityImages(List<IFormFile> files, string ActivityId, string alternatetext, [FromServices] BlobStorageService _blobStorageService)
        {
            if (files == null || files.Count == 0)
            {
                return Json(new { status = 0, message = "No files selected." });
            }
            try
            {
                foreach (var file in files)
                {
                    if (!file.ContentType.StartsWith("image/"))
                    {
                        return Json(new { status = 0, message = "Invalid file type. Only images are allowed." });
                    }
                    if (file.Length > maxFileSize)
                    {
                        return Json(new { status = 0, message = "File size exceeds 200 KB limit." });
                    }

                    if (string.IsNullOrEmpty(ActivityId) || !int.TryParse(ActivityId, out int parsedActivityId) || parsedActivityId <= 0)
                    {
                        return Json(new { status = 0, message = "Something went wrong, please try again." });
                    }
                    // Generate a unique file name
                    string fileName = Path.Combine(_folderName, "Activities", "ActivityImages", ActivityId, Path.GetRandomFileName() + Path.GetExtension(file.FileName)).Replace("\\", "/");

                    var stream = file.OpenReadStream();
                    var fileUrl = await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);

                    if (!string.IsNullOrEmpty(fileUrl))
                    {
                        ActivitiesImagesDTO image = new ActivitiesImagesDTO();
                        image.StatusFlag = true;
                        image.AlternateText = alternatetext;
                        image.ImagePath = fileName;
                        image.ActivityId = Convert.ToInt32(ActivityId);
                        var res = _repository.SaveActivityImages(image);
                        if (res.Status != "success")
                        {
                            return Json(new { status = 0, message = res.Message });
                        }
                    }
                }

                return Json(new { status = 1, message = "File(s) uploaded successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { status = -1, message = $"Error: {ex.Message}" });
            }
        }

        [HttpPost]
        public IActionResult ImageAction(int ImageId, string ImageAction, int ActivityId)
        {
            return Json(_repository.ImageAction(ImageId, ImageAction, ActivityId));
        }

        [HttpPost]
        public IActionResult ImageAction2(int ImageId, string ImageAction, int ActivityId)
        {
            return Json(_repository.ImageAction2(ImageId, ImageAction, ActivityId));
        }
        [HttpPost]
        public IActionResult ImageAction3(int ImageId, string ImageAction, int ActivityId)
        {
            return Json(_repository.ImageAction3(ImageId, ImageAction, ActivityId));
        }

        [HttpPost]
        public ActionResult UpdateAlternateText(ActivitiesImagesDTO data)
        {
            return Json(_repository.UpdateAlternateText(data));
        }

        #endregion

        #region Activity:- Inclusion / Exclusion
        public IActionResult ActivityInclusionExclusion(int ActivityId)
        {
            if (ActivityId <= 0 || !_repository.GetActivityAvalableOrnot(ActivityId))
            {
                return RedirectToAction("Index");
            }
            ViewBag.ActivityId = ActivityId;
            return View();
        }

        [HttpGet]
        public IActionResult GetActivityInclusionExclusionList(int ActivityId)
        {
            var result = _repository.GetActivityInclusionExclusionList(ActivityId);
            return Json(new { status = "success", data = result });
        }

        [HttpPost]
        public IActionResult SaveActivityInclusionExclusion([FromBody] List<ActivitiesInclusionExclusionDTO> activityInclusion)
        {
            return Json(_repository.SaveActivityInclusionExclusion(activityInclusion));
        }

        #endregion

        #region Activity Buying Price / Slab
        public IActionResult ActivityBuyingPrice(int ActivityId = 0, int slabId = 0)
        {
            if (ActivityId <= 0 || !_repository.GetActivityAvalableOrnot(ActivityId))
            {
                return RedirectToAction("Index");
            }

            ViewBag.IsOptionOrTransferAdded = _repository.IsOptionOrTransferAdded(ActivityId);
            ViewBag.ActivityId = ActivityId;
            ViewBag.SlabsList = _repository.GetActivitiesSlabList(ActivityId);
            ViewBag.BuyingPrice = _repository.GetActivityBuyingPriceList(ActivityId, slabId);
            return View();
        }

        [HttpGet]
        public IActionResult GetActivityDynamicSlabs(int activityId)
        {

            return Json(_repository.GetActivitiesSlabList(activityId));
        }

        [HttpPost]
        public IActionResult SaveActivitySlab(ActivitiesSlabDTO data)
        {
            return Json(_repository.SaveActivitySlab(data));
        }

        [HttpPost]
        public IActionResult DeleteActivitySlab(int SlabId)
        {
            return Json(_repository.DeleteActivitySlab(SlabId));
        }

        [HttpGet]
        public IActionResult GetActivityBuyingPrices(int ActivityId, int SlabId)
        {
            return Ok(_repository.GetActivityBuyingPriceList(ActivityId, SlabId));
        }

        [HttpPost]
        public IActionResult SaveActivityBuyingPrice([FromBody] List<ActivitiesBuyingPricesDTO> BuyingPrice)
        {
            if (ModelState.IsValid)
            {
                var status = _repository.SaveActivityBuyingPrice(BuyingPrice);
                return Json(status);
            }
            return View();
        }


        #endregion

        #region Activity Selling Price

        public IActionResult ActivitySellingPrice(int ActivityId, int SlabId)
        {
            if (ActivityId <= 0 || !_repository.GetActivityAvalableOrnot(ActivityId))
            {
                return RedirectToAction("Index");
            }

            ViewBag.IsSellingPriceAdded = _repository.IsBuyingPriceAdded(ActivityId);
            ViewBag.ActivityId = ActivityId;
            ViewBag.SlabsList = _repository.GetActivitiesSlabList(ActivityId);
            ViewBag.SellingPrice = _repository.GetActivitySellingPriceList(ActivityId, SlabId);
            return View();
        }

        [HttpGet]
        public IActionResult GetActivitySellingPrices(int ActivityId, int SlabId)
        {

            return Ok(_repository.GetActivitySellingPriceList(ActivityId, SlabId));
        }

        [HttpPost]
        public IActionResult SaveActivitySellingPrice([FromBody] List<ActivitiesSellingPricesDTO> sellingPrice)
        {
            return Json(_repository.SaveActivitySellingPrice(sellingPrice));
        }


        #endregion

        //need to work
        #region Activity List
        public IActionResult Index()
        {
            ViewBag.ActivityType = _repository.GetActivitiesTypeForDropDown().Data;
            ViewBag.CountryList = _repository.GetCountriesList();
            var data = _repository.GetActivitiesList();
            return View(data);
        }

        [HttpPost]
        public ActionResult<(List<ActivityListItemDTO> PackageList, int TotalPage)> GetActivityList([FromBody] SearchActivityListDTO data)
        {
            try
            {
                var (packages, totalPage) = _repository.GetActivityList(data);
                int itemsPerPage = data.PageSize;
                int currentPage = data.PageId;
                int startIndex = (currentPage - 1) * itemsPerPage + 1;
                return Ok(new { packages, totalPage, startIndex });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public ActionResult ExportActivitylist([FromBody] SearchActivityListDTO data)
        {
            data.PageSize = 10000000;
            var (packages, totalPage) = _repository.GetActivityList(data);
            var expdata = ExcelExporter.GenerateExcel(packages);
            return File(expdata, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                "Activities.xlsx");
        }

        [HttpPost]
        public JsonResult UpdateActivityStatus(int ActivityId, bool NewStatus)
        {
            var response = _repository.UpdateActivityStatus(ActivityId, NewStatus);
            return Json(response);
        }

        #endregion


        //need to work
        #region Country/City wise Pages
        public IActionResult CountryCityPage()
        {
            var PageList = _ActivitiesDbContext.ActivityCountryCityDynamicPage
                .Select(c => new ActivitiesCountryCityDynamicPage
                {
                    Id = c.Id,
                    Name = c.Name ?? "",
                })
                .ToList();

            ViewBag.PageList = PageList;
            return View();
        }

        [HttpPost]
        public JsonResult SavePage(ActivitiesCountryCityDynamicPage model)
        {
            return Json(_repository.SavePage(model));
        }
        [HttpPost]
        public async Task<JsonResult> CountryCityDynamicPageBannerImages(IFormFile Image, ActivitiesCountryCityDynamicPageBannerImages model, [FromServices] BlobStorageService _blobStorageService)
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

                    string fileName = Path.Combine(_folderName, "ActivityCountryCityPageBannerImages", Guid.NewGuid().ToString() + Path.GetExtension(file.FileName)).Replace("\\", "/");

                    using var stream = file.OpenReadStream();
                    await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);
                    model.imageURL = fileName;
                }
            }
            return Json(_repository.CountryCityDynamicPageBannerImages(model));
        }
        [HttpPost]
        public JsonResult CountryCityDynamicPageRaating(ActivitiesCountryCityDynamicPageRaating model)
        {

            return Json(_repository.CountryCityDynamicPageRaating(model));
        }
        [HttpPost]
        public JsonResult CountryCityDynamicPageHeading(ActivitiesCountryCityDynamicPageHeading model)
        {
            return Json(_repository.CountryCityDynamicPageHeading(model));
        }
        [HttpPost]
        public JsonResult CountryCityDynamicPagePackage(ActivitiesCountryCityDynamicPagePackage model)
        {
            return Json(_repository.CountryCityDynamicPagePackage(model));
        }
        [HttpGet]
        public IActionResult GetCountryCityPageHeading(int PageId)
        {
            var exists = _ActivitiesDbContext.ActivityCountryCityDynamicPageHeading.Where(x => x.PageId == PageId).FirstOrDefault();
            return Ok(exists);
        }
        [HttpGet]
        public IActionResult GetCountryCityPageRating(int PageId)
        {
            var exists = _ActivitiesDbContext.ActivityCountryCityDynamicPageRaating.Where(x => x.PageId == PageId).FirstOrDefault();
            return Ok(exists);
        }
        [HttpGet]
        public IActionResult GetCountryCityPageBanner(int PageId, int bannertype)
        {
            if (bannertype == 1)// 1 Mean TOP Banner 
            {
                var exists = _ActivitiesDbContext.ActivityCountryCityDynamicPageBannerImages.Where(x => x.PageId == PageId).Select(b => new
                {
                    Id = b.Id,
                    PageId = b.PageId,
                    Title = b.Title,
                    imageURL = "https://blueberry.azureedge.net/" + b.imageURL,
                    imageAlt = b.imageAlt,
                    ButtonURL = b.ButtonURL,
                    ButtonTitle = b.ButtonTitle,
                    statusflag = b.statusflag
                }).FirstOrDefault();
                return Ok(exists);
            }
            else if (bannertype == 2)// 2 Mean Mid Banner 
            {
                if (_ActivitiesDbContext.ActivityCountryCityDynamicPageBannerImages.Where(x => x.PageId == PageId).Count() > 1)
                {
                    var exists = _ActivitiesDbContext.ActivityCountryCityDynamicPageBannerImages.Where(x => x.PageId == PageId).Select(b => new
                    {
                        Id = b.Id,
                        PageId = b.PageId,
                        Title = b.Title,
                        imageURL = "https://blueberry.azureedge.net/" + b.imageURL,
                        imageAlt = b.imageAlt,
                        ButtonURL = b.ButtonURL,
                        ButtonTitle = b.ButtonTitle,
                        statusflag = b.statusflag
                    }).OrderByDescending(t => t.Id).FirstOrDefault();
                    return Ok(exists);
                }
            }
            return Ok(null);
        }
        public ResponseModel GetSelectedModulesForPackage()
        {
            ResponseModel rm = new();
            try
            {

                //var result = _Dbcontext.Package_Details.Where(x => x.StatusFlag == true).Select().ToList();
                //rm.Data = result;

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
        public IActionResult GetCountryCityPagePackage(int PageId)
        {
            var exists = _ActivitiesDbContext.ActivityCountryCityDynamicPagePackage.Where(x => x.PageId == PageId).FirstOrDefault();
            return Ok(exists);
        }

        [HttpGet]
        public JsonResult GetPageFAQs(int pageId)
        {
            if (pageId <= 0)
            {
                return Json("Invalid Page ID");
            }
            List<ActivitiesCountryCityDynamicPageFAQ> faqs = new List<ActivitiesCountryCityDynamicPageFAQ>();
            faqs = _repository.GetPageFAQs(pageId);
            if (faqs == null || !faqs.Any())
            {
                return Json("No FAQs found for the given Page ID.");
            }

            return Json(faqs);
        }
        [HttpPost]
        public JsonResult SaveFAQs([FromBody] List<ActivitiesCountryCityDynamicPageFAQ> faqs)
        {
            return Json(_repository.SaveFAQs(faqs));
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
        #endregion

        public IActionResult FeaturedActivities()
        {
            var model = _repository.GetFeaturedActivities();
            return View(model.Data);
        }

        public IActionResult SaveFeaturedActivities(FeaturedActivities model)
        {
            var res = _repository.SaveFeaturedActivities(model);
            return Json(res);
        }

        public ResponseModel GetThingsToDoforActivity()
        {
            ResponseModel rm = new();
            try
            {
                var result = _CommonDbcontext.ThingsToDoPage.Where(x => x.StatusFlag == true)
                .Select(c => new ThingsToDoPage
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
        public IActionResult ThingsToDoActivity()
        {
            var model = _repository.GetThingstodoActivity();
            return View(model.Data);
        }

        public IActionResult SaveThingsToDoActivity(ThingsToDoActivityPage model)
        {
            var res = _repository.SaveThingsToDoActivity(model);
            return Json(res);
        }
        


       
        public async Task<IActionResult> Type()
        {
            var data = (IEnumerable<SmartActivityType>)(await _repository.GetAllTypesAsync()).Data!;
            
            
            return View(data);
        }

        public async Task<IActionResult> Group()
        {

            var data = (IEnumerable<SmartActivityGroup>)(await _repository.GetAllGroupsAsync()).Data!;
            return View( data);
        }

        public async Task<IActionResult> Experience()
        {
            
            var data = (IEnumerable<SmartActivityExperience>)(await _repository.GetAllExperienceAsync()).Data!;
            return View(data);
        }

        public async Task<IActionResult> AddOns()
        {
            
            var data = (IEnumerable<SmartActivityAddOn>)(await _repository.GetAllAddOnAsync()).Data!;
            return View (data);
        }


        #region AJAX GET BY ID (for Edit)

        [HttpGet]
        public async Task<IActionResult> GetTypeById(int id)
        {
            var res = await _repository.GetTypeByIdAsync(id);
            if (res.Status == "Error") return NotFound(res.Message);
            return Json(res.Data);
        }

        [HttpGet]
        public async Task<IActionResult> GetGroupById(int id)
        {
            var res = await _repository.GetGroupByIdAsync(id);
            if (res.Status == "Error") return NotFound(res.Message);
            return Json(res.Data);
        }

        [HttpGet]
        public async Task<IActionResult> GetExperienceById(int id)
        {
            var res = await _repository.GetExperienceByIdAsync(id);
            if (res.Status == "Error") return NotFound(res.Message);
            return Json(res.Data);
        }

        [HttpGet]
        public async Task<IActionResult> GetAddOnById(int id)
        {
            var res = await _repository.GetAddOnByIdAsync(id);
            if (res.Status == "Error") return NotFound(res.Message);
            return Json(res.Data);
        }

        #endregion

        #region SAVE (Create / Update)

        [HttpPost]
        public async Task<IActionResult> SaveType(SmartActivityType model, IFormFile? WebImageFile, IFormFile? MobileImageFile)
        {
            var res = await _repository.SaveTypeAsync(model, WebImageFile, MobileImageFile);
            return Json(res);
        }

        [HttpPost]
        public async Task<IActionResult> SaveGroup(SmartActivityGroup model, IFormFile? WebImageFile, IFormFile? MobileImageFile)
        {
            var res = await _repository.SaveGroupAsync(model, WebImageFile, MobileImageFile);
            return Json(res);
        }

        [HttpPost]
        public async Task<IActionResult> SaveExperience(SmartActivityExperience model)
        {
            var res = await _repository.SaveExperienceAsync(model);
            return Json(res);
        }

        [HttpPost]
        public async Task<IActionResult> SaveAddOn(SmartActivityAddOn model)
        {
            var res = await _repository.SaveAddOnAsync(model);
            return Json(res);
        }

        #endregion

        #region Toggle / Delete (postback with confirm)

        [HttpPost]
        public async Task<IActionResult> Toggle(int id, string mode)
        {
            ResponseModel res = new ResponseModel();

            switch (mode)
            {
                case "type": res = await _repository.ToggleTypeStatusAsync(id); break;
                case "group": res = await _repository.ToggleGroupStatusAsync(id); break;
                case "exp": res = await _repository.ToggleExperienceStatusAsync(id); break;
                case "addon": res = await _repository.ToggleAddOnStatusAsync(id); break;
            }

            // For now full redirect; if you want AJAX, can change later.
            return Json(res); 
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id, string mode)
        {
            ResponseModel res = new ResponseModel();

            switch (mode)
            {
                case "type": res = await _repository.DeleteTypeAsync(id); break;
                case "group": res = await _repository.DeleteGroupAsync(id); break;
                case "exp": res = await _repository.DeleteExperienceAsync(id); break;
                case "addon": res = await _repository.DeleteAddOnAsync(id); break;
            }

            return Json(res);
        }

       


        #endregion
    }


}


