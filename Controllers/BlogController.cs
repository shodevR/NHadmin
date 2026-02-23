using ClosedXML.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using NHBackendMigration.Constant;
using NHBackendMigration.Interface;
using NHBackendMigration.Migrations.CouponDb;
using NHBackendMigration.Models;
using NHBackendMigration.Services;
using NHBackendMigration.ViewModel;
using NuGet.Protocol.Core.Types;
using System.ComponentModel.Design;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NHBackendMigration.Controllers
{
    public class BlogController : Controller
    {
        private readonly string _folderName = "nhmigration";

        private readonly IBlogRepository _repository;
        public List<SelectListItem> CountryEnumList;

        public BlogController(IBlogRepository repository)
        {
            _repository = repository;
            CountryEnumList = Enum.GetValues(typeof(CountryOriginEnum))
                        .Cast<CountryOriginEnum>()
                        .Select(e => new SelectListItem
                        {
                            Value = ((int)e).ToString(),
                            Text = e.ToString()
                        })
                        .ToList();
        }

        #region Blog
        //Blog Description
        public IActionResult Description(int BlogId)
        {
            if (BlogId <= 0)
            {
                return RedirectToAction("Index");
            }

            if (!_repository.GetBlogAvalableOrnot(BlogId))
            {
                return RedirectToAction("Index");
            }
            ViewBag.BlogId = BlogId;
            return View();
        }



        [HttpPost]
        public async Task<IActionResult> CreateUpdatBlog(BlogDetailDTO model, IFormFile BannerImage, IFormFile Thumbnail, [FromServices] BlobStorageService _blobStorageService)
        {

            ResponseModel responseModel = new ResponseModel();
            const long maxFileSize = 200 * 1024;
            try
            {
                ResponseModel data = _repository.CreateUpdatBlog(model);
                if (data.Status != "success")
                {
                    return Json(data);
                }

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Data = data.Data;
                responseModel.Message = data.Message;

                int blogId = (int)data.Data;
                string bannerPath;
                string thumbnailPath;
                bool uplodeImg = false;

                BlogImgDTO blogImg = new BlogImgDTO();
                blogImg.BlogId = blogId;

                if (BannerImage != null)
                {
                    if (!BannerImage.ContentType.StartsWith("image/"))
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Invalid Banner Image type. Only images are allowed.";
                        return Json(responseModel);
                    }
                    else if (BannerImage.Length > maxFileSize)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Banner Image size exceeds 200 KB limit.";
                        return Json(responseModel);
                    }

                    bannerPath = Path.Combine(_folderName, "Blog", "BlogBannerImages", blogImg.BlogId.ToString(), Path.GetRandomFileName() + Path.GetExtension(BannerImage.FileName))
                                  .Replace("\\", "/");

                    using var streamBI = BannerImage.OpenReadStream();
                    var fileUrlBI = await _blobStorageService.UploadFileAsync(streamBI, bannerPath, BannerImage.ContentType);

                    blogImg.BannerImage = bannerPath;

                    uplodeImg = true;
                }

                if(Thumbnail!=null)
                {

                    if (!Thumbnail.ContentType.StartsWith("image/"))
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Invalid Thumbnail Image type. Only images are allowed.";
                        return Json(responseModel);
                    }
                    if (Thumbnail.Length > maxFileSize)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Thumbnail Image size exceeds 200 KB limit.";
                        return Json(responseModel);
                    }

                    thumbnailPath = Path.Combine(_folderName, "Blog", "BlogThumbnailImages", blogImg.BlogId.ToString(), Path.GetRandomFileName() + Path.GetExtension(Thumbnail.FileName))
                                     .Replace("\\", "/");
                    using var streamTI = Thumbnail.OpenReadStream();
                    var fileUrlTI = await _blobStorageService.UploadFileAsync(streamTI, thumbnailPath, Thumbnail.ContentType);

                    blogImg.Thumbnail = thumbnailPath;

                    uplodeImg = true;

                }
                if(uplodeImg)
                {
                    var imgRes=_repository.SaveBlogImg(blogImg);
                    if(imgRes.Status!= "success")
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = $"Blog saved but image update failed: {imgRes.Message}";
                        return Json(responseModel);
                    }
                    responseModel.Message += " & Images uploaded successfully.";
                }
                return Json(responseModel);
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = $"Error: {ex.Message}";
                return Json(responseModel);
            }
        }

        //public async Task<IActionResult> SaveBlog(BlogDetailDTO model, IFormFile BannerImage, IFormFile Thumbnail, [FromServices] BlobStorageService _blobStorageService)
        //{

        //    ResponseModel responseModel = new ResponseModel();
        //    const long maxFileSize = 200 * 1024;

        //    if (BannerImage == null)
        //    {
        //        return Json(new { status = 0, message = "Banner Image not selected." });
        //    }
        //    if (Thumbnail == null)
        //    {
        //        return Json(new { status = 0, message = "Thumbnail Image not selected." });
        //    }
        //    try
        //    {

        //        if (!BannerImage.ContentType.StartsWith("image/"))
        //        {
        //            responseModel.Status = StatusEnums.error.ToString();
        //            responseModel.Message = "Invalid Banner Image type. Only images are allowed.";
        //            return Json(responseModel);
        //        }
        //        if (BannerImage.Length > maxFileSize)
        //        {
        //            responseModel.Status = StatusEnums.error.ToString();
        //            responseModel.Message = "Banner Image size exceeds 200 KB limit.";
        //            return Json(responseModel);
        //        }
        //        if (!Thumbnail.ContentType.StartsWith("image/"))
        //        {
        //            responseModel.Status = StatusEnums.error.ToString();
        //            responseModel.Message = "Invalid Thumbnail Image type. Only images are allowed.";
        //            return Json(responseModel);
        //        }
        //        if (Thumbnail.Length > maxFileSize)
        //        {
        //            responseModel.Status = StatusEnums.error.ToString();
        //            responseModel.Message = "Thumbnail Image size exceeds 200 KB limit.";
        //            return Json(responseModel);
        //        }


        //        // Generate a unique file name
        //        string BIName = Path.Combine(_folderName, "Blog", "BlogBannerImages", "@ID", Path.GetRandomFileName() + Path.GetExtension(BannerImage.FileName))
        //                          .Replace("\\", "/");
        //        string TIName = Path.Combine(_folderName, "Blog", "BlogThumbnailImages", "@ID", Path.GetRandomFileName() + Path.GetExtension(Thumbnail.FileName))
        //                         .Replace("\\", "/");

        //        model.Thumbnail = TIName;
        //        model.BannerImage = BIName;
        //        responseModel = SaveBlog(model);


        //        if (responseModel.Status != "success")
        //        {
        //            return Json(responseModel);
        //        }
        //        var res = (BlogDetailDTO)responseModel.Data;
        //        BIName = res.BannerImage;
        //        TIName = res.Thumbnail;




        //        using var streamBI = BannerImage.OpenReadStream();
        //        var fileUrlBI = await _blobStorageService.UploadFileAsync(streamBI, BIName, BannerImage.ContentType);

        //        using var streamTI = Thumbnail.OpenReadStream();
        //        var fileUrlTI = await _blobStorageService.UploadFileAsync(streamTI, TIName, Thumbnail.ContentType);


        //        responseModel.Status = StatusEnums.success.ToString();
        //        responseModel.Message = responseModel.Message;
        //        responseModel.Data = res.BlogId;
        //        return Json(responseModel);
        //    }
        //    catch (Exception ex)
        //    {
        //        responseModel.Status = StatusEnums.error.ToString();
        //        responseModel.Message = $"Error: {ex.Message}";
        //        return Json(responseModel);
        //    }
        //}
       
        
        //public async Task<IActionResult> UpdateBlog(BlogDetailDTO model, IFormFile BannerImage, IFormFile Thumbnail, [FromServices] BlobStorageService _blobStorageService)
        //{
        //    ResponseModel responseModel = new ResponseModel();
        //    const long maxFileSize = 200 * 1024;
        //    try
        //    {

        //        if (BannerImage != null)
        //        {
        //            if (!BannerImage.ContentType.StartsWith("image/"))
        //            {
        //                responseModel.Status = StatusEnums.error.ToString();
        //                responseModel.Message = "Invalid Banner Image type. Only images are allowed.";
        //                return Json(responseModel);
        //            }
        //            if (BannerImage.Length > maxFileSize)
        //            {
        //                responseModel.Status = StatusEnums.error.ToString();
        //                responseModel.Message = "Banner Image size exceeds 200 KB limit.";
        //                return Json(responseModel);
        //            }
        //            string BIName = Path.Combine(_folderName, "Blog", "BlogBannerImages", model.BlogId.ToString(), Path.GetRandomFileName() + Path.GetExtension(BannerImage.FileName))
        //        .Replace("\\", "/");


        //            model.BannerImage = BIName;
        //        }
        //        if (Thumbnail != null)
        //        {
        //            if (!Thumbnail.ContentType.StartsWith("image/"))
        //            {
        //                responseModel.Status = StatusEnums.error.ToString();
        //                responseModel.Message = "Invalid Thumbnail Image type. Only images are allowed.";
        //                return Json(responseModel);
        //            }
        //            if (Thumbnail.Length > maxFileSize)
        //            {
        //                responseModel.Status = StatusEnums.error.ToString();
        //                responseModel.Message = "Thumbnail Image size exceeds 200 KB limit.";
        //                return Json(responseModel);
        //            }
        //            string TIName = Path.Combine(_folderName, "Blog", "BlogThumbnailImages", model.BlogId.ToString(), Path.GetRandomFileName() + Path.GetExtension(Thumbnail.FileName))
        //                     .Replace("\\", "/");

        //            model.Thumbnail = TIName;

        //        }

        //        responseModel = SaveBlog(model);
        //        if (responseModel.Status != "success")
        //        {
        //            return Json(responseModel);
        //        }
        //        if (BannerImage != null)
        //        {
        //            using var streamBI = BannerImage.OpenReadStream();
        //            var fileUrlBI = await _blobStorageService.UploadFileAsync(streamBI, model.BannerImage, BannerImage.ContentType);
        //        }
        //        if (Thumbnail != null)
        //        {
        //            using var streamTI = Thumbnail.OpenReadStream();
        //            var fileUrlTI = await _blobStorageService.UploadFileAsync(streamTI, model.Thumbnail, Thumbnail.ContentType);
        //        }
        //        responseModel.Status = StatusEnums.success.ToString();
        //        responseModel.Message = responseModel.Message;
        //        responseModel.Data = model.BlogId;
        //        return Json(responseModel);
        //    }
        //    catch (Exception ex)
        //    {
        //        responseModel.Status = StatusEnums.error.ToString();
        //        responseModel.Message = $"Error: {ex.Message}";
        //        return Json(responseModel);
        //    }
        //}


        //private ResponseModel SaveBlog(BlogDetailDTO model)
        //{
        //    return _repository.SaveBlog(model);
        //}


        public async Task<IActionResult> Create(int BlogId = 0)
        {

            var model = new BlogDetailDTO();
            ResponseModel data = _repository.GetMasterCategoryDropdown();
            List<BlogCategoryMasterDTO> CatData = new List<BlogCategoryMasterDTO>();
            CatData = (List<BlogCategoryMasterDTO>)data.Data;
            ViewBag.CateoryList = CatData;
            ViewBag.CountryEnum = CountryEnumList;
            //data = _repository.GetRegionDropdown();
            //List<BlogRegionMasterDTO> ResData = new List<BlogRegionMasterDTO>();
            //ResData = (List<BlogRegionMasterDTO>)data.Data;
            //ViewBag.RegionList = ResData;

            ViewBag.country = Commonbase.GetCountry();

            if (BlogId != 0)
                model = _repository.GetBlogDetailByIdAsync(BlogId);

            int CountryId = (int)(model.CountryId != null ? model.CountryId : 0);
            ViewBag.city = Commonbase.GetCity(CountryId);
            ViewBag.Author = _repository.GetAuthorList();

            return View(model);  // This will return the Create.cshtml view
        }
        public IActionResult Index()
        {
            ResponseModel data = _repository.GetMasterCategoryDropdown();
            List<BlogCategoryMasterDTO> CatData = new List<BlogCategoryMasterDTO>();
            CatData = (List<BlogCategoryMasterDTO>)data.Data;
            ViewBag.CateoryList = CatData;


            data = _repository.GetRegionDropdown();
            List<BlogRegionMasterDTO> ResData = new List<BlogRegionMasterDTO>();
            ResData = (List<BlogRegionMasterDTO>)data.Data;
            ViewBag.RegionList = ResData;


            return View();
        }
        [HttpGet]
        public JsonResult GetBlogList(int CategoryId, int Region, int IsPublish, string SearchText, int CountryOrigin)
        {
            ResponseModel data = _repository.GetBlogList(CategoryId, Region, IsPublish, SearchText, CountryOrigin);
            return Json(data.Data);
        }
        [HttpPost]
        public IActionResult ExportBlog(int CategoryId, int Region, int IsPublish, string SearchText, int CountryOrigin)
        {
            //sStaycationList.PageSize = 0;
            //sStaycationList.PageId = 0;
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("BlogList");
                //SStaycationList sStaycationList = new SStaycationList();
                ResponseModel obj_RS = _repository.GetBlogList(CategoryId, Region, IsPublish, SearchText, CountryOrigin);
                List<BlogListItem> data = (List<BlogListItem>)obj_RS.Data;
                //List<BookingViewData> data = _repository.GetBookings(0, FromDate, ToDate, "", "", 10000000, 1).Result;
                // Add headers
                worksheet.Cell(1, 1).Value = "Blog Id";
                worksheet.Cell(1, 2).Value = "Title";
                worksheet.Cell(1, 3).Value = "Slug";
                worksheet.Cell(1, 4).Value = "Category";
                worksheet.Cell(1, 5).Value = "Region";
                worksheet.Cell(1, 6).Value = "Published";
                worksheet.Cell(1, 7).Value = "Status";
                worksheet.Cell(1, 8).Value = "CountryOrigin";

                // Add data
                for (int i = 0; i < data.Count; i++)
                {
                    var item = data[i];
                    worksheet.Cell(i + 2, 1).Value = item.BlogId;
                    worksheet.Cell(i + 2, 2).Value = item.Title;
                    worksheet.Cell(i + 2, 3).Value = item.Slug;
                    worksheet.Cell(i + 2, 4).Value = item.Categories;
                    worksheet.Cell(i + 2, 5).Value = item.Regions;
                    worksheet.Cell(i + 2, 6).Value = item.IsPublished;
                    worksheet.Cell(i + 2, 7).Value = item.StatusFlag;
                    worksheet.Cell(i + 2, 8).Value = item.CountryOrigin;

                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    stream.Position = 0;
                    return File(stream.ToArray(),
                                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                "BlogList.xlsx");
                }
            }
        }
        public JsonResult UpdateBlogStatus(int BlogId, bool NewStatus)
        {
            var response = _repository.UpdateBlogStatus(BlogId, NewStatus);
            return Json(response);
        }

        #endregion

        #region CategoryMaster

        public IActionResult CategoryMaster()
        {
            var data = _repository.GetRegionDropdown();
            List<BlogRegionMasterDTO> ResData = new List<BlogRegionMasterDTO>();
            ResData = (List<BlogRegionMasterDTO>)data.Data;
            ViewBag.RegionList = ResData;

            return View();
        }
        [HttpGet]
        public JsonResult GetMasterCategory()
        {
            ResponseModel data = _repository.GetMasterCategory();
            List<BlogCategoryMasterDTO> res = new List<BlogCategoryMasterDTO>();
            res = (List<BlogCategoryMasterDTO>)data.Data;
            return Json(res);
        }
        public async Task<IActionResult> SaveCategoryMaster(List<IFormFile> files, string categoryName, int? categoryId, string tags, string BannerAlt, IFormFile BannerImagefiles, [FromServices] BlobStorageService _blobStorageService)
        {
            ResponseModel responseModel = new ResponseModel();
            const long maxFileSize = 200 * 1024;

            if (files == null || files.Count == 0)
            {
                return Json(new { status = 0, message = "No files selected." });
            }
            if (BannerImagefiles == null)
            {
                return Json(new { status = 0, message = "select banner image " });
            }

            try
            {
                if (!BannerImagefiles.ContentType.StartsWith("image/"))
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Invalid file type. Only images are allowed.";
                    return Json(responseModel);
                }
                if (BannerImagefiles.Length > maxFileSize)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "File size exceeds 200 KB limit.";
                    return Json(responseModel);
                }
                // Generate a unique file name
                string fileNameBanner = Path.Combine(_folderName, "Blog", "CategoryBannerImages", Path.GetRandomFileName() + Path.GetExtension(BannerImagefiles.FileName))
                                  .Replace("\\", "/");

                using var streambanner = BannerImagefiles.OpenReadStream();
                var fileUrlBanner = await _blobStorageService.UploadFileAsync(streambanner, fileNameBanner, BannerImagefiles.ContentType);

                foreach (var file in files)
                {

                    if (!file.ContentType.StartsWith("image/"))
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Invalid file type. Only images are allowed.";
                        return Json(responseModel);
                    }
                    if (file.Length > maxFileSize)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "File size exceeds 200 KB limit.";
                        return Json(responseModel);
                    }
                    // Generate a unique file name
                    string fileName = Path.Combine(_folderName, "Blog", "CategoryImages", "@ID", Path.GetRandomFileName() + Path.GetExtension(file.FileName))
                                      .Replace("\\", "/");

                    responseModel = SaveCategory(categoryName, fileName, categoryId, tags, BannerAlt, fileNameBanner);
                    if (responseModel.Status != "success")
                    {
                        return Json(responseModel);
                    }
                    fileName = responseModel.Data.ToString();




                    using var stream = file.OpenReadStream();
                    var fileUrl = await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);

                }
                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "Category saved successfully.";
                return Json(responseModel);
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = $"Error: {ex.Message}";
                return Json(responseModel);
            }
        }
        public async Task<IActionResult> UpdateCategoryMaster(List<IFormFile> files, string categoryName, int? categoryId, string tags, string BannerAlt, IFormFile BannerImagefiles, [FromServices] BlobStorageService _blobStorageService)
        {



            ResponseModel responseModel = new ResponseModel();
            const long maxFileSize = 200 * 1024;
            string fileName = "";
            string fileNameBanner = "";


            try
            {
                if (BannerImagefiles != null)
                {
                    if (!BannerImagefiles.ContentType.StartsWith("image/"))
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Invalid file type. Only images are allowed.";
                        return Json(responseModel);
                    }
                    if (BannerImagefiles.Length > maxFileSize)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "File size exceeds 200 KB limit.";
                        return Json(responseModel);
                    }
                    // Generate a unique file name
                    fileNameBanner = Path.Combine(_folderName, "Blog", "CategoryBannerImages", Path.GetRandomFileName() + Path.GetExtension(BannerImagefiles.FileName))
                                      .Replace("\\", "/");

                    using var streambanner = BannerImagefiles.OpenReadStream();
                    var fileUrlBanner = await _blobStorageService.UploadFileAsync(streambanner, fileNameBanner, BannerImagefiles.ContentType);
                }
                foreach (var file in files)
                {

                    if (!file.ContentType.StartsWith("image/"))
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Invalid file type. Only images are allowed.";
                        return Json(responseModel);
                    }
                    if (file.Length > maxFileSize)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "File size exceeds 200 KB limit.";
                        return Json(responseModel);
                    }
                    // Generate a unique file name
                    fileName = Path.Combine(_folderName, "Blog", "CategoryImages", categoryId.ToString(), Path.GetRandomFileName() + Path.GetExtension(file.FileName))
                                     .Replace("\\", "/");

                    using var stream = file.OpenReadStream();
                    var fileUrl = await _blobStorageService.UploadFileAsync(stream, fileName, file.ContentType);
                }

                responseModel = SaveCategory(categoryName, fileName, categoryId, tags, BannerAlt, fileNameBanner);
                if (responseModel.Status != "success")
                {
                    return Json(responseModel);
                }






                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = responseModel.Message;
                return Json(responseModel);
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = $"Error: {ex.Message}";
                return Json(responseModel);
            }
        }
        private ResponseModel SaveCategory(string categoryName, string fileName, int? categoryId, string tags, string BannerAlt, string BannerImage)
        {
            BlogCategoryMasterDTO categoryMaster = new BlogCategoryMasterDTO();
            categoryMaster.CategoryName = categoryName;
            categoryMaster.CategoryImage = fileName;
            categoryMaster.Tags = tags;
            categoryMaster.CategoryId = Convert.ToInt32(categoryId);
            categoryMaster.BannerAlt = BannerAlt;
            categoryMaster.BannerImagePath = BannerImage;
            return _repository.SaveCategory(categoryMaster);
        }
        [HttpGet]
        public JsonResult GetMasterCategoryById(int id)
        {
            return Json(_repository.GetCategoryById(id));
        }
        public JsonResult UpdateCategoryMasterStatus(int CategoryId, bool NewStatus)
        {
            var response = _repository.UpdateCategoryMasterStatus(CategoryId, NewStatus);
            return Json(response);
        }

        #endregion

        #region Blog Comments
        public IActionResult BlogComment()
        {
            return View();
        }
        [HttpGet]
        public JsonResult GetBlogComments()
        {
            ResponseModel data = _repository.GetBlogComments();
            List<BlogCommentDTO> res = new List<BlogCommentDTO>();
            res = (List<BlogCommentDTO>)data.Data;
            return Json(res);
        }
        [HttpPost]
        public JsonResult UpdateBlogCommentStatus(int CommentId, bool NewStatus)
        {
            var response = _repository.UpdateBlogCommentStatus(CommentId, NewStatus);
            return Json(response);
        }

        #endregion

        #region MasterRegion
        public IActionResult RegionMaster()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetMasterRegion()
        {
            ResponseModel data = _repository.GetRegion();
            List<BlogRegionMasterDTO> res = new List<BlogRegionMasterDTO>();
            res = (List<BlogRegionMasterDTO>)data.Data;
            return Json(res);
        }

        [HttpPost]
        public JsonResult SaveMasterRegion(BlogRegionMasterDTO model)
        {

            return Json(_repository.SaveRegion(model));
        }

        [HttpGet]
        public JsonResult GetMasterRegionById(int id)
        {
            return Json(_repository.GetRegionById(id));
        }
        public JsonResult UpdateRegionStatus(int RegionId, bool NewStatus)
        {
            var response = _repository.UpdateRegionStatus(RegionId, NewStatus);
            return Json(response);
        }

        #endregion
        #region Faq

        public IActionResult Faq(int BlogId)
        {
            if (BlogId <= 0)
            {
                return RedirectToAction("Index");
            }

            if (!_repository.GetBlogAvalableOrnot(BlogId))
            {
                return RedirectToAction("Index");
            }
            ViewBag.BlogId = BlogId;
            return View();
        }

        [HttpGet]
        public IActionResult GetBlogFaq(int BlogId)
        {
            var BlogDescription = _repository.GetBlogFaq(BlogId);
            return Ok(BlogDescription);
        }

        [HttpGet]
        public IActionResult RemoveAllBlogFaq(int blogId)
        {
            var result = _repository.RemoveAllBlogFaq(blogId);
            return Ok(result);
        }


        [HttpPost]
        public async Task<IActionResult> SaveBlogFaq()
        {
            ResponseModel responseModel = new ResponseModel();
            string requestBody;

            using (var reader = new StreamReader(Request.Body))
            {
                requestBody = await reader.ReadToEndAsync();
            }

            List<BlogFaqDTO> sData;
            try
            {
                sData = JsonConvert.DeserializeObject<List<BlogFaqDTO>>(requestBody);
            }
            catch (Newtonsoft.Json.JsonException)
            {
                responseModel.Status = "error";
                responseModel.Message = "Invalid JSON format!";
                return Json(responseModel);
            }

            if (sData == null || sData[0].BlogId == 0)
            {
                responseModel.Status = "error";
                responseModel.Message = "Invalid Blog Id or missing data!";
                return Json(responseModel);
            }

            // Call repository method and handle the response
            ResponseModel repoResponse = _repository.AddFaq(sData);

            if (repoResponse == null)
            {
                responseModel.Status = "error";
                responseModel.Message = "Failed to save Blog description!";
                return Json(responseModel);
            }

            return Json(repoResponse);
        }
        #endregion

        #region TravelGuide
        public async Task<IActionResult> TravelGuideCreate(int TravelGuideId = 0)
        {

            var model = new TravelGuideDTO();
            ViewBag.CountryList = Commonbase.GetCountry();
            ViewBag.CountryEnum = CountryEnumList;

            if (TravelGuideId != 0)
                model = _repository.GetTravelGuideDetailById(TravelGuideId);

            int CountryId = (int)(model.CountryId != null ? model.CountryId : 0);
            ViewBag.city = Commonbase.GetCity(CountryId);
            ViewBag.Tags = _repository.GetTagsByCatID(6).Data;

            return View(model);  // This will return the Create.cshtml view
        }

        [HttpPost]
        public async Task<IActionResult> SaveTravelGuide(TravelGuideDTO model, IFormFile BannerImage, IFormFile ThumbnailImage, [FromServices] BlobStorageService _blobStorageService)
        {

            ResponseModel responseModel = new ResponseModel();
            const long maxFileSize = 200 * 1024;

            if (BannerImage == null)
            {
                return Json(new { status = 0, message = "Banner Image not selected." });
            }
            if (ThumbnailImage == null)
            {
                return Json(new { status = 0, message = "Thumbnail Image not selected." });
            }
            try
            {



                if (!BannerImage.ContentType.StartsWith("image/"))
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Invalid Banner Image type. Only images are allowed.";
                    return Json(responseModel);
                }
                if (BannerImage.Length > maxFileSize)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Banner Image size exceeds 200 KB limit.";
                    return Json(responseModel);
                }
                if (!ThumbnailImage.ContentType.StartsWith("image/"))
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Invalid Thumbnail Image type. Only images are allowed.";
                    return Json(responseModel);
                }
                if (ThumbnailImage.Length > maxFileSize)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Thumbnail Image size exceeds 200 KB limit.";
                    return Json(responseModel);
                }


                // Generate a unique file name
                string BIName = Path.Combine(_folderName, "TravelGuide", "BannerImages", "@ID", Path.GetRandomFileName() + Path.GetExtension(BannerImage.FileName))
                                  .Replace("\\", "/");
                string TIName = Path.Combine(_folderName, "TravelGuide", "ThumbnailImages", "@ID", Path.GetRandomFileName() + Path.GetExtension(ThumbnailImage.FileName))
                                 .Replace("\\", "/");

                model.ThumbnailImage = TIName;
                model.BannerImage = BIName;
                responseModel = SaveTravelGuide(model);


                if (responseModel.Status != "success")
                {
                    return Json(responseModel);
                }
                var res = (TravelGuideDTO)responseModel.Data;
                BIName = res.BannerImage;
                TIName = res.ThumbnailImage;




                using var streamBI = BannerImage.OpenReadStream();
                var fileUrlBI = await _blobStorageService.UploadFileAsync(streamBI, BIName, BannerImage.ContentType);

                using var streamTI = ThumbnailImage.OpenReadStream();
                var fileUrlTI = await _blobStorageService.UploadFileAsync(streamTI, TIName, ThumbnailImage.ContentType);


                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "Travel Guide saved successfully.";
                return Json(responseModel);
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = $"Error: {ex.Message}";
                return Json(responseModel);
            }
        }
        public async Task<IActionResult> UpdateTravelGuide(TravelGuideDTO model, IFormFile BannerImage, IFormFile ThumbnailImage, [FromServices] BlobStorageService _blobStorageService)
        {



            ResponseModel responseModel = new ResponseModel();
            const long maxFileSize = 200 * 1024;



            try
            {

                if (BannerImage != null)
                {
                    if (!BannerImage.ContentType.StartsWith("image/"))
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Invalid Banner Image type. Only images are allowed.";
                        return Json(responseModel);
                    }
                    if (BannerImage.Length > maxFileSize)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Banner Image size exceeds 200 KB limit.";
                        return Json(responseModel);
                    }
                    string BIName = Path.Combine(_folderName, "TravelGuide", "BannerImages", model.TravelGuideId.ToString(), Path.GetRandomFileName() + Path.GetExtension(BannerImage.FileName))
                .Replace("\\", "/");

                    using var streamBI = BannerImage.OpenReadStream();
                    var fileUrlBI = await _blobStorageService.UploadFileAsync(streamBI, BIName, BannerImage.ContentType);
                    model.BannerImage = BIName;


                }
                if (ThumbnailImage != null)
                {
                    if (!ThumbnailImage.ContentType.StartsWith("image/"))
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Invalid Thumbnail Image type. Only images are allowed.";
                        return Json(responseModel);
                    }
                    if (ThumbnailImage.Length > maxFileSize)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Thumbnail Image size exceeds 200 KB limit.";
                        return Json(responseModel);
                    }
                    string TIName = Path.Combine(_folderName, "TravelGuide", "ThumbnailImages", model.TravelGuideId.ToString(), Path.GetRandomFileName() + Path.GetExtension(ThumbnailImage.FileName))
                             .Replace("\\", "/");
                    using var streamTI = ThumbnailImage.OpenReadStream();
                    var fileUrlTI = await _blobStorageService.UploadFileAsync(streamTI, TIName, ThumbnailImage.ContentType);
                    model.ThumbnailImage = TIName;

                }


                responseModel = SaveTravelGuide(model);
                if (responseModel.Status != "success")
                {
                    return Json(responseModel);
                }






                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "Travel Guide saved successfully.";
                return Json(responseModel);
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = $"Error: {ex.Message}";
                return Json(responseModel);
            }
        }
        private ResponseModel SaveTravelGuide(TravelGuideDTO model)
        {
            return _repository.SaveTravelGuide(model);
        }
        public IActionResult TravelGuideIndex()
        {
            ViewBag.CountryList = Commonbase.GetCountry();

            return View();
        }
        public JsonResult GetTravelGuideList(int CountryId, int StateId, int CityId, int IsPublish, string SearchText, int countryOrigin)
        {
            ResponseModel data = _repository.GetTravelGuideList(CountryId, StateId, CityId, IsPublish, SearchText, countryOrigin);
            return Json(data.Data);
        }
        [HttpPost]
        public IActionResult ExportTravelGuide(int CountryId, int StateId, int CityId, int IsPublish, string SearchText, int countryOrigin)
        {
            //sStaycationList.PageSize = 0;
            //sStaycationList.PageId = 0;
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("TravelGuideList");
                //SStaycationList sStaycationList = new SStaycationList();
                ResponseModel obj_RS = _repository.GetTravelGuideList(CountryId, StateId, CityId, IsPublish, SearchText, countryOrigin);
                List<TravelGuideViewModel> data = (List<TravelGuideViewModel>)obj_RS.Data;
                //List<BookingViewData> data = _repository.GetBookings(0, FromDate, ToDate, "", "", 10000000, 1).Result;
                // Add headers
                worksheet.Cell(1, 1).Value = "Travel Guard Id";
                worksheet.Cell(1, 2).Value = "Title";
                worksheet.Cell(1, 3).Value = "Slug";
                worksheet.Cell(1, 4).Value = "Thumbnail";
                worksheet.Cell(1, 5).Value = "IsPublished";
                worksheet.Cell(1, 6).Value = "StatusFlag";
                worksheet.Cell(1, 7).Value = "Country";
                worksheet.Cell(1, 8).Value = "City";
                worksheet.Cell(1, 9).Value = "CountryOrigin";

                // Add data
                for (int i = 0; i < data.Count; i++)
                {
                    var item = data[i];
                    worksheet.Cell(i + 2, 1).Value = item.TravelGuideId;
                    worksheet.Cell(i + 2, 2).Value = item.Title;
                    worksheet.Cell(i + 2, 3).Value = item.Slug;
                    worksheet.Cell(i + 2, 4).Value = item.ThumbnailImage;
                    worksheet.Cell(i + 2, 5).Value = item.IsPublished;
                    worksheet.Cell(i + 2, 6).Value = item.StatusFlag;
                    worksheet.Cell(i + 2, 7).Value = item.Country;
                    worksheet.Cell(i + 2, 8).Value = item.City;
                    worksheet.Cell(i + 2, 9).Value = item.CountryOrigin;

                }

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    stream.Position = 0;
                    return File(stream.ToArray(),
                                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                                "TravelGuideList.xlsx");
                }
            }
        }

        public JsonResult UpdateTravelGuideStatus(int TravelGuideId, bool NewStatus)
        {
            var response = _repository.UpdateTravelGuideStatus(TravelGuideId, NewStatus);
            return Json(response);
        }

        public IActionResult GetTravelGuideDescription(int TravelGuideId)
        {
            var TravelGuideDescription = _repository.GetTravelGuideDescription(TravelGuideId);
            return Ok(TravelGuideDescription);
        }

        [HttpPost]
        public async Task<IActionResult> SaveTravelGuideDescription()
        {
            ResponseModel responseModel = new ResponseModel();
            string requestBody;

            using (var reader = new StreamReader(Request.Body))
            {
                requestBody = await reader.ReadToEndAsync();
            }

            // Manually deserialize the JSON string into TravelGuideDescriptionEnt
            List<TravelGuideDescriptionDTO> sData;
            try
            {
                sData = JsonConvert.DeserializeObject<List<TravelGuideDescriptionDTO>>(requestBody);
            }
            catch (Newtonsoft.Json.JsonException)
            {
                responseModel.Status = "error";
                responseModel.Message = "Invalid JSON format!";
                return Json(responseModel);
            }

            if (sData == null || sData[0].TravelGuideId == 0)
            {
                responseModel.Status = "error";
                responseModel.Message = "Invalid Travel Guide Id or missing data!";
                return Json(responseModel);
            }

            // Call repository method and handle the response
            ResponseModel repoResponse = _repository.AddTravelGuideDescription(sData);

            if (repoResponse == null)
            {
                responseModel.Status = "error";
                responseModel.Message = "Failed to save TravelGuide description!";
                return Json(responseModel);
            }

            return Json(repoResponse);
        }
        public IActionResult TravelGuideDescription(int TravelGuideId)
        {
            if (TravelGuideId <= 0)
            {
                return RedirectToAction("TravelGuideIndex");
            }

            if (!_repository.GetTravelGuideAvailableOrNot(TravelGuideId))
            {
                return RedirectToAction("TravelGuideIndex");
            }
            ViewBag.TravelGuideId = TravelGuideId;
            return View();
        }

        public IActionResult TravelGuideListDesc(int DescriptionId, string DescriptionTitle)
        {
            if (DescriptionId <= 0)
            {
                return RedirectToAction("TravelGuideIndex");
            }

            if (!_repository.GetTGDescAvailableOrNot(DescriptionId))
            {
                return RedirectToAction("TravelGuideIndex");
            }
            ViewBag.DescriptionId = DescriptionId;
            ViewBag.DescriptionTitle = DescriptionTitle;

            return View();
        }
        public IActionResult GetTravelGuideDescList(int DescriptionId)
        {
            var TravelGuideDescription = _repository.GetTravelGuideDescList(DescriptionId);
            return Ok(TravelGuideDescription);
        }

        [HttpPost]
        public async Task<IActionResult> SaveTravelGuideDescList(IFormCollection form, [FromServices] BlobStorageService _blobStorageService)
        {
            ResponseModel responseModel = new ResponseModel();
            var descriptionList = new List<TravelGuideDescListDTO>();
            int mainDescriptionIdnew = 0;
            try
            {
                int i = 1;
                int j = 1;

                while (form.ContainsKey($"Descriptions[{i}].listDetail"))
                {
                    var data = GetTGDescListImagesPath(Convert.ToInt32(form[$"Descriptions[{i}].listId"]), form.Files[$"Descriptions[{i}].Image"]);
                    if (data.Status == "error")
                    {
                        responseModel.Status = data.Status;
                        responseModel.Message = data.Message;
                        return Json(responseModel);

                    }
                    if (form[$"Descriptions[{i}].imageAltText"] == "")
                    {
                        responseModel.Status = "error";
                        responseModel.Message = "Please type Alt Text";
                        return Json(responseModel);
                    }

                    i++;
                }
                int.TryParse(form["DescriptionId"], out int mainDescriptionId);

                mainDescriptionIdnew= mainDescriptionId;
                while (form.ContainsKey($"Descriptions[{j}].listDetail"))
                {
                    var dto = new TravelGuideDescListDTO
                    {
                        ListId = int.TryParse(form[$"Descriptions[{j}].listId"], out var listIdVal) ? listIdVal : 0,
                        DescriptionId = int.TryParse(form[$"Descriptions[{j}].descriptionId"], out var descIdVal) ? descIdVal : mainDescriptionId,
                        ListDetail = form[$"Descriptions[{j}].listDetail"],
                        Slug = "",
                        ImageAltText = form[$"Descriptions[{j}].imageAltText"],
                        StatusFlag = true,
                        Image = form.Files[$"Descriptions[{j}].Image"],
                        ImagePath = Convert.ToString(GetTGDescListImagesPath(Convert.ToInt32(form[$"Descriptions[{j}].listId"]), form.Files[$"Descriptions[{j}].Image"]).Data)
                    };

                    descriptionList.Add(dto);
                    j++;
                }
            }
            catch (Newtonsoft.Json.JsonException)
            {
                responseModel.Status = "error";
                responseModel.Message = "Invalid  format!";
                return Json(responseModel);
            }



            ResponseModel repoResponse = _repository.AddTravelGuideDescList(descriptionList, mainDescriptionIdnew);
            if (repoResponse.Status == "success")
            {
                foreach (var item in ((List<TravelGuideDescListDTO>)repoResponse.Data))
                {
                    if (item.Image != null)
                    {
                        using var streamBI = item.Image.OpenReadStream();
                        var fileUrlBI = await _blobStorageService.UploadFileAsync(streamBI, item.ImagePath, item.Image.ContentType);
                    }
                }
            }
            else
            {
                responseModel.Status = "error";
                responseModel.Message = "Failed to save Travel Guide List description!";
                return Json(responseModel);
            }

            return Json(repoResponse);
        }
        ResponseModel GetTGDescListImagesPath(int ListId, IFormFile Image)
        {
            string ImagePath = null;
            ResponseModel responseModel = new ResponseModel();
            const long maxFileSize = 200 * 1024;

            if (Image != null)
            {
                if (!Image.ContentType.StartsWith("image/"))
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Invalid Image type. Only images are allowed.";
                }
                if (Image.Length > maxFileSize)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Image size exceeds 200 KB limit.";
                }
                else
                {
                    if (ListId == 0)
                        ImagePath = Path.Combine(_folderName, "TravelGuide", "DescListImages", "@ID", Path.GetRandomFileName() + Path.GetExtension(Image.FileName))
                                            .Replace("\\", "/");
                    else
                        ImagePath = Path.Combine(_folderName, "TravelGuide", "DescListImages", ListId.ToString(), Path.GetRandomFileName() + Path.GetExtension(Image.FileName))
                                   .Replace("\\", "/");
                    responseModel.Message = "";
                    responseModel.Status = "success";
                    responseModel.Data = ImagePath;
                }
            }
            else
            {
                if (ListId == 0)
                {
                    responseModel.Message = "Image not selected.";
                    responseModel.Status = "error";
                }
            }

            return responseModel;

        }
        [HttpGet]
        public JsonResult GetTagsByCatId(int CatId)
        {
            ResponseModel data = _repository.GetTagsByCatID(CatId);
            return Json(data.Data);
        }
        [HttpGet]
        public JsonResult GetTagsByCatIDs(string CatIds)
        {
            ResponseModel data = _repository.GetTagsByCatIDs(CatIds);
            return Json(data.Data);
        }
        #endregion

        #region Author Profile Master

        public IActionResult AuthorProfile()
        {
            return View();
        }
        [HttpGet]
        public JsonResult GetAuthorProfile()
        {
            ResponseModel data = _repository.GetAuthorProfile();
            List<AuthorProfile> res = new List<AuthorProfile>();
            res = (List<AuthorProfile>)data.Data;
            return Json(res);
        }
        public async Task<IActionResult> SaveAuthor(IFormFile image, string Name, string Slug, int Id, string Email, string Description, string Alt, [FromServices] BlobStorageService _blobStorageService)
        {
            ResponseModel responseModel = new ResponseModel();
            const long maxFileSize = 200 * 1024;

            if (image == null && Id == 0)
            {
                return Json(new { status = 0, message = "select banner image " });
            }

            try
            {
                AuthorProfile authorProfile = new AuthorProfile();
                if (image != null)
                {
                    if (!image.ContentType.StartsWith("image/"))
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Invalid file type. Only images are allowed.";
                        return Json(responseModel);
                    }
                    if (image.Length > maxFileSize)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "File size exceeds 200 KB limit.";
                        return Json(responseModel);
                    }
                    // Generate a unique file name
                    string fileName = Path.Combine(_folderName, "Blog", "AuthorProfileImages", Path.GetRandomFileName() + Path.GetExtension(image.FileName))
                                      .Replace("\\", "/");

                    using var streambanner = image.OpenReadStream();
                    var fileUrlBanner = await _blobStorageService.UploadFileAsync(streambanner, fileName, image.ContentType);
                    authorProfile.ProfileImage = fileName;
                }

                authorProfile.Id = Id;
                authorProfile.Name = Name;
                authorProfile.Slug = Slug;
                authorProfile.Email = Email;
                authorProfile.Description = Description;
                authorProfile.Alt = Alt;


                return Json(await _repository.SaveAuthorAsync(authorProfile));
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = $"Error: {ex.Message}";
                return Json(responseModel);
            }
        }

        [HttpGet]
        public JsonResult GetAuthorById(int id)
        {
            return Json(_repository.GetAuthorById(id));
        }
        public JsonResult UpdateAuthorStatus(int Id, bool NewStatus)
        {
            var response = _repository.UpdateAuthorStatus(Id, NewStatus);
            return Json(response);
        }

        #endregion
    }
}
