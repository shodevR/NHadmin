using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.DotNet.Scaffolding.Shared.Project;
using Microsoft.EntityFrameworkCore;
using Mono.TextTemplating;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NHBackendAPIMigration.Services;
using NHBackendMigration.Constant;
using NHBackendMigration.Interface;
using NHBackendMigration.Models;
using NHBackendMigration.Repository;
using NHBackendMigration.Services;
using NHBackendMigration.ViewModel;
using System;
using System.Drawing.Printing;
using System.IO.Packaging;
using System.Linq.Expressions;
using System.Reflection;
using System.Threading.Tasks;
using static NHBackendMigration.Models.VisaService;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NHBackendMigration.Controllers
{
    public class PackageController : Controller
    {
        private readonly string _connectionString;
        private readonly string _containerName = "adminpanel";
        private readonly string _folderName = "nhmigration";
        private readonly string _folderName1 = "nhmigration/Package/countryImage";
        private readonly string _folderName2 = "nhmigration/Package/packageTypeIcon";
        private readonly string baseUrl = "https://blueberry.azureedge.net/";
        private readonly ImageUploadService _imageUploadService;

        //public PackageController(IConfiguration configuration)
        //{
        //    _connectionString = configuration.GetValue<string>("AzureStorage:ConnectionString");
        //}
        private readonly IPackageRepository _repository;
        public readonly IHttpContextAccessor _contextAccessor;
        private readonly HolidayDbContext _Dbcontext;
        private readonly CommonDbContext _CommonDbcontext;
        private readonly ActivitiesDbContext _activityDBContext;
        private readonly StaycationDBContext _staycationDBContext;
        private readonly VisaDBContext _visaDBContext;

        public List<SelectListItem> CountryEnumList;
        public List<SelectListItem> VisaEnumList;

        public List<SelectListItem> ModuleList;


        public PackageController(IPackageRepository repository, HolidayDbContext context, CommonDbContext Commoncontext, IHttpContextAccessor contextAccessor,
            ActivitiesDbContext _activityContext, StaycationDBContext _staycationContext, VisaDBContext _visaContext, ImageUploadService imageUploadService)
        {
            _repository = repository;
            _contextAccessor = contextAccessor;
            _Dbcontext = context;
            _CommonDbcontext = Commoncontext;
            _activityDBContext = _activityContext;
            _staycationDBContext = _staycationContext;
            _visaDBContext = _visaContext;
            _imageUploadService = imageUploadService;

            CountryEnumList = Enum.GetValues(typeof(CountryOriginEnum)).Cast<CountryOriginEnum>()
                             .Select(e => new SelectListItem
                             {
                                 Value = ((int)e).ToString(),
                                 Text = e.ToString()
                             }).ToList();

            VisaEnumList = Enum.GetValues(typeof(Visa)).Cast<Visa>()
                             .Select(e => new SelectListItem
                             {
                                 Value = ((int)e).ToString(),
                                 Text = e.ToString()
                             }).ToList();
        }



        //package 

        public IActionResult Index()
        {
            ResponseModel data = _repository.GetPackageTypes();
            List<Package_Type> res = new List<Package_Type>();
            res = (List<Package_Type>)data.Data;
            //var countryList = _repository.GetCountry();
            var countryList = _repository.PackagecountrylistwithoutOrigin();
            ViewBag.PackageTypes = res;
            ViewBag.CountryList = countryList;
            return View();
        }

        [HttpPost]
        public ActionResult GetPackageList([FromBody] SPackageList data)
        {
            try
            {
                var (packages, totalPage, totalCount, countryCount, cityCount) = _repository.GetPackageList(data);

                int itemsPerPage = data.PageSize;
                int currentPage = data.PageId;
                int index = (currentPage - 1) * itemsPerPage + 1;

                return Ok(new
                {
                    packages,
                    totalPage,
                    totalCount,
                    countryCount,
                    cityCount,
                    index
                });
            }
            catch (Exception ex)
            {
                // Log the exception (optional)
                return StatusCode(500, "Internal server error: " + ex.Message);
            }
        }

        [HttpGet]
        public async Task<JsonResult> InActiveExpPackage()
        {
            var result = await _repository.InActiveExpPackage();
            return Json(result);
        }

        [HttpPost]
        public ActionResult ExportPackagelist([FromBody] SPackageList data)
        {
            data.PageSize = 10000000;
            var (packages, totalPage, totalCount, countryCount, cityCount) = _repository.GetPackageList(data);
            var expdata = ExcelExporter.GenerateExcel(packages);
            return File(expdata, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                "Packages.xlsx");
        }


        [HttpPost]
        public JsonResult UpdatePackageStatus(int PackageId, bool NewStatus)
        {
            var response = _repository.UpdatePackageStatus(PackageId, NewStatus);
            return Json(response);
        }

        public IActionResult Packagetype()
        {
            return View();
        }
        public JsonResult GetPackageTypes()
        {
            ResponseModel data = _repository.GetPackageTypes();
            List<Package_Type> res = new List<Package_Type>();
            res = (List<Package_Type>)data.Data;
            return Json(res);
        }
        [HttpPost]
        public async Task<JsonResult> SavePackageType(PackageTypeEnt model)
        {
            var result = await _repository.Savepackagetype(model);
            return Json(result);
        }


        [HttpGet]
        public JsonResult GetPackageTypeById(int id)
        {
            return Json(_repository.GetPackageTypeById(id));
        }


        //package CancellationPolicy
        public IActionResult CancellationPolicy()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetCancellationPolicy()
        {
            ResponseModel data = _repository.GetCancellationPolicy();
            List<PackageCancellationEnt> res = new List<PackageCancellationEnt>();
            res = (List<PackageCancellationEnt>)data.Data;
            return Json(res);
        }

        [HttpPost]
        public JsonResult SaveCancellationPolicy(PackageCancellationEnt model)
        {

            return Json(_repository.SaveCancellationPolicy(model));
        }


        [HttpGet]
        public JsonResult GetCancellationPolicyById(int id)
        {
            return Json(_repository.GetCancellationPolicyById(id));
        }

        // Package create Basic Details
        public async Task<IActionResult> Create(int PackageId = 0)
        {
            ViewBag.PackageId = PackageId;
            ViewBag.CountryEnum = CountryEnumList;
            // Get the list of package types correctly
            ResponseModel data = _repository.GetPackageTypes();
            if (data.Status == StatusEnums.success.ToString() && data.Data is List<Package_Type> packageTypeList)
            {
                ViewBag.PackageTypes = packageTypeList;
            }
            else
            {
                ViewBag.PackageTypes = new List<Package_Type>(); // Assign empty list if there's an error
            }

            // Fetch Cancellation Policies
            ResponseModel cancellationData = _repository.GetCancellationPolicy();
            if (cancellationData.Status == StatusEnums.success.ToString() && cancellationData.Data is List<PackageCancellationEnt> cancellationList)
            {
                ViewBag.CancellationPolicies = cancellationList;
            }
            else
            {
                ViewBag.CancellationPolicies = new List<PackageCancellationEnt>(); // Assign empty list if there's an error
            }
            List<PackageFeature> Features = _Dbcontext.PackageFeature
               .Where(c => c.Status == true)
               .Select(c => new PackageFeature
               {
                   FeatureId = c.FeatureId,
                   FeatureName = c.FeatureName
               })
               .ToList();
            ViewBag.Features = Features;
            List<SmartHolidayExperience> Experience = _Dbcontext.SmartHolidayExperience
               .Where(c => c.IsActive == true)
               .Select(c => new SmartHolidayExperience
               {
                   Id = c.Id,
                   Name = c.Name
               })
               .ToList();
            ViewBag.SmartExperience = Experience;
            List<SmartHolidayInterest> SmartInterest = _Dbcontext.SmartHolidayInterest
               .Where(c => c.IsActive == true)
               .Select(c => new SmartHolidayInterest
               {
                   Id = c.Id,
                   Name = c.Name
               })
               .ToList();
            ViewBag.SmartInterest = SmartInterest;
            List<SmartHolidayTripType> SmartTripType = _Dbcontext.SmartHolidayTripType
               .Where(c => c.IsActive == true)
               .Select(c => new SmartHolidayTripType
               {
                   Id = c.Id,
                   Name = c.Name
               })
               .ToList();
            ViewBag.SmartTripType = SmartTripType;

            PackageDetailEnt? packageData = null;

            if (PackageId > 0)
            {
                packageData = await _repository.GetPackageDetailByIdAsync(PackageId);
            }

            var model = packageData ?? new PackageDetailEnt(); // Always send a non-null model

            return View(model); // Pass via model, NOT ViewBag
        }


        [HttpPost]
        public JsonResult CreateOrUpdatePackage(PackageDetailEnt model)
        {
            return Json(_repository.CreateOrUpdatePackage(model));
        }

        [HttpPost]
        public async Task<IActionResult> UploadPdfs(IFormCollection form, [FromServices] BlobStorageService _blobStorageService)
        {
            try
            {
                var file = form.Files.FirstOrDefault(); // Get the first file
                var packageId = form["packageId"];

                int packageI = 0; // Default value

                if (int.TryParse(form["packageId"], out int parsedId))
                {
                    packageI = parsedId;
                }

                if (packageId == 0)
                {
                    return Json(new { status = 0, message = "Invalid package selection. Please refresh the page and try again." });
                }

                if (file == null)
                {
                    return Json(new { status = 0, message = "No file selected." });
                }

                if (file.ContentType.ToLower() != "application/pdf")
                {
                    return Json(new { status = 0, message = "Not a valid PDF." });
                }

                string fileName = Path.Combine(_folderName, "Holidays", "PackageInclusionPdfFiles", packageId,
                                   Path.GetRandomFileName() + Path.GetExtension(file.FileName))
                                   .Replace("\\", "/");

                using var stream = file.OpenReadStream();
                var fileUrl = await _blobStorageService.UploadFileAsync(stream, fileName, "application/pdf");

                if (!string.IsNullOrEmpty(fileUrl))
                {
                    string pathWithCdn = "https://blueberry.azureedge.net/" + fileName;
                    return Json(new { status = 1, message = "File uploaded successfully!", pathWithCdn });
                }
                else
                {
                    return Json(new { status = 0, message = "File upload failed." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { status = -1, message = $"Error details: {ex.Message}" });
            }
        }


        //Package Description
        public IActionResult Description(int PackageId)
        {
            if (PackageId <= 0)
            {
                return RedirectToAction("Index");
            }

            if (!_repository.GetPackageAvalableOrnot(PackageId))
            {
                return RedirectToAction("Index");
            }
            ViewBag.PackageId = PackageId;
            return View();
        }


        [HttpGet]
        public IActionResult GetPackageDescription(int PackageId)
        {
            var packageDescription = _repository.GetPackageDescription(PackageId);
            return Ok(packageDescription);
        }

        [HttpPost]
        public async Task<IActionResult> SavePackageDescription()
        {
            ResponseModel responseModel = new ResponseModel();
            string requestBody;

            using (var reader = new StreamReader(Request.Body))
            {
                requestBody = await reader.ReadToEndAsync();
            }

            // Manually deserialize the JSON string into PackageDescriptionEnt
            PackageDescriptionEnt sData;
            try
            {
                sData = JsonConvert.DeserializeObject<PackageDescriptionEnt>(requestBody);
            }
            catch (Newtonsoft.Json.JsonException)
            {
                responseModel.Status = "error";
                responseModel.Message = "Invalid JSON format!";
                return Json(responseModel);
            }

            if (sData == null || sData.PackageId == 0)
            {
                responseModel.Status = "error";
                responseModel.Message = "Invalid PackageId or missing data!";
                return Json(responseModel);
            }

            // Call repository method and handle the response
            ResponseModel repoResponse = _repository.AddDescription(sData);

            if (repoResponse == null)
            {
                responseModel.Status = "error";
                responseModel.Message = "Failed to save package description!";
                return Json(responseModel);
            }

            return Json(repoResponse);
        }

        [HttpPost]
        public JsonResult DeletePackageDescription(int id)
        {
            try
            {

                bool isDeleted = _repository.DeleteDescriptionById(id);
                if (isDeleted)
                {
                    return Json(new { status = "success", message = "Description deleted successfully." });
                }
                return Json(new { status = "error", message = "Failed to delete the description." });
            }
            catch (Exception ex)
            {
                return Json(new { status = "error", message = ex.Message });
            }
        }

        public IActionResult StateMaster(int CountryId)
        {
            //var stateMaster = _repository.GetAllStates(CountryId);
            var countryList = _repository.GetCountry();

            ViewBag.CountryList = countryList;
            return View();
        }

        [HttpPost]
        public JsonResult SavePackageState(PackageStatesEnt model)
        {
            return Json(_repository.SavePackageState(model));
        }

        [HttpGet]
        public async Task<IActionResult> GetPackageStateById(int Id)
        {
            var packageState = await _repository.GetPackageStateByIdAsync(Id);
            return Ok(packageState);
        }


        [HttpGet]
        public JsonResult GetPackageStateList(int CountryId)
        {
            ResponseModel packageState = _repository.GetPackageStates(CountryId);
            List<PackageStatesEnt> res = new List<PackageStatesEnt>();
            res = (List<PackageStatesEnt>)packageState.Data;
            return Json(res);
        }
        public IActionResult CityMaster()
        {
            var countryList = _repository.GetCountry();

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
        //public async Task<JsonResult> SavePackageCityMaster(PackageCityMasterEnt model, IFormFile file, [FromServices] BlobStorageService _blobStorageService)
        //{
        //    const long maxFileSize = 200 * 1024;

        //    try
        //    {
        //        // File validation
        //        if (file == null)
        //        {
        //            return Json(new { status = 0, message = "No file selected." });
        //        }

        //        if (!file.ContentType.StartsWith("image/"))
        //        {
        //            return Json(new { status = 0, message = "Invalid file type. Only images are allowed." });
        //        }

        //        if (file.Length > maxFileSize)
        //        {
        //            return Json(new { status = 0, message = "File size exceeds 200 KB limit." });
        //        }

        //        // Generate random file name
        //        Random random = new Random();
        //        string random4Digit = Convert.ToString(random.Next(1000, 10000));
        //        string fileName = Path.Combine(_folderName, "Package", "Packageimage", random4Digit, Path.GetRandomFileName() + Path.GetExtension(file.FileName))
        //            .Replace("\\", "/");

        //        // Upload the file to Blob storage
        //        using (var stream = file.OpenReadStream())
        //        {
        //            var fileUrl = await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);
        //            model.ImageURL = fileUrl;
        //        }

        //        // Save data to the repository
        //        var result = _repository.SavePackageCityMaster(model);
        //        return Json(result);
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the error (ensure you have a logger)


        //        // Return the error message
        //        return Json(new { status = 0, message = "An error occurred while saving the data: " + ex.Message });
        //    }
        //}
        public async Task<JsonResult> SavePackageCityMaster(PackageCityMasterEnt model, IFormFile file, [FromServices] BlobStorageService _blobStorageService)
        {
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

                    // Generate random file name
                    Random random = new Random();
                    string random4Digit = random.Next(1000, 10000).ToString();
                    string fileName = Path.Combine(_folderName, "Package", "Packageimage", random4Digit, Path.GetRandomFileName() + Path.GetExtension(file.FileName))
                        .Replace("\\", "/");

                    // Upload the file to Blob storage
                    using (var stream = file.OpenReadStream())
                    {
                        var fileUrl = await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);
                        model.ImageURL = fileUrl;
                    }
                }

                // Save data to the repository (whether or not file is present)
                var result = _repository.SavePackageCityMaster(model);
                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { status = 0, message = "An error occurred while saving the data: " + ex.Message });
            }
        }

        [HttpPost]
        public IActionResult DeleteCityMaster(int CityId)
        {
            var result = _repository.DeleteCityMaster(CityId);
            return Json(result);
        }

        public IActionResult CityMap(int PackageId)
        {
            if (PackageId <= 0)
            {
                return RedirectToAction("Index");
            }

            if (!_repository.GetPackageAvalableOrnot(PackageId))
            {
                return RedirectToAction("Index");
            }

            ViewBag.PackageId = PackageId;
            ViewBag.CityList = _repository.GetPackageCityMap(PackageId);
            ViewBag.Property = _repository.GetPackageDynamicSlabs(PackageId);
            ViewBag.CountryList = _repository.GetCountry();
            return View();
        }


        [HttpGet]
        public IActionResult GetCityCountryStatePrefix(string Prefix)
        {
            var cityCountry = _repository.GetCityCountryStatePrefix(Prefix);
            return Json(cityCountry);
        }

        [HttpPost]
        public IActionResult SavePackageCityMap(PackageCityMapEnt data)
        {
            if (data == null || data.PackageId == 0)
            {
                TempData["Message"] = "Something went wrong!";
                return RedirectToAction("Index");

            }
            else if (data.Nights == 0)
            {
                TempData["Message"] = "Nights not be Zero(0)";
                return RedirectToAction("CityMap", new { PackageId = data.PackageId });
            }

            if (data.CityId == 0)
            {
                TempData["Message"] = "please select city from list!";
                return RedirectToAction("CityMap", new { PackageId = data.PackageId });
            }
            var result = _repository.SaveUpdatePackageCityMap(data);

            if (result.Status == "success")
            {
                TempData["Message"] = result.Message;
                return RedirectToAction("CityMap", new { PackageId = data.PackageId });
            }
            else
            {
                TempData["Message"] = result.Message;
                return RedirectToAction("CityMap", new { PackageId = data.PackageId });
            }
        }

        [HttpPost]
        public IActionResult RemoveCityMap(PackageCityMapEnt data)
        {

            var result = _repository.RemoveCityMap(data);
            return Json(result);
        }

        public IActionResult Itinerary(int PackageId)
        {
            if (PackageId <= 0)
            {
                return RedirectToAction("Index");
            }

            if (!_repository.GetPackageAvalableOrnot(PackageId))
            {
                return RedirectToAction("Index");
            }

            ResponseModel TransferTypes = _repository.GetTransferTypes();
            if (TransferTypes.Status == StatusEnums.success.ToString() && TransferTypes.Data is List<PackageTransferTypesEnt> TransferTypesList)
            {
                ViewBag.TransferTypesList = TransferTypesList;
            }
            else
            {
                ViewBag.TransferTypesList = new List<PackageTransferTypesEnt>(); // Assign empty list if there's an error
            }




            ResponseModel MealsTypes = _repository.GetMealsTypes();

            if (MealsTypes.Status == StatusEnums.success.ToString() && MealsTypes.Data is List<PackageMealsTypeEnt> PackageMealsTypesList)
            {
                ViewBag.MealsTypesList = PackageMealsTypesList;
            }
            else
            {
                ViewBag.MealsTypesList = new List<PackageMealsTypeEnt>(); // Assign empty list if there's an error
            }


            ViewBag.PackageId = PackageId;
            ViewBag.PackageItinerary = _repository.GetPackageItinerary(PackageId);
            return View();
        }
        [HttpGet]
        public JsonResult GetPackageItinerary(int packageId)
        {
            return Json(_repository.GetPackageItinerary(packageId));
        }

        [HttpPost]
        public JsonResult SavePackageItinerary([FromBody] List<PackageItineraryEnt> itineraryData)
        {
            if (itineraryData == null || itineraryData.Count == 0)
            {
                return Json(new { Status = "error", Message = "No data received." });
            }

            var response = _repository.SavePackageItinerary(itineraryData);
            return Json(response);
        }


        [HttpPost]
        public async Task<IActionResult> UploadPackageItineraryImages(List<IFormFile> files, string packageId, string itineraryId, string alternatetext, [FromServices] BlobStorageService _blobStorageService)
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
                    if (file.Length > maxFileSize)
                    {
                        return Json(new { status = 0, message = "File size exceeds 200 KB limit." });
                    }

                    if (string.IsNullOrEmpty(packageId) || !int.TryParse(packageId, out int parsedPackageId) || parsedPackageId <= 0)
                    {
                        return Json(new { status = 0, message = "Something went wrong, please try again." });
                    }



                    // Generate a unique file name
                    string fileName = Path.Combine(_folderName, "Holidays", "PackageItineraryImages", packageId, itineraryId, Path.GetRandomFileName() + Path.GetExtension(file.FileName))
                                      .Replace("\\", "/");

                    using var stream = file.OpenReadStream();
                    var fileUrl = await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);

                    if (!string.IsNullOrEmpty(fileUrl))
                    {
                        //fileUrls.Add(fileUrl);
                        PackageItineraryImageEnt image = new PackageItineraryImageEnt();
                        image.PackageItineraryImageId = 0;
                        image.ItineraryId = Convert.ToInt32(itineraryId);
                        image.StatusFlag = true;
                        image.AlternateText = alternatetext;
                        image.ImagePath = fileName;
                        image.PackageId = Convert.ToInt32(packageId);

                        var res = _repository.SavePackageItineraryImage(image);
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
        public async Task<IActionResult> UploadPackageItineraryActivityImages(List<IFormFile> files, string packageId, string itineraryId, string alternatetext, [FromServices] BlobStorageService _blobStorageService)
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

                    if (string.IsNullOrEmpty(packageId) || !int.TryParse(packageId, out int parsedPackageId) || parsedPackageId <= 0)
                    {
                        return Json(new { status = 0, message = "Something went wrong, please try again." });
                    }



                    // Generate a unique file name
                    string fileName = Path.Combine(_folderName, "Holidays", "PackageItineraryActivityImages", packageId, itineraryId, Path.GetRandomFileName() + Path.GetExtension(file.FileName))
                                      .Replace("\\", "/");

                    using var stream = file.OpenReadStream();
                    var fileUrl = await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);

                    if (!string.IsNullOrEmpty(fileUrl))
                    {
                        //fileUrls.Add(fileUrl);
                        PackageItineraryActivityImageEnt image = new PackageItineraryActivityImageEnt();
                        image.PackageItineraryActivityImageId = 0;
                        image.ItineraryId = Convert.ToInt32(itineraryId);
                        image.StatusFlag = true;
                        image.AlternateText = alternatetext;
                        image.ImagePath = fileName;
                        image.PackageId = Convert.ToInt32(packageId);

                        var res = _repository.SavePackageItineraryActivityImage(image);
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
        public JsonResult GetPackageItineraryImages(int PackageId, int ItineraryId)
        {
            return Json(_repository.GetPackageItineraryImages(PackageId, ItineraryId));
        }
        [HttpGet]
        public JsonResult GetPackageItineraryActivityImages(int PackageId, int ItineraryId)
        {
            return Json(_repository.GetPackageItineraryActivityImages(PackageId, ItineraryId));
        }

        [HttpPost]
        public ActionResult UpdateItineraryImagesAlternateText(PackageItineraryImageEnt data)
        {
            try
            {
                var status = _repository.UpdateItineraryImagesAlternateText(data);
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
        public ActionResult UpdateItineraryActivityImagesAlternateText(PackageItineraryActivityImageEnt data)
        {
            try
            {
                var status = _repository.UpdateItineraryActivityImagesAlternateText(data);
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
        public IActionResult ItineraryImagesDelete(int packageItineraryImageId, int ItineraryId, int PackageId)
        {
            var result = _repository.ItineraryImagesDelete(packageItineraryImageId, ItineraryId, PackageId);
            return Json(result);
        }
        [HttpPost]
        public IActionResult ItineraryActivityImagesDelete(int packageItineraryImageId, int ItineraryId, int PackageId)
        {
            var result = _repository.ItineraryActivityImagesDelete(packageItineraryImageId, ItineraryId, PackageId);
            return Json(result);
        }


        public IActionResult Images(int PackageId)
        {
            if (PackageId <= 0)
            {
                return RedirectToAction("Index");
            }

            if (!_repository.GetPackageAvalableOrnot(PackageId))
            {
                return RedirectToAction("Index");
            }
            ViewBag.PackageId = PackageId;
            ViewBag.PackageImages = _repository.GetPackageImages(PackageId);
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> UploadImages(List<IFormFile> files, string packageId, string alternatetext, [FromServices] BlobStorageService _blobStorageService)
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
                    if (file.Length > maxFileSize)
                    {
                        return Json(new { status = 0, message = "File size exceeds 200 KB limit." });
                    }

                    // Generate a unique file name
                    string fileName = Path.Combine(_folderName, "Holidays", "PackageImages", packageId, Path.GetRandomFileName() + Path.GetExtension(file.FileName))
                                      .Replace("\\", "/");

                    using var stream = file.OpenReadStream();
                    var fileUrl = await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);

                    if (!string.IsNullOrEmpty(fileUrl))
                    {
                        //fileUrls.Add(fileUrl);
                        PackageImageEnt image = new PackageImageEnt();
                        image.ImageId = 0;
                        image.StatusFlag = true;
                        image.AlternateText = alternatetext;
                        image.Path = fileName;
                        image.PackageId = Convert.ToInt32(packageId);

                        var res = _repository.SavePackageImage(image);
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
        public ActionResult UpdateAlternateText(PackageImageEnt data)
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
        public IActionResult ImageAction(int ImageId, string ImageAction, int PackageId)
        {
            var result = _repository.ImageAction(ImageId, ImageAction, PackageId);
            return Json(result);
        }
        public IActionResult Price(int PackageId)
        {
            if (PackageId <= 0)
            {
                return RedirectToAction("Index");
            }

            if (!_repository.GetPackageAvalableOrnot(PackageId))
            {
                return RedirectToAction("Index");
            }
            bool IsDynamicPackage = _repository.GetPackageIsDynamicPackage(PackageId);

            ViewBag.PackageId = PackageId;
            ViewBag.IsDynamicPackage = IsDynamicPackage;
            var cityList = _repository.GetPackageCityMap(PackageId);
            ViewBag.CityList = cityList;
            ViewBag.TotalNights = cityList.Sum(c => c.Nights);
            return View();
        }


        [HttpPost]
        public IActionResult SaveDynamicSlab(PackageDynamicSlabEnt data)
        {
            var result = _repository.SaveDynamicSlab(data);
            return Json(result);

        }
        [HttpGet]
        public JsonResult GetPackageDynamicSlabs(int packageId)
        {
            return Json(_repository.GetPackageDynamicSlabs(packageId));
        }

        [HttpPost]
        public IActionResult DeleteDynamicSlab(PackageDynamicSlabEnt data)
        {
            var result = _repository.DeleteDynamicSlab(data);
            return Json(result);
        }

        [HttpGet]
        public JsonResult GetPackagePrice(int packageId, int slabId)
        {
            return Json(_repository.GetPackagePrice(packageId, slabId));
        }

        [HttpPost]
        public IActionResult SavePackagePrice(PackagePriceRootEnt request)
        {
            return Json(_repository.SavePackagePrice(request));
        }

        [HttpGet]
        public JsonResult GetPackageSlabs(int packageId)
        {
            var slabs = _repository.GetPackageSlabs(packageId)
                .Select(s => new
                {
                    Date = s.Date.ToString("yyyy-MM-dd"),
                    DateId = s.DateId
                })
                .ToList();

            return Json(slabs);
        }

        [HttpPost]
        public JsonResult SavePackageSlabs(PackageDateEnt slab)
        {
            var response = _repository.SavePackageSlabs(slab);
            return Json(response);
        }

        [HttpDelete]
        public JsonResult DeleteSlab(int slabId, int PackageId)
        {
            var response = _repository.DeleteSlab(slabId, PackageId);
            return Json(response);
        }


        public IActionResult PackageCityDetailList()
        {
            ResponseModel a = _repository.packageCityDetailsList();
            List<PackageCityDetail> packages = a.Data as List<PackageCityDetail>;

            if (packages == null)
            {
                packages = new List<PackageCityDetail>();
            }
            return View(packages);
        }

        public ActionResult PackageCityDetailcreate(int packageId)
        {
            ViewBag.CountryList = _repository.GetCreatedPackagesCountry().Data;
            ViewBag.PackageType = _repository.GetPackageTypes().Data;
            return View();
        }
        [HttpPost]
        public JsonResult PackageCityDetailListCreateOrUpdate(PackageCityDetail model)
        {
            // PackageDetailEnt model=new PackageDetailEnt();
            return Json(_repository.packageCityDetailsCreate(model));
        }
        public List<Cityviewmodel> GetCreatedPackagesCity(int CountryId)
        {
            return _repository.GetCreatedPackagesCity(CountryId).Data as List<Cityviewmodel>;
        }

        [HttpPost]
        public async Task<IActionResult> PackageCityDetailcreate(PackageCityDetail model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.CountryList = _repository.GetCreatedPackagesCountry().Data;
                ViewBag.PackageType = _repository.GetPackageTypes().Data;

                return View(model);
            }

            try
            {
                string fileName = null;
                if (model.BannerImage1 != null)
                {
                    string uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                    if (!Directory.Exists(uploadsFolder))
                    {
                        Directory.CreateDirectory(uploadsFolder);
                    }

                    fileName = Guid.NewGuid().ToString() + Path.GetExtension(model.BannerImage1.FileName);
                    string filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await model.BannerImage1.CopyToAsync(stream);
                    }
                }

                // Save to DB
                var packageCityDetail = new PackageCityDetail
                {
                    CountryId = model.CountryId,
                    CityId = model.CityId,
                    PackageType = model.PackageType,
                    slug = model.slug,
                    BestTimeToVisit = model.BestTimeToVisit,
                    Status = model.Status,
                    CreatedDate = DateTime.Now,
                    CountryName = model.CountryName,
                    CityName = model.CityName,
                    //BannerImage = fileName // Store file name in DB
                };

                // _context.PackageCityDetails.Add(packageCityDetail);
                // await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Package City Detail created successfully!";
                return RedirectToAction("PackageCityDetailList");
            }
            catch (Exception ex)
            {

                ModelState.AddModelError("", "An error occurred while saving the data.");
                return View(model);

            }
        }


        public IActionResult HotelsMap(int PackageId)
        {
            if (PackageId <= 0)
            {
                return RedirectToAction("Index");
            }

            if (!_repository.GetPackageAvalableOrnot(PackageId))
            {
                return RedirectToAction("Index");
            }

            ResponseModel AccommodationTypesData = _repository.GetAccommodationTypes();
            if (AccommodationTypesData.Status == StatusEnums.success.ToString() && AccommodationTypesData.Data is List<PackageAccommodationTypesEnt> AccommodationTypesList)
            {
                ViewBag.AccommodationTypesList = AccommodationTypesList;
            }
            else
            {
                ViewBag.AccommodationTypesList = new List<PackageAccommodationTypesEnt>(); // Assign empty list if there's an error
            }

            List<PackageHotelsEnt2> PackageHotelsEntList = _repository.GetHotelsMapListWithDetails(PackageId);

            ResponseModel TransferTypes = _repository.GetTransferTypes();
            if (TransferTypes.Status == StatusEnums.success.ToString() && TransferTypes.Data is List<PackageTransferTypesEnt> TransferTypesList)
            {
                ViewBag.TransferTypesList = TransferTypesList;
            }
            else
            {
                ViewBag.TransferTypesList = new List<PackageTransferTypesEnt>(); // Assign empty list if there's an error
            }

            ResponseModel MealsTypes = _repository.GetMealsTypes();

            if (MealsTypes.Status == StatusEnums.success.ToString() && MealsTypes.Data is List<PackageMealsTypeEnt> PackageMealsTypesList)
            {
                ViewBag.MealsTypesList = PackageMealsTypesList;
            }
            else
            {
                ViewBag.MealsTypesList = new List<PackageMealsTypeEnt>(); // Assign empty list if there's an error
            }

            ViewBag.PackageId = PackageId;
            ViewBag.PackageHotelsEntList = PackageHotelsEntList;
            ViewBag.CityList = _repository.GetPackageCityMap(PackageId);
            ViewBag.Property = _repository.GetPackageDynamicSlabs(PackageId);
            return View();
        }




        public IActionResult TransferTypes()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetTransferTypes()
        {
            ResponseModel data = _repository.GetTransferTypes();
            List<PackageTransferTypesEnt> res = new List<PackageTransferTypesEnt>();
            res = (List<PackageTransferTypesEnt>)data.Data;
            return Json(res);
        }

        [HttpPost]
        public JsonResult SaveTransferTypes(PackageTransferTypesEnt model)
        {

            return Json(_repository.SaveTransferTypes(model));
        }


        [HttpGet]
        public JsonResult GetTransferTypesById(int id)
        {
            return Json(_repository.GetTransferTypesById(id));
        }


        public IActionResult PackageMeals()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetMealsTypes()
        {
            ResponseModel data = _repository.GetMealsTypes();
            List<PackageMealsTypeEnt> res = new List<PackageMealsTypeEnt>();
            res = (List<PackageMealsTypeEnt>)data.Data;
            return Json(res);
        }

        [HttpPost]
        public JsonResult SaveMealsTypes(PackageMealsTypeEnt model)
        {

            return Json(_repository.SaveMealsTypes(model));
        }

        [HttpGet]
        public JsonResult GetMealsTypesById(int id)
        {
            return Json(_repository.GetMealsTypesById(id));
        }

        public IActionResult AccommodationTypes()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetAccommodationTypes()
        {
            ResponseModel data = _repository.GetAccommodationTypes();
            List<PackageAccommodationTypesEnt> res = new List<PackageAccommodationTypesEnt>();
            res = (List<PackageAccommodationTypesEnt>)data.Data;
            return Json(res);
        }

        [HttpPost]
        public JsonResult SaveAccommodationTypes(PackageAccommodationTypesEnt model)
        {

            return Json(_repository.SaveAccommodationTypes(model));
        }


        [HttpGet]
        public JsonResult GetAccommodationTypesById(int id)
        {
            return Json(_repository.GetAccommodationTypesById(id));
        }
        [HttpPost]
        public JsonResult SaveHotelsMap(PackageHotelsEnt model)
        {

            return Json(_repository.SaveHotelsMap(model));
        }

        [HttpPost]
        public JsonResult RemoveHotelsMap(PackageHotelsEnt model)
        {

            return Json(_repository.RemoveHotelsMap(model));
        }

        [HttpGet]
        public JsonResult GetHotelsMapList()
        {
            return Json(_repository.GetHotelsMapList());
        }

        [HttpGet]
        public JsonResult GetPackageHotelMapImages(int PackageId, int HotelMapId)
        {
            return Json(_repository.GetPackageHotelMapImages(PackageId, HotelMapId));
        }


        [HttpPost]
        public async Task<IActionResult> UploadPackageHotelImages(List<IFormFile> files, string packageId, string hotelMapId, string alternatetext, [FromServices] BlobStorageService _blobStorageService)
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
                    if (file.Length > maxFileSize)
                    {
                        return Json(new { status = 0, message = "File size exceeds 200 KB limit." });
                    }

                    if (string.IsNullOrEmpty(packageId) || !int.TryParse(packageId, out int parsedPackageId) || parsedPackageId <= 0)
                    {
                        return Json(new { status = 0, message = "Something went wrong, please try again." });
                    }



                    // Generate a unique file name
                    string fileName = Path.Combine(_folderName, "Holidays", "PackageHotelsImages", packageId, hotelMapId, Path.GetRandomFileName() + Path.GetExtension(file.FileName))
                                      .Replace("\\", "/");

                    using var stream = file.OpenReadStream();
                    var fileUrl = await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);

                    if (!string.IsNullOrEmpty(fileUrl))
                    {
                        //fileUrls.Add(fileUrl);
                        PackageHotelsImageEnt image = new PackageHotelsImageEnt();
                        image.PackageHotelsImageId = 0;
                        image.HotelMapId = Convert.ToInt32(hotelMapId);
                        image.StatusFlag = true;
                        image.AlternateText = alternatetext;
                        image.ImagePath = fileName;
                        image.PackageId = Convert.ToInt32(packageId);

                        var res = _repository.SavePackageHotelsImage(image);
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
        public ActionResult UpdateHotelImagesAlternateText(PackageHotelsImageEnt data)
        {
            try
            {
                var status = _repository.UpdateHotelImagesAlternateText(data);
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
        public IActionResult HotelImagesDelete(int HotelMapId, int PackageHotelsImageId, int PackageId)
        {
            var result = _repository.HotelImagesDelete(HotelMapId, PackageHotelsImageId, PackageId);
            return Json(result);
        }


        public IActionResult TransfersMap(int PackageId)
        {
            if (PackageId <= 0)
            {
                return RedirectToAction("Index");
            }

            if (!_repository.GetPackageAvalableOrnot(PackageId))
            {
                return RedirectToAction("Index");
            }

            ResponseModel TransferTypes = _repository.GetTransferTypes();
            if (TransferTypes.Status == StatusEnums.success.ToString() && TransferTypes.Data is List<PackageTransferTypesEnt> TransferTypesList)
            {
                ViewBag.TransferTypesList = TransferTypesList;
            }
            else
            {
                ViewBag.TransferTypesList = new List<PackageTransferTypesEnt>(); // Assign empty list if there's an error
            }



            ViewBag.PackageId = PackageId;
            ViewBag.PackageTransfersMap = _repository.GetPackageTransfersMap(PackageId);
            return View();
        }


        [HttpGet]
        public JsonResult GetPackageTransfersMap(int packageId)
        {
            return Json(_repository.GetPackageTransfersMap(packageId));
        }

        [HttpPost]
        public JsonResult SavePackageTransfersMap([FromBody] List<PackageTransfersMapEnt> transfersData)
        {
            if (transfersData == null || transfersData.Count == 0)
            {
                return Json(new { Status = "error", Message = "No data received." });
            }

            var response = _repository.SavePackageTransfersMap(transfersData);
            return Json(response);
        }



        public IActionResult SightseeingMap(int PackageId)
        {
            if (PackageId <= 0)
            {
                return RedirectToAction("Index");
            }

            if (!_repository.GetPackageAvalableOrnot(PackageId))
            {
                return RedirectToAction("Index");
            }

            ResponseModel TransferTypes = _repository.GetTransferTypes();
            if (TransferTypes.Status == StatusEnums.success.ToString() && TransferTypes.Data is List<PackageTransferTypesEnt> TransferTypesList)
            {
                ViewBag.TransferTypesList = TransferTypesList;
            }
            else
            {
                ViewBag.TransferTypesList = new List<PackageTransferTypesEnt>(); // Assign empty list if there's an error
            }


            ResponseModel MealsTypes = _repository.GetMealsTypes();

            if (MealsTypes.Status == StatusEnums.success.ToString() && MealsTypes.Data is List<PackageMealsTypeEnt> PackageMealsTypesList)
            {
                ViewBag.MealsTypesList = PackageMealsTypesList;
            }
            else
            {
                ViewBag.MealsTypesList = new List<PackageMealsTypeEnt>(); // Assign empty list if there's an error
            }


            ViewBag.PackageId = PackageId;
            ViewBag.PackageSightseeing = _repository.GetPackageSightseeing(PackageId);
            return View();
        }


        [HttpGet]
        public JsonResult GetPackageSightseeing(int packageId)
        {
            return Json(_repository.GetPackageSightseeing(packageId));
        }

        [HttpPost]
        public JsonResult SavePackageSightseeing([FromBody] List<PackageSightseeingEnt> sightseeingData)
        {
            if (sightseeingData == null || sightseeingData.Count == 0)
            {
                return Json(new { Status = "error", Message = "No data received." });
            }

            var response = _repository.SavePackageSightseeing(sightseeingData);
            return Json(response);
        }




        [HttpGet]
        public JsonResult GetPackageSightseeingImages(int PackageId, int SightseeingId)
        {
            return Json(_repository.GetPackageSightseeingImages(PackageId, SightseeingId));
        }


        [HttpPost]
        public async Task<IActionResult> UploadPackageSightseeingImages(List<IFormFile> files, string packageId, string sightseeingId, string alternatetext, [FromServices] BlobStorageService _blobStorageService)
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
                    if (file.Length > maxFileSize)
                    {
                        return Json(new { status = 0, message = "File size exceeds 200 KB limit." });
                    }

                    if (string.IsNullOrEmpty(packageId) || !int.TryParse(packageId, out int parsedPackageId) || parsedPackageId <= 0)
                    {
                        return Json(new { status = 0, message = "Something went wrong, please try again." });
                    }



                    // Generate a unique file name
                    string fileName = Path.Combine(_folderName, "Holidays", "PackageSightseeingImages", packageId, sightseeingId, Path.GetRandomFileName() + Path.GetExtension(file.FileName))
                                      .Replace("\\", "/");

                    using var stream = file.OpenReadStream();
                    var fileUrl = await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);

                    if (!string.IsNullOrEmpty(fileUrl))
                    {
                        //fileUrls.Add(fileUrl);
                        PackageSightseeingImageEnt image = new PackageSightseeingImageEnt();
                        image.PackageSightseeingImageId = 0;
                        image.SightseeingId = Convert.ToInt32(sightseeingId);
                        image.StatusFlag = true;
                        image.AlternateText = alternatetext;
                        image.ImagePath = fileName;
                        image.PackageId = Convert.ToInt32(packageId);

                        var res = _repository.SavePackageSightseeingImage(image);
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
        public ActionResult UpdateSightseeingImagesAlternateText(PackageSightseeingImageEnt data)
        {
            try
            {
                var status = _repository.UpdateSightseeingImagesAlternateText(data);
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
        public IActionResult SightseeingImagesDelete(int PackageSightseeingImageId, int SightseeingId, int PackageId)
        {
            var result = _repository.SightseeingImagesDelete(PackageSightseeingImageId, SightseeingId, PackageId);
            return Json(result);
        }



        public IActionResult InclusionExclusion(int PackageId)
        {
            if (PackageId <= 0)
            {
                return RedirectToAction("Index");
            }

            if (!_repository.GetPackageAvalableOrnot(PackageId))
            {
                return RedirectToAction("Index");
            }

            ViewBag.PackageId = PackageId;
            return View();
        }

        [HttpGet]
        public IActionResult GetPackageInclusion(int packageId)
        {
            var result = _repository.GetPackageInclusionExclusion(packageId);
            return Json(new { status = "success", data = result.Data });
        }

        [HttpPost]
        public IActionResult SavePackageInclusion([FromBody] PackageInclusionExclusionRequestEnt packageRequest)
        {
            var response = _repository.AddInclusionExclusion(packageRequest);
            return Json(response);
        }
        [HttpPost]
        public IActionResult DeleteInclusionById(int id)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {

                var inclusion = _Dbcontext.Package_Inclusion_Exclusion.FirstOrDefault(i => i.InclusionExclusionId == id);


                if (inclusion == null)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Inclusion/Exclusion not found.";
                    return Json(responseModel);
                }


                else
                {
                    inclusion.StatusFlag = false;
                }


                _Dbcontext.SaveChanges();


                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "Inclusion/Exclusion deleted successfully.";
                return Json(responseModel);
            }
            catch (Exception ex)
            {
                // If an error occurs, return an error message
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Error: " + ex.Message;
                return Json(responseModel);
            }
        }

        public IActionResult DiscoverOptions()
        {
            var countryList = _CommonDbcontext.TP_CountryMaster
                .Select(c => new CountryMasterEnt
                {
                    ID = c.ID,
                    Name = c.Name ?? "",
                    CountryCode = c.CountryCode ?? "",
                    Slug = c.Slug ?? "",
                    Nationality = c.Nationality ?? "",
                    MobileCode = c.MobileCode ?? 0
                })
                .ToList();

            ViewBag.CountryList = countryList; // Pass data to ViewBag
            ViewBag.CountryEnum = CountryEnumList;

            return View();
        }

        //[HttpGet]
        //public IActionResult DiscList(int? sectionModule)
        //{
        //    var query = _Dbcontext.DiscoverOpt.AsQueryable();

        //    if (sectionModule.HasValue && Enum.IsDefined(typeof(DiscoverMore), sectionModule.Value))
        //    {
        //        query = query.Where(x => x.SectionModule == (DiscoverMore)sectionModule.Value);
        //    }

        //    var data = query.Select(x => new
        //    {
        //        x.Id,
        //        x.SectionModule,
        //        x.Name,
        //        x.Slug,
        //        x.CountryId,
        //        x.CityId,
        //        x.IsActive
        //    }).ToList();

        //    return Json(data);
        //}
        [HttpGet]
        public IActionResult DiscList(int? sectionModule)
        {
            var query = _Dbcontext.DiscoverOpt.AsQueryable();
            if (sectionModule.HasValue && Enum.IsDefined(typeof(DiscoverMore), sectionModule.Value))
            {
                query = query.Where(x => x.SectionModule == (DiscoverMore)sectionModule.Value);
            }

            var data = (from opt in query
                        join city in _Dbcontext.Package_CityMaster
                            on opt.CityId equals city.CityId into cityGroup
                        from city in cityGroup.DefaultIfEmpty()
                        select new
                        {
                            opt.Id,
                            opt.SectionModule,
                            opt.Name,
                            opt.Slug,
                            opt.CountryId,
                            opt.CityId,
                            opt.IsActive
                        }).ToList();


            var Holidaycities = _Dbcontext.Package_CityMaster.ToList();
            var activitycities = _activityDBContext.ActivitiesCity.ToList();
            var staycationcities = _staycationDBContext.Staycation_CityMaster.ToList();
            var hotelcities = _CommonDbcontext.TP_CityMaster.ToList();

            var enrichedData = data.Select(item =>
             {
                 string _modulename = string.Empty;
                 _modulename = Convert.ToString(item.SectionModule);

                 string _cityname = string.Empty;

                 switch (_modulename)
                 {
                     case "Holiday":
                         _cityname = Holidaycities.FirstOrDefault(c => c.CityId == item.CityId)?.CityName ?? "N/A";
                         break;

                     case "Activity":
                         _cityname = activitycities.FirstOrDefault(c => c.CityId == item.CityId)?.CityName ?? "N/A";
                         break;


                     case "Staycation":
                         _cityname = staycationcities.FirstOrDefault(c => c.CityId == item.CityId)?.CityName ?? "N/A";
                         break;
                     case "Hotel":
                         _cityname = hotelcities.FirstOrDefault(c => c.Id == item.CityId)?.Name ?? "N/A";
                         break;
                     default:
                         _cityname = "N/A";
                         break;
                 }


                 return new
                 {
                     item.Id,
                     item.SectionModule,
                     item.Name,
                     item.Slug,
                     item.CountryId,
                     item.CityId,
                     CityName = _cityname,
                     item.IsActive
                 };
             }).ToList();


            return Json(new
            {
                DiscoverOptions = enrichedData

            });

        }



        [HttpPost]
        public IActionResult SaveDisc(DiscoverOpt model)
        {
            ResponseModel response = new ResponseModel();

            try
            {
                var userId = Convert.ToInt32(_contextAccessor?.HttpContext?.Session.GetString("EmployeeId"));
                if (!Enum.IsDefined(typeof(DiscoverMore), model.SectionModule))
                {
                    response.Message = "Invalid Section Module.";
                    return Json(response);
                }

                if (model.Id > 0)
                {
                    // Update existing record
                    var existingRecord = _Dbcontext.DiscoverOpt.Find(model.Id);
                    if (existingRecord != null)
                    {
                        existingRecord.SectionModule = model.SectionModule; // Enum assignment
                        existingRecord.Name = model.Name;
                        existingRecord.Slug = model.Slug;
                        existingRecord.CountryId = model.CountryId;
                        existingRecord.CityId = model.CityId;
                        existingRecord.CountryEnum = model.CountryEnum;
                        existingRecord.IsActive = model.IsActive;
                        existingRecord.UpdatedBy = userId;
                        existingRecord.UpdatedOn = DateTime.Now;

                        _Dbcontext.DiscoverOpt.Update(existingRecord);
                    }
                    else
                    {
                        response.Message = "Record not found.";
                        return Json(response);
                    }
                }
                else
                {
                    // Insert new record
                    _Dbcontext.DiscoverOpt.Add(new DiscoverOpt
                    {
                        SectionModule = model.SectionModule, // Enum assignment
                        Name = model.Name,
                        Slug = model.Slug,
                        CountryId = model.CountryId,
                        CityId = model.CityId,
                        IsActive = model.IsActive,
                        CountryEnum = model.CountryEnum,
                        CreatedBy = userId,
                        CreatedOn = DateTime.Now
                    });
                }

                _Dbcontext.SaveChanges();
                response.Message = "Data saved successfully.";
                response.Status = StatusEnums.success.ToString();
            }
            catch (Exception ex)
            {
                response.Message = ex.Message;
            }

            return Json(response);
        }



        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {

            var Result = await _repository.DeleteDiscAsync(id);
            return Json(new { success = Result.Status, message = Result.Message });
        }
        [HttpGet]
        public IActionResult GetById(int id)
        {
            var data = _Dbcontext.DiscoverOpt.FirstOrDefault(x => x.Id == id);
            if (data == null)
                return NotFound(new { message = "Record not found!" });

            return Ok(data);
        }

        public IActionResult DynamicPage()
        {
            ViewBag.ModuleList = ModuleList;
            return View();
        }
        [HttpPost]
        public IActionResult CreatePage([FromForm] Package_DynamicPage dynamicPage)
        {
            ResponseModel model = new();

            try
            {
                var isExist = _Dbcontext.Package_DynamicPage.Where(x => x.PageName == dynamicPage.PageName || x.PageSlug == dynamicPage.PageSlug).Any();
                if (!isExist)
                {
                    if (dynamicPage == null || string.IsNullOrWhiteSpace(dynamicPage.PageName) || string.IsNullOrWhiteSpace(dynamicPage.PageSlug))
                    {
                        model.Status = StatusEnums.error.ToString();
                        model.Message = "Invalid input data.";
                        return BadRequest(model);
                    }
                    if (dynamicPage.Pageid == 0)
                    {
                        _Dbcontext.Package_DynamicPage.Add(dynamicPage);
                        _Dbcontext.SaveChanges();
                    }
                    else
                    {
                        var result = _Dbcontext.Package_DynamicPage.Where(x => x.Pageid == dynamicPage.Pageid).FirstOrDefault();
                        if (result != null)
                        {
                            result.SectionModule = dynamicPage.SectionModule;
                            result.StatusFlag = dynamicPage.StatusFlag;
                            result.PageSlug = dynamicPage.PageSlug;
                            result.PageDescription = dynamicPage.PageDescription;
                            result.PageName = dynamicPage.PageName;
                            _Dbcontext.SaveChanges();
                        }
                    }

                    model.Status = StatusEnums.success.ToString();
                    model.Message = "Record added successfully.";
                    model.Data = dynamicPage;
                }
                else
                {
                    model.Status = StatusEnums.success.ToString();
                    model.Message = "Kindly use Unique Page Name or Slug.";
                }
                return Ok(model);
            }
            catch (Exception ex)
            {
                model.Status = StatusEnums.error.ToString();
                model.Message = ex.Message;
                return StatusCode(500, model);
            }
        }
        [HttpPost]
        public IActionResult CreateDescriptionofPage(Package_DynamicPageDescription Package_DynamicPageDescription)
        {
            ResponseModel model = new();
            try
            {
                // Validate input
                if (Package_DynamicPageDescription == null || !Package_DynamicPageDescription.DynamicPageid.HasValue)
                {
                    model.Status = StatusEnums.error.ToString();
                    model.Message = "Invalid input data. Dynamic Page ID is required.";
                    return BadRequest(model);
                }

                // Check if the dynamic page exists
                var existingPage = _Dbcontext.Package_DynamicPage.FirstOrDefault(p => p.Pageid == Package_DynamicPageDescription.DynamicPageid);
                if (existingPage == null)
                {
                    model.Status = StatusEnums.error.ToString();
                    model.Message = "Dynamic Page not found.";
                    return NotFound(model);
                }

                // Check if a description already exists for this page
                var existingDescription = _Dbcontext.Package_DynamicPageDescription
                    .FirstOrDefault(d => d.DynamicPageid == Package_DynamicPageDescription.DynamicPageid);

                if (existingDescription != null)
                {
                    // Update existing description
                    existingDescription.Description = Package_DynamicPageDescription.Description;
                }
                else
                {
                    // Add new description
                    _Dbcontext.Package_DynamicPageDescription.Add(Package_DynamicPageDescription);
                }

                _Dbcontext.SaveChanges();

                model.Status = StatusEnums.success.ToString();
                model.Message = "Description saved successfully.";
                model.Data = Package_DynamicPageDescription;
                return Ok(model);
            }
            catch (Exception ex)
            {
                model.Status = StatusEnums.error.ToString();
                model.Message = ex.Message;
                return StatusCode(500, model);
            }
        }
        [HttpGet]
        public IActionResult PageList(int? sectionModule)
        {
            var query = _Dbcontext.Package_DynamicPage.AsQueryable();

            if (sectionModule.HasValue && Enum.IsDefined(typeof(DiscoverMore), sectionModule.Value))
            {
                query = query.Where(x => x.SectionModule == (DiscoverMore)sectionModule.Value);
            }

            var data = query.Select(x => new
            {
                x.Pageid,
                x.SectionModule,
                x.PageName,
                x.StatusFlag,
                x.PageDescription,
                x.PageSlug
            }).ToList();

            return Json(data);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePageDetails([FromForm] Package_DynamicPageDetails details)
        {
            ResponseModel model = new ResponseModel();

            try
            {
                if (details == null || details.Pageid <= 0)
                {
                    model.Status = StatusEnums.error.ToString();
                    model.Message = "Invalid input data.";
                    return BadRequest(model);
                }

                if (string.IsNullOrEmpty(details.PackageId))
                {
                    model.Status = StatusEnums.error.ToString();
                    model.Message = "PackageId cannot be null or empty.";
                    return BadRequest(model);
                }
                if (details.DynamicPageid == 0)
                {
                    _Dbcontext.Package_DynamicPageDetails.Add(details);
                    await _Dbcontext.SaveChangesAsync();
                }
                else
                {
                    var result = await _Dbcontext.Package_DynamicPageDetails.Where(x => x.MappingPageId == details.MappingPageId && x.DynamicPageid == details.DynamicPageid).FirstOrDefaultAsync();
                    if (result != null)
                    {
                        result.StatusFlag = details.StatusFlag;
                        result.HeadingText = details.HeadingText;
                        result.PackageId = details.PackageId;
                        result.Pageid = details.Pageid;
                        await _Dbcontext.SaveChangesAsync();
                    }
                }
                model.Status = StatusEnums.success.ToString();
                model.Message = "Page details added successfully.";
                model.Data = details;

                return Ok(model);
            }
            catch (Exception ex)
            {
                model.Status = StatusEnums.error.ToString();
                model.Message = ex.Message;
                return StatusCode(500, model);
            }
        }

        [HttpPost]
        public async Task<IActionResult> UploadPageImages(int pageId, int moduleId, int MappingPageId, [FromForm] List<IFormFile> images,
        [FromServices] BlobStorageService _blobStorageService, [FromForm] List<string> Title, [FromForm] List<string> URL)
        {
            ResponseModel model = new();

            try
            {
                if (pageId <= 0 || MappingPageId <= 0 || Title == null || URL == null)
                {
                    model.Status = StatusEnums.error.ToString();
                    model.Message = "Invalid page ID or missing data.";
                    return BadRequest(model);
                }

                if (Title.Count != URL.Count || (images != null && images.Count > Title.Count))
                {
                    model.Status = StatusEnums.error.ToString();
                    model.Message = "Title, URL and images count mismatch.";
                    return BadRequest(model);
                }

                const long maxFileSize = 200 * 1024;
                List<string> imagePaths = new();

                var existingRecords = await _Dbcontext.Package_DynamicBannerImage
                    .Where(p => p.Pageid == pageId && p.MappingPageId == MappingPageId)
                    .ToListAsync();

                for (int i = 0; i < Title.Count; i++)
                {
                    string fileUrl = null;
                    string fileName = null;
                    if (images != null && i < images.Count && images[i] != null && images[i].Length > 0)
                    {
                        var image = images[i];
                        if (!image.ContentType.StartsWith("image/"))
                        {
                            return Json(new { status = 0, message = "Invalid file type. Only images are allowed." });
                        }
                        if (image.Length > maxFileSize)
                        {
                            return Json(new { status = 0, message = "File size exceeds 200 KB limit." });
                        }

                        fileName = Path.Combine(_folderName, "DynamicPage", moduleId.ToString(), pageId.ToString(),
                            Path.GetRandomFileName() + Path.GetExtension(image.FileName))
                            .Replace("\\", "/");

                        using var stream = image.OpenReadStream();
                        fileUrl = await _blobStorageService.UploadFileAsync(stream, fileName, image.ContentType);
                        imagePaths.Add(fileUrl);
                    }

                    var existingRecord = existingRecords.FirstOrDefault(p =>
                        p.Title == Title[i] && p.URL == URL[i]);

                    if (existingRecord != null)
                    {
                        if (!string.IsNullOrEmpty(fileName))
                        {
                            existingRecord.ImagePath = fileName;
                        }
                        existingRecord.StatusFlag = true;
                        _Dbcontext.Package_DynamicBannerImage.Update(existingRecord);

                        existingRecords.Remove(existingRecord);
                    }
                    else
                    {
                        var newImage = new Package_DynamicBannerImage
                        {
                            Pageid = pageId,
                            Title = Title[i],
                            URL = URL[i],
                            ImagePath = fileName,
                            MappingPageId = MappingPageId,
                            StatusFlag = true
                        };
                        await _Dbcontext.Package_DynamicBannerImage.AddAsync(newImage);
                    }
                }

                foreach (var record in existingRecords)
                {
                    record.StatusFlag = false;
                    _Dbcontext.Package_DynamicBannerImage.Update(record);
                }

                await _Dbcontext.SaveChangesAsync();

                model.Status = StatusEnums.success.ToString();
                model.Message = "Data saved successfully.";
                model.Data = imagePaths;

                return Ok(model);
            }
            catch (Exception ex)
            {
                model.Status = StatusEnums.error.ToString();
                model.Message = ex.Message;
                return StatusCode(500, model);
            }
        }

        [HttpGet]
        public IActionResult GetPageDescription(int dynamicPageId)
        {
            ResponseModel model = new ResponseModel();
            try
            {
                // Find the description for the specific dynamic page
                var pageDescription = _Dbcontext.Package_DynamicPageDescription
                    .FirstOrDefault(d => d.DynamicPageid == dynamicPageId);

                if (pageDescription == null)
                {
                    model.Status = StatusEnums.error.ToString();
                    model.Message = "No description found for this page.";
                    return NotFound(model);
                }

                model.Status = StatusEnums.success.ToString();
                model.Message = "Description retrieved successfully.";
                model.Data = pageDescription;
                return Ok(model);
            }
            catch (Exception ex)
            {
                model.Status = StatusEnums.error.ToString();
                model.Message = ex.Message;
                return StatusCode(500, model);
            }
        }

        public IActionResult GetDynamicPageDetails(int pageId)
        {
            ResponseModel model = new ResponseModel();
            try
            {
                // Find the description for the specific dynamic page
                var pageDescription = _Dbcontext.Package_DynamicPageDetails
                    .FirstOrDefault(d => d.Pageid == pageId);

                if (pageDescription == null)
                {
                    model.Status = StatusEnums.error.ToString();
                    model.Message = "No description found for this page.";
                    return NotFound(model);
                }

                model.Status = StatusEnums.success.ToString();
                model.Message = "Description retrieved successfully.";
                model.Data = pageDescription;
                return Ok(model);
            }
            catch (Exception ex)
            {
                model.Status = StatusEnums.error.ToString();
                model.Message = ex.Message;
                return StatusCode(500, model);
            }
        }
        [HttpPost]
        public IActionResult CreatePageOption([FromForm] PageOptions pg)
        {
            ResponseModel rm = new();
            try
            {
                var isExist = _Dbcontext.PageOptions.Where(x => x.Title == pg.Title && pg.Id == 0).Any();
                if (!isExist)
                {
                    if (pg.Id == 0)
                    {
                        _Dbcontext.PageOptions.Add(pg);
                        _Dbcontext.SaveChanges();
                        rm.Data = pg.Id;
                    }
                    else
                    {
                        var result = _Dbcontext.PageOptions.Where(i => i.Id == pg.Id).FirstOrDefault();
                        if (result != null)
                        {
                            result.Option = pg.Option;
                            result.StatusFlag = pg.StatusFlag;
                            result.Title = pg.Title;
                            _Dbcontext.SaveChanges();
                        }
                        rm.Data = result.Id;
                    }
                    rm.Status = StatusEnums.success.ToString();
                    rm.Message = "Created Page Option Successfully.";
                }
                else
                {
                    rm.Status = StatusEnums.success.ToString();
                    rm.Message = "Kindly Use Unique Title.";
                }
            }
            catch (Exception ex)
            {
                rm.Message = ex.Message;
                rm.Status = StatusEnums.error.ToString();
            }
            return Ok(rm);
        }
        public ResponseModel GetPageOption(int PageId)
        {
            ResponseModel rm = new();
            try
            {
                var result = _Dbcontext.PageOptions.Where(x => x.PageId == PageId && x.StatusFlag == true).ToList();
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
        public ResponseModel GetPageOptionOfID(int Id)
        {
            ResponseModel rm = new();
            try
            {
                var result = _Dbcontext.PageOptions.Where(x => Id == 0 || x.Id == Id && x.StatusFlag == true).ToList();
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
        [HttpPost]
        public IActionResult DeletePageDetail(int Id)
        {
            ResponseModel rm = new();
            try
            {
                var result = _Dbcontext.PageOptions.Where(i => i.Id == Id).FirstOrDefault();
                if (result != null)
                {
                    result.StatusFlag = false;
                    _Dbcontext.SaveChanges();
                }
                var images = _Dbcontext.Package_DynamicBannerImage.Where(x => x.MappingPageId == Id);
                foreach (var img in images)
                {
                    img.StatusFlag = false;
                }
                _Dbcontext.SaveChanges();
                var mappings = _Dbcontext.Package_DynamicPageDetails
                    .Where(x => x.MappingPageId == Id);

                foreach (var mapping in mappings)
                {
                    mapping.StatusFlag = false;
                }
                _Dbcontext.SaveChanges();
                return Ok(new { status = "success" });
            }
            catch (Exception ex)
            {
                rm.Message = ex.Message;
                rm.Status = StatusEnums.error.ToString();
            }
            return Ok(rm);
        }
        public ResponseModel GetSelectedModules(int moduleId)
        {
            ResponseModel rm = new();
            try
            {
                if (moduleId == 1)
                {
                    var result = _Dbcontext.Package_Details.Where(x => x.StatusFlag == true).ToList();
                    rm.Data = result;
                }
                if (moduleId == 2)
                {
                    var result = _activityDBContext.ActivitiesDetails.Where(x => x.StatusFlag == true).ToList();
                    rm.Data = result;
                }
                if (moduleId == 3)
                {
                    var result = _staycationDBContext.Staycations.Where(x => x.Status == true).ToList();
                    rm.Data = result;
                }
                if (moduleId == 4)
                {
                    var result = _visaDBContext.VisaDetails.Where(x => x.StatusFlag == true).ToList();
                    rm.Data = result;
                }
                rm.Status = StatusEnums.success.ToString();
            }
            catch (Exception ex)
            {
                rm.Message = ex.Message;
                rm.Status = StatusEnums.error.ToString();
            }
            return rm;
        }
        public ResponseModel GetPreviouslySelectedDataForPage(int moduleId, int pageId, int id)
        {
            ResponseModel rm = new();
            try
            {
                var result = _Dbcontext.Package_DynamicPageDetails.Where(x => x.Pageid == pageId && x.StatusFlag == true && x.MappingPageId == id
                && x.HeadingText == (moduleId == 1 ? "Holiday" : moduleId == 2 ? "Activity" : moduleId == 3 ? "Staycation" : moduleId == 4 ? "Visa" : "Image")).ToList();
                rm.Data = result;
                rm.Status = StatusEnums.success.ToString();
            }
            catch (Exception ex)
            {
                rm.Status = StatusEnums.error.ToString();
                rm.Message = ex.Message;
            }
            return rm;
        }
        public ResponseModel GetDynamicBannerImage(int moduleId, int pageId, int id)
        {
            ResponseModel rm = new();
            try
            {
                var result = _Dbcontext.Package_DynamicBannerImage.Where(x => x.Pageid == pageId && x.MappingPageId == id).ToList();//&& Convert.ToInt32(x.ImagePath.Split('/')[6]) == moduleId
                rm.Data = result;
                rm.Status = StatusEnums.success.ToString();
            }
            catch (Exception ex)
            {
                rm.Status = StatusEnums.error.ToString();
                rm.Message = ex.Message;
            }
            return rm;
        }
        [HttpGet]
        public IActionResult CheckOptionExists(string title)
        {
            var exists = _Dbcontext.PageOptions.Any(x => x.Title == title);
            return Ok(new { exists = exists });
        }

        [HttpPost]
        public IActionResult UpdateImageStatus(int MappingPageId)
        {
            try
            {
                var images = _Dbcontext.Package_DynamicBannerImage.Where(x => x.MappingPageId == MappingPageId);
                foreach (var img in images)
                {
                    img.StatusFlag = false;
                }
                _Dbcontext.SaveChanges();
                return Ok(new { status = "success" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = "error", message = ex.Message });
            }
        }

        [HttpPost]
        public IActionResult UpdateModuleStatus(int mappingPageId, string moduleType)
        {
            try
            {
                var mappings = _Dbcontext.Package_DynamicPageDetails
                    .Where(x => x.MappingPageId == mappingPageId);

                foreach (var mapping in mappings)
                {
                    mapping.StatusFlag = false;
                }
                _Dbcontext.SaveChanges();
                return Ok(new { status = "success" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = "error", message = ex.Message });
            }
        }
        [HttpGet]
        public IActionResult GetPageDetails(int pageId)
        {
            var page = _Dbcontext.Package_DynamicPage.FirstOrDefault(x => x.Pageid == pageId);
            if (page == null) return NotFound();

            return Ok(new
            {
                pageName = page.PageName,
                slug = page.PageSlug,
                description = page.PageDescription
            });
        }

        [HttpGet]
        public IActionResult CheckPageNameExists(string pageName)
        {
            var exists = _Dbcontext.Package_DynamicPage.Any(x => x.PageName == pageName);
            return Ok(new { exists = exists });
        }

        [HttpPost]
        public IActionResult UpdatePageDetails([FromForm] Package_DynamicPage model)
        {
            try
            {
                var page = _Dbcontext.Package_DynamicPage.FirstOrDefault(x => x.Pageid == model.Pageid);
                if (page == null) return NotFound();

                if (model.PageName != page.PageName)
                {
                    if (_Dbcontext.Package_DynamicPage.Any(x => x.PageName == model.PageName))
                    {
                        return BadRequest(new { message = "Page name already exists" });
                    }
                    page.PageName = model.PageName;
                }

                page.PageDescription = model.PageDescription;
                _Dbcontext.SaveChanges();

                return Ok(new { message = "Page updated successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = ex.Message });
            }
        }
        [HttpPost]
        public IActionResult UpdateOptionPriorities([FromBody] Dictionary<int, int> priorityUpdates)
        {
            try
            {
                var optionIds = priorityUpdates.Keys.ToList();
                var optionsToUpdate = _Dbcontext.PageOptions
                    .Where(x => optionIds.Contains(x.Id))
                    .ToList();

                foreach (var option in optionsToUpdate)
                {
                    if (priorityUpdates.TryGetValue(option.Id, out int newPriority))
                    {
                        option.Priority = newPriority;
                    }
                }

                _Dbcontext.SaveChanges();

                return Ok(new { status = "success", message = "Priorities updated" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { status = "error", message = ex.Message });
            }
        }

        #region Country/City wise Pages
        public IActionResult CountryCityPage()
        {
            var PageList = _Dbcontext.CountryCityDynamicPage
                .Select(c => new CountryCityDynamicPage
                {
                    Id = c.Id,
                    //Name = c.Name ?? "",
                    Name = c.Name + (c.CountryEnum == 1 ? " (" + CountryOriginEnum.India.ToString() + ")" : (c.CountryEnum == 2 ? " (" + CountryOriginEnum.UAE.ToString() + ")" : "")) ?? "",
                })
                .ToList();
            ViewBag.CountryEnum = CountryEnumList;
            ViewBag.PageList = PageList;
            return View();
        }

        [HttpPost]
        public JsonResult SavePage(CountryCityDynamicPage model)
        {
            return Json(_repository.SavePage(model));
        }
        [HttpPost]
        public async Task<JsonResult> CountryCityDynamicPageBannerImages(IFormFile Image, CountryCityDynamicPageBannerImages model, [FromServices] BlobStorageService _blobStorageService)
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
                    string fileName = Path.Combine(_folderName +"/HolidayCountryCityPageBannerImages", Guid.NewGuid().ToString() + Path.GetExtension(file.FileName)).Replace("\\", "/");

                    using var stream = file.OpenReadStream();
                    await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);
                    model.imageURL = "adminpanel/" + fileName;
                }
            }
            return Json(_repository.CountryCityDynamicPageBannerImages(model));
        }
        [HttpPost]
        public JsonResult CountryCityDynamicPageRaating(CountryCityDynamicPageRaating model)
        {

            return Json(_repository.CountryCityDynamicPageRaating(model));
        }
        [HttpPost]
        public JsonResult CountryCityDynamicPageHeading(CountryCityDynamicPageHeading model)
        {
            return Json(_repository.CountryCityDynamicPageHeading(model));
        }
        [HttpPost]
        public JsonResult CountryCityDynamicPagePackage(CountryCityDynamicPagePackage model)
        {
            return Json(_repository.CountryCityDynamicPagePackage(model));
        }
        [HttpGet]
        public IActionResult GetCountryCityPageHeading(int PageId)
        {
            var exists = _Dbcontext.CountryCityDynamicPageHeading.Where(x => x.PageId == PageId).FirstOrDefault();
            return Ok(exists);
        }
        [HttpGet]
        public IActionResult GetCountryCityPageRating(int PageId)
        {
            var exists = _Dbcontext.CountryCityDynamicPageRaating.Where(x => x.PageId == PageId).FirstOrDefault();
            return Ok(exists);
        }
        [HttpGet]
        public IActionResult GetCountryCityPageFAQ(int PageId)
        {
            var exists = _Dbcontext.CountryCityDynamicPageFAQ.Where(x => x.PageId == PageId).FirstOrDefault();
            return Ok(exists);
        }
        [HttpGet]
        public JsonResult GetPageFAQs(int pageId)
        {
            if (pageId <= 0)
            {
                return Json("Invalid Page ID");
            }
            List<CountryCityDynamicPageFAQ> faqs = new List<CountryCityDynamicPageFAQ>();
            faqs = _repository.GetPageFAQs(pageId);
            if (faqs == null || !faqs.Any())
            {
                return Json("No FAQs found for the given Page ID.");
            }

            return Json(faqs);
        }
        [HttpPost]
        public JsonResult SaveFAQs([FromBody] List<CountryCityDynamicPageFAQ> faqs)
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
        [HttpGet]
        public IActionResult GetCountryCityPageBanner(int PageId, int bannertype)
        {
            if (bannertype == 1)// 1 Mean TOP Banner 
            {
                var exists = _Dbcontext.CountryCityDynamicPageBannerImages.Where(x => x.PageId == PageId).FirstOrDefault();
                return Ok(exists);
            }
            else if (bannertype == 2)// 2 Mean Mid Banner 
            {
                if (_Dbcontext.CountryCityDynamicPageBannerImages.Where(x => x.PageId == PageId).Count() > 1)
                {
                    var exists = _Dbcontext.CountryCityDynamicPageBannerImages.Where(x => x.PageId == PageId).OrderByDescending(t => t.Id).FirstOrDefault();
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
        [HttpGet]
        public IActionResult GetCountryCityPagePackage(int PageId)
        {
            var exists = _Dbcontext.CountryCityDynamicPagePackage.Where(x => x.PageId == PageId).FirstOrDefault();
            return Ok(exists);
        }
        #endregion
        public IActionResult HolidayMaster(int id = 0)
        {
            ViewBag.PackageId = id;
            ViewBag.CountryEnum = CountryEnumList;
            ViewBag.VisaEnum = VisaEnumList;
            HolidayMaster? holidaymasterdata = null;
            if (id > 0)
            {
                holidaymasterdata = _repository.GetHolidayMasterByIdAsync(id).Result; // Use await
            }
            var countryList = _repository.GetCountry();
            //ViewBag.CountryList = countryList;
            ViewBag.masterData = holidaymasterdata ?? new HolidayMaster(); // Ensure it's never null
            //var PageList = _Dbcontext.CountryCityDynamicPage
            //    .Select(c => new CountryCityDynamicPage
            //    {
            //        Id = c.Id,
            //        Name = c.Name ?? "",
            //    })
            //    .ToList();

            //ViewBag.PageList = PageList;
            return View();
        }
        [HttpGet]
        public JsonResult GetCountryByPackageOrigan(int origin)
        {
            bool IsIndia = false;
            bool IsUAE = false;
            if (origin == (int)CountryOriginEnum.India)
                IsIndia = true;
            else if (origin == (int)CountryOriginEnum.UAE)
                IsUAE = true;
            var countriesList = _repository.GetCountryByPackageOrigan(IsIndia, IsUAE);
            return Json(countriesList);
        }
        [HttpPost]
        public async Task<JsonResult> SaveHolidayMasterData(IFormFile Image, HolidayMaster model, [FromServices] BlobStorageService _blobStorageService)
        {
            // On ADD (Id == 0), image is required
            if (model.Id == 0 && Image == null)
            {
                return Json(new { status = 0, message = "Image is required for new entries." });
            }
            // Handle file upload
            if (Image != null)
            {
                const long maxFileSize = 200 * 1024;
                if (!Image.ContentType.StartsWith("image/"))
                {
                    return Json(new { status = 0, message = "Invalid file type. Only images are allowed." });
                }
                if (Image.Length > maxFileSize)
                {
                    return Json(new { status = 0, message = "File size exceeds 200 KB limit." });
                }

                var file = Image;
                if (file != null && file.Length > 0)
                {
                    string fileName = Path.Combine(_folderName +"/HolidayMasterImages", Guid.NewGuid().ToString() + Path.GetExtension(file.FileName)).Replace("\\", "/");

                    using var stream = file.OpenReadStream();
                    var finl = await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);
                    model.ImageURL = fileName;
                }
            }
            return Json(_repository.SaveHolidayMasterData(model));
        }
        [HttpGet]
        public JsonResult GetHolidayMasterData(int CountryOrigin, int VisaType)
        {
            var data = _repository.GetHolidayMasterList()
                .Where(h =>
                 (CountryOrigin == 0 || (int)h.CountryEnum == CountryOrigin) &&
                 (VisaType == 0 || (int)h.Visa == VisaType)
                 )
                .Select((h, i) => new
                {
                    h.Id,
                    ImageURL = "https://blueberrydatastorage.blob.core.windows.net/adminpanel/" + h.ImageURL,
                    h.Slug,
                    h.CountryId,
                    CountryName = _repository.GetCountry().FirstOrDefault(x => x.ID == h.CountryId)?.Name ?? "N/A",
                    h.CountryEnum,
                    CountryOrigin = ((CountryOriginEnum)h.CountryEnum).ToString(), // Enum to name
                    h.Visa,
                    VisaType = ((Visa)h.Visa).ToString(), // Enum to name
                    Statusflag = h.Statusflag ? "Active" : "In-Active"
                }).ToList();

            return Json(data);
        }

        #region Package Feature
        [HttpGet]
        public IActionResult GetPackageFeatureById(int id)
        {
            ResponseModel response = _repository.GetPackageFeatureById(id);
            return Ok(response);
        }

        public IActionResult PackageFeature()
        {
            return View();
        }
        public JsonResult GetPackageFeature()
        {
            ResponseModel data = _repository.GetPackageFeature();
            List<PackageFeatureList> res = new List<PackageFeatureList>();
            res = (List<PackageFeatureList>)data.Data;
            return Json(res);
        }
        //[HttpPost]
        //public async Task<IActionResult> SavePackageFeature(PackageFeature model)
        //{
        //    return Json(new { status = 0, message = "No files selected." });
        //    //return Json(_repository.AddOrUpdatePackageFeature(model));
        //}
        public async Task<IActionResult> SavePackageFeature(IFormFile? icon, string? FeatureName, string? FeatureDesc, int FeatureId, [FromServices] BlobStorageService _blobStorageService)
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
                        fileName = Path.Combine(_folderName, "PackageFeatureIcons", "@ID", Path.GetRandomFileName() + Path.GetExtension(icon.FileName))
                                         .Replace("\\", "/");
                    }
                    else
                    {
                        fileName = Path.Combine(_folderName, "PackageFeatureIcons", Convert.ToString(FeatureId), Path.GetRandomFileName() + Path.GetExtension(icon.FileName))
                                         .Replace("\\", "/");
                    }

                }
                PackageFeature model = new PackageFeature()
                {
                    FeatureId = FeatureId,
                    FeatureName = FeatureName,
                    Icon = fileName
                };
                //responseModel = SaveCategory(categoryName, fileName, categoryId);
                responseModel = _repository.AddOrUpdatePackageFeature(model);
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
                responseModel.Message = "Package Feature added successfully.";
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
        public JsonResult UpdatePackageFeatureStatus(int Id, bool NewStatus)
        {
            var response = _repository.UpdatePackageFeatureStatus(Id, NewStatus);
            return Json(response);
        }
        #endregion Package Feature

        public IActionResult ManagePackageCountryImages()
        {
            var countryList = _CommonDbcontext.TP_CountryMaster.ToList();
            var packageImages = _Dbcontext.PackageCountryImage.ToList();

            var images = packageImages
                .Select(v => new PackageCountryImageViewModel
                {
                    id = v.id,
                    CountryId = v.CountryId,
                    ImagePath = baseUrl + v.ImagePath,
                    CountryName = countryList.FirstOrDefault(c => c.ID == v.CountryId)?.Name ?? "Unknown"
                })
                .ToList();

            ViewBag.Countries = countryList;
            return View(images);
        }

        [HttpPost]
        public async Task<IActionResult> ManagePackageCountryImages(int? id, int CountryId, IFormFile File)
        {
            if (File != null && File.Length > 0)
            {
                string extension = Path.GetExtension(File.FileName);
                string fileName = $"{_folderName1}/packagecountry_{Guid.NewGuid()}{extension}";
                using var stream = File.OpenReadStream();
                string filePath = await _imageUploadService.UploadFileAsync(stream, fileName, File.ContentType);

                PackageCountryImage entity;

                // If editing an existing record
                if (id.HasValue)
                {
                    entity = await _Dbcontext.PackageCountryImage.FindAsync(id.Value);
                    if (entity != null)
                    {
                        entity.CountryId = CountryId;
                        entity.ImagePath = fileName;
                        _Dbcontext.PackageCountryImage.Update(entity);
                    }
                }
                else
                {
                    // If an image already exists for the country, update it instead of adding a new one
                    entity = _Dbcontext.PackageCountryImage.FirstOrDefault(x => x.CountryId == CountryId);
                    if (entity != null)
                    {
                        entity.ImagePath = fileName;
                        _Dbcontext.PackageCountryImage.Update(entity);
                        TempData["Info"] = "Existing image updated.";
                    }
                    else
                    {
                        // Add new entry
                        entity = new PackageCountryImage
                        {
                            CountryId = CountryId,
                            ImagePath = fileName
                        };
                        _Dbcontext.PackageCountryImage.Add(entity);
                        TempData["Success"] = "New image added.";
                    }
                }

                await _Dbcontext.SaveChangesAsync();
            }

            return RedirectToAction("ManagePackageCountryImages");
        }

        [HttpGet]
        public ResponseModel GetCountryCityPageById(int id)
        {
            ResponseModel rm = new();
            try
            {
                rm.Data = _Dbcontext.CountryCityDynamicPage.Where(x => x.StatusFlag == true && x.Id == id).FirstOrDefault();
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
        public ResponseModel GetPageByCountryId(int id)
        {
            ResponseModel rm = new();
            try
            {
                var PageList = _Dbcontext.CountryCityDynamicPage
                    .Where(x => x.StatusFlag == true && x.CountryEnum == id)
                .Select(c => new CountryCityDynamicPage
                {
                    Id = c.Id,
                    //Name = c.Name ?? "",
                    Name = c.Name + (c.CountryEnum == 1 ? " (" + CountryOriginEnum.India.ToString() + ")" : (c.CountryEnum == 2 ? " (" + CountryOriginEnum.UAE.ToString() + ")" : "")) ?? "",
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
        public async Task<IActionResult> DeletePackageCountryImage(int id)
        {
            var image = await _Dbcontext.PackageCountryImage.FindAsync(id);
            if (image != null)
            {
                _Dbcontext.PackageCountryImage.Remove(image);
                await _Dbcontext.SaveChangesAsync();
                TempData["Success"] = "Image deleted successfully.";
            }
            else
            {
                TempData["Error"] = "Image not found.";
            }

            return RedirectToAction("ManagePackageCountryImages");
        }
        [HttpPost]
        public JsonResult UpdateHolidayMasterStatus(int Id, bool NewStatus)
        {
            var response = _repository.UpdateHolidayMasterStatus(Id, NewStatus);
            return Json(response);
        }

        #region Best time to visit
        public IActionResult BestTimeToVisitMst(int id = 0)
        {
            var data = _repository.GetBestTimeToVisitMstById(id) ?? new Package_BestTimeToVisitMst();
            ViewBag.CountryEnum = CountryEnumList;
            return View(data);
        }
        public JsonResult GetBestTimeToVisitMst()
        {
            ResponseModel data = _repository.GetBestTimeToVisitMst();
            List<Package_BestTimeToVisitMst> res = new List<Package_BestTimeToVisitMst>();
            res = (List<Package_BestTimeToVisitMst>)data.Data;
            return Json(res);
        }

        [HttpPost]
        public JsonResult SaveBestTimeToVisitMst(Package_BestTimeToVisitMst model)
        {
            var result = _repository.SaveBestTimeToVisit(model);
            return Json(result);
        }


        [HttpGet]
        public JsonResult GetBestTimeToVisitMstById(int id)
        {
            return Json(_repository.GetPackageTypeById(id));
        }

        public ResponseModel GetSelectedCities()
        {
            ResponseModel rm = new();
            try
            {
                var result = _Dbcontext.Package_CityMaster.Where(x => x.StatusFlag == true)
                .Select(c => new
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

        #endregion

        #region Smart Search AI
        public IActionResult SmartHolidayTripType(int page = 1)
        {
            const int pageSize = 10;

            var data = _Dbcontext.SmartHolidayTripType
                .OrderByDescending(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            int total = _Dbcontext.SmartHolidayTripType.Count();

            ViewBag.Page = page;
            ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);

            // for create/edit mode
            ViewBag.FormMode = "Create";
            ViewBag.EditItem = null;

            return View(data);
        }

        // -------- SAVE (Create + Update) ----------
        [HttpPost]
        public async Task<IActionResult> SaveTripType(SmartHolidayTripType model, IFormFile WebImageFile, IFormFile MobileImageFile, [FromServices] BlobStorageService _blobStorageService)
        {
            SmartHolidayTripType entity;

            if (model.Id == 0)
            {
                // Create
                entity = new SmartHolidayTripType
                {
                    Name = model.Name,
                    AltText = model.AltText,
                    IsActive = model.IsActive
                };

                entity.WebImage = await UploadToBlob(WebImageFile, "Web/", _blobStorageService);
                if (MobileImageFile != null)
                    entity.MobileImage = await UploadToBlob(MobileImageFile, "Mobile/", _blobStorageService);
                else { entity.MobileImage = ""; }

                _Dbcontext.SmartHolidayTripType.Add(entity);
            }
            else
            {
                // Update
                entity = await _Dbcontext.SmartHolidayTripType.FindAsync(model.Id);
                if (entity == null) return NotFound();

                entity.Name = model.Name;
                entity.AltText = model.AltText;
                entity.IsActive = model.IsActive;

                if (WebImageFile != null)
                    entity.WebImage = await UploadToBlob(WebImageFile, "Web/", _blobStorageService);

                if (MobileImageFile != null)
                    entity.MobileImage = await UploadToBlob(MobileImageFile, "Mobile/", _blobStorageService);
            }

            await _Dbcontext.SaveChangesAsync();

            return RedirectToAction("SmartHolidayTripType");
        }

        // -------- EDIT (Load into same view) ----------
        public IActionResult EditTripType(int id, int page = 1)
        {
            var editItem = _Dbcontext.SmartHolidayTripType.Find(id);
            if (editItem == null) return RedirectToAction("SmartHolidayTripType");

            const int pageSize = 10;
            var data = _Dbcontext.SmartHolidayTripType
                .OrderByDescending(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Page = page;
            ViewBag.TotalPages = (int)Math.Ceiling(_Dbcontext.SmartHolidayTripType.Count() / (double)pageSize);

            ViewBag.FormMode = "Edit";
            ViewBag.EditItem = editItem;

            return View("SmartHolidayTripType", data);
        }

        // -------- DELETE (Soft Delete) ----------
        public async Task<IActionResult> DeleteTripType(int id)
        {
            var entity = await _Dbcontext.SmartHolidayTripType.FindAsync(id);
            if (entity != null)
            {
                entity.IsActive = false;
                await _Dbcontext.SaveChangesAsync();
            }

            return RedirectToAction("SmartHolidayTripType");
        }

        // Upload helper
        private async Task<string> UploadToBlob(IFormFile file, string folder, [FromServices] BlobStorageService _blobStorageService)
        {
            if (file == null) return null;
            string fileName = Path.Combine(_folderName, "Holidays", "SmartHolidayTripType", folder,
                                   Path.GetRandomFileName() + Path.GetExtension(file.FileName))
                                   .Replace("\\", "/");

            using var stream = file.OpenReadStream();
            var fileUrl = await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);

            string pathWithCdn = "https://blueberry.azureedge.net/" + fileName;

            return pathWithCdn;
        }
        public IActionResult SmartHolidayInterest(int page = 1)
        {
            const int pageSize = 10;

            var data = _Dbcontext.SmartHolidayInterest
                .OrderByDescending(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            int total = _Dbcontext.SmartHolidayInterest.Count();

            ViewBag.Page = page;
            ViewBag.TotalPages = (int)Math.Ceiling(total / (double)pageSize);

            ViewBag.Mode = "Create";
            ViewBag.EditItem = null;

            return View(data);
        }
        [HttpPost]
        public IActionResult SaveSmartHolidayInterest(SmartHolidayInterest model)
        {
            SmartHolidayInterest entity;

            if (model.Id == 0)
            {
                // CREATE
                entity = new SmartHolidayInterest
                {
                    Name = model.Name,
                    IsActive = model.IsActive
                };

                _Dbcontext.SmartHolidayInterest.Add(entity);
            }
            else
            {
                // UPDATE
                entity = _Dbcontext.SmartHolidayInterest.Find(model.Id);

                if (entity == null)
                    return RedirectToAction("SmartHolidayInterest");

                entity.Name = model.Name;
                entity.IsActive = model.IsActive;
            }

            _Dbcontext.SaveChanges();
            return RedirectToAction("SmartHolidayInterest");
        }
        public IActionResult EditSmartHolidayInterest(int id, int page = 1)
        {
            var edit = _Dbcontext.SmartHolidayInterest.Find(id);
            if (edit == null)
                return RedirectToAction("SmartHolidayInterest");

            const int pageSize = 10;

            var data = _Dbcontext.SmartHolidayInterest
                .OrderByDescending(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Page = page;
            ViewBag.TotalPages = (int)Math.Ceiling(_Dbcontext.SmartHolidayInterest.Count() / (double)pageSize);

            ViewBag.Mode = "Edit";
            ViewBag.EditItem = edit;

            return View("SmartHolidayInterest", data);
        }
        public IActionResult DeleteSmartHolidayInterest(int id)
        {
            var item = _Dbcontext.SmartHolidayInterest.Find(id);
            if (item != null)
            {
                item.IsActive = false; // soft delete
                _Dbcontext.SaveChanges();
            }

            return RedirectToAction("SmartHolidayInterest");
        }

        public IActionResult SmartHolidayExperience(int page = 1)
        {
            int pageSize = 10;

            var list = _Dbcontext.SmartHolidayExperience
                .OrderBy(x => x.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            ViewBag.Page = page;
            ViewBag.TotalPages = (int)Math.Ceiling(
                _Dbcontext.SmartHolidayExperience.Count() / (double)pageSize
            );

            return View(list);
        }
        [HttpPost]
        public IActionResult SaveSmartHolidayExperience(SmartHolidayExperience model)
        {
            SmartHolidayExperience entity;

            if (model.Id == 0)
            {
                // CREATE
                entity = new SmartHolidayExperience
                {
                    Name = model.Name,
                    IsActive = model.IsActive
                };
                _Dbcontext.SmartHolidayExperience.Add(entity);
            }
            else
            {
                // EDIT
                entity = _Dbcontext.SmartHolidayExperience.Find(model.Id);
                if (entity == null) return RedirectToAction("SmartHolidayExperience");

                entity.Name = model.Name;
                entity.IsActive = model.IsActive;
            }

            _Dbcontext.SaveChanges();
            return RedirectToAction("SmartHolidayExperience");
        }
        public IActionResult EditSmartHolidayExperience(int id, int page = 1)
        {
            var editItem = _Dbcontext.SmartHolidayExperience.Find(id);
            ViewBag.EditItem = editItem;
            ViewBag.Mode = "Update";

            return SmartHolidayExperience(page);
        }
        public IActionResult DeleteSmartHolidayExperience(int id)
        {
            var item = _Dbcontext.SmartHolidayExperience.Find(id);
            if (item != null)
            {
                item.IsActive = false;
                _Dbcontext.SaveChanges();
            }

            return RedirectToAction("SmartHolidayExperience");
        }

        #endregion
    }
}