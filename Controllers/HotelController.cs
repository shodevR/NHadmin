using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using NHBackendMigration.Constant;
using NHBackendMigration.Interface;
using NHBackendMigration.Models;
using NHBackendMigration.Services;
using System.Data;
using Path = System.IO.Path;

namespace NHBackendMigration.Controllers
{
    public class HotelController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly CommonDbContext _Dbcontext;
        public readonly IHttpContextAccessor _contextAccessor;
        private readonly IHotelRepository _repository;
        public List<SelectListItem> CountryEnumList;
        private readonly HotelDbContext _hoteldbcontext;
        private readonly BlobStorageService _blobStorageService;
        private readonly string _folderName = "nhmigration";
        private readonly string ImgBaseUrl = "https://blueberry.azureedge.net/";
        private readonly string SiteBaseUrl = "https://nhmigrationfrontendlive.blueberry-travel.com";
        private readonly string SitemapsBackUpPath = "E:\\nhMigration\\NHmigrationfrontendLive";
        private readonly string SitemapsPath = "E:\\nhMigration\\NHmigrationfrontendLive\\NextHolidays-Frontend-\\public";

        public List<SelectListItem> SEOModuleEnumList;
        public HotelController(ILogger<HomeController> logger, IHttpContextAccessor contextAccessor, CommonDbContext context, IHotelRepository repository,
             BlobStorageService blobStorageService, HotelDbContext hotelDbContext)
        {
            _logger = logger;
            _contextAccessor = contextAccessor;
            _Dbcontext = context;
            _repository = repository;
            _blobStorageService = blobStorageService;
            _hoteldbcontext = hotelDbContext;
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
        public IActionResult GetCountries()
        {
            // First, get all country codes from Hotels (using _hoteldbcontext)
            var hotelCountryCodes = _hoteldbcontext.Hotels
                .Select(h => h.CountryCode)
                .Distinct()
                .ToList();

            // Then, query TP_CountryMaster using _Dbcontext
            var countries = _Dbcontext.TP_CountryMaster
                .Where(c => hotelCountryCodes.Contains(c.CountryCode))
                .OrderBy(c => c.Name)
                .Select(c => new { c.CountryCode, c.Name })
                .ToList();
            return Json(countries);
        }
        public IActionResult GetCities(string countryCode)
        {
            var cities = _hoteldbcontext.Hotels
                .Where(h => h.CountryCode == countryCode)
                .Select(h => h.City)
                .Distinct()
                .OrderBy(c => c)
                .ToList();
            return Json(cities);
        }
        [HttpGet]
        public JsonResult GetCitiesByCountryId(int countryId, int stateId = 0)
        {
            var cityList = _Dbcontext.TP_CityMaster.Where(c => c.CountryID == countryId).Select(c => new { CityId = c.Id, CityName = c.Name });
            return Json(cityList);
        }
        public IActionResult Index(string search, string countryCode, string city, int page = 1, int pageSize = 10, string sortBy = "Name", string sortOrder = "asc")
        {
            var hotelsQuery = _hoteldbcontext.Hotels.AsQueryable();

            if (!string.IsNullOrEmpty(countryCode))
                hotelsQuery = hotelsQuery.Where(h => h.CountryCode == countryCode);

            if (!string.IsNullOrEmpty(city))
                hotelsQuery = hotelsQuery.Where(h => h.City == city);

            if (!string.IsNullOrEmpty(search))
                hotelsQuery = hotelsQuery.Where(h => h.Name.Contains(search));

            // sorting
            hotelsQuery = sortBy switch
            {
                "IsIndiaRecommend" => sortOrder == "asc" ? hotelsQuery.OrderBy(h => h.isIndiaRecommend) : hotelsQuery.OrderByDescending(h => h.isIndiaRecommend),
                "IsUAERecommend" => sortOrder == "asc" ? hotelsQuery.OrderBy(h => h.isUAERecommend) : hotelsQuery.OrderByDescending(h => h.isUAERecommend),
                "Rating" => sortOrder == "asc" ? hotelsQuery.OrderBy(h => h.Rating) : hotelsQuery.OrderByDescending(h => h.Rating),
                "Offer" => sortOrder == "asc" ? hotelsQuery.OrderBy(h => h.Offer) : hotelsQuery.OrderByDescending(h => h.Offer),
                "StrikePrice" => sortOrder == "asc" ? hotelsQuery.OrderBy(h => h.StrikePrice) : hotelsQuery.OrderByDescending(h => h.StrikePrice),
                "tagline" => sortOrder == "asc" ? hotelsQuery.OrderBy(h => h.tagline) : hotelsQuery.OrderByDescending(h => h.tagline),
                "IsDeals" => sortOrder == "asc" ? hotelsQuery.OrderBy(h => h.isDeals) : hotelsQuery.OrderByDescending(h => h.isDeals),
                "IsUAEExclusive" => sortOrder == "asc" ? hotelsQuery.OrderBy(h => h.isUAEExclusive) : hotelsQuery.OrderByDescending(h => h.isUAEExclusive),
                "IsIndiaExclusive" => sortOrder == "asc" ? hotelsQuery.OrderBy(h => h.isIndiaExclusive) : hotelsQuery.OrderByDescending(h => h.isIndiaExclusive),
                _ => sortOrder == "asc" ? hotelsQuery.OrderBy(h => h.Name) : hotelsQuery.OrderByDescending(h => h.Name)
            };

            int totalCount = hotelsQuery.Count();
            var hotels = hotelsQuery
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            // Calculate start and end page for pagination
            int maxPagesToShow = 5; // e.g., show 5 page links at a time
            int startPage = Math.Max(1, page - maxPagesToShow / 2);
            int endPage = Math.Min(totalPages, startPage + maxPagesToShow - 1);

            // Adjust startPage if endPage hits the last page
            if (endPage - startPage < maxPagesToShow - 1)
                startPage = Math.Max(1, endPage - maxPagesToShow + 1);

            var PageList = _Dbcontext.SeasonalDealPageCategory
                .Select(c => new SeasonalDealPageCategory
                {
                    Id = c.Id,
                    PageName = c.PageName + (c.CountryEnum == 1 ? " (India)" : (c.CountryEnum == 2 ? " (UAE)" : "")),
                })
                .ToList();

            ViewBag.SortBy = sortBy;
            ViewBag.SortOrder = sortOrder;
            ViewBag.PageList = PageList;
            ViewBag.TotalPages = totalPages;
            ViewBag.PageNumber = page;
            ViewBag.PageSize = pageSize;
            ViewBag.SearchTerm = search;
            ViewBag.SelectedCountry = countryCode;
            ViewBag.SelectedCity = city;
            ViewBag.StartPage = startPage;
            ViewBag.EndPage = endPage;

            return View(hotels);
        }
        [HttpPost]
        public async Task<IActionResult> UpdateIndiaExclusive(int hotelId, bool isExclusive)
        {
            await _repository.UpdateIndiaExclusivePropertyAsync(hotelId, isExclusive);
            return Json(new { success = true });
        }
        [HttpPost]
        public JsonResult UpdateSeasonalDeal(int hotelId, string page)
        {
            try
            {
                var hotel = _hoteldbcontext.Hotels.FirstOrDefault(h => h.Hid == hotelId);
                if (hotel != null)
                {
                    hotel.SeasonalDeal = page == "Select Page" ? "" : page;
                    _hoteldbcontext.SaveChanges();
                    return Json(new { success = true });
                }
                return Json(new { success = false, message = "Hotel not found" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }
        [HttpPost]
        public async Task<IActionResult> UpdateDeals(int hotelId, bool isDeals)
        {
            await _repository.updateDeals(hotelId, isDeals);
            return Json(new { success = true });
        }
        [HttpPost]
        public async Task<IActionResult> UpdateUAEExclusive(int hotelId, bool isExclusive)
        {
            await _repository.UpdateUAEExclusivePropertyAsync(hotelId, isExclusive);
            return Json(new { success = true });
        }
        [HttpPost]
        public async Task<IActionResult> updateIndiaRecommend(int hotelId, bool isRecommend)
        {
            await _repository.updateIndiaRecommend(hotelId, isRecommend);
            return Json(new { success = true });
        }
        [HttpPost]
        public async Task<IActionResult> updateUAERecommend(int hotelId, bool isRecommend)
        {
            await _repository.updateUAERecommend(hotelId, isRecommend);
            return Json(new { success = true });
        }
        [HttpPost]
        public IActionResult UpdateRating(int id, string rating)
        {
            var hotel = _hoteldbcontext.Hotels.FirstOrDefault(h => h.Hid == id);
            if (hotel == null)
                return NotFound();

            hotel.star_rating = rating == null ? "" : rating;
            _hoteldbcontext.SaveChanges();

            return Json(new { success = true });
        }
        [HttpPost]
        public IActionResult UpdateOffer(int id, string offer)
        {
            var hotel = _hoteldbcontext.Hotels.FirstOrDefault(h => h.Hid == id);
            if (hotel == null) return NotFound();

            hotel.Offer = offer == null ? "" : offer;
            _hoteldbcontext.SaveChanges();
            return Json(new { success = true });
        }
        [HttpPost]
        public IActionResult UpdateStrikePrice(int id, string strikePrice)
        {
            var hotel = _hoteldbcontext.Hotels.FirstOrDefault(h => h.Hid == id);
            if (hotel == null) return NotFound();

            hotel.StrikePrice = strikePrice == null ? "" : strikePrice;
            _hoteldbcontext.SaveChanges();
            return Json(new { success = true });
        }
        [HttpPost]
        public IActionResult UpdateTagline(int id, string tagline)
        {
            var hotel = _hoteldbcontext.Hotels.FirstOrDefault(h => h.Hid == id);
            if (hotel == null) return NotFound();

            hotel.tagline = tagline == null ? "" : tagline;
            _hoteldbcontext.SaveChanges();
            return Json(new { success = true });
        }
        public async Task<IActionResult> CountryManage(int? id, int page = 1, int pageSize = 10)
        {
            // If editing
            DiscoveredCountry country = id.HasValue
                        ? await _hoteldbcontext.DiscoveredCountry.FindAsync(id)
                        : new DiscoveredCountry();


            var totalCount = await _hoteldbcontext.DiscoveredCountry.CountAsync();
            var countries = await _hoteldbcontext.DiscoveredCountry
                .OrderBy(c => c.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var hotelCountryCodes = _hoteldbcontext.Hotels
                .Select(h => h.CountryCode)
                .Distinct()
                .ToList();

            // Then, query TP_CountryMaster using _Dbcontext
            var countryList = _Dbcontext.TP_CountryMaster
                .Where(c => hotelCountryCodes.Contains(c.CountryCode))
                .OrderBy(c => c.Name)
                .Select(c => new { c.Name, c.CountryCode })
                .ToList();

            ViewBag.CountryNames = new SelectList(countryList, "CountryCode", "Name");

            var model = new CountryManageViewModel
            {
                Country = country,
                Countries = countries,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };

            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> UploadCountryImage(IFormFile file, [FromServices] BlobStorageService _blobStorageService, string type = "image")
        {
            const long maxFileSize = 200 * 1024; // 200 KB

            if (file == null)
                return Json(new { status = 0, message = "No file selected." });

            if (!file.ContentType.StartsWith("image/"))
                return Json(new { status = 0, message = "Invalid file type. Only images are allowed." });

            if (file.Length > maxFileSize)
                return Json(new { status = 0, message = "File size exceeds 200 KB limit." });

            try
            {
                // Generate folder dynamically based on type (mobile or main)
                string subFolder = type == "mobile" ? "Mobile" : "Main";
                string fileName = Path.Combine(_folderName, "Hotel", "Countries", subFolder, Path.GetRandomFileName() + Path.GetExtension(file.FileName))
                                  .Replace("\\", "/");

                using var stream = file.OpenReadStream();
                var fileUrl = await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);

                return Json(new { status = 1, message = "Upload successful", fileUrl });
            }
            catch (Exception ex)
            {
                return Json(new { status = 0, message = "Upload failed: " + ex.Message });
            }
        }
        [HttpPost]
        public async Task<IActionResult> CountryManage(CountryManageViewModel vm)
        {
            vm.Country.Name ??= "";
            vm.Country.Code ??= "";
            vm.Country.Image ??= "";
            vm.Country.MobileImage ??= "";
            vm.Country.AltText ??= "";
            vm.Country.AvgPrice ??= "";
            vm.Country.CityName ??= "";

            if (vm.Country.Id == 0) // New
            {
                _hoteldbcontext.DiscoveredCountry.Add(vm.Country);
            }
            else // Update
            {
                _hoteldbcontext.DiscoveredCountry.Update(vm.Country);
            }

            await _hoteldbcontext.SaveChangesAsync();
            //return RedirectToAction(nameof(CountryManage), new { page = vm.Page, pageSize = vm.PageSize });
            return RedirectToAction(nameof(CountryManage),
    new { id = (int?)null, page = vm.Page, pageSize = vm.PageSize });

        }
        public async Task<IActionResult> CountryDelete(int id)
        {
            var country = await _hoteldbcontext.DiscoveredCountry.FindAsync(id);
            if (country != null)
            {
                _hoteldbcontext.DiscoveredCountry.Remove(country);
                await _hoteldbcontext.SaveChangesAsync();
            }
            return RedirectToAction(nameof(CountryManage));
        }
        [HttpGet]
        public async Task<IActionResult> TopCityManage(int page = 1, int pageSize = 10)
        {
            // Get countries for dropdown
            var hotelCountryCodes = _hoteldbcontext.Hotels
                .Select(h => h.CountryCode)
                .Distinct()
                .ToList();

            var countries = _Dbcontext.TP_CountryMaster
                .Where(c => hotelCountryCodes.Contains(c.CountryCode))
                .OrderBy(c => c.Name)
                .Select(c => new SelectListItem
                {
                    Value = c.CountryCode,
                    Text = c.Name
                })
                .ToList();

            var vm = new TopCityManageViewModel
            {
                Page = page,
                PageSize = pageSize,
                Cities = await _hoteldbcontext.TopCity
                    .OrderBy(c => c.Name)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync(),
                TotalCount = await _hoteldbcontext.TopCity.CountAsync(),
                Countries = countries
            };

            return View(vm);
        }
        [HttpPost]
        public async Task<IActionResult> TopCityManage(TopCityManageViewModel vm, IFormFile imageFile, IFormFile mobileImageFile, [FromServices] BlobStorageService _blobStorageService)
        {
            if (string.IsNullOrWhiteSpace(vm.City.Name) || string.IsNullOrWhiteSpace(vm.City.AvgPrice))
            {
                ModelState.AddModelError("", "Name and AvgPrice are required.");
            }

            const long maxFileSize = 200 * 1024; // 200 KB

            // Handle main image
            if (imageFile != null)
            {
                if (!imageFile.ContentType.StartsWith("image/"))
                    ModelState.AddModelError("", "Only image files are allowed.");
                else if (imageFile.Length > maxFileSize)
                    ModelState.AddModelError("", "File size exceeds 200 KB.");
                else
                {
                    string fileName = $"{_folderName}/Hotel/TopCities/{Guid.NewGuid()}{Path.GetExtension(imageFile.FileName)}";
                    using var stream = imageFile.OpenReadStream();
                    vm.City.Image = await _blobStorageService.UploadFileAsync(stream, fileName, imageFile.ContentType);
                }
            }
            else
            {
                vm.City.Image = vm.City.Image ?? "";
            }

            // Handle mobile image
            if (mobileImageFile != null)
            {
                if (!mobileImageFile.ContentType.StartsWith("image/"))
                    ModelState.AddModelError("", "Only mobile image files are allowed.");
                else if (mobileImageFile.Length > maxFileSize)
                    ModelState.AddModelError("", "Mobile image file size exceeds 200 KB.");
                else
                {
                    string fileName = $"{_folderName}/Hotel/TopCities/Mobile/{Guid.NewGuid()}{Path.GetExtension(mobileImageFile.FileName)}";
                    using var stream = mobileImageFile.OpenReadStream();
                    vm.City.MobileImage = await _blobStorageService.UploadFileAsync(stream, fileName, mobileImageFile.ContentType);
                }
            }
            else
            {
                vm.City.MobileImage = vm.City.MobileImage ?? "";
            }

            if (vm.City.Id == 0)
                _hoteldbcontext.TopCity.Add(vm.City);
            else
                _hoteldbcontext.TopCity.Update(vm.City);

            await _hoteldbcontext.SaveChangesAsync();
            return RedirectToAction(nameof(TopCityManage), new { page = vm.Page, pageSize = vm.PageSize });
        }
        [HttpGet]
        public async Task<IActionResult> EditTopCity(int id, int page = 1, int pageSize = 10)
        {
            var city = await _hoteldbcontext.TopCity.FindAsync(id);
            if (city == null) return NotFound();

            var hotelCountryCodes = _hoteldbcontext.Hotels
                .Select(h => h.CountryCode)
                .Distinct()
                .ToList();

            var countries = _Dbcontext.TP_CountryMaster
                .Where(c => hotelCountryCodes.Contains(c.CountryCode))
                .OrderBy(c => c.Name)
                .Select(c => new SelectListItem
                {
                    Value = c.CountryCode,
                    Text = c.Name
                })
                .ToList();

            var vm = new TopCityManageViewModel
            {
                City = city,
                Cities = await _hoteldbcontext.TopCity
                    .OrderBy(c => c.Name)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync(),
                TotalCount = await _hoteldbcontext.TopCity.CountAsync(),
                Page = page,
                PageSize = pageSize,
                Countries = countries
            };

            return View("TopCityManage", vm);
        }
        [HttpPost]
        public async Task<IActionResult> DeleteTopCity(int id)
        {
            var city = await _hoteldbcontext.TopCity.FindAsync(id);
            if (city != null)
            {
                _hoteldbcontext.TopCity.Remove(city);
                await _hoteldbcontext.SaveChangesAsync();
            }
            return RedirectToAction(nameof(TopCityManage));
        }
        public IActionResult CreateOrEditHotelReview(int id = 0)
        {
            var model = id == 0 ? new HotelReview() : _repository.GetHotelReviewById(id);

            // Step 1: Get distinct country codes from Hotels (Hotel DB)
            var hotelCountries = _hoteldbcontext.Hotels
                .Select(h => h.CountryCode)
                .Distinct()
                .ToList();

            // Step 2: Get matching countries from TP_CountryMaster (Common DB)
            var countryList = _Dbcontext.TP_CountryMaster
                .Where(c => hotelCountries.Contains(c.CountryCode))
                .Select(c => new { c.CountryCode, c.Name })
                .OrderBy(x => x.Name)
                .ToList();

            string selectedCountryCode = null;
            if (model.ReviewId > 0)
            {
                selectedCountryCode = _hoteldbcontext.Hotels
                    .Where(h => h.Hid == model.Hid)
                    .Select(h => h.CountryCode)
                    .FirstOrDefault();
            }

            // Country list from tp_countrymaster
            var countryList1 = _Dbcontext.TP_CountryMaster
                .Select(c => new { c.CountryCode, c.Name })
                .OrderBy(c => c.Name)
                .ToList();

            ViewBag.Countries = new SelectList(countryList1, "CountryCode", "Name", selectedCountryCode);
            // If editing, pre-fill city & hotel dropdowns
            if (model.ReviewId > 0)
            {
                var hotel = _hoteldbcontext.Hotels.FirstOrDefault(h => h.Hid == model.Hid);
                if (hotel != null)
                {
                    // Get full country name from TP_CountryMaster
                    var countryName = _Dbcontext.TP_CountryMaster
                        .Where(c => c.CountryCode == hotel.CountryCode)
                        .Select(c => c.Name)
                        .FirstOrDefault();

                    // Store selected values for later use in the view
                    ViewBag.SelectedCountry = countryName;   // ✅ full country name now
                    ViewBag.SelectedCity = hotel.City;

                    // Countries (use full names)
                    var hotelCountryCodes = _hoteldbcontext.Hotels
                        .Select(h => h.CountryCode)
                        .Distinct()
                        .ToList();

                    // Step 2: Use those codes in Common DB query
                    var countries = _Dbcontext.TP_CountryMaster
                        .Where(c => hotelCountryCodes.Contains(c.CountryCode))
                        .Select(c => new { c.CountryCode, c.Name })
                        .OrderBy(c => c.Name)
                        .ToList();
                    ViewBag.Countries = new SelectList(countries, "CountryCode", "Name", hotel.CountryCode);

                    // Cities for this country
                    var cityList = _hoteldbcontext.Hotels
                        .Where(h => h.CountryCode == hotel.CountryCode)
                        .Select(h => h.City)
                        .Distinct()
                        .OrderBy(x => x)
                        .ToList();
                    ViewBag.Cities = new SelectList(cityList, hotel.City);

                    // Hotels for this city
                    var hotelList = _hoteldbcontext.Hotels
                        .Where(h => h.City == hotel.City && h.CountryCode == hotel.CountryCode)
                        .Select(h => new { h.Hid, h.Name })
                        .OrderBy(x => x.Name)
                        .ToList();
                    ViewBag.Hotels = new SelectList(hotelList, "Hid", "Name", model.Hid);
                }
            }

            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> CreateOrEditHotelReview(HotelReview model, IFormFile userImage, List<IFormFile> reviewImages, [FromServices] BlobStorageService _blobStorageService)
        {
            try
            {
                // Handle profile image
                if (userImage != null)
                {
                    string fileName = $"{_folderName}/Hotel/HotelReview/{Guid.NewGuid()}{Path.GetExtension(userImage.FileName)}";
                    using var stream = userImage.OpenReadStream();
                    var fileUrl = await _blobStorageService.UploadFileAsync(stream, fileName, userImage.ContentType);
                    model.UserImageUrl = fileUrl;
                }
                else if (!string.IsNullOrEmpty(Request.Form["ExistingUserImageUrl"]))
                {
                    model.UserImageUrl = Request.Form["ExistingUserImageUrl"];
                }

                if (reviewImages != null && reviewImages.Count > 0)
                {
                    model.ReviewImages = new List<string>();

                    foreach (var image in reviewImages)
                    {
                        string fileName = $"{_folderName}/Hotel/HotelReview/{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
                        using var stream = image.OpenReadStream();
                        var fileUrl = await _blobStorageService.UploadFileAsync(stream, fileName, image.ContentType);
                        model.ReviewImages.Add(fileUrl);
                    }

                    // Also add back existing ones (so they don't get lost)
                    if (Request.Form["ExistingReviewImages"].Count > 0)
                    {
                        model.ReviewImages.AddRange(Request.Form["ExistingReviewImages"].ToList());
                    }
                }
                else
                {
                    // If no new images, keep the existing ones
                    if (Request.Form["ExistingReviewImages"].Count > 0)
                    {
                        model.ReviewImages = Request.Form["ExistingReviewImages"].ToList();
                    }
                    else
                    {
                        model.ReviewImages = new List<string>();
                    }
                }

                if (model.ReviewId == 0)
                {
                    _repository.AddHotelReview(model);
                }
                else
                {
                    _repository.UpdateHotelReview(model);
                }

                return RedirectToAction("HotelReviewList");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "An error occurred while saving the review: " + ex.Message);
            }

            // Repopulate dropdowns if we need to return the view
            var hotelCountries = _hoteldbcontext.Hotels
                .Select(h => h.CountryCode)
                .Distinct()
                .ToList();

            // Step 2: Get matching countries from TP_CountryMaster (Common DB)
            var countryList = _Dbcontext.TP_CountryMaster
                .Where(c => hotelCountries.Contains(c.CountryCode))
                .Select(c => new { c.CountryCode, c.Name })
                .OrderBy(x => x.Name)
                .ToList();

            // Step 3: Assign to ViewBag
            ViewBag.Countries = new SelectList(countryList, "CountryCode", "Name");

            return View(model);
        }
        [HttpPost]
        public IActionResult DeleteHotelReview(int id)
        {
            _repository.DeleteHotelReview(id);
            return RedirectToAction("HotelReviewList");
        }
        [HttpGet]
        public IActionResult GetHotelsByCity(string countryCode, string city)
        {
            var hotels = _hoteldbcontext.Hotels
                .Where(h => h.CountryCode == countryCode && h.City == city)
                .Select(h => new
                {
                    hid = h.Hid,
                    name = h.Name
                })
                .OrderBy(h => h.name)
                .ToList();

            return Json(hotels);
        }
        public async Task<IActionResult> HotelReviewList(int page = 1, int pageSize = 10)
        {
            var result = await _repository.GetHotelReviewsAsync(page, pageSize);
            ViewBag.PageSize = pageSize;
            return View(result);
        }
        [HttpGet]
        public async Task<IActionResult> Create(int? id)
        {
            var countries = await _repository.GetAllCountriesAsync();
            ViewBag.Countries = new SelectList(countries, "CountryCode", "Name");

            if (id == null)  // New create
                return View();

            var existing = await _hoteldbcontext.CityDataFromCountryAndTypes.FindAsync(id);
            if (existing == null || !existing.StatusFlag)
                return NotFound();

            // Load types for selected country
            var types = await _repository.GetTypesByCountryAsync(existing.CountryCode);
            ViewBag.Types = types;

            // Load cities for selected country + type
            var cities = await _hoteldbcontext.Hotels
                .Where(h => h.CountryCode == existing.CountryCode && h.Kind == existing.Kind)
                .Select(h => h.City)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();
            ViewBag.Cities = cities;

            return View(existing);
        }
        [HttpGet]
        public async Task<JsonResult> GetTypes(string countryCode)
        {
            var types = await _repository.GetTypesByCountryAsync(countryCode);
            return Json(types);
        }
        public async Task<IActionResult> GetCity(string countryCode, string type)
        {
            var cities = await _hoteldbcontext.Hotels
                .Where(h => h.CountryCode == countryCode && h.Kind == type)
                .Select(h => h.City)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync();

            return Json(cities);
        }
        [HttpPost]
        public async Task<IActionResult> Create(int? id, CityDataFromCountryAndType dto, IFormFile cityImageFile, IFormFile cityMobileImageFile,
    [FromServices] BlobStorageService _blobStorageService)
        {
            const long maxFileSize = 200 * 1024; // 200 KB

            if (id == null) // new create
            {
                dto.StatusFlag = true;

                if (cityImageFile != null && cityImageFile.Length > 0)
                {
                    if (!cityImageFile.ContentType.StartsWith("image/"))
                        return Json(new { status = 0, message = "Invalid file type. Only images are allowed." });

                    if (cityImageFile.Length > maxFileSize)
                        return Json(new { status = 0, message = "File size exceeds 200 KB limit." });

                    string fileName = Path.Combine(_folderName, "Hotel", "CityDataFromCountryAndType",
                        Path.GetRandomFileName() + Path.GetExtension(cityImageFile.FileName)).Replace("\\", "/");

                    using var stream = cityImageFile.OpenReadStream();
                    dto.CityImage = await _blobStorageService.UploadFileAsync(stream, fileName, cityImageFile.ContentType);
                }

                // Mobile Image
                if (cityMobileImageFile != null && cityMobileImageFile.Length > 0)
                {
                    if (!cityMobileImageFile.ContentType.StartsWith("image/"))
                        return Json(new { status = 0, message = "Invalid file type. Only images are allowed." });

                    if (cityMobileImageFile.Length > maxFileSize)
                        return Json(new { status = 0, message = "Mobile image file size exceeds 200 KB limit." });

                    string mobileFileName = Path.Combine(_folderName, "Hotel", "CityDataFromCountryAndType", "Mobile",
                        Path.GetRandomFileName() + Path.GetExtension(cityMobileImageFile.FileName)).Replace("\\", "/");

                    using var stream = cityMobileImageFile.OpenReadStream();
                    dto.MobileImage = await _blobStorageService.UploadFileAsync(stream, mobileFileName, cityMobileImageFile.ContentType);
                }

                await _repository.SaveHotelDataAsync(dto);
                TempData["Success"] = "Hotel data saved successfully!";
            }
            else // update existing
            {
                var existing = await _hoteldbcontext.CityDataFromCountryAndTypes.FindAsync(id);
                if (existing == null || !existing.StatusFlag)
                    return NotFound();

                existing.CountryCode = dto.CountryCode;
                existing.Kind = dto.Kind;
                existing.CityName = dto.CityName;
                existing.AvgPrice = dto.AvgPrice;

                // Main Image
                if (cityImageFile != null && cityImageFile.Length > 0)
                {
                    if (!cityImageFile.ContentType.StartsWith("image/"))
                        return Json(new { status = 0, message = "Invalid file type. Only images are allowed." });

                    if (cityImageFile.Length > maxFileSize)
                        return Json(new { status = 0, message = "File size exceeds 200 KB limit." });

                    string fileName = Path.Combine(_folderName, "Hotel", "CityDataFromCountryAndType",
                        Path.GetRandomFileName() + Path.GetExtension(cityImageFile.FileName)).Replace("\\", "/");

                    using var stream = cityImageFile.OpenReadStream();
                    existing.CityImage = await _blobStorageService.UploadFileAsync(stream, fileName, cityImageFile.ContentType);
                }

                // Mobile Image
                if (cityMobileImageFile != null && cityMobileImageFile.Length > 0)
                {
                    if (!cityMobileImageFile.ContentType.StartsWith("image/"))
                        return Json(new { status = 0, message = "Invalid file type. Only images are allowed." });

                    if (cityMobileImageFile.Length > maxFileSize)
                        return Json(new { status = 0, message = "Mobile image file size exceeds 200 KB limit." });

                    string mobileFileName = Path.Combine(_folderName, "Hotel", "CityDataFromCountryAndType", "Mobile",
                        Path.GetRandomFileName() + Path.GetExtension(cityMobileImageFile.FileName)).Replace("\\", "/");

                    using var stream = cityMobileImageFile.OpenReadStream();
                    existing.MobileImage = await _blobStorageService.UploadFileAsync(stream, mobileFileName, cityMobileImageFile.ContentType);
                }

                await _hoteldbcontext.SaveChangesAsync();
                TempData["Success"] = "Hotel data updated successfully!";
            }

            return RedirectToAction("List");
        }
        public IActionResult List()
        {
            var data = _hoteldbcontext.CityDataFromCountryAndTypes
                .Where(h => h.StatusFlag)
                .OrderBy(h => h.CountryCode)
                .Select(h => new CityHotelViewModel
                {
                    Id = h.Id,
                    CountryCode = h.CountryCode,
                    Kind = h.Kind,
                    CityName = h.CityName,
                    AvgPrice = h.AvgPrice,
                    CityImage = h.CityImage,
                    MobileImage = h.MobileImage
                })
                .ToList();

            return View(data);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _hoteldbcontext.CityDataFromCountryAndTypes.FindAsync(id);
            if (existing == null)
                return NotFound();

            existing.StatusFlag = false; // soft delete
            await _hoteldbcontext.SaveChangesAsync();

            TempData["Success"] = "Hotel data deleted successfully!";
            return RedirectToAction("List");
        }
        int PageSize = 50;

        [HttpGet]
        public IActionResult AddCityIso(int page = 1, string searchTerm = "")
        {
            var query = _Dbcontext.TP_CityMaster
                .Where(c => !string.IsNullOrEmpty(c.Name))
                .Join(_Dbcontext.TP_CountryMaster,
                    city => city.CountryID,
                    country => country.ID,
                    (city, country) => new
                    {
                        city.Id,
                        city.Name,
                        city.ISO3,
                        CountryName = country.Name 
                    });

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(c => c.Name.Contains(searchTerm) || c.CountryName.Contains(searchTerm));
            }

            var totalCities = query.Count();
            var totalPages = (int)Math.Ceiling(totalCities / (double)PageSize);

            var cities = query
                .OrderBy(c => c.Name)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .Select(c => new CityIsoViewModel
                {
                    CityId = c.Id,
                    CityName = c.Name,
                    Iso3Code = c.ISO3,
                    CountryName = c.CountryName
                })
                .ToList();

            var viewModel = new CityIsoPagedViewModel
            {
                Cities = cities,
                CurrentPage = page,
                TotalPages = totalPages,
                PageSize = PageSize
            };

            ViewBag.SearchTerm = searchTerm;

            return View(viewModel);
        }

        [HttpPost]
        public IActionResult AddCityIso(CityIsoPagedViewModel model, string searchTerm = "")
        {
            foreach (var item in model.Cities)
            {
                var city = _Dbcontext.TP_CityMaster.FirstOrDefault(c => c.Id == item.CityId);
                if (city != null)
                {
                    city.ISO3 = item.Iso3Code;
                }
            }

            _Dbcontext.SaveChanges();

            return RedirectToAction("AddCityIso", new { page = model.CurrentPage, searchTerm });
        }
    }
}
