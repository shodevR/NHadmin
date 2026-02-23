using System.Drawing;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using ClosedXML.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mono.TextTemplating;
using Newtonsoft.Json;
using NHBackendMigration.Constant;
using NHBackendMigration.Interface;
using NHBackendMigration.Migrations.StaycationDB;
using NHBackendMigration.Models;
using NHBackendMigration.Services;
using NHBackendMigration.ViewModel;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NHBackendMigration.Controllers
{
    public class StaycationController : Controller
    {
        private readonly string _connectionString;
        private readonly string _containerName = "adminpanel";
        private readonly string _folderName = "nhmigration";

        //public PackageController(IConfiguration configuration)
        //{
        //    _connectionString = configuration.GetValue<string>("AzureStorage:ConnectionString");
        //}
        private readonly IStaycationRepository _repository;
        public readonly IHttpContextAccessor _contextAccessor;
        private readonly StaycationDBContext _Dbcontext;
        private readonly HolidayDbContext _HolidayDbcontext;
        public StaycationController(IStaycationRepository repository, CommonDbContext _context, IHttpContextAccessor contextAccessor, StaycationDBContext dbcontext, HolidayDbContext holidayDbcontext)
        {
            _repository = repository;
            _contextAccessor = contextAccessor;
            _Dbcontext = dbcontext;
            _HolidayDbcontext = holidayDbcontext;
        }

        #region Staycation Type
        public IActionResult StaycationType()
        {
            return View();
        }
        public JsonResult GetStaycationTypes()
        {
            ResponseModel data = _repository.GetStaycationTypes();
            List<Staycation_TypeList> res = new List<Staycation_TypeList>();
            res = (List<Staycation_TypeList>)data.Data;
            return Json(res);
        }
        [HttpPost]
        public async Task<IActionResult> SaveStaycationType(Staycation_TypeEntDTO obj, [FromServices] BlobStorageService _blobStorageService)
        {
            ResponseModel responseModel = new ResponseModel();
            const long maxFileSize = 200 * 1024;
            string fileName = string.Empty;
            try
            {
                if (obj.Icon != null)
                {
                    if (!obj.Icon.ContentType.StartsWith("image/"))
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
                if (obj.Icon != null)
                {
                    if (obj.StaycationTypeId == 0)
                    {
                        fileName = Path.Combine(_folderName, "StaycationTypeIcons", "@ID", Path.GetRandomFileName() + Path.GetExtension(obj.Icon.FileName))
                                         .Replace("\\", "/");
                    }
                    else
                    {
                        fileName = Path.Combine(_folderName, "StaycationTypeIcons", Convert.ToString(obj.StaycationTypeId), Path.GetRandomFileName() + Path.GetExtension(obj.Icon.FileName))
                                         .Replace("\\", "/");
                    }

                }
                Staycation_TypeEnt model = new Staycation_TypeEnt()
                {
                    StaycationTypeId = obj.StaycationTypeId,
                    StaycationTypeName = obj.StaycationTypeName,
                    Status = obj.Status,
                    Icon = fileName
                };
                //responseModel = SaveCategory(categoryName, fileName, categoryId);
                responseModel = _repository.AddOrUpdateStaycationType(model);
                if (responseModel.Status.ToLower() != "success")
                {
                    return Json(responseModel);
                }
                fileName = responseModel.Data.ToString();



                if (obj.Icon != null)
                {
                    using var stream = obj.Icon.OpenReadStream();
                    var fileUrl = await _blobStorageService.UploadFileAsync(stream, fileName, obj.Icon.ContentType);
                }

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "Staycation Type added successfully.";
                return Json(responseModel);
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = $"Error: {ex.Message}";
                return Json(responseModel);
            }
        }
        public JsonResult GetStaycationTypeById(int id)
        {
            return Json(_repository.GetStaycationbyId(id));
        }
        [HttpPost]
        public JsonResult UpdateStaycationTypeStatus(int Id, bool NewStatus)
        {
            var response = _repository.UpdateStaycationTypeStatus(Id, NewStatus);
            return Json(response);
        }
        #endregion Staycation Type
        #region Staycation Facilities
        public IActionResult StaycationFacilities()
        {
            return View();
        }
        public JsonResult GetStaycationFacilities()
        {
            ResponseModel data = _repository.GetStaycationFacilities();
            List<StaycationFacilityList> res = new List<StaycationFacilityList>();
            res = (List<StaycationFacilityList>)data.Data;
            return Json(res);
        }
        //[HttpPost]
        //public async Task<IActionResult> SaveStaycationFacilities(StaycationFacility model)
        //{
        //    return Json(new { status = 0, message = "No files selected." });
        //    //return Json(_repository.AddOrUpdateStaycationFacilities(model));
        //}
        public async Task<IActionResult> SaveStaycationFacilities(IFormFile? icon, string? facilityName, string? facilityDesc, int facilityId, [FromServices] BlobStorageService _blobStorageService)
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
                        fileName = Path.Combine(_folderName, "StaycationFacilityIcons", "@ID", Path.GetRandomFileName() + Path.GetExtension(icon.FileName))
                                         .Replace("\\", "/");
                    }
                    else
                    {
                        fileName = Path.Combine(_folderName, "StaycationFacilityIcons", Convert.ToString(facilityId), Path.GetRandomFileName() + Path.GetExtension(icon.FileName))
                                         .Replace("\\", "/");
                    }

                }
                StaycationFacility model = new StaycationFacility()
                {
                    FacilityId = facilityId,
                    FacilityName = facilityName,
                    FacilityDesc = facilityDesc,
                    Icon = fileName
                };
                //responseModel = SaveCategory(categoryName, fileName, categoryId);
                responseModel = _repository.AddOrUpdateStaycationFacilities(model);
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
                responseModel.Message = "Staycation Facilities added successfully.";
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
        public JsonResult UpdateStaycationFacilityStatus(int Id, bool NewStatus)
        {
            var response = _repository.UpdateStaycationFacilityStatus(Id, NewStatus);
            return Json(response);
        }
        #endregion Staycation Facilities
        #region Staycation Feature
        [HttpGet]
        public IActionResult GetStaycationFeatureById(int id)
        {
            ResponseModel response = _repository.GetStaycationFeatureById(id);
            return Ok(response);
        }
        public IActionResult StaycationFeature()
        {
            return View();
        }
        public JsonResult GetStaycationFeature()
        {
            ResponseModel data = _repository.GetStaycationFeature();
            List<StaycationFeatureList> res = new List<StaycationFeatureList>();
            res = (List<StaycationFeatureList>)data.Data;
            return Json(res);
        }
        //[HttpPost]
        //public async Task<IActionResult> SaveStaycationFeature(StaycationFeature model)
        //{
        //    return Json(new { status = 0, message = "No files selected." });
        //    //return Json(_repository.AddOrUpdateStaycationFeature(model));
        //}
        public async Task<IActionResult> SaveStaycationFeature(IFormFile? icon, string? FeatureName, string? FeatureDesc, int FeatureId, [FromServices] BlobStorageService _blobStorageService)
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
                    if (FeatureId == 0)
                    {
                        fileName = Path.Combine(_folderName, "StaycationFeatureIcons", "@ID", Path.GetRandomFileName() + Path.GetExtension(icon.FileName))
                                         .Replace("\\", "/");
                    }
                    else
                    {
                        fileName = Path.Combine(_folderName, "StaycationFeatureIcons", Convert.ToString(FeatureId), Path.GetRandomFileName() + Path.GetExtension(icon.FileName))
                                         .Replace("\\", "/");
                    }

                }
                StaycationFeature model = new StaycationFeature()
                {
                    FeatureId = FeatureId,
                    FeatureName = FeatureName,
                    Icon = fileName
                };
                //responseModel = SaveCategory(categoryName, fileName, categoryId);
                responseModel = _repository.AddOrUpdateStaycationFeature(model);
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
                responseModel.Message = "Staycation Feature added successfully.";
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
        public JsonResult UpdateStaycationFeatureStatus(int Id, bool NewStatus)
        {
            var response = _repository.UpdateStaycationFeatureStatus(Id, NewStatus);
            return Json(response);
        }
        #endregion Staycation Feature
        #region Room Facilities
        public IActionResult RoomFacilities()
        {
            return View();
        }
        public JsonResult GetRoomFacilities()
        {
            ResponseModel data = _repository.GetRoomFacilities();
            List<RoomFacilityList> res = new List<RoomFacilityList>();
            res = (List<RoomFacilityList>)data.Data;
            return Json(res);
        }
        //[HttpPost]
        //public JsonResult SaveRoomFacilities(RoomFacility model)
        //{
        //    return Json(_repository.AddOrUpdateRoomFacilities(model));
        //}
        public async Task<IActionResult> SaveRoomFacilities(IFormFile? icon, string? facilityName, string? facilityDesc, int facilityId, bool isExtraGuestPolicy, [FromServices] BlobStorageService _blobStorageService)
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
                        fileName = Path.Combine(_folderName, "RoomFacilityIcons", "@ID", Path.GetRandomFileName() + Path.GetExtension(icon.FileName))
                                         .Replace("\\", "/");
                    }
                    else
                    {
                        fileName = Path.Combine(_folderName, "RoomFacilityIcons", Convert.ToString(facilityId), Path.GetRandomFileName() + Path.GetExtension(icon.FileName))
                                         .Replace("\\", "/");
                    }

                }
                RoomFacility model = new RoomFacility()
                {
                    FacilityId = facilityId,
                    FacilityName = facilityName,
                    FacilityDesc = facilityDesc,
                    Icon = fileName,
                    IsExtraGuestPolicy = isExtraGuestPolicy
                };
                //responseModel = SaveCategory(categoryName, fileName, categoryId);
                responseModel = _repository.AddOrUpdateRoomFacilities(model);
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
                responseModel.Message = "Staycation Facilities added successfully.";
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
        public JsonResult UpdateRoomFacilityStatus(int Id, bool NewStatus)
        {
            var response = _repository.UpdateRoomFacilityStatus(Id, NewStatus);
            return Json(response);
        }
        #endregion Room Facilities
        #region Room Master
        public IActionResult RoomMaster()
        {
            return View();
        }
        public JsonResult GetRooms()
        {
            ResponseModel data = _repository.GetRooms();
            List<RoomMasterList> res = new List<RoomMasterList>();
            res = (List<RoomMasterList>)data.Data;
            return Json(res);
        }
        [HttpPost]
        public JsonResult SaveRoom(RoomMaster model)
        {
            return Json(_repository.AddOrUpdateRoom(model));
        }
        public JsonResult GetRoomById(int id)
        {
            return Json(_repository.GetRoombyId(id));
        }
        [HttpPost]
        public JsonResult UpdateRoomMasterStatus(int Id, bool NewStatus)
        {
            var response = _repository.UpdateRoomMasterStatus(Id, NewStatus);
            return Json(response);
        }
        #endregion Room Master
        #region Staycation CRUD
        public IActionResult Create(int StaycationId = 0)
        {
            ViewBag.StaycationId = StaycationId;

            // Get the list of package types correctly
            // ResponseModel data = _repository.GetStaycationTypes();
            var data = _Dbcontext.StaycationTypes.Where(r => r.Status == true).ToList();
            if (data is List<Staycation_TypeEnt> staycationTypeList)
            {
                ViewBag.staycationtype = staycationTypeList;
            }
            else
            {
                ViewBag.staycationtype = new List<Staycation_TypeEnt>(); // Assign empty list if there's an error
            }

            Staycations_Ent staycationData = new Staycations_Ent();
            if (StaycationId > 0)
            {
                staycationData = _repository.GetStaycationById(StaycationId);
            }
            ViewBag.StaycationData = staycationData;
            ViewBag.country = Commonbase.GetCountry();
            int countryid = (int)(staycationData.CountryId != null ? staycationData.CountryId : 0);
            int stateid = (int)(staycationData.StateId != null ? staycationData.StateId : 0);

            List<StaycationCityMasterEnt> CM = _Dbcontext.Staycation_CityMaster
                .Where(c => c.CountryId == staycationData.CountryId
                    && (stateid == 0 || c.StateId == stateid)
                    && c.StatusFlag == true)
                .Select(c => new StaycationCityMasterEnt
                {
                    CityId = c.CityId,
                    CityName = c.CityName
                })
                .ToList();
            ViewBag.city = CM;
            List<PackageStatesEnt> state = _HolidayDbcontext.Package_States
                    .Where(c => c.CountryId == countryid)
                    .Select(c => new PackageStatesEnt
                    {
                        Id = c.Id,
                        Name = c.Name,
                        Slug = c.Slug,
                        Type = c.Type,
                        CountryId = c.CountryId,
                        StatusFlag = c.StatusFlag
                    })
                    .ToList();
            ViewBag.States = state;
            List<StaycationFeature> Features = _Dbcontext.StaycationFeature
               .Where(c => c.Status == true)
               .Select(c => new StaycationFeature
               {
                   FeatureId = c.FeatureId,
                   FeatureName = c.FeatureName
               })
               .ToList();
            ViewBag.Features = Features;
            List<SmartStaycationGroup> sg = _Dbcontext.SmartStaycationGroup
               .Where(c => c.IsActive == true)
               .Select(c => new SmartStaycationGroup
               {
                   Id = c.Id,
                   Name = c.Name
               })
               .ToList();
            ViewBag.SmartGroup = sg;
            List<SmartStaycationPrefferedHotel> sp = _Dbcontext.SmartStaycationPrefferedHotel
               .Where(c => c.IsActive == true)
               .Select(c => new SmartStaycationPrefferedHotel
               {
                   Id = c.Id,
                   Name = c.Name
               })
               .ToList();
            ViewBag.SmarPrefferedHotel = sp;
            List<SmartStaycationInclusion> si = _Dbcontext.SmartStaycationInclusion
               .Where(c => c.IsActive == true)
               .Select(c => new SmartStaycationInclusion
               {
                   Id = c.Id,
                   Name = c.Name
               })
               .ToList();
            ViewBag.SmartInclusion = si;
            List<SmartStaycationExperience> se = _Dbcontext.SmartStaycationExperience
              .Where(c => c.IsActive == true)
              .Select(c => new SmartStaycationExperience
              {
                  Id = c.Id,
                  Name = c.Name
              })
              .ToList();
            ViewBag.SmartExperience = se;
            // ViewBag.city = _repository.GetCitiesByCountryAndState(countryid, 0);
            //ViewBag.staycationtype = _repository.GetStaycationTypes().Data;
            var model = staycationData ?? new Staycations_Ent();
            return View(model);
        }
        [HttpGet]
        public JsonResult GetAllStaycations()
        {
            ResponseModel data = _repository.GetAllStaycations();
            List<Staycations_Ent> res = new List<Staycations_Ent>();
            res = (List<Staycations_Ent>)data.Data;
            return Json(res);
        }

        //[HttpGet]
        //public JsonResult GetStaycationById(int id)
        //{
        //    ResponseModel data = _repository.GetStaycationById(id);
        //    return Json(data);
        //}

        [HttpPost]
        public JsonResult UpdateStaycation([FromBody] Staycations_Ent staycation)
        {
            ResponseModel data = _repository.UpdateStaycation(staycation);
            return Json(data);
        }

        [HttpPost]
        public JsonResult AddStaycation([FromBody] Staycations_Ent staycation)
        {
            ResponseModel data = _repository.AddStaycation(staycation);
            return Json(data);
        }

        [HttpPost]
        public JsonResult SaveStaycation(Staycations_Ent model)
        {
            return Json(_repository.AddOrUpdateStaycation(model));
        }
        #endregion Staycation CRUD
        #region Staycation List
        public IActionResult Index()
        {
            ViewBag.CountryList = Commonbase.GetCountry();
            //  ViewBag.StaycationType = _repository.GetStaycationTypes().Data;
            ViewBag.StaycationType = _Dbcontext.StaycationTypes.Where(r => r.Status == true).ToList();
            return View();
        }
        public JsonResult GetStaycationList()
        {
            //SStaycationList sStaycationList = new SStaycationList();
            //ResponseModel data = _repository.StaycationList(sStaycationList);
            //List<SStaycationList> res = new List<SStaycationList>();
            //res = List<SStaycationList>data.Data;
            //return Json(res);

            SStaycationList sStaycationList = new SStaycationList();
            var dt = _repository.StaycationList(sStaycationList);
            StaycationListResponse data = (StaycationListResponse)dt.Data;
            return Json(data.Staycations);
        }

        [HttpGet]
        public async Task<JsonResult> InActiveExpStaycation()
        {
            var result = await _repository.InActiveExpStaycation();
            return Json(result);
        }

        [HttpPost]
        public IActionResult ExportStaycation(SStaycationList sStaycationList)
        {
            sStaycationList.PageSize = 0;
            sStaycationList.PageId = 0;
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("StaycationList");
                //SStaycationList sStaycationList = new SStaycationList();
                ResponseModel obj_RS = _repository.StaycationList(sStaycationList);
                StaycationListResponse data = (StaycationListResponse)obj_RS.Data;
                //List<BookingViewData> data = _repository.GetBookings(0, FromDate, ToDate, "", "", 10000000, 1).Result;
                // Add headers
                worksheet.Cell(1, 1).Value = "Staycation Id";
                worksheet.Cell(1, 2).Value = "Staycation Name";
                worksheet.Cell(1, 3).Value = "Slug";
                worksheet.Cell(1, 4).Value = "Country";
                worksheet.Cell(1, 5).Value = "City";
                worksheet.Cell(1, 6).Value = "Staycation Type";

                // Add data
                for (int i = 0; i < data.Staycations.Count; i++)
                {
                    var item = data.Staycations[i];
                    worksheet.Cell(i + 2, 1).Value = item.StaycationId;
                    worksheet.Cell(i + 2, 2).Value = item.StaycationName;
                    worksheet.Cell(i + 2, 3).Value = item.Slug;
                    worksheet.Cell(i + 2, 4).Value = item.CountryName;
                    worksheet.Cell(i + 2, 5).Value = item.CityName;
                    worksheet.Cell(i + 2, 6).Value = item.StaycationTypeName;
                    worksheet.Cell(i + 2, 7).Value = item.Status;

                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    stream.Position = 0;
                    return File(stream.ToArray(),
                                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                "StaycationList.xlsx");
                }
            }
        }
        [HttpPost]
        public ActionResult<(List<StaycationListModel> PackageList, int TotalPage, int TotalStaycations)> GetStaycationList([FromBody] SStaycationList data)
        {
            try
            {
                ResponseModel rsModel = _repository.StaycationList(data);
                StaycationListResponse RS_staycations = (StaycationListResponse)rsModel.Data;
                var staycations = RS_staycations.Staycations;
                var totalPage = RS_staycations.TotalPage;
                var totalStaycations = RS_staycations.TotalStaycations;
                //var (staycations, totalPage) = _repository.StaycationList(data);
                int itemsPerPage = data.PageSize;
                int currentPage = data.PageId;
                int index = (currentPage - 1) * itemsPerPage + 1;
                return Ok(new { staycations, totalPage, index, totalStaycations });
            }
            catch (Exception ex)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public JsonResult UpdateStaycationStatus(int StaycationId, bool NewStatus)
        {
            var response = _repository.UpdateStaycationStatus(StaycationId, NewStatus);
            return Json(response);
        }
        #endregion Staycation List

        #region Staycation Description
        //staycation description
        public IActionResult Description(int StaycationId = 0)
        {
            if (StaycationId <= 0 || !_Dbcontext.Staycations.Any(p => p.StaycationId == StaycationId))
            {
                return RedirectToAction("Index");
            }

            ViewBag.StaycationId = StaycationId;
            return View();
        }
        [HttpPost]
        public JsonResult AddOrUpdateStaycationDescription(StaycationDescriptionEnt descriptionEnt)
        {
            ResponseModel data = _repository.AddOrUpdateStaycationDescription(descriptionEnt);
            return Json(data);
        }
        [HttpGet]
        public JsonResult GetAllStaycationDescriptions()
        {
            ResponseModel data = _repository.GetAllStaycationDescriptions();
            List<Staycation_DescriptionEnt> res = new List<Staycation_DescriptionEnt>();
            res = (List<Staycation_DescriptionEnt>)data.Data;
            return Json(res);
        }
        [HttpGet]
        public JsonResult GetStaycationDescriptionById(int staycationId)
        {
            ResponseModel data = _repository.GetStaycationDescriptionById(staycationId);
            return Json(data);
        }
        [HttpPost]
        public JsonResult DeleteStaycationDescription(int id)
        {
            ResponseModel data = _repository.DeleteStaycationDescription(id);
            return Json(data);
        }
        //RoomOptions
        #endregion Staycation Description
        #region Room Mapping
        public IActionResult RoomOption(int StaycationId = 0)
        {
            if (StaycationId <= 0 || !_Dbcontext.Staycations.Any(p => p.StaycationId == StaycationId))
            {
                return RedirectToAction("Index");
            }
            ResponseModel data = _repository.GetRoomsTrue();
            if (data.Status == StatusEnums.success.ToString() && data.Data is List<RoomMaster> rooms)
            {
                ViewBag.Rooms = rooms;
            }
            else
            {
                ViewBag.Rooms = new List<RoomMaster>(); // Assign empty list if there's an error
            }
            ViewBag.StaycationId = StaycationId;
            return View();
        }
        [HttpPost]
        public JsonResult AddOrUpdateRoomOption(SaveRoomOptionRequest RoomOption)
        {
            ResponseModel data = _repository.AddOrUpdateRoomOption(RoomOption);
            return Json(data);
        }
        [HttpGet]
        public JsonResult GetAllRoomOptions()
        {
            ResponseModel data = _repository.GetAllRoomOptions();
            List<RoomOption> res = new List<RoomOption>();
            res = (List<RoomOption>)data.Data;
            return Json(res);
        }
        [HttpGet]
        public JsonResult GetRoomOptionById(int staycationId)
        {
            ResponseModel data = _repository.GetRoomOptionById(staycationId);
            return Json(data);
        }
        [HttpPost]
        public JsonResult DeleteRoomOption(int id)
        {
            ResponseModel data = _repository.DeleteRoomOption(id);
            return Json(data);
        }
        #endregion Room Mapping
        #region Meal Operations
        [HttpPost]
        public JsonResult AddOrUpdateMeal([FromBody] Meal meal)
        {
            ResponseModel data = _repository.AddOrUpdateMeal(meal);
            return Json(data);
        }
        [HttpGet]
        public JsonResult GetAllMeals()
        {
            ResponseModel data = _repository.GetAllMeals();
            List<Meal> res = (List<Meal>)data.Data;
            return Json(res);
        }
        [HttpGet]
        public JsonResult GetMealById(int id)
        {
            ResponseModel data = _repository.GetMealById(id);
            return Json(data);
        }
        [HttpPost]
        public JsonResult DeleteMeal(int id)
        {
            ResponseModel data = _repository.DeleteMeal(id);
            return Json(data);
        }
        #endregion Meal Operations

        #region MealMap Operations
        public IActionResult MealsMap(int StaycationId = 0)
        {
            if (StaycationId <= 0 || !_Dbcontext.Staycations.Any(p => p.StaycationId == StaycationId))
            {
                return RedirectToAction("Index");
            }
            var Meals = (from meal in _Dbcontext.Meals
                         join mealMap in _Dbcontext.MealsMap
                                    on new { meal.MealId, StaycationId = StaycationId }
                                    equals new { mealMap.MealId, mealMap.StaycationId }
                                    into mealGroup
                         from mealMap in mealGroup.DefaultIfEmpty() // Left Join
                         where meal.Status == true // Applying T1.Status = 1
                         select new BindMealMap
                         {
                             MapId = mealMap != null ? mealMap.MapId : 0, // Handling NULL with 0
                             MealId = meal.MealId,
                             MealName = meal.MealName,
                             Status = mealMap != null ? mealMap.Status : false // Handling NULL with false
                         }).ToList();
            //var MealList= Meals.ToList();
            //var Meals = _Dbcontext.Meals.Where(r => r.Status == true).ToList();
            if (Meals is List<BindMealMap> Meal1)
            {
                ViewBag.Meals = Meals;
            }
            else
            {
                ViewBag.Meals = new List<BindMealMap>(); // Assign empty list if there's an error
            }
            ViewBag.StaycationId = StaycationId;
            return View();
        }
        [HttpPost]
        public JsonResult AddOrUpdateMealMap(SaveMealMapRequest mealMaps)
        {
            ResponseModel data = _repository.AddOrUpdateMealMap(mealMaps);
            return Json(data);
        }
        [HttpGet]
        public JsonResult GetAllMealMaps()
        {
            ResponseModel data = _repository.GetAllMealMaps();
            List<MealMap> res = (List<MealMap>)data.Data;
            return Json(res);
        }
        [HttpGet]
        public JsonResult GetMealMapById(int id)
        {
            ResponseModel data = _repository.GetMealMapById(id);
            return Json(data);
        }
        [HttpPost]
        public JsonResult DeleteMealMap(int id)
        {
            ResponseModel data = _repository.DeleteMealMap(id);
            return Json(data);
        }
        [HttpGet]
        public JsonResult GetMeals(int? mapId = null, int? staycationId = null, int? mealId = null)
        {
            ResponseModel data = _repository.GetMeals(mapId, staycationId, mealId);
            List<Meal> res = (List<Meal>)data.Data;
            return Json(res);
        }
        #endregion MealMap Operations

        #region Staycation Image
        public IActionResult Images(int StaycationId)
        {
            if (StaycationId <= 0 || !_Dbcontext.Staycations.Any(p => p.StaycationId == StaycationId))
            {
                return RedirectToAction("Index");
            }
            ViewBag.StaycationId = StaycationId;
            ViewBag.StaycationImages = _repository.GetStaycationImages(StaycationId);
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UploadImages(List<IFormFile> files, string staycationId, string alternatetext, [FromServices] BlobStorageService _blobStorageService)
        {
            if (files == null || files.Count == 0)
            {
                return Json(new { status = 0, message = "No files selected." });
            }

            try
            {
                //List<string> fileUrls = new List<string>();
                const long maxFileSize = 200 * 1024;

                foreach (var file in files)
                {
                    //if (!(file.ContentType.Equals("image/avif", StringComparison.OrdinalIgnoreCase) || file.ContentType.Equals("image/webp", StringComparison.OrdinalIgnoreCase)))
                    //{
                    //    return Json(new { status = 0, message = "Invalid file type. Only .AVIF and .WebP images are allowed." });
                    //}

                    if (!file.ContentType.StartsWith("image/"))
                    {
                        return Json(new { status = 0, message = "Invalid file type. Only images are allowed." });
                    }
                    //if (file.Length > maxFileSize)
                    //{
                    //    return Json(new { status = 0, message = "File size exceeds 200 KB limit." });
                    //}

                    // Generate a unique file name
                    string fileName = Path.Combine(_folderName, "StaycationImages", staycationId, Path.GetRandomFileName() + Path.GetExtension(file.FileName))
                                      .Replace("\\", "/");

                    using var stream = file.OpenReadStream();
                    var fileUrl = await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);

                    if (!string.IsNullOrEmpty(fileUrl))
                    {
                        //fileUrls.Add(fileUrl);
                        StaycationImageEnt image = new StaycationImageEnt();
                        image.ImageId = 0;
                        image.StatusFlag = true;
                        image.AlternateText = alternatetext;
                        image.Path = fileName;
                        image.StaycationId = Convert.ToInt32(staycationId);

                        var res = _repository.SaveStaycationImage(image);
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
        public ActionResult UpdateAlternateText(StaycationImageEnt data)
        {
            try
            {
                var status = _repository.UpdateAlternateText(data);
                return Json(status);
            }
            catch (Exception ex)
            {
                ResponseModel responseModel = new ResponseModel();
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Failed to save image Alternate Text. Error: " + ex.Message;
                return Json(responseModel);
            }
        }

        [HttpPost]
        public IActionResult ImageAction(int ImageId, string ImageAction, int StaycationId)
        {
            var result = _repository.ImageAction(ImageId, ImageAction, StaycationId);
            return Json(result);
        }

        [HttpPost]
        public IActionResult ImageAction2(int ImageId, string ImageAction, int StaycationId)
        {
            return Json(_repository.ImageAction2(ImageId, ImageAction, StaycationId));
        }
        #endregion Staycation Image

        #region Staycation PropertyImage
        public IActionResult PropertyImages(int StaycationId)
        {
            if (StaycationId <= 0 || !_Dbcontext.Staycations.Any(p => p.StaycationId == StaycationId))
            {
                return RedirectToAction("Index");
            }
            ViewBag.StaycationId = StaycationId;
            ViewBag.StaycationPropertyImages = _repository.GetStaycationPropertyImages(StaycationId);
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UploadPropertyImages(List<IFormFile> files, string staycationId, string alternatetext, [FromServices] BlobStorageService _blobStorageService)
        {
            if (files == null || files.Count == 0)
            {
                return Json(new { status = 0, message = "No files selected." });
            }

            try
            {
                //List<string> fileUrls = new List<string>();
                const long maxFileSize = 200 * 1024;

                foreach (var file in files)
                {
                    //if (!(file.ContentType.Equals("PropertyImage/avif", StringComparison.OrdinalIgnoreCase) || file.ContentType.Equals("PropertyImage/webp", StringComparison.OrdinalIgnoreCase)))
                    //{
                    //    return Json(new { status = 0, message = "Invalid file type. Only .AVIF and .WebP PropertyImages are allowed." });
                    //}

                    if (!file.ContentType.StartsWith("image/"))
                    {
                        return Json(new { status = 0, message = "Invalid file type. Only Images are allowed." });
                    }
                    //if (file.Length > maxFileSize)
                    //{
                    //    return Json(new { status = 0, message = "File size exceeds 200 KB limit." });
                    //}

                    // Generate a unique file name
                    string fileName = Path.Combine(_folderName, "StaycationPropertyImages", staycationId, Path.GetRandomFileName() + Path.GetExtension(file.FileName))
                                      .Replace("\\", "/");

                    using var stream = file.OpenReadStream();
                    var fileUrl = await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);

                    if (!string.IsNullOrEmpty(fileUrl))
                    {
                        //fileUrls.Add(fileUrl);
                        StaycationPropertyImageEnt PropertyImage = new StaycationPropertyImageEnt();
                        PropertyImage.PropertyImageId = 0;
                        PropertyImage.StatusFlag = true;
                        PropertyImage.AlternateText = alternatetext;
                        PropertyImage.Path = fileName;
                        PropertyImage.StaycationId = Convert.ToInt32(staycationId);

                        var res = _repository.SaveStaycationPropertyImage(PropertyImage);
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
        public ActionResult UpdatePropertyAlternateText(StaycationPropertyImageEnt data)
        {
            try
            {
                var status = _repository.UpdatePropertyAlternateText(data);
                return Json(status);
            }
            catch (Exception ex)
            {
                ResponseModel responseModel = new ResponseModel();
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Failed to save PropertyImage Alternate Text. Error: " + ex.Message;
                return Json(responseModel);
            }
        }

        [HttpPost]
        public IActionResult PropertyImageAction(int PropertyImageId, string PropertyImageAction, int StaycationId)
        {
            var result = _repository.PropertyImageAction(PropertyImageId, PropertyImageAction, StaycationId);
            return Json(result);
        }
        #endregion Staycation PropertyImage

        #region HouseRule Operations
        public IActionResult HouseRule(int StaycationId = 0)
        {
            if (StaycationId <= 0 || !_Dbcontext.Staycations.Any(p => p.StaycationId == StaycationId))
            {
                return RedirectToAction("Index");
            }
            var houseRuleId = 0;
            if (_Dbcontext.HouseRule.Any(r => r.StaycationId == StaycationId))
            {
                houseRuleId = _Dbcontext.HouseRule.Where(r => r.StaycationId == StaycationId).Select(r => r.HouseRuleId).FirstOrDefault();
            }
            HouseRule houseRuleData = new HouseRule();
            if (houseRuleId > 0)
            {
                houseRuleData = _repository.GetHouseRuleById(houseRuleId);
            }
            ViewBag.StaycationId = StaycationId;
            ViewBag.HouseRuleId = houseRuleId;
            ViewBag.HouseRuleData = houseRuleData;
            return View();
        }
        // Add or update a HouseRule (if HouseRuleId == 0, it will add; otherwise, update)
        [HttpPost]
        public JsonResult AddOrUpdateHouseRule(HouseRule rule)
        {
            ResponseModel data = _repository.AddOrUpdateHouseRule(rule);
            return Json(data);
        }

        // Retrieve all HouseRules
        [HttpGet]
        public JsonResult GetAllHouseRules()
        {
            ResponseModel data = _repository.GetAllHouseRules();
            List<HouseRule> rules = (List<HouseRule>)data.Data;
            return Json(rules);
        }

        // Retrieve a specific HouseRule by its ID
        [HttpGet]
        public JsonResult GetHouseRuleById(int id)
        {
            HouseRule data = _repository.GetHouseRuleById(id);
            return Json(data);
        }

        // Delete a HouseRule by its ID
        [HttpPost]
        public JsonResult DeleteHouseRule(int id)
        {
            ResponseModel data = _repository.DeleteHouseRule(id);
            return Json(data);
        }

        #endregion HouseRule Operations


        [HttpGet]
        public JsonResult getRoomsTrue()
        {
            ResponseModel data = _repository.GetRoomsTrue();
            List<RoomMaster> rooms = (List<RoomMaster>)data.Data;
            return Json(rooms);
        }
        #region StaycationFacility Methods

        [HttpPost]
        public IActionResult AddOrUpdateStaycationFacility([FromBody] StaycationFacility facility)
        {
            ResponseModel response = _repository.AddOrUpdateStaycationFacility(facility);
            return Ok(response);
        }

        [HttpGet]
        public IActionResult GetAllStaycationFacilities()
        {
            ResponseModel response = _repository.GetAllStaycationFacilities();
            return Ok(response);
        }

        [HttpGet]
        public IActionResult GetStaycationFacilityById(int id)
        {
            ResponseModel response = _repository.GetStaycationFacilityById(id);
            return Ok(response);
        }

        [HttpPost]
        public IActionResult DeleteStaycationFacility(int id)
        {
            ResponseModel response = _repository.DeleteStaycationFacility(id);
            return Ok(response);
        }
        [HttpGet]
        public IActionResult GetStaycationFacilitiesByStaycationId(int id)
        {
            ResponseModel response = _repository.GetStaycationFacilitiesByStaycationId(id);
            return Ok(response);
        }


        #endregion

        #region FacilityMap Methods

        public IActionResult StaycationFacilityMap(int StaycationId = 0)
        {
            if (StaycationId <= 0 || !_Dbcontext.Staycations.Any(p => p.StaycationId == StaycationId))
            {
                return RedirectToAction("Index");
            }
            var Facilities = (from facility in _Dbcontext.StaycationFacilities
                              join facilitymap in _Dbcontext.FacilityMaps
                                         on new { facility.FacilityId, StaycationId = StaycationId }
                                         equals new { facilitymap.FacilityId, facilitymap.StaycationId }
                                         into mealGroup
                              from mealMap in mealGroup.DefaultIfEmpty() // Left Join
                              where facility.Status == true // Applying T1.Status = 1
                              select new BindFacilityMap
                              {
                                  MapId = mealMap != null ? mealMap.MapId : 0, // Handling NULL with 0
                                  FacilityId = facility.FacilityId,
                                  FacilityName = facility.FacilityName,
                                  Status = mealMap != null ? mealMap.Status : false, // Handling NULL with false
                                  ShowOnStaycationListing = mealMap != null ? mealMap.ShowOnStaycationListing : false // Handling NULL with false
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
            ViewBag.StaycationId = StaycationId;
            return View();
        }
        [HttpPost]
        public IActionResult AddOrUpdateFacilityMap(SaveFacilityMapRequest map)
        {
            ResponseModel response = _repository.AddOrUpdateFacilityMap(map);
            return Ok(response);
        }

        [HttpGet]
        public IActionResult GetAllFacilityMaps()
        {
            ResponseModel response = _repository.GetAllFacilityMaps();
            return Ok(response);
        }

        [HttpGet]
        public IActionResult GetFacilityMapById(int id)
        {
            ResponseModel response = _repository.GetFacilityMapById(id);
            return Ok(response);
        }

        [HttpPost]
        public IActionResult DeleteFacilityMap(int id)
        {
            ResponseModel response = _repository.DeleteFacilityMap(id);
            return Ok(response);
        }

        #endregion

        #region RoomFacility Methods
        public IActionResult RoomFacilityMap(int StaycationId = 0, int RoomId = 0)
        {
            if (StaycationId <= 0 || !_Dbcontext.Staycations.Any(p => p.StaycationId == StaycationId))
            {
                return RedirectToAction("Index");
            }
            var Facilities = (from facility in _Dbcontext.RoomFacilities
                              join facilitymap in _Dbcontext.FacilityMapRooms
                                         on new { facility.FacilityId }
                                         equals new { facilitymap.FacilityId }
                                         into mealGroup
                              from facMap in mealGroup
                              .Where(m => m.StaycationId == StaycationId &&
                             (m.RoomId == 0 || m.RoomId == RoomId))
                              .DefaultIfEmpty() // Left Join
                              where facility.Status == true // Applying T1.Status = 1
                              select new BindRoomFacilityMap
                              {
                                  MapId = facMap != null ? facMap.MapId : 0,
                                  RoomId = facMap != null ? facMap.RoomId : 0,
                                  FacilityId = facility.FacilityId,
                                  FacilityName = facility.FacilityName,
                                  Status = facMap != null ? facMap.Status : false
                              }).ToList();
            //var MealList= Meals.ToList();
            //var Meals = _Dbcontext.Meals.Where(r => r.Status == true).ToList();
            if (Facilities is List<BindRoomFacilityMap> Facility)
            {
                ViewBag.Facility = Facility;
            }
            else
            {
                ViewBag.Meals = new List<BindFacilityMap>(); // Assign empty list if there's an error
            }
            ResponseModel data = _repository.GetRoomsTrue();
            if (data.Status == StatusEnums.success.ToString() && data.Data is List<RoomMaster> rooms)
            {
                ViewBag.Rooms = rooms;
            }
            else
            {
                ViewBag.Rooms = new List<RoomMaster>(); // Assign empty list if there's an error
            }
            ViewBag.StaycationId = StaycationId;
            ViewBag.RoomId = RoomId;
            return View();
        }
        [HttpPost]
        public IActionResult AddOrUpdateRoomFacility([FromBody] RoomFacility facility)
        {
            ResponseModel response = _repository.AddOrUpdateRoomFacility(facility);
            return Ok(response);
        }

        [HttpGet("roomFacilities")]
        public IActionResult GetAllRoomFacilities()
        {
            ResponseModel response = _repository.GetAllRoomFacilities();
            return Ok(response);
        }

        [HttpGet]
        public IActionResult GetRoomFacilityById(int id)
        {
            ResponseModel response = _repository.GetRoomFacilityById(id);
            return Ok(response);
        }

        [HttpPost]
        public IActionResult DeleteRoomFacility(int id)
        {
            ResponseModel response = _repository.DeleteRoomFacility(id);
            return Ok(response);
        }

        #endregion

        #region FacilityMapRoom Methods

        [HttpPost]
        public IActionResult AddOrUpdateFacilityMapRoom(SaveRoomFacilityMapRequest map)
        {
            ResponseModel response = _repository.AddOrUpdateFacilityMapRoom(map);
            return Ok(response);
        }

        [HttpGet]
        public IActionResult GetAllFacilityMapRooms()
        {
            ResponseModel response = _repository.GetAllFacilityMapRooms();
            return Ok(response);
        }

        [HttpGet]
        public IActionResult GetFacilityMapRoomById(int id)
        {
            ResponseModel response = _repository.GetFacilityMapRoomById(id);
            return Ok(response);
        }

        [HttpPost]
        public IActionResult DeleteFacilityMapRoom(int id)
        {
            ResponseModel response = _repository.DeleteFacilityMapRoom(id);
            return Ok(response);
        }
        [HttpGet]
        public IActionResult GetRoomFacilitiesByRoomId(int id)
        {
            ResponseModel response = _repository.GetRoomFacilitiesByRoomId(id);
            return Ok(response);
        }
        #endregion
        #region Buying Price Endpoints
        public IActionResult BuyingPrice(int StaycationId = 0)
        {
            if (StaycationId <= 0 || !_Dbcontext.Staycations.Any(p => p.StaycationId == StaycationId))
            {
                return RedirectToAction("Index");
            }
            ResponseModel response = _repository.GetSlabsByStaycationId(StaycationId);
            List<Slab> res = new List<Slab>();
            res = (List<Slab>)response.Data;
            ViewBag.Slabs = res;
            ViewBag.StaycationId = StaycationId;
            return View();
        }
        [HttpPost]
        public IActionResult AddOrUpdateBuyingPrice(SaveBuyingPriceRequest requestData)
        {
            ResponseModel response = _repository.AddOrUpdateStaycationsBuyingPrice(requestData);
            return Ok(response);
        }

        [HttpGet]
        public IActionResult GetBuyingPrices(int staycationId, int slabId)
        {
            ResponseModel response = _repository.GetStaycationsBuyingPricesByStaycationAndSlab(staycationId, slabId);
            return Ok(response);
        }

        #endregion

        #region Selling Price Endpoints

        public IActionResult SellingPrice(int StaycationId = 0)
        {
            if (StaycationId <= 0 || !_Dbcontext.Staycations.Any(p => p.StaycationId == StaycationId))
            {
                return RedirectToAction("Index");
            }
            ResponseModel response = _repository.GetSlabsByStaycationId(StaycationId);
            List<Slab> res = new List<Slab>();
            res = (List<Slab>)response.Data;
            ViewBag.Slabs = res;
            ViewBag.StaycationId = StaycationId;
            return View();
        }

        [HttpPost]
        public IActionResult AddOrUpdateSellingPrice(SaveSellingPriceRequest requestData)
        {
            ResponseModel response = _repository.AddOrUpdateStaycationsSellingPrice(requestData);
            return Ok(response);
        }

        [HttpGet]
        public IActionResult GetSellingPrices(int staycationId, int slabId)
        {
            ResponseModel response = _repository.GetStaycationsSellingPricesByStaycationAndSlab(staycationId, slabId);
            return Ok(response);
        }

        #endregion
        #region Slab Endpoints

        [HttpPost]
        public IActionResult AddOrUpdateSlab(Slab slab)
        {
            ResponseModel response = _repository.AddOrUpdateSlab(slab);
            return Ok(response);
        }

        [HttpGet]
        public JsonResult GetSlabsByStaycationId(int staycationId)
        {
            ResponseModel response = _repository.GetSlabsByStaycationId(staycationId);
            //List<SSlab> res = new List<SSlab>();
            //res = (List<SSlab>)response.Data;
            return Json(response);
        }

        [HttpGet]
        public JsonResult CopySlab(int StaycationId, int FromSlab, int ToSlab)
        {
            ResponseModel response = _repository.CopyStaycationSlab(StaycationId, FromSlab, ToSlab);
            return Json(response);
        }


        [HttpPost]
        public IActionResult DeleteSlab(int slabId)
        {
            ResponseModel response = _repository.DeleteSlab(slabId);
            return Ok(response);
        }

        #endregion

        #region City Master
        //[HttpGet]
        //public JsonResult GetStaycationStateList()
        //{
        //    ResponseModel staycationState = _repository.GetStaycationStates();
        //    List<StaycationStatesEnt> res = new List<StaycationStatesEnt>();
        //    res = (List<StaycationStatesEnt>)staycationState.Data;
        //    return Json(res);
        //}
        public IActionResult CityMaster()
        {
            var countryList = Commonbase.GetCountry();

            ViewBag.CountryList = countryList; // Pass data to ViewBag

            return View();
        }

        [HttpGet]
        public JsonResult GetCitiesByCountryId(int countryId, int stateId = 0)
        {
            var cityList = _repository.GetCitiesByCountryAndState(countryId, stateId);
            return Json(cityList);
        }

        [HttpPost]
        public JsonResult SaveStaycationCityMaster1(StaycationCityMasterEnt model)
        {
            return Json(_repository.SaveStaycationCityMaster(model));
        }
        [HttpPost]
        public async Task<IActionResult> SaveStaycationCityMaster(StaycationCityMasterEnt model, [FromServices] BlobStorageService _blobStorageService)
        {
            ResponseModel responseModel = new ResponseModel();
            const long maxFileSize = 200 * 1024;
            string fileName = string.Empty;
            try
            {
                if (model.ImageName != null)
                {
                    if (!model.ImageName.ContentType.StartsWith("image/"))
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
                if (model.ImageName != null)
                {
                    if (model.CityId == 0)
                    {
                        fileName = Path.Combine(_folderName, "Staycation", "CityMasterImages", "@ID", Path.GetRandomFileName() + Path.GetExtension(model.ImageName.FileName))
                                         .Replace("\\", "/");
                    }
                    else
                    {
                        fileName = Path.Combine(_folderName, "Staycation", "CityMasterImages", Convert.ToString(model.CityId), Path.GetRandomFileName() + Path.GetExtension(model.ImageName.FileName))
                                         .Replace("\\", "/");
                    }

                }
                StaycationCityMasterEnt cityMaster = new StaycationCityMasterEnt()
                {
                    CityId = model.CityId,
                    CityName = model.CityName,
                    Slug = model.Slug,
                    Type = model.Type,
                    CountryId = model.CountryId,
                    StateId = model.StateId,
                    SlugStaycation = model.SlugStaycation,
                    ImageURL = fileName,
                    StatusFlag = true
                };
                //responseModel = SaveCategory(categoryName, fileName, categoryId);
                responseModel = _repository.SaveStaycationCityMaster(cityMaster);
                if (responseModel.Status.ToLower() != "success")
                {
                    return Json(responseModel);
                }
                fileName = responseModel.Data.ToString();



                if (model.ImageName != null)
                {
                    using var stream = model.ImageName.OpenReadStream();
                    var fileUrl = await _blobStorageService.UploadFileAsync(stream, fileName, model.ImageName.ContentType);
                }

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "City added successfully.";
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
        public IActionResult DeleteCityMaster(int CityId)
        {
            var result = _repository.DeleteCityMaster(CityId);
            return Json(result);
        }
        //public IActionResult CityMap(int StaycationId)
        //{
        //    if (StaycationId <= 0)
        //    {
        //        return RedirectToAction("Index");
        //    }

        //    if (!_repository.GetStaycationAvalableOrnot(StaycationId))
        //    {
        //        return RedirectToAction("Index");
        //    }

        //    ViewBag.StaycationId = StaycationId;
        //    ViewBag.CityList = _repository.GetStaycationCityMap(StaycationId);

        //    return View();
        //}
        #endregion City Master
        #region Room Images

        [HttpPost]
        public async Task<IActionResult> UploadStaycationRoomImages(List<IFormFile> files, string staycationId, string roomId, string alternatetext, string description, [FromServices] BlobStorageService _blobStorageService)
        {
            if (files == null || files.Count == 0)
            {
                return Json(new { status = 0, message = "No files selected." });
            }

            try
            {
                //List<string> fileUrls = new List<string>();
                const long maxFileSize = 200 * 1024;

                foreach (var file in files)
                {
                    //if (!(file.ContentType.Equals("image/avif", StringComparison.OrdinalIgnoreCase) || file.ContentType.Equals("image/webp", StringComparison.OrdinalIgnoreCase)))
                    //{
                    //    return Json(new { status = 0, message = "Invalid file type. Only .AVIF and .WebP images are allowed." });
                    //}

                    if (!file.ContentType.StartsWith("image/"))
                    {
                        return Json(new { status = 0, message = "Invalid file type. Only images are allowed." });
                    }
                    //if (file.Length > maxFileSize)
                    //{
                    //    return Json(new { status = 0, message = "File size exceeds 200 KB limit." });
                    //}

                    if (string.IsNullOrEmpty(staycationId) || !int.TryParse(staycationId, out int parsedStaycationId) || parsedStaycationId <= 0)
                    {
                        return Json(new { status = 0, message = "Something went wrong, please try again." });
                    }



                    // Generate a unique file name
                    string fileName = Path.Combine(_folderName, "Staycation", "RoomImages", staycationId, roomId, description, Path.GetRandomFileName() + Path.GetExtension(file.FileName))
                                      .Replace("\\", "/");

                    using var stream = file.OpenReadStream();
                    var fileUrl = await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);

                    if (!string.IsNullOrEmpty(fileUrl))
                    {
                        //fileUrls.Add(fileUrl);
                        StaycationRoomImageEnt image = new StaycationRoomImageEnt();
                        image.StaycationRoomImageId = 0;
                        image.RoomId = Convert.ToInt32(roomId);
                        image.Status = true;
                        image.AlternateText = alternatetext;
                        image.ImagePath = fileName;
                        image.StaycationId = Convert.ToInt32(staycationId);
                        image.Description = description;

                        var res = _repository.SaveStaycationRoomImage(image);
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

        [HttpGet]
        public JsonResult GetStaycationRoomImages(int StaycationId, int RoomId, string Description)
        {
            return Json(_repository.GetStaycationRoomImages(StaycationId, RoomId, Description));
        }

        [HttpPost]
        public ActionResult UpdateRoomImagesAlternateText(StaycationRoomImageEnt data)
        {
            try
            {
                var status = _repository.UpdateRoomImagesAlternateText(data);
                return Json(status);
            }
            catch (Exception ex)
            {
                ResponseModel responseModel = new ResponseModel();
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Failed to save image Alternate Text. Error: " + ex.Message;
                return Json(responseModel);
            }
        }


        [HttpPost]
        public IActionResult RoomImagesDelete(int staycationRoomImageId, int RoomId, int StaycationId)
        {
            var result = _repository.RoomImagesDelete(staycationRoomImageId, RoomId, StaycationId);
            return Json(result);
        }

        #endregion Room Images

        //#region Staycation Reviews
        //public IActionResult StaycationReviewList()
        //{
        //    return View();
        //}
        //public JsonResult GetStaycationReviews()
        //{
        //    ResponseModel data = _repository.GetStaycationReviews();
        //    List<Staycation_TypeEnt> res = new List<Staycation_TypeEnt>();
        //    res = (List<Staycation_TypeEnt>)data.Data;
        //    return Json(res);
        //}
        //[HttpPost]
        //public JsonResult SaveStaycationReview(Staycation_TypeEnt model)
        //{
        //    return Json(_repository.AddOrUpdateStaycationReview(model));
        //}
        //public JsonResult GetStaycationReviewById(int id)
        //{
        //    return Json(_repository.GetStaycationbyId(id));
        //}
        //#endregion Staycation Reviews

        #region Country/City wise Pages
        public IActionResult CountryCityPage()
        {
            var PageList = _Dbcontext.StaycationCountryCityDynamicPage
                .Select(c => new StaycationCountryCityDynamicPage
                {
                    Id = c.Id,
                    Name = c.Name ?? "",
                })
                .ToList();

            ViewBag.PageList = PageList;
            return View();
        }

        [HttpPost]
        public JsonResult SavePage(StaycationCountryCityDynamicPage model)
        {
            return Json(_repository.SavePage(model));
        }
        [HttpPost]
        public async Task<JsonResult> CountryCityDynamicPageBannerImages(IFormFile Image, StaycationCountryCityDynamicPageBannerImages model, [FromServices] BlobStorageService _blobStorageService)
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
                    string fileName = Path.Combine(_folderName + "StaycationCountryCityPageBannerImages", Guid.NewGuid().ToString() + Path.GetExtension(file.FileName)).Replace("\\", "/");

                    using var stream = file.OpenReadStream();
                    await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);
                    model.imageURL =  fileName;
                }
            }
            return Json(_repository.CountryCityDynamicPageBannerImages(model));
        }
        [HttpPost]
        public JsonResult CountryCityDynamicPageRaating(StaycationCountryCityDynamicPageRaating model)
        {

            return Json(_repository.CountryCityDynamicPageRaating(model));
        }
        [HttpPost]
        public JsonResult CountryCityDynamicPageHeading(StaycationCountryCityDynamicPageHeading model)
        {
            return Json(_repository.CountryCityDynamicPageHeading(model));
        }
        [HttpPost]
        public JsonResult CountryCityDynamicPagePackage(StaycationCountryCityDynamicPagePackage model)
        {
            return Json(_repository.CountryCityDynamicPagePackage(model));
        }
        [HttpGet]
        public IActionResult GetCountryCityPageHeading(int PageId)
        {
            var exists = _Dbcontext.StaycationCountryCityDynamicPageHeading.Where(x => x.PageId == PageId).FirstOrDefault();
            return Ok(exists);
        }
        [HttpGet]
        public IActionResult GetCountryCityPageRating(int PageId)
        {
            var exists = _Dbcontext.StaycationCountryCityDynamicPageRaating.Where(x => x.PageId == PageId).FirstOrDefault();
            return Ok(exists);
        }
        [HttpGet]
        public IActionResult GetCountryCityPageBanner(int PageId, int bannertype)
        {
            if (bannertype == 1)// 1 Mean TOP Banner 
            {
                var exists = _Dbcontext.StaycationCountryCityDynamicPageBannerImages.Where(x => x.PageId == PageId).FirstOrDefault();
                return Ok(exists);
            }
            else if (bannertype == 2)// 2 Mean Mid Banner 
            {
                if (_Dbcontext.StaycationCountryCityDynamicPageBannerImages.Where(x => x.PageId == PageId).Count() > 1)
                {
                    var exists = _Dbcontext.StaycationCountryCityDynamicPageBannerImages.Where(x => x.PageId == PageId).OrderByDescending(t => t.Id).FirstOrDefault();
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

                var result = _Dbcontext.Staycations.Where(x => x.Status == true)
                .Select(c => new StaycationCountryCityDynamicPage
                {
                    Id = c.StaycationId,
                    Name = c.StaycationName ?? "",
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
            var exists = _Dbcontext.StaycationCountryCityDynamicPagePackage.Where(x => x.PageId == PageId).FirstOrDefault();
            return Ok(exists);
        }
        [HttpGet]
        public JsonResult GetPageFAQs(int pageId)
        {
            if (pageId <= 0)
            {
                return Json("Invalid Page ID");
            }
            List<StaycationCountryCityDynamicPageFAQ> faqs = new List<StaycationCountryCityDynamicPageFAQ>();
            faqs = _repository.GetPageFAQs(pageId);
            if (faqs == null || !faqs.Any())
            {
                return Json("No FAQs found for the given Page ID.");
            }

            return Json(faqs);
        }
        [HttpPost]
        public JsonResult SaveFAQs([FromBody] List<StaycationCountryCityDynamicPageFAQ> faqs)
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

        #region Smart Search AI
        public IActionResult SmartStaycationGroup(int page = 1)
        {
            int pageSize = 10;

            var list = _Dbcontext.SmartStaycationGroup
                .OrderBy(x => x.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Page = page;
            ViewBag.TotalPages = (int)Math.Ceiling(
                _Dbcontext.SmartStaycationGroup.Count() / (double)pageSize
            );

            return View(list);
        }
        public IActionResult EditSmartStaycationGroup(int id, int page = 1)
        {
            var editItem = _Dbcontext.SmartStaycationGroup.Find(id);

            ViewBag.EditItem = editItem;
            ViewBag.Mode = "Update";

            // Get the data for the main view
            int pageSize = 10;
            var list = _Dbcontext.SmartStaycationGroup
                .OrderBy(x => x.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Page = page;
            ViewBag.TotalPages = (int)Math.Ceiling(
                _Dbcontext.SmartStaycationGroup.Count() / (double)pageSize
            );

            // Explicitly specify the view name
            return View("SmartStaycationGroup", list);
        }
        public IActionResult DeleteSmartStaycationGroup(int id)
        {
            var item = _Dbcontext.SmartStaycationGroup.Find(id);
            if (item != null)
            {
                item.IsActive = false;
                _Dbcontext.SaveChanges();
            }

            return RedirectToAction("SmartStaycationGroup");
        }
        [HttpPost]
        public async Task<IActionResult> SaveSmartStaycationGroup(
            SmartStaycationGroup model,
            IFormFile WebImageFile,
            IFormFile MobileImageFile,
            [FromServices] BlobStorageService _blobStorageService
        )
        {
            SmartStaycationGroup entity;

            if (model.Id == 0)
            {
                entity = new SmartStaycationGroup
                {
                    Name = model.Name,
                    AltText = model.AltText,
                    IsActive = model.IsActive
                };

                _Dbcontext.SmartStaycationGroup.Add(entity);
            }
            else
            {
                entity = _Dbcontext.SmartStaycationGroup.Find(model.Id);
                if (entity == null) return RedirectToAction("SmartStaycationGroup");

                entity.Name = model.Name;
                entity.AltText = model.AltText;
                entity.IsActive = model.IsActive;
            }

            // Upload Web Image
            if (WebImageFile != null)
            {
                string fileName = Path.Combine(_folderName, "Staycation", "SmartStaycationGroup", "Web",
                                   Path.GetRandomFileName() + Path.GetExtension(WebImageFile.FileName))
                                   .Replace("\\", "/");

                using var stream = WebImageFile.OpenReadStream();
                await _blobStorageService.UploadFileAsync(stream, fileName, WebImageFile.ContentType);

                entity.WebImage = "https://blueberry.azureedge.net/" + fileName;
            }

            // Upload Mobile Image
            if (MobileImageFile != null)
            {
                string fileName = Path.Combine(_folderName, "Staycation", "SmartStaycationGroup", "Mobile",
                                  Path.GetRandomFileName() + Path.GetExtension(MobileImageFile.FileName))
                                  .Replace("\\", "/");

                using var stream = MobileImageFile.OpenReadStream();
                await _blobStorageService.UploadFileAsync(stream, fileName, MobileImageFile.ContentType);

                entity.MobileImage = "https://blueberry.azureedge.net/" + fileName;
            }

            _Dbcontext.SaveChanges();
            return RedirectToAction("SmartStaycationGroup");
        }

        public IActionResult SmartStaycationPrefferedHotel(int page = 1)
        {
            int pageSize = 10;

            var list = _Dbcontext.SmartStaycationPrefferedHotel
                .OrderBy(x => x.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Page = page;
            ViewBag.TotalPages = (int)Math.Ceiling(
                _Dbcontext.SmartStaycationPrefferedHotel.Count() / (double)pageSize
            );

            return View(list);
        }

        public IActionResult EditSmartStaycationPrefferedHotel(int id, int page = 1)
        {
            var editItem = _Dbcontext.SmartStaycationPrefferedHotel.Find(id);

            if (editItem == null)
                return RedirectToAction("SmartStaycationPrefferedHotel");

            ViewBag.EditItem = editItem;
            ViewBag.Mode = "Update";
            ViewBag.Page = page;

            // Get the data for the main view
            int pageSize = 10;
            var list = _Dbcontext.SmartStaycationPrefferedHotel
                .OrderBy(x => x.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.TotalPages = (int)Math.Ceiling(
                _Dbcontext.SmartStaycationPrefferedHotel.Count() / (double)pageSize
            );

            return View("SmartStaycationPrefferedHotel", list);
        }

        public IActionResult DeleteSmartStaycationPrefferedHotel(int id)
        {
            var item = _Dbcontext.SmartStaycationPrefferedHotel.Find(id);
            if (item != null)
            {
                item.IsActive = false;
                _Dbcontext.SaveChanges();
            }
            return RedirectToAction("SmartStaycationPrefferedHotel");
        }

        [HttpPost]
        public IActionResult SaveSmartStaycationPrefferedHotel(SmartStaycationPrefferedHotel model)
        {
            SmartStaycationPrefferedHotel entity;

            if (model.Id == 0)
            {
                entity = new SmartStaycationPrefferedHotel
                {
                    Name = model.Name,
                    IsActive = model.IsActive
                };
                _Dbcontext.SmartStaycationPrefferedHotel.Add(entity);
            }
            else
            {
                entity = _Dbcontext.SmartStaycationPrefferedHotel.Find(model.Id);
                if (entity == null) return RedirectToAction("SmartStaycationPrefferedHotel");

                entity.Name = model.Name;
                entity.IsActive = model.IsActive;
            }

            _Dbcontext.SaveChanges();
            return RedirectToAction("SmartStaycationPrefferedHotel");
        }

        public IActionResult SmartStaycationInclusion(int page = 1)
        {
            int pageSize = 10;

            var list = _Dbcontext.SmartStaycationInclusion
                .OrderBy(x => x.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Page = page;
            ViewBag.TotalPages = (int)Math.Ceiling(
                _Dbcontext.SmartStaycationInclusion.Count() / (double)pageSize
            );

            return View(list);
        }
        public IActionResult EditSmartStaycationInclusion(int id, int page = 1)
        {
            var editItem = _Dbcontext.SmartStaycationInclusion.Find(id);

            ViewBag.EditItem = editItem;
            ViewBag.Mode = "Update";

            return SmartStaycationInclusion(page);
        }
        [HttpPost]
        public IActionResult SaveSmartStaycationInclusion(SmartStaycationInclusion model)
        {
            SmartStaycationInclusion entity;

            if (model.Id == 0)
            {
                entity = new SmartStaycationInclusion
                {
                    Name = model.Name,
                    IsActive = model.IsActive  // default true from form
                };

                _Dbcontext.SmartStaycationInclusion.Add(entity);
            }
            else
            {
                entity = _Dbcontext.SmartStaycationInclusion.Find(model.Id);
                if (entity == null) return RedirectToAction("SmartStaycationInclusion");

                entity.Name = model.Name;
                entity.IsActive = model.IsActive;
            }

            _Dbcontext.SaveChanges();
            return RedirectToAction("SmartStaycationInclusion");
        }
        public IActionResult DeleteSmartStaycationInclusion(int id)
        {
            var item = _Dbcontext.SmartStaycationInclusion.Find(id);
            if (item != null)
            {
                item.IsActive = false;
                _Dbcontext.SaveChanges();
            }

            return RedirectToAction("SmartStaycationInclusion");
        }

        public IActionResult SmartStaycationExperience(int? id, int page = 1)
        {
            int pageSize = 10;

            var list = _Dbcontext.SmartStaycationExperience
                        .OrderBy(x => x.Id)
                        .Skip((page - 1) * pageSize)
                        .Take(pageSize)
                        .ToList();

            ViewBag.PageNumber = page;
            ViewBag.TotalPages = (int)Math.Ceiling(_Dbcontext.SmartStaycationExperience.Count() / (double)pageSize);

            if (id != null)
                ViewBag.EditItem = _Dbcontext.SmartStaycationExperience.Find(id);

            return View(list);
        }
        [HttpPost]
        public IActionResult SmartStaycationExperienceSave(SmartStaycationExperience model)
        {
            if (model.Id == 0)
            {
                _Dbcontext.SmartStaycationExperience.Add(model);
            }
            else
            {
                var dbItem = _Dbcontext.SmartStaycationExperience.Find(model.Id);
                dbItem.Name = model.Name;
                dbItem.IsActive = model.IsActive;
            }

            _Dbcontext.SaveChanges();
            return RedirectToAction("SmartStaycationExperience");
        }
        [HttpPost]
        public IActionResult SmartStaycationExperienceDelete(int id)
        {
            var item = _Dbcontext.SmartStaycationExperience.Find(id);
            item.IsActive = false;
            _Dbcontext.SaveChanges();

            return RedirectToAction("SmartStaycationExperience");
        }
        #endregion
    }
}

