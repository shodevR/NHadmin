using Azure.Storage.Blobs.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using Mono.TextTemplating;
using Newtonsoft.Json.Linq;
using NHBackendMigration.Constant;
using NHBackendMigration.Interface;
using NHBackendMigration.Migrations;
using NHBackendMigration.Models;
using NHBackendMigration.ViewModel;
using NuGet.Protocol.Core.Types;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Reflection.Metadata;
using System.Security.Policy;
using System.Text.RegularExpressions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NHBackendMigration.Repository
{
    public class BlogRepository : IBlogRepository
    {
        private readonly BlogDbContext _Dbcontext;
        private readonly CommonDbContext _DbCommoncontext;
        public readonly IHttpContextAccessor _contextAccessor;

        public BlogRepository(BlogDbContext context, CommonDbContext commoncontext, IHttpContextAccessor contextAccessor)
        {
            _Dbcontext = context;
            _DbCommoncontext = commoncontext;
            _contextAccessor = contextAccessor;
        }

        public int GetCurrentUserId()
        {
            return Convert.ToInt32(_contextAccessor?.HttpContext?.Session.GetString("EmployeeId"));
        }

        #region CategoryMaster
        public ResponseModel SaveCategory(BlogCategoryMasterDTO model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                string UpdatedFileName = "";
                model.CategoryName = model.CategoryName?.Trim();
                model.Slug = GenerateSlug(model.CategoryName).ToLower().Trim();

                // Check if BlogCategoryName or Slug already exists (Case-insensitive check)
                bool isDuplicate = _Dbcontext.BlogCategoryMaster.AsNoTracking()
                    .Any(p => (p.CategoryName.ToLower() == model.CategoryName.ToLower() || p.Slug.ToLower() == model.Slug)
                        && p.CategoryId != model.CategoryId
                        );

                if (isDuplicate)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Category Name or Slug already exists.";
                    return responseModel;
                }

                if (model.CategoryId == 0) // Add Mode
                {
                    var newBlogCategory = new BlogCategoryMaster
                    {
                        CategoryName = model.CategoryName,
                        Tags = model.Tags,
                        Slug = model.Slug,
                        StatusFlag = true,
                        CategoryImage = "",
                        BannerAlt = model.BannerAlt,
                        BannerImagePath = model.BannerImagePath
                    };

                    _Dbcontext.BlogCategoryMaster.Add(newBlogCategory);
                    _Dbcontext.SaveChanges();
                    newBlogCategory.CategoryImage = model.CategoryImage.Replace("@ID", newBlogCategory.CategoryId.ToString());
                    _Dbcontext.SaveChanges();
                    UpdatedFileName = newBlogCategory.CategoryImage;
                }
                else // Edit Mode
                {
                    var existingBlogCategory = _Dbcontext.BlogCategoryMaster
                        .FirstOrDefault(p => p.CategoryId == model.CategoryId);

                    if (existingBlogCategory == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Category not found";
                        return responseModel;
                    }
                    if (model.CategoryImage != "")
                    {
                        existingBlogCategory.CategoryImage = model.CategoryImage;
                    }
                    if (model.BannerImagePath != "")
                    {
                        existingBlogCategory.BannerImagePath = model.BannerImagePath;
                    }
                    existingBlogCategory.CategoryName = model.CategoryName;
                    existingBlogCategory.Slug = model.Slug;
                    existingBlogCategory.Tags = model.Tags;
                    existingBlogCategory.BannerAlt = model.BannerAlt;
                    //existingBlogCategory.BannerImagePath = model.BannerImagePath;
                    _Dbcontext.SaveChanges();

                }

                try
                {
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Data = UpdatedFileName;
                    responseModel.Message = model.CategoryId == 0 ? "Category Added successfully" : "Category Updated successfully";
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
        public ResponseModel GetMasterCategory()
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                // Step 1: Get all categories from DB
                var categoryList = _Dbcontext.BlogCategoryMaster
                    .ToList(); // now we can work in memory

                // Step 2: Get all regions for matching
                var allRegions = _Dbcontext.BlogRegionMaster
                    .ToDictionary(r => r.RegionId, r => r.RegionName); // faster lookup

                // Step 3: Map to DTOs with processed Tags
                var BlogCategoryMaster = categoryList
                    .Select(c =>
                    {
                        List<string> regionNames = new List<string>();

                        if (!string.IsNullOrWhiteSpace(c.Tags))
                        {
                            regionNames = c.Tags
                                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                                .Select(tag => int.TryParse(tag.Trim(), out var idVal) ? idVal : (int?)null)
                                .Where(id => id.HasValue && allRegions.ContainsKey(id.Value))
                                .Select(id => allRegions[id.Value])
                                .ToList();
                        }

                        return new BlogCategoryMasterDTO
                        {
                            CategoryId = c.CategoryId,
                            CategoryImage = c.CategoryImage,
                            CategoryName = c.CategoryName,
                            Slug = c.Slug,
                            StatusFlag = c.StatusFlag,
                            Tags = string.Join(", ", regionNames), // Replace with region names
                            BannerAlt = c.BannerAlt,
                            BannerImagePath = c.BannerImagePath
                        };
                    })
                    .ToList();

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Data = BlogCategoryMaster;
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }

            return responseModel;
        }

        //public ResponseModel GetMasterCategory()
        //{
        //    ResponseModel responseModel = new ResponseModel();
        //    try
        //    {
        //        var BlogCategoryMaster = _Dbcontext.BlogCategoryMaster
        //                      .Select(c => new BlogCategoryMasterDTO
        //                      {
        //                          CategoryId = c.CategoryId,
        //                          CategoryImage = c.CategoryImage,
        //                          CategoryName = c.CategoryName,
        //                          Slug = c.Slug,
        //                          StatusFlag = c.StatusFlag,
        //                          Tags = c.Tags
        //                      })
        //       .ToList();

        //        responseModel.Status = StatusEnums.success.ToString();
        //        responseModel.Data = BlogCategoryMaster;
        //    }
        //    catch (Exception ex)
        //    {
        //        responseModel.Status = StatusEnums.error.ToString();
        //        responseModel.Message = ex.Message;
        //    }
        //    return responseModel;
        //}
        public BlogCategoryMasterDTO GetCategoryById(int id)
        {
            var BlogCategoryMasterDTO = _Dbcontext.BlogCategoryMaster
              .Where(p => p.CategoryId == id)
              .Select(c => new BlogCategoryMasterDTO
              {
                  CategoryId = c.CategoryId,
                  CategoryImage = c.CategoryImage,
                  CategoryName = c.CategoryName,
                  Slug = c.Slug,
                  Tags = c.Tags,
                  BannerAlt = c.BannerAlt,
                  BannerImagePath = c.BannerImagePath
              })
              .FirstOrDefault();
            return BlogCategoryMasterDTO;
        }
        public ResponseModel GetMasterCategoryDropdown()
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                var BlogCategoryMaster = _Dbcontext.BlogCategoryMaster
               .Where(p => p.StatusFlag == true
                   && p.Slug != "things-to-do" && p.Slug != "travel-guide" //add this line by kk on 17/5/2025
                   )
               .Select(c => new BlogCategoryMasterDTO
               {
                   CategoryId = c.CategoryId,
                   CategoryName = c.CategoryName,
                   Slug = c.Slug

               })
               .ToList();

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Data = BlogCategoryMaster;
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;
        }
        public ResponseModel UpdateCategoryMasterStatus(int CategoryId, bool NewStatus)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var CategoryMaster = _Dbcontext.BlogCategoryMaster.Find(CategoryId);
                if (CategoryMaster == null)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Category not found.";
                    return responseModel;
                }

                CategoryMaster.StatusFlag = NewStatus;

                try
                {
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Category status changed successfully.";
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
        #endregion

        #region BlogComments
        public ResponseModel GetBlogComments()
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                var Blogcomments = _Dbcontext.BlogComment
                              .Select(c => new BlogCommentDTO
                              {
                                  CommentId = c.CommentId,
                                  UserName = c.UserName,
                                  EmailId = c.EmailId,
                                  Comment = c.Comment,
                                  BlogId = c.BlogId,
                                  PageUrl = c.PageUrl,
                                  StatusFlag = c.StatusFlag
                              })
               .ToList().OrderByDescending(s=>s.CommentId);

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Data = Blogcomments;
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;
        }
        public ResponseModel UpdateBlogCommentStatus(int CommentId, bool NewStatus)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var blog = _Dbcontext.BlogComment.Find(CommentId);
                if (blog == null)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Blog comment not found.";
                    return responseModel;
                }

                blog.StatusFlag = NewStatus;

                try
                {
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Blog comment status changed successfully.";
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
        #endregion

        #region Region Master
        public ResponseModel GetRegion()
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                var Region = _Dbcontext.BlogRegionMaster
               .Select(c => new BlogRegionMasterDTO
               {
                   RegionId = c.RegionId,
                   RegionName = c.RegionName,
                   Slug = c.Slug,
                   StatusFlag = c.StatusFlag

               })
               .ToList();

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Data = Region;
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;
        }
        public ResponseModel GetRegionDropdown()
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                var Region = _Dbcontext.BlogRegionMaster.Where(p => p.StatusFlag == true)
               .Select(c => new BlogRegionMasterDTO
               {
                   RegionId = c.RegionId,
                   RegionName = c.RegionName,
                   Slug = c.Slug

               })
               .ToList();

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Data = Region;
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;
        }
        public ResponseModel SaveRegion(BlogRegionMasterDTO model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                model.RegionName = model.RegionName?.Trim();
                model.Slug = GenerateSlug(model.RegionName).ToLower().Trim();

                // Check if BlogRegionName or Slug already exists (Case-insensitive check)
                bool isDuplicate = _Dbcontext.BlogRegionMaster.AsNoTracking()
                    .Any(p => (p.RegionName.ToLower() == model.RegionName.ToLower())
                        && p.RegionId != model.RegionId
                        );

                if (isDuplicate)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Tag Name already exists.";
                    return responseModel;
                }

                if (model.RegionId == 0) // Add Mode
                {
                    var newBlogRegion = new BlogRegionMaster
                    {
                        RegionName = model.RegionName,
                        Slug = model.Slug,
                        StatusFlag = true
                    };

                    _Dbcontext.BlogRegionMaster.Add(newBlogRegion);
                }
                else // Edit Mode
                {
                    var existingBlogRegion = _Dbcontext.BlogRegionMaster
                        .FirstOrDefault(p => p.RegionId == model.RegionId);

                    if (existingBlogRegion == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Tag not found";
                        return responseModel;
                    }

                    existingBlogRegion.RegionName = model.RegionName;
                    existingBlogRegion.Slug = model.Slug;
                }

                try
                {
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.RegionId == 0 ? "Tag Added successfully" : "Tag Updated successfully";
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
        public BlogRegionMasterDTO GetRegionById(int id)
        {
            var BlogRegionMasterDTO = _Dbcontext.BlogRegionMaster
              .Where(p => p.RegionId == id)
              .Select(c => new BlogRegionMasterDTO
              {
                  RegionId = c.RegionId,
                  RegionName = c.RegionName,
                  Slug = c.Slug
              })
              .FirstOrDefault();
            return BlogRegionMasterDTO;
        }
        public ResponseModel UpdateRegionStatus(int RegionId, bool NewStatus)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var blog = _Dbcontext.BlogRegionMaster.Find(RegionId);
                if (blog == null)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Tag not found.";
                    return responseModel;
                }

                blog.StatusFlag = NewStatus;

                try
                {
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Tag status changed successfully.";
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
        #endregion


        #region Blog
        public BlogDetailDTO GetBlogDetailByIdAsync(int blogId)
        {
            var obj = _Dbcontext.BlogDetail
           .Where(b => b.BlogId == blogId)
           .Select(b => new BlogDetailDTO
           {
               BlogId = b.BlogId,
               Title = b.Title,
               //Regions = string.Join(", ", _Dbcontext.BlogRegionMap
               //    .Where(brm => brm.BlogId == blogId && brm.StatusFlag)
               //    .Select(brm => brm.BlogRegionId)
               //    .ToList()),
               Categories = string.Join(", ", _Dbcontext.BlogCategoryMap
                   .Where(bcm => bcm.BlogId == blogId && bcm.StatusFlag)
                   .Select(bcm => bcm.BlogCategoryId)
                   .ToList()),
               ShortDescription = b.ShortDescription,
               Description = b.Description,
               BannerImage = "https://blueberry.azureedge.net/" + b.BannerImage,
               Thumbnail = "https://blueberry.azureedge.net/" + b.Thumbnail,
               BannerAltText = b.BannerAltText,
               ThumbnailAltText = b.ThumbnailAltText,
               Slug = b.Slug,
               IsPublished = b.IsPublished,
               StatusFlag = b.StatusFlag,
               Views = b.Views,
               LastPublishedDate = b.LastPublishedDate,
               TimeToRead = b.TimeToRead,
               BlogModuleIds = b.BlogModuleIds,
               CityIds = b.CityIds,
               MonthIds = b.MonthIds,
               CountryId = b.CountryId,
               Tags = b.Tags,
               //Author = b.Author,
               BlogCategoryTags = b.BlogCategoryTags,
               CountryEnum = b.CountryEnum.ToString(),
               AuthorId=b.AuthorId
           })
           .FirstOrDefault();



            return obj;
        }
        public List<AuthorProfileDTO> GetAuthorList()
        {
            var list = _Dbcontext.AuthorProfile
            .AsNoTracking()
            .Where(a => a.StatusFlag)
            .Select(a => new AuthorProfileDTO
            {
                Id = a.Id,
                Name = a.Name
            })
            .ToList();

            return list;
        }
        public ResponseModel GetBlogList(int CateoryId, int Region, int IsPublish, string SearchText, int CountryOrigin)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                bool? publish = IsPublish == 0 ? false : IsPublish == 1 ? true : null;

                // Step 1: Build base query
                var blogQuery = from blog in _Dbcontext.BlogDetail
                                join map in _Dbcontext.BlogCategoryMap on blog.BlogId equals map.BlogId
                                join category in _Dbcontext.BlogCategoryMaster on map.BlogCategoryId equals category.CategoryId
                                where (IsPublish == 2 || blog.IsPublished == publish)
                                      && (CateoryId == 0 || CateoryId == map.BlogCategoryId)
                                      && (CountryOrigin == 0 || CountryOrigin == blog.CountryEnum)
                                      && (("," + blog.BlogCategoryTags + ",").Contains("," + Region.ToString() + ",") || Region == 0)
                                select new
                                {
                                    blog.BlogId,
                                    blog.Title,
                                    category.CategoryName,
                                    blog.Slug,
                                    blog.Thumbnail,
                                    blog.IsPublished,
                                    blog.StatusFlag,
                                    blog.BlogModuleIds,
                                    blog.BlogCategoryTags,
                                    blog.CountryEnum
                                };

                var result = blogQuery.ToList();

                // Step 2: Extract unique tag IDs from all blogs
                var allTagIds = result
                    .Where(x => !string.IsNullOrEmpty(x.BlogCategoryTags))
                    .SelectMany(x => x.BlogCategoryTags
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(id => int.TryParse(id.Trim(), out var val) ? val : 0)
                        .Where(id => id > 0))
                    .Distinct()
                    .ToList();

                // Step 3: Get tag (region) names from master table
                var regionDict = _Dbcontext.BlogRegionMaster
                    .Where(r => r.StatusFlag && allTagIds.Contains(r.RegionId))
                    .ToDictionary(r => r.RegionId, r => r.RegionName);

                // Step 4: Group and project results
                var groupedResult = result
                    .GroupBy(x => x.BlogId)
                    .Select(g =>
                    {
                        var blog = g.First();
                        var tagIds = !string.IsNullOrEmpty(blog.BlogCategoryTags)
                            ? blog.BlogCategoryTags
                                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                                .Select(id => int.TryParse(id.Trim(), out var val) ? val : 0)
                                .Where(id => id > 0)
                                .ToList()
                            : new List<int>();

                        var regionNames = tagIds
                            .Where(id => regionDict.ContainsKey(id))
                            .Select(id => regionDict[id])
                            .ToList();

                        return new BlogListItem
                        {
                            BlogId = blog.BlogId,
                            Title = blog.Title,
                            Categories = string.Join(", ", g.Select(x => x.CategoryName).Distinct()),
                            Slug = blog.Slug,
                            Thumbnail = blog.Thumbnail,
                            IsPublished = blog.IsPublished == true ? "Published" : "Drafted",
                            StatusFlag = blog.StatusFlag,
                            BlogModuleIds = blog.BlogModuleIds,
                            Regions = string.Join(", ", regionNames),
                            CountryOrigin = (blog.CountryEnum == 1 ? CountryOriginEnum.India.ToString() : (blog.CountryEnum == 2 ? CountryOriginEnum.UAE.ToString() : ""))
                        };
                    })
                    .ToList();

                if (!string.IsNullOrEmpty(SearchText))
                {
                    groupedResult = groupedResult
                    .Where(p =>
                        (!string.IsNullOrEmpty(p.Title) && p.Title.Contains(SearchText, StringComparison.OrdinalIgnoreCase)) ||
                        (!string.IsNullOrEmpty(p.Slug) && string.Equals(p.Slug, SearchText, StringComparison.OrdinalIgnoreCase))
                    )
                    .ToList();
                }

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Data = groupedResult;
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }

            return responseModel;
        }


        public ResponseModel SaveBlogImg(BlogImgDTO model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                var existingBlog = _Dbcontext.BlogDetail.FirstOrDefault(p => p.BlogId == model.BlogId);

                if (existingBlog == null)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Blog not found";
                    return responseModel;
                }

                // Update only if values are provided
                if (!string.IsNullOrEmpty(model.Thumbnail))
                {
                    existingBlog.Thumbnail = model.Thumbnail;
                }

                if (!string.IsNullOrEmpty(model.BannerImage))
                {
                    existingBlog.BannerImage = model.BannerImage;
                }

                _Dbcontext.SaveChanges();
                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "Images saved.";
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Unexpected error while saving image: " + ex.Message;
            }
            return responseModel;
        }


        public ResponseModel CreateUpdatBlog(BlogDetailDTO model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                model.Title = model.Title?.Trim();
                if (string.IsNullOrEmpty(model.Title))
                {
                    return new ResponseModel { Status = StatusEnums.error.ToString(), Message = "Blog Name cannot be empty." };
                }

                if (string.IsNullOrEmpty(model.Slug))
                {
                    model.Slug = CreateBlogURLSlug(model.Title);
                }

                bool isDuplicate = _Dbcontext.BlogDetail.AsNoTracking()
                    .Any(p => (p.Title.ToLower() == model.Title.ToLower() || p.Slug.ToLower() == model.Slug.ToLower())
                              && p.BlogId != model.BlogId);

                if (isDuplicate)
                {
                    return new ResponseModel { Status = StatusEnums.error.ToString(), Message = "Blog Name or Slug already exists." };
                }

                if (model.BlogId == 0)
                {
                    var newBlog = new BlogDetail
                    {
                        BlogId = model.BlogId,
                        AuthorId = model.AuthorId,
                        Title = model.Title,
                        ShortDescription = model.ShortDescription,
                        Description = model.Description,
                        BannerImage = model.BannerImage ?? "",
                        Thumbnail = model.Thumbnail ?? "",
                        BannerAltText = model.BannerAltText ?? "",
                        ThumbnailAltText = model.ThumbnailAltText ?? "",
                        Slug = model.Slug,
                        IsPublished = model.IsPublished,
                        StatusFlag = true,
                        Views = model.Views,
                        LastPublishedDate = model.LastPublishedDate,
                        TimeToRead = model.TimeToRead,
                        BlogModuleIds = model.BlogModuleIds ?? "",
                        CountryId = model.CountryId,
                        CityIds = model.CityIds,
                        MonthIds = model.MonthIds ?? "",
                        Tags = model.Tags,
                        Author = model.Author ?? "",
                        BlogCategoryTags = model.BlogCategoryTags,
                        CreatedBy = GetCurrentUserId(),
                        CreatedOn = DateTime.Now,
                        CountryEnum = Convert.ToInt16(model.CountryEnum)
                    };

                    _Dbcontext.BlogDetail.Add(newBlog);
                    _Dbcontext.SaveChanges();

                    foreach (string catid in model.Categories.Split(','))
                    {
                        var NewBlogCatMap = new BlogCategoryMap
                        {
                            BlogId = newBlog.BlogId,
                            BlogCategoryId = Convert.ToInt32(catid),
                            StatusFlag = true

                        };

                        _Dbcontext.BlogCategoryMap.Add(NewBlogCatMap);
                    }
                    //foreach (string rgnid in model.Regions.Split(','))
                    //{
                    //    var NewBlogRegMap = new BlogRegionMap
                    //    {
                    //        BlogId = newBlog.BlogId,
                    //        BlogRegionId = Convert.ToInt32(rgnid),
                    //        StatusFlag = true

                    //    };

                    //    _Dbcontext.BlogRegionMap.Add(NewBlogRegMap);
                    //}

                    responseModel.Message = "Blog Added successfully";
                    responseModel.Data = newBlog.BlogId;
                    responseModel.Status = StatusEnums.success.ToString();

                    return responseModel;
                }
                else
                {
                    var existingBlog = _Dbcontext.BlogDetail.FirstOrDefault(p => p.BlogId == model.BlogId);

                    if (existingBlog == null)
                    {
                        return new ResponseModel { Status = StatusEnums.error.ToString(), Message = "Blog not found" };
                    }

                    existingBlog.Title = model.Title;
                    existingBlog.ShortDescription = model.ShortDescription;
                    existingBlog.Description = model.Description;

                    // Update only if new images provided, else keep old ones
                    if (!string.IsNullOrEmpty(model.Thumbnail))
                        existingBlog.Thumbnail = model.Thumbnail;

                    if (!string.IsNullOrEmpty(model.BannerImage))
                        existingBlog.BannerImage = model.BannerImage;

                    existingBlog.BannerAltText = model.BannerAltText ?? "";
                    existingBlog.ThumbnailAltText = model.ThumbnailAltText ?? "";
                    existingBlog.Slug = model.Slug;
                    existingBlog.IsPublished = model.IsPublished;
                    existingBlog.StatusFlag = model.StatusFlag;
                    existingBlog.Views = model.Views;
                    existingBlog.LastPublishedDate = model.LastPublishedDate;
                    existingBlog.CountryId = model.CountryId;
                    existingBlog.TimeToRead = model.TimeToRead;
                    existingBlog.BlogModuleIds = model.BlogModuleIds ?? "";
                    existingBlog.MonthIds = model.MonthIds ?? "";
                    existingBlog.CityIds = model.CityIds ?? existingBlog.CityIds;
                    existingBlog.Tags = model.Tags;
                    existingBlog.Author = model.Author ?? "";
                    existingBlog.AuthorId = model.AuthorId;
                    existingBlog.BlogCategoryTags = model.BlogCategoryTags;
                    existingBlog.UpdatedBy = GetCurrentUserId();
                    existingBlog.UpdatedOn = DateTime.Now;
                    existingBlog.CountryEnum = Convert.ToInt16(model.CountryEnum);

                    if (model.Categories != null)
                    {
                        _Dbcontext.BlogCategoryMap.Where(b => b.BlogId == model.BlogId) // Filter condition
                        .ExecuteUpdate(update => update.SetProperty(b => b.StatusFlag, false));

                        foreach (string catid in model.Categories.Split(','))
                        {

                            var cat = _Dbcontext.BlogCategoryMap
                           .FirstOrDefault(p => p.BlogId == model.BlogId && p.BlogCategoryId == Convert.ToInt32(catid));

                            if (cat == null)
                            {
                                var NewBlogCatMap = new BlogCategoryMap
                                {
                                    BlogId = model.BlogId,
                                    BlogCategoryId = Convert.ToInt32(catid),
                                    StatusFlag = true

                                };
                                _Dbcontext.BlogCategoryMap.Add(NewBlogCatMap);

                            }
                            else
                            {
                                cat.StatusFlag = true;
                            }


                        }
                    }

                    //if (model.Regions != null)
                    //{
                    //    _Dbcontext.BlogRegionMap.Where(b => b.BlogId == model.BlogId) // Filter condition
                    //     .ExecuteUpdate(update => update.SetProperty(b => b.StatusFlag, false));

                    //    foreach (string rgnid in model.Regions.Split(','))
                    //    {
                    //        var rgn = _Dbcontext.BlogRegionMap
                    //       .FirstOrDefault(p => p.BlogId == model.BlogId && p.BlogRegionId == Convert.ToInt32(rgnid));
                    //        if (rgn == null)
                    //        {
                    //            var NewBlogRegMap = new BlogRegionMap
                    //            {
                    //                BlogId = model.BlogId,
                    //                BlogRegionId = Convert.ToInt32(rgnid),
                    //                StatusFlag = true

                    //            };
                    //            _Dbcontext.BlogRegionMap.Add(NewBlogRegMap);

                    //        }
                    //        else
                    //        {
                    //            rgn.StatusFlag = true;
                    //        }
                    //    }
                    //}




                    _Dbcontext.SaveChanges();
                    responseModel.Data = model.BlogId;
                    responseModel.Message = "Blog Updated successfully";
                    responseModel.Status = StatusEnums.success.ToString();
                    return responseModel;
                }

            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Unexpected error: " + ex.Message;
                return responseModel;
            }

        }

        //public ResponseModel SaveBlog(BlogDetailDTO model)
        //{
        //    ResponseModel responseModel = new ResponseModel();
        //    try
        //    {
        //        BlogDetail DataToReturn = new BlogDetail();

        //        model.Title = model.Title?.Trim();
        //        if (model.Slug.IsNullOrEmpty())
        //        {
        //            model.Slug = GenerateSlug(model.Title).ToLower().Trim();
        //        }

        //        // Check if BlogBlogName or Slug already exists (Case-insensitive check)
        //        bool isDuplicate = _Dbcontext.BlogDetail.AsNoTracking()
        //            .Any(p => (p.Title.ToLower() == model.Title.ToLower() || p.Slug.ToLower() == model.Slug)
        //                && p.BlogId != model.BlogId
        //                );

        //        if (isDuplicate)
        //        {
        //            responseModel.Status = StatusEnums.error.ToString();
        //            responseModel.Message = "Blog Name or Slug already exists.";
        //            return responseModel;
        //        }

        //        if (model.BlogId == 0) // Add Mode
        //        {
        //            var newBlogBlog = new BlogDetail
        //            {
        //                BlogId = model.BlogId,
        //                Title = model.Title,
        //                ShortDescription = model.ShortDescription,
        //                Description = model.Description,
        //                BannerImage = model.BannerImage,
        //                Thumbnail = model.Thumbnail,
        //                BannerAltText = model.BannerAltText,
        //                ThumbnailAltText = model.ThumbnailAltText,
        //                Slug = model.Slug,
        //                IsPublished = model.IsPublished,
        //                StatusFlag = true,
        //                Views = model.Views,
        //                LastPublishedDate = model.LastPublishedDate,
        //                TimeToRead = model.TimeToRead,
        //                BlogModuleIds = model.BlogModuleIds ?? "",
        //                CountryId = model.CountryId,
        //                CityIds = model.CityIds,
        //                MonthIds = model.MonthIds ?? "",
        //                Tags = model.Tags,
        //                Author = model.Author,
        //                BlogCategoryTags = model.BlogCategoryTags,
        //                CreatedBy = GetCurrentUserId(),
        //                CreatedOn = DateTime.Now,
        //                CountryEnum = Convert.ToInt16(model.CountryEnum)
        //            };




        //            _Dbcontext.BlogDetail.Add(newBlogBlog);
        //            _Dbcontext.SaveChanges();

        //            foreach (string catid in model.Categories.Split(','))
        //            {
        //                var NewBlogCatMap = new BlogCategoryMap
        //                {
        //                    BlogId = newBlogBlog.BlogId,
        //                    BlogCategoryId = Convert.ToInt32(catid),
        //                    StatusFlag = true

        //                };

        //                _Dbcontext.BlogCategoryMap.Add(NewBlogCatMap);
        //            }
        //            //foreach (string rgnid in model.Regions.Split(','))
        //            //{
        //            //    var NewBlogRegMap = new BlogRegionMap
        //            //    {
        //            //        BlogId = newBlogBlog.BlogId,
        //            //        BlogRegionId = Convert.ToInt32(rgnid),
        //            //        StatusFlag = true

        //            //    };

        //            //    _Dbcontext.BlogRegionMap.Add(NewBlogRegMap);
        //            //}

        //            newBlogBlog.Thumbnail = model.Thumbnail.Replace("@ID", newBlogBlog.BlogId.ToString());
        //            newBlogBlog.BannerImage = model.BannerImage.Replace("@ID", newBlogBlog.BlogId.ToString());
        //            _Dbcontext.SaveChanges();
        //            DataToReturn = newBlogBlog;



        //        }
        //        else // Edit Mode
        //        {
        //            var existingBlogBlog = _Dbcontext.BlogDetail
        //                .FirstOrDefault(p => p.BlogId == model.BlogId);

        //            if (existingBlogBlog == null)
        //            {
        //                responseModel.Status = StatusEnums.error.ToString();
        //                responseModel.Message = "Blog not found";
        //                return responseModel;
        //            }
        //            if (model.Thumbnail != null)
        //            {
        //                existingBlogBlog.Thumbnail = model.Thumbnail;
        //            }
        //            if (model.BannerImage != null)
        //            {
        //                existingBlogBlog.BannerImage = model.BannerImage;
        //            }
        //            existingBlogBlog.Title = model.Title;
        //            existingBlogBlog.ShortDescription = model.ShortDescription;
        //            existingBlogBlog.Description = model.Description;
        //            existingBlogBlog.BannerAltText = model.BannerAltText;
        //            existingBlogBlog.ThumbnailAltText = model.ThumbnailAltText;
        //            existingBlogBlog.Slug = model.Slug;
        //            existingBlogBlog.IsPublished = model.IsPublished;
        //            existingBlogBlog.StatusFlag = model.StatusFlag;
        //            existingBlogBlog.Views = model.Views;
        //            existingBlogBlog.LastPublishedDate = model.LastPublishedDate;
        //            existingBlogBlog.CountryId = model.CountryId;
        //            existingBlogBlog.TimeToRead = model.TimeToRead;
        //            existingBlogBlog.BlogModuleIds = model.BlogModuleIds ?? "";
        //            existingBlogBlog.MonthIds = model.MonthIds ?? "";
        //            existingBlogBlog.CityIds = model.CityIds == null ? existingBlogBlog.CityIds : model.CityIds;
        //            existingBlogBlog.Tags = model.Tags;
        //            existingBlogBlog.Author = model.Author;
        //            existingBlogBlog.BlogCategoryTags = model.BlogCategoryTags;
        //            existingBlogBlog.UpdatedBy = GetCurrentUserId();
        //            existingBlogBlog.UpdatedOn = DateTime.Now;
        //            existingBlogBlog.CountryEnum = Convert.ToInt16(model.CountryEnum);

        //            if (model.Categories != null)
        //            {
        //                _Dbcontext.BlogCategoryMap.Where(b => b.BlogId == model.BlogId) // Filter condition
        //                .ExecuteUpdate(update => update.SetProperty(b => b.StatusFlag, false));

        //                foreach (string catid in model.Categories.Split(','))
        //                {

        //                    var cat = _Dbcontext.BlogCategoryMap
        //                   .FirstOrDefault(p => p.BlogId == model.BlogId && p.BlogCategoryId == Convert.ToInt32(catid));

        //                    if (cat == null)
        //                    {
        //                        var NewBlogCatMap = new BlogCategoryMap
        //                        {
        //                            BlogId = model.BlogId,
        //                            BlogCategoryId = Convert.ToInt32(catid),
        //                            StatusFlag = true

        //                        };
        //                        _Dbcontext.BlogCategoryMap.Add(NewBlogCatMap);

        //                    }
        //                    else
        //                    {
        //                        cat.StatusFlag = true;
        //                    }


        //                }
        //            }
        //            //if (model.Regions != null)
        //            //{
        //            //    _Dbcontext.BlogRegionMap.Where(b => b.BlogId == model.BlogId) // Filter condition
        //            //     .ExecuteUpdate(update => update.SetProperty(b => b.StatusFlag, false));

        //            //    foreach (string rgnid in model.Regions.Split(','))
        //            //    {
        //            //        var rgn = _Dbcontext.BlogRegionMap
        //            //       .FirstOrDefault(p => p.BlogId == model.BlogId && p.BlogRegionId == Convert.ToInt32(rgnid));
        //            //        if (rgn == null)
        //            //        {
        //            //            var NewBlogRegMap = new BlogRegionMap
        //            //            {
        //            //                BlogId = model.BlogId,
        //            //                BlogRegionId = Convert.ToInt32(rgnid),
        //            //                StatusFlag = true

        //            //            };
        //            //            _Dbcontext.BlogRegionMap.Add(NewBlogRegMap);

        //            //        }
        //            //        else
        //            //        {
        //            //            rgn.StatusFlag = true;
        //            //        }
        //            //    }
        //            //}




        //            _Dbcontext.SaveChanges();

        //        }

        //        try
        //        {
        //            responseModel.Status = StatusEnums.success.ToString();
        //            var BlogDetailDTOreturn = new BlogDetailDTO
        //            {
        //                Thumbnail = DataToReturn.Thumbnail,
        //                BannerImage = DataToReturn.BannerImage,
        //                BlogId = DataToReturn.BlogId

        //            };
        //            responseModel.Data = BlogDetailDTOreturn;
        //            responseModel.Message = model.BlogId == 0 ? "Blog Added successfully" : "Blog Updated successfully";
        //        }
        //        catch (Exception dbEx)
        //        {
        //            responseModel.Status = StatusEnums.error.ToString();
        //            responseModel.Message = "Database error: " + dbEx.Message;
        //            return responseModel;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        responseModel.Status = StatusEnums.error.ToString();
        //        responseModel.Message = "Unexpected error: " + ex.Message;
        //    }

        //    return responseModel;

        //}
        public ResponseModel UpdateBlogStatus(int BlogId, bool NewStatus)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var blog = _Dbcontext.BlogDetail.Find(BlogId);
                if (blog == null)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Blog not found.";
                    return responseModel;
                }

                blog.StatusFlag = NewStatus;
                blog.UpdatedBy = GetCurrentUserId();
                blog.UpdatedOn = DateTime.Now;

                try
                {
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Blog status changed successfully.";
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

        public bool GetBlogAvalableOrnot(int BlogId)
        {
            // Check if the Blog exists
            bool status = _Dbcontext.BlogDetail.Any(pd => pd.BlogId == BlogId);
            return status;
        }

        #endregion

        #region Faq
        public List<BlogFaqDTO> GetBlogFaq(int BlogId)
        {
            try
            {

                var pa = _Dbcontext.BlogFaq
                    .Where(d => d.BlogId == BlogId && d.StatusFlag == true)
                    .Select(p => new BlogFaqDTO
                    {
                        FaqId = p.FaqId,
                        Question = p.Question,
                        Answer = p.Answer
                    })
                    .ToList();


                return pa;
            }
            catch (Exception ex)
            {

                return new List<BlogFaqDTO>();

            }
        }
        public ResponseModel AddFaq(List<BlogFaqDTO> BlogFaqDTOObj)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {

                var exObj = _Dbcontext.BlogFaq
                    .Where(d => d.BlogId == BlogFaqDTOObj[0].BlogId && d.StatusFlag == true)
                    .ToList();

                foreach (var faq in exObj)
                {
                    if (!BlogFaqDTOObj.Any(d => d.FaqId == faq.FaqId))
                    {
                        faq.StatusFlag = false;
                    }
                }

                // Step 2: Merge (Insert/Update) descriptions
                foreach (var obj in BlogFaqDTOObj)
                {
                    var exFaqObj = exObj.FirstOrDefault(d => d.FaqId == obj.FaqId);

                    if (exFaqObj != null)
                    {
                        // Update existing record
                        exFaqObj.Question = obj.Question;
                        exFaqObj.Answer = obj.Answer;
                        exFaqObj.StatusFlag = true; // Ensure it's active
                        exFaqObj.UpdatedBy = GetCurrentUserId();
                        exFaqObj.UpdatedOn = DateTime.Now;
                        _Dbcontext.BlogFaq.Update(exFaqObj);
                        _Dbcontext.SaveChanges();
                        responseModel.Status = StatusEnums.success.ToString();
                        responseModel.Message = "Faq Updated successfully...";
                    }
                    else
                    {
                        // Insert new record
                        BlogFaq ent = new BlogFaq();
                        ent.BlogId = BlogFaqDTOObj[0].BlogId;
                        ent.Question = obj.Question;
                        ent.Answer = obj.Answer;
                        ent.StatusFlag = true;
                        ent.CreatedBy = GetCurrentUserId();
                        ent.CreatedOn = DateTime.Now;
                        _Dbcontext.Add(ent);
                        _Dbcontext.SaveChanges();
                        responseModel.Status = StatusEnums.success.ToString();
                        responseModel.Message = "Faq added successfully...";
                        responseModel.Data = ent.FaqId;
                    }
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;
        }

       

        public ResponseModel RemoveAllBlogFaq(int blogId)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                var faqs = _Dbcontext.BlogFaq
                    .Where(d => d.BlogId == blogId && d.StatusFlag)
                    .ToList();

                if (!faqs.Any())
                {
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "No active FAQs found for this blog.";
                    return responseModel;
                }

                foreach (var faq in faqs)
                {
                    faq.StatusFlag = false;
                    faq.UpdatedOn = DateTime.Now;
                    faq.UpdatedBy = GetCurrentUserId();
                }

                _Dbcontext.SaveChanges();

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "All FAQs for this blog have been removed successfully.";
                responseModel.Data = null;
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Error while removing FAQs: " + ex.Message;
            }
            return responseModel;
        }


        #endregion

        #region TravelGuide
        public ResponseModel SaveTravelGuide(TravelGuideDTO model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                TravelGuide DataToReturn = new TravelGuide();
                model.Title = model.Title?.Trim();
                if (string.IsNullOrEmpty(model.Slug))
                    model.Slug = GenerateSlug(model.Title).ToLower().Trim();

                // Check if TravelGuideTravelGuideName or Slug already exists (Case-insensitive check)
                bool isDuplicate = _Dbcontext.TravelGuide.AsNoTracking()
                    .Any(p => (p.Title.ToLower() == model.Title.ToLower() || p.Slug.ToLower() == model.Slug)
                        && p.TravelGuideId != model.TravelGuideId
                        );

                if (isDuplicate)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Travel Guide Title or Slug already exists.";
                    return responseModel;
                }

                if (model.TravelGuideId == 0) // Add Mode
                {
                    var newTravelGuideTravelGuide = new TravelGuide
                    {
                        TravelGuideId = model.TravelGuideId,
                        Title = model.Title,
                        ShortDescription = model.ShortDescription,
                        BannerImage = model.BannerImage,
                        ThumbnailImage = model.ThumbnailImage,
                        BannerAltText = model.BannerAltText,
                        ThumbnailAltText = model.ThumbnailAltText,
                        Slug = model.Slug,
                        IsPublished = model.IsPublished,
                        StatusFlag = true,
                        LastPublishedDate = DateTime.Now,
                        TimeToRead = model.TimeToRead,
                        CountryId = model.CountryId,
                        CityId = model.CityId,
                        StateId = model.StateId,
                        Tags = model.Tags,
                        CreatedBy = GetCurrentUserId(),
                        CreatedOn = DateTime.Now,
                        CountryEnum = Convert.ToInt16(model.CountryEnum)
                    };
                    _Dbcontext.TravelGuide.Add(newTravelGuideTravelGuide);
                    _Dbcontext.SaveChanges();


                    newTravelGuideTravelGuide.ThumbnailImage = model.ThumbnailImage.Replace("@ID", newTravelGuideTravelGuide.TravelGuideId.ToString());
                    newTravelGuideTravelGuide.BannerImage = model.BannerImage.Replace("@ID", newTravelGuideTravelGuide.TravelGuideId.ToString());
                    _Dbcontext.SaveChanges();
                    DataToReturn = newTravelGuideTravelGuide;



                }
                else // Edit Mode
                {
                    var existingTravelGuideTravelGuide = _Dbcontext.TravelGuide
                        .FirstOrDefault(p => p.TravelGuideId == model.TravelGuideId);

                    if (existingTravelGuideTravelGuide == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Travel Guide not found";
                        return responseModel;
                    }
                    if (model.ThumbnailImage != null)
                    {
                        existingTravelGuideTravelGuide.ThumbnailImage = model.ThumbnailImage;
                    }
                    if (model.BannerImage != null)
                    {
                        existingTravelGuideTravelGuide.BannerImage = model.BannerImage;
                    }
                    existingTravelGuideTravelGuide.Title = model.Title;
                    existingTravelGuideTravelGuide.ShortDescription = model.ShortDescription;
                    existingTravelGuideTravelGuide.BannerAltText = model.BannerAltText;
                    existingTravelGuideTravelGuide.ThumbnailAltText = model.ThumbnailAltText;
                    existingTravelGuideTravelGuide.Slug = model.Slug;
                    existingTravelGuideTravelGuide.IsPublished = model.IsPublished;
                    existingTravelGuideTravelGuide.StatusFlag = model.StatusFlag;
                    existingTravelGuideTravelGuide.LastPublishedDate = DateTime.Now;
                    existingTravelGuideTravelGuide.CountryId = model.CountryId;
                    existingTravelGuideTravelGuide.TimeToRead = model.TimeToRead;
                    existingTravelGuideTravelGuide.CityId = model.CityId;
                    existingTravelGuideTravelGuide.StateId = model.StateId;
                    existingTravelGuideTravelGuide.Tags = model.Tags;
                    existingTravelGuideTravelGuide.UpdatedBy = GetCurrentUserId();
                    existingTravelGuideTravelGuide.UpdatedOn = DateTime.Now;
                    existingTravelGuideTravelGuide.CountryEnum = Convert.ToInt16(model.CountryEnum);

                    _Dbcontext.SaveChanges();

                }

                try
                {
                    responseModel.Status = StatusEnums.success.ToString();
                    var TravelGuideDTOreturn = new TravelGuideDTO
                    {
                        ThumbnailImage = DataToReturn.ThumbnailImage,
                        BannerImage = DataToReturn.BannerImage,

                    };
                    responseModel.Data = TravelGuideDTOreturn;
                    responseModel.Message = model.TravelGuideId == 0 ? "Travel Guide Added successfully" : "Travel Guide Updated successfully";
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

        public ResponseModel GetTravelGuideList(int CountryId, int StateId, int CityId, int IsPublish, string SearchText, int countryOrigin)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                bool? publish = IsPublish == 0 ? false : IsPublish == 1 ? true : null;

                var cities = _DbCommoncontext.TP_CityMaster.ToList();
                var countries = _DbCommoncontext.TP_CountryMaster.ToList();

                var TravelGuideQuery = (from TravelGuide in _Dbcontext.TravelGuide
                                        where (IsPublish == 2 || TravelGuide.IsPublished == Convert.ToBoolean(publish))
                                              && (CountryId == 0 || CountryId == TravelGuide.CountryId)
                                              && (CityId == 0 || CityId == TravelGuide.CityId)
                                              && (countryOrigin == 0 || countryOrigin == TravelGuide.CountryEnum)

                                        select new
                                        {
                                            TravelGuide.TravelGuideId,
                                            TravelGuide.Title,
                                            TravelGuide.Slug,
                                            TravelGuide.ThumbnailImage,
                                            IsPublished = TravelGuide.IsPublished == true ? "Published" : "Drafted",
                                            TravelGuide.StatusFlag,
                                            TravelGuide.CountryId,
                                            TravelGuide.CityId,
                                            TravelGuide.CountryEnum,
                                        }).ToList();

                var TravelGuideQuery1 = (from TravelGuide in TravelGuideQuery
                                         select new TravelGuideViewModel
                                         {
                                             TravelGuideId = TravelGuide.TravelGuideId,
                                             Title = TravelGuide.Title,
                                             Slug = TravelGuide.Slug,
                                             ThumbnailImage = TravelGuide.ThumbnailImage,
                                             IsPublished = TravelGuide.IsPublished,
                                             StatusFlag = TravelGuide.StatusFlag,
                                             Country = countries.FirstOrDefault(a => a.ID == TravelGuide.CountryId)?.Name ?? "",
                                             City = cities.FirstOrDefault(a => a.Id == TravelGuide.CityId)?.Name ?? "",
                                             CountryOrigin = (TravelGuide.CountryEnum == 1 ? CountryOriginEnum.India.ToString() : (TravelGuide.CountryEnum == 2 ? CountryOriginEnum.UAE.ToString() : ""))

                                         }).ToList();

                if (!string.IsNullOrEmpty(SearchText))
                {
                    TravelGuideQuery1 = TravelGuideQuery1.Where(p => p.Title.Contains(SearchText, StringComparison.OrdinalIgnoreCase)).ToList();
                }

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Data = TravelGuideQuery1;
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;
        }
        public ResponseModel UpdateTravelGuideStatus(int TravelGuideId, bool NewStatus)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var blog = _Dbcontext.TravelGuide.Find(TravelGuideId);
                if (blog == null)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Travel Guide not found.";
                    return responseModel;
                }

                blog.StatusFlag = NewStatus;
                blog.UpdatedOn = DateTime.Now;
                blog.UpdatedBy = GetCurrentUserId();

                try
                {
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Travel Guide status changed successfully.";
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
        public TravelGuideDTO GetTravelGuideDetailById(int TravelGuideId)
        {
            var obj = _Dbcontext.TravelGuide
       .Where(b => b.TravelGuideId == TravelGuideId)
       .Select(b => new TravelGuideDTO
       {
           TravelGuideId = b.TravelGuideId,
           Title = b.Title,
           ShortDescription = b.ShortDescription,
           BannerImage = "https://blueberry.azureedge.net/" + b.BannerImage,
           ThumbnailImage = "https://blueberry.azureedge.net/" + b.ThumbnailImage,
           BannerAltText = b.BannerAltText,
           ThumbnailAltText = b.ThumbnailAltText,
           Slug = b.Slug,
           IsPublished = b.IsPublished,
           StatusFlag = b.StatusFlag,
           LastPublishedDate = b.LastPublishedDate,
           TimeToRead = b.TimeToRead,
           CityId = b.CityId,
           CountryId = b.CountryId,
           Tags = b.Tags,
           CountryEnum = b.CountryEnum.ToString()
       })
       .FirstOrDefault();



            return obj;
        }
        public List<TravelGuideDescriptionDTO> GetTravelGuideDescription(int TravelGuideId)
        {
            try
            {

                var pa = _Dbcontext.TravelGuideDescription
                    .Where(d => d.TravelGuideId == TravelGuideId && d.StatusFlag == true)
                    .Select(p => new TravelGuideDescriptionDTO
                    {
                        DescriptionId = p.DescriptionId,
                        DescriptionTitle = p.DescriptionTitle,
                        DescriptionDetail = p.DescriptionDetail,
                        ButtonText = p.ButtonText,
                        ButtonLink = p.ButtonLink
                    })
                    .ToList();


                return pa;
            }
            catch (Exception ex)
            {
                // Log the exception (replace with your logging mechanism)
                //Console.WriteLine($"Error in GetTravelGuideDescription: {ex.Message}");

                // Return an empty object to avoid null reference exceptions
                return new List<TravelGuideDescriptionDTO>();

            }
        }
        public ResponseModel AddTravelGuideDescription(List<TravelGuideDescriptionDTO> TravelGuideDescriptionDTO)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {

                var existingDescriptions = _Dbcontext.TravelGuideDescription
                    .Where(d => d.TravelGuideId == TravelGuideDescriptionDTO[0].TravelGuideId && d.StatusFlag == true)
                    .ToList();

                foreach (var desc in existingDescriptions)
                {
                    if (!TravelGuideDescriptionDTO.Any(d => d.DescriptionId == desc.DescriptionId))
                    {
                        desc.StatusFlag = false;
                    }
                }

                // Step 2: Merge (Insert/Update) descriptions
                foreach (var newDesc in TravelGuideDescriptionDTO)
                {
                    var existingDesc = existingDescriptions.FirstOrDefault(d => d.DescriptionId == newDesc.DescriptionId);
                    string slug = GenerateSlug(newDesc.DescriptionTitle).ToLower().Trim();

                    if (existingDesc != null)
                    {
                        // Update existing record
                        existingDesc.DescriptionDetail = newDesc.DescriptionDetail;
                        existingDesc.DescriptionTitle = newDesc.DescriptionTitle;
                        existingDesc.ButtonLink = newDesc.ButtonLink;
                        existingDesc.ButtonText = newDesc.ButtonText;
                        existingDesc.StatusFlag = true; // Ensure it's active
                        existingDesc.Slug = slug;
                        existingDesc.UpdatedBy = GetCurrentUserId();
                        existingDesc.UpdatedOn = DateTime.Now;
                        _Dbcontext.TravelGuideDescription.Update(existingDesc);
                        _Dbcontext.SaveChanges();
                        responseModel.Status = StatusEnums.success.ToString();
                        responseModel.Message = " Description Updated successfully...";
                    }
                    else
                    {
                        // Insert new record
                        TravelGuideDescription ent = new TravelGuideDescription();
                        ent.TravelGuideId = TravelGuideDescriptionDTO[0].TravelGuideId;
                        ent.DescriptionDetail = newDesc.DescriptionDetail;
                        ent.DescriptionTitle = newDesc.DescriptionTitle;
                        ent.ButtonLink = newDesc.ButtonLink;
                        ent.ButtonText = newDesc.ButtonText;
                        ent.Slug = slug;
                        ent.StatusFlag = true;
                        ent.CreatedBy = GetCurrentUserId();
                        ent.CreatedOn = DateTime.Now;
                        _Dbcontext.Add(ent);
                        _Dbcontext.SaveChanges();
                        responseModel.Status = StatusEnums.success.ToString();
                        responseModel.Message = " Description added successfully...";
                        responseModel.Data = ent.DescriptionId;
                    }
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;
        }
        public bool GetTravelGuideAvailableOrNot(int TravelGuideId)
        {
            // Check if the Blog exists
            bool status = _Dbcontext.TravelGuide.Any(pd => pd.TravelGuideId == TravelGuideId);
            return status;
        }
        public List<TravelGuideDescListDTO> GetTravelGuideDescList(int DescriptionId)
        {
            try
            {

                var pa = _Dbcontext.TravelGuideDescList
                    .Where(d => d.DescriptionId == DescriptionId && d.StatusFlag == true)
                    .Select(p => new TravelGuideDescListDTO
                    {
                        ListId = p.ListId,
                        ImageAltText = p.ImageAltText,
                        ImagePath = "https://blueberry.azureedge.net/" + p.ImagePath,
                        ListDetail = p.ListDetail
                    })
                    .ToList();


                return pa;
            }
            catch (Exception ex)
            {
                // Log the exception (replace with your logging mechanism)
                //Console.WriteLine($"Error in GetTravelGuideDescList: {ex.Message}");

                // Return an empty object to avoid null reference exceptions
                return new List<TravelGuideDescListDTO>();

            }
        }
        public ResponseModel AddTravelGuideDescList(List<TravelGuideDescListDTO> TravelGuideDescListDTO, int mainDescriptionId)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (TravelGuideDescListDTO.Count>0)
                {
                    var existingDescLists = _Dbcontext.TravelGuideDescList
                    .Where(d => d.DescriptionId == TravelGuideDescListDTO[0].DescriptionId && d.StatusFlag == true)
                    .ToList();

                    foreach (var desc in existingDescLists)
                    {
                        if (!TravelGuideDescListDTO.Any(d => d.ListId == desc.ListId))
                        {
                            desc.StatusFlag = false;
                        }
                    }

                    // Step 2: Merge (Insert/Update) descriptions
                    foreach (var newDesc in TravelGuideDescListDTO)
                    {
                        var existingDesc = existingDescLists.FirstOrDefault(d => d.ListId == newDesc.ListId);
                        string slug = GenerateSlug(newDesc.ImageAltText).ToLower().Trim();

                        if (existingDesc != null)
                        {
                            // Update existing record
                            existingDesc.ListDetail = newDesc.ListDetail;
                            existingDesc.ImageAltText = newDesc.ImageAltText;

                            existingDesc.StatusFlag = true; // Ensure it's active
                            existingDesc.Slug = slug;
                            if (newDesc.Image != null)
                            {
                                existingDesc.ImagePath = newDesc.ImagePath;
                            }
                            existingDesc.UpdatedBy = GetCurrentUserId();
                            existingDesc.UpdatedOn = DateTime.Now;
                            _Dbcontext.TravelGuideDescList.Update(existingDesc);

                            _Dbcontext.SaveChanges();
                            responseModel.Status = StatusEnums.success.ToString();
                            responseModel.Message = " Desc List Updated successfully...";
                            responseModel.Data = TravelGuideDescListDTO;

                        }
                        else
                        {
                            // Insert new record
                            TravelGuideDescList ent = new TravelGuideDescList();
                            ent.DescriptionId = TravelGuideDescListDTO[0].DescriptionId;
                            ent.ListDetail = newDesc.ListDetail;
                            ent.ImageAltText = newDesc.ImageAltText;
                            ent.ImagePath = "";
                            ent.Slug = slug;
                            ent.StatusFlag = true;
                            ent.CreatedBy = GetCurrentUserId();
                            ent.CreatedOn = DateTime.Now;
                            _Dbcontext.Add(ent);
                            _Dbcontext.SaveChanges();
                            newDesc.ImagePath = newDesc.ImagePath.Replace("@ID", ent.ListId.ToString());
                            ent.ImagePath = newDesc.ImagePath;

                            _Dbcontext.SaveChanges();

                            responseModel.Status = StatusEnums.success.ToString();
                            responseModel.Message = " Desc List added successfully...";
                            responseModel.Data = TravelGuideDescListDTO;
                        }
                    }

                }
                else
                {
                    if(mainDescriptionId>0)
                    {
                        var existingDescLists = _Dbcontext.TravelGuideDescList
                        .Where(d => d.DescriptionId == mainDescriptionId && d.StatusFlag == true)
                        .ToList();

                        foreach (var desc in existingDescLists)
                        {
                            if (!TravelGuideDescListDTO.Any(d => d.ListId == desc.ListId))
                            {
                                desc.StatusFlag = false;
                            }
                        }
                        _Dbcontext.SaveChanges();
                        responseModel.Status = StatusEnums.success.ToString();
                        responseModel.Message = " Desc List removed successfully...";
                        responseModel.Data = TravelGuideDescListDTO;
                    }
                    else
                    {
                        responseModel.Status = StatusEnums.success.ToString();
                        responseModel.Message = "Something went wrong. Please refresh the page or close this tab and try again.";
                        responseModel.Data = TravelGuideDescListDTO;
                    }

                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;
        }
        public bool GetTGDescAvailableOrNot(int DescriptionId)
        {
            // Check if the Blog exists
            bool status = _Dbcontext.TravelGuideDescription.Any(pd => pd.DescriptionId == DescriptionId);
            return status;
        }


        #endregion
        #region Methods
        public static string GenerateSlug(string Type)
        {
            if (string.IsNullOrWhiteSpace(Type))
                return string.Empty;

            // Convert to lowercase
            string slug = Type.ToLower();

            // Replace special characters with '-'
            slug = Regex.Replace(slug, @"[^a-z0-9\s-]", "");

            // Replace spaces and multiple hyphens with a single '-'
            slug = Regex.Replace(slug, @"\s+", "-").Trim('-');

            return slug;
        }

        private string CreateBlogURLSlug(string productName)
        {

            if (string.IsNullOrWhiteSpace(productName))
                return string.Empty;

            productName = productName.Trim();
            // Replace special characters with '-'
            string urlSlug = ReplaceSpecialCharacters(productName, '-');
            urlSlug = urlSlug.ToLower();

            string generatedUrlSlug = urlSlug;
            int index = 1;

            // Check if slug exists in the database and append an index if needed
            while (_Dbcontext.BlogDetail.AsNoTracking().Any(p => p.Slug == urlSlug))
            {
                urlSlug = $"{generatedUrlSlug}-{index}";
                index++;
            }
            return urlSlug;
        }
        private string ReplaceSpecialCharacters(string input, char replacement)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            // Replace any non-alphanumeric characters with the specified replacement character
            return Regex.Replace(input, @"[^a-zA-Z0-9]+", replacement.ToString());
        }

        public string ToTitleCase(string str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return str;

            // Split the string into words
            string[] words = str.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            // Convert each word: First letter uppercase, rest lowercase
            for (int i = 0; i < words.Length; i++)
            {
                words[i] = char.ToUpper(words[i][0]) + words[i].Substring(1).ToLower();
            }

            // Join the words back into a single string
            return string.Join(" ", words);
        }
        #endregion
        public ResponseModel GetTagsByCatID(int CatId)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                var RegionIds = _Dbcontext.BlogCategoryMaster.Where(x => x.CategoryId == CatId && x.StatusFlag).FirstOrDefault().Tags;
                if (!string.IsNullOrEmpty(RegionIds))
                {
                    var IntRegionIds = RegionIds
                          .Split(',', StringSplitOptions.RemoveEmptyEntries)
                          .Select(id => int.TryParse(id.Trim(), out var val) ? val : 0)
                          .Where(val => val > 0)
                          .ToList();
                    var tags = _Dbcontext.BlogRegionMaster.Where(x => IntRegionIds.Contains(x.RegionId))
                               .Select(c => new BlogRegionMasterDTO
                               {
                                   RegionId = c.RegionId,
                                   RegionName = c.RegionName,
                                   Slug = c.Slug,
                                   StatusFlag = c.StatusFlag

                               })
                               .ToList();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Data = tags;
                }



            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;
        }
        public ResponseModel GetTagsByCatIDs(string CatIds)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                var CatIdlist = new List<int>();

                if (!string.IsNullOrEmpty(CatIds))
                {
                    CatIdlist = CatIds
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(id => int.TryParse(id.Trim(), out var val) ? val : 0)
                        .Where(val => val > 0)
                        .ToList();
                }

                // Get all Tags from selected categories
                var RegionIdsList = _Dbcontext.BlogCategoryMaster
                    .Where(x => CatIdlist.Contains(x.CategoryId) && x.StatusFlag && !string.IsNullOrEmpty(x.Tags))
                    .Select(x => x.Tags)
                    .ToList();

                // Flatten and de-duplicate region IDs
                var IntRegionIds = RegionIdsList
                    .SelectMany(tags => tags.Split(',', StringSplitOptions.RemoveEmptyEntries))
                    .Select(tag => int.TryParse(tag.Trim(), out var val) ? val : 0)
                    .Where(val => val > 0)
                    .Distinct()
                    .ToList();

                if (IntRegionIds.Any())
                {
                    var tags = _Dbcontext.BlogRegionMaster
                        .Where(x => IntRegionIds.Contains(x.RegionId))
                        .Select(c => new BlogRegionMasterDTO
                        {
                            RegionId = c.RegionId,
                            RegionName = c.RegionName,
                            Slug = c.Slug,
                            StatusFlag = c.StatusFlag
                        }).OrderBy(y => y.RegionName)
                        .ToList();

                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Data = tags;
                }
                else
                {
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Data = new List<BlogRegionMasterDTO>();
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }

            return responseModel;
        }

        #region Author Profile
        public async Task<ResponseModel> SaveAuthorAsync(AuthorProfile model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                model.Name = model.Name?.Trim();

                // Check duplicate name (case-insensitive)
                bool isDuplicate = await _Dbcontext.AuthorProfile
                    .AsNoTracking().AnyAsync(p => p.Name.ToLower() == model.Name.ToLower() && p.Id != model.Id);

                if (isDuplicate)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Author Name already exists.";
                    return responseModel;
                }
                
                if (model.Id == 0) // Insert
                {
                    var newAuthor = new AuthorProfile
                    {
                        Name = model.Name,
                        Slug = GenerateSlug(model.Name),
                        Email = model.Email,
                        Description = model.Description,
                        Alt = model.Alt,
                        ProfileImage = model.ProfileImage ?? "",
                        StatusFlag = true,
                        CreatedBy = GetCurrentUserId(),
                        CreatedOn = DateTime.Now
                    };

                    await _Dbcontext.AuthorProfile.AddAsync(newAuthor);
                    await _Dbcontext.SaveChangesAsync();

                    responseModel.Message = "Author added successfully.";
                }
                else // Update
                {
                    var existingAuthor = await _Dbcontext.AuthorProfile.FirstOrDefaultAsync(p => p.Id == model.Id);

                    if (existingAuthor == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Author not found.";
                        return responseModel;
                    }

                    if (!string.IsNullOrEmpty(model.ProfileImage))
                    {
                        existingAuthor.ProfileImage = model.ProfileImage;
                    }

                    existingAuthor.Name = model.Name;
                    existingAuthor.Slug = model.Slug;
                    existingAuthor.Email = model.Email;
                    existingAuthor.Description = model.Description;
                    existingAuthor.Alt = model.Alt;
                    existingAuthor.UpdatedOn = DateTime.Now;
                    existingAuthor.UpdatedBy = GetCurrentUserId();

                    await _Dbcontext.SaveChangesAsync();

                    responseModel.Message = "Author updated successfully.";
                }

                responseModel.Status = StatusEnums.success.ToString();
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Unexpected error: " + ex.Message;
            }

            return responseModel;
        }

        

        public ResponseModel GetAuthorProfile()
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                // Step 1: Get all categories from DB
                var categoryList = _Dbcontext.AuthorProfile
                    .ToList(); // now we can work in memory


                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Data = categoryList;
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }

            return responseModel;
        }
        public AuthorProfile GetAuthorById(int id)
        {
            var BlogCategoryMasterDTO = _Dbcontext.AuthorProfile
              .Where(p => p.Id == id).FirstOrDefault();
            return BlogCategoryMasterDTO;
        }
        public ResponseModel UpdateAuthorStatus(int Id, bool NewStatus)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var CategoryMaster = _Dbcontext.AuthorProfile.Find(Id);
                if (CategoryMaster == null)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Author not found.";
                    return responseModel;
                }

                CategoryMaster.StatusFlag = NewStatus;
                CategoryMaster.UpdatedOn = DateTime.Now;
                CategoryMaster.UpdatedBy = GetCurrentUserId();

                try
                {
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Author status changed successfully.";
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
        #endregion
    }
}
