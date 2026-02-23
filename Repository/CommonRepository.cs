using DocumentFormat.OpenXml.Drawing.Diagrams;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Diagnostics;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using Newtonsoft.Json;
using NHBackendMigration.Constant;
using NHBackendMigration.Interface;
using NHBackendMigration.Migrations;
using NHBackendMigration.Models;
using NHBackendMigration.Services;
using NHBackendMigration.ViewModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static NHBackendMigration.Models.VisaService;

namespace NHBackendMigration.Repository
{
    public class CommonRepository : ICommonRepository
    {
        private readonly CommonDbContext _context;
        private readonly HolidayDbContext _Holidaycontext;
        private readonly ActivitiesDbContext _activityDBContext;
        private readonly StaycationDBContext _staycationDBContext;
        private readonly VisaDBContext _visaDBContext;
        private readonly HotelDbContext _hotelDbContext;
        public readonly IConfiguration _configuration;

        public string Commondbname = "";
        public readonly IHttpContextAccessor _contextAccessor;
        public CommonRepository(CommonDbContext commonDb, IConfiguration configuration, HolidayDbContext _Holiday, IHttpContextAccessor contextAccessor,
             ActivitiesDbContext _activityContext, StaycationDBContext _staycationContext, VisaDBContext _visaContext, HotelDbContext hotelDbContext)
        {
            _context = commonDb;
            _Holidaycontext = _Holiday;
            _configuration = configuration;
            Commondbname = _configuration.GetSection("NHCommonDbName").ToString();
            _contextAccessor = contextAccessor;
            _activityDBContext = _activityContext;
            _staycationDBContext = _staycationContext;
            _visaDBContext = _visaContext;
            _hotelDbContext = hotelDbContext;
        }




        public async Task<IEnumerable<BannerImage>> GetAllBannerImages()
        {
            return await _context.BannerImage.ToListAsync();
        }

        // public BannerImage GetBannerImagesById(int? id)

        // {
        //     //return _context.BannerImage.Where(x => x.BannerImageId == id && x.IsActive == true).FirstOrDefault(); // ✅ Returns correct type
        // }
        public async Task<BannerImage> GetBannerImagesById(int? id)
        {
            return await _context.BannerImage.FirstOrDefaultAsync(x => x.BannerImageId == id);
        }
        //public async Task DeleteBannerImageAsync(int id)
        //{
        //    var banner = await _context.BannerImage.FindAsync(id);
        //    if (banner != null)
        //    {
        //        banner.IsActive = false;
        //        await _context.SaveChangesAsync();
        //    }
        //}
        public async Task<ResponseModel> AddOrUpdateBannerImage(BannerImage bannerImage, BlobStorageService blobStorageService, bool isNew)
        {
            ResponseModel model = new ResponseModel();
            try
            {
                BannerImage existingBanner = null;

                if (!isNew)
                {
                    existingBanner = await _context.BannerImage.FindAsync(bannerImage.BannerImageId);
                    if (existingBanner == null)
                    {
                        model.Status = StatusEnums.error.ToString();
                        model.Message = "Banner image not found.";
                        return model;
                    }
                }

                // If a new file is uploaded, update or set the URL
                //if (bannerImage.BannerImageFile != null)
                //{
                //    var folderName = "BannerImage";
                //    var fileName = Path.Combine(folderName, Path.GetRandomFileName() + Path.GetExtension(bannerImage.BannerImageFile.FileName))
                //        .Replace("\\", "/");

                //    using var stream = bannerImage.BannerImageFile.OpenReadStream();
                //    var fileUrl = await blobStorageService.UploadFileAsync(stream, fileName, bannerImage.BannerImageFile.ContentType);

                //    if (isNew)
                //    {
                //        bannerImage.BannerImageURL = fileUrl;
                //    }
                //    else
                //    {
                //        existingBanner.BannerImageURL = fileUrl;
                //    }
                //}

                if (isNew)
                {
                    bannerImage.CreationDate = DateTime.Now;
                    _context.BannerImage.Add(bannerImage);
                }
                else
                {
                    existingBanner.BannerType = bannerImage.BannerType;
                    existingBanner.CountryEnum = bannerImage.CountryEnum;
                    existingBanner.RedirectionURL = bannerImage.RedirectionURL;
                    existingBanner.IsActive = bannerImage.IsActive;
                    if (!string.IsNullOrEmpty(bannerImage.BannerImageURL))
                        existingBanner.BannerImageURL = bannerImage.BannerImageURL;
                    if (!string.IsNullOrEmpty(bannerImage.BannerMobileImageURL))
                        existingBanner.BannerMobileImageURL = bannerImage.BannerMobileImageURL;
                    existingBanner.UpdatedBy = bannerImage.UpdatedBy;
                    existingBanner.UpdatedDate = DateTime.Now;
                }

                await _context.SaveChangesAsync();
                model.Status = StatusEnums.success.ToString();
                model.Message = isNew ? "Banner image added successfully." : "Banner image updated successfully.";
            }
            catch (Exception ex)
            {
                model.Status = StatusEnums.error.ToString();
                model.Message = ex.Message;
            }
            return model;
        }


        public List<Countryviewmodel> CountryList(int ModuleId)
        {
            var result = _Holidaycontext.Database.SqlQueryRaw<Countryviewmodel>(@"
        SELECT DISTINCT 
            CN.ID, 
            CN.Name
        FROM Package_CityMap pcm
        JOIN Package_CityMaster c ON pcm.CityId = c.CityId
        JOIN {Commondbname}..TP_CountryMaster CN ON c.CountryId = CN.ID")
            .ToList();

            return result;
        }

        public async Task<List<Review>> ReviewList()
        {
            var result = await _context.Review.AsNoTracking().OrderByDescending(r=>r.ReviewId).ToListAsync();
            return result;
        }
        //public async Task DeleteReview(int reviewId)
        //{
        //    var review = await _context.Review.FindAsync(reviewId);
        //    if (review != null)
        //    {
        //        review.StatusFlag = false;
        //        await _context.SaveChangesAsync();
        //    }
        //}
        public async Task UpdateReviewStatus(int reviewId, int empId)
        {
            var review = await _context.Review.FindAsync(reviewId);
            if (review != null)
            {
                review.StatusFlag = !review.StatusFlag;
                review.UpdatedOn = DateTime.Now;
                review.UpdatedBy = empId;
                await _context.SaveChangesAsync();
            }
        }

        public async Task<ResponseModel> StoreDailyTaskService(DailyTaskLogDTO data)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                var taskRecord = new DailyTaskLog
                {
                    Module = data.Module,
                    Status = data.Status,
                    ServiceId = data.ServiceId,
                    Message = data.Message,
                    TaskRunDateTime = DateTime.Now
                };

                _context.DailyTaskLogs.Add(taskRecord);
                await _context.SaveChangesAsync();

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "Task log stored successfully.";
                responseModel.Data = taskRecord.DailyTaskId;
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;
        }

        public async Task<string> GetServiceSlugsAsyncById(int Id, int moduleType, int countryOrigin)
        {
            IQueryable<string> query = null;

            bool IsIndia = countryOrigin == 1;
            bool IsUae = countryOrigin == 2;

            switch ((ReviewSectionModule)moduleType)
            {
                case ReviewSectionModule.Holiday:
                    query = _Holidaycontext.Package_Details
                        .Where(s => s.IsIndia == IsIndia && s.IsUAE == IsUae && s.PackageId == Id)
                        .Select(s => s.Slug);
                    break;

                case ReviewSectionModule.Activity:
                    query = _activityDBContext.ActivitiesDetails
                        .Where(s => IsUae && s.ActivityId == Id)
                        .Select(s => s.Slug);
                    break;

                case ReviewSectionModule.Staycation:
                    query = _staycationDBContext.Staycations
                        .Where(s => IsUae && s.StaycationId == Id)
                        .Select(s => s.Slug);
                    break;

                case ReviewSectionModule.Visa:
                    query = _visaDBContext.VisaDetails
                        .Where(s => IsUae && s.VisaId == Id)
                        .Select(s => s.Slug);
                    break;

                case ReviewSectionModule.CountryCityPage:
                    query = _context.CommonCountryCityDynamicPage
                        .Where(s => s.Id == Id && s.CountryEnum == countryOrigin)
                        .Select(s => s.Slug);
                    break;

                case ReviewSectionModule.SeasonalDealsPage:
                    query = from sub in _context.SeasonalDealPageSubCategory
                            join cat in _context.SeasonalDealPageCategory
                                on sub.CategoryId equals cat.Id
                            where sub.Id == Id && cat.CountryEnum == countryOrigin
                            select sub.Slug;
                    break;

                default:
                    return string.Empty;
            }

            if (query == null) return string.Empty;

            return await query.FirstOrDefaultAsync() ?? string.Empty;
        }
        public async Task<ServiceSlugDto> GetServiceSlugsIdAsync(string search, int moduleType, int countryOrigin)
        {
            IQueryable<ServiceSlugDto>? query = null;
            bool IsIndia = false;
            bool IsUea = false;
            if (countryOrigin == 1)
            {
                IsIndia = true;
            }
            if (countryOrigin == 2)
            {
                IsUea = true;
            }
            if (!string.IsNullOrEmpty(search))
            {
                switch ((ReviewSectionModule)moduleType)
                {
                    case ReviewSectionModule.Holiday:
                        query = _Holidaycontext.Package_Details.Where(s => s.StatusFlag && s.IsIndia == IsIndia && s.IsUAE == IsUea && s.Slug.ToLower() == search.ToLower())
                                .Select(s => new ServiceSlugDto
                                {
                                    Id = s.PackageId,
                                    Text = s.Slug
                                });
                        break;

                    case ReviewSectionModule.Activity:
                        query = _activityDBContext.ActivitiesDetails
                            .Where(s => s.StatusFlag && IsUea && string.IsNullOrEmpty(search) ||
                                        s.Slug.ToLower().Equals(search.ToLower()))
                            .Select(s => new ServiceSlugDto
                            {
                                Id = s.ActivityId,
                                Text = s.Slug
                            });
                        break;

                    case ReviewSectionModule.Staycation:
                        query = _staycationDBContext.Staycations
                            .Where(s => s.Status == true && IsUea && string.IsNullOrEmpty(search) ||
                                        s.Slug.ToLower().Equals(search.ToLower()))
                            .Select(s => new ServiceSlugDto
                            {
                                Id = s.StaycationId,
                                Text = s.Slug
                            });
                        break;

                    //case ReviewSectionModule.Hotel:
                    //    query = _hotelDbContext.Hotels
                    //        .Where(s => string.IsNullOrEmpty(search) ||
                    //                    s.Slug.ToLower().Equals(search.ToLower()))
                    //    .Select(s => new ServiceSlugDto
                    //    {
                    //        Id = s.HotelId,
                    //        Text = s.Slug
                    //    });
                    //    break;


                    case ReviewSectionModule.Visa:
                        query = _visaDBContext.VisaDetails
                            .Where(s => s.StatusFlag == true && IsUea && string.IsNullOrEmpty(search) ||
                                        s.Slug.ToLower().Equals(search.ToLower()))
                            .Select(s => new ServiceSlugDto
                            {
                                Id = s.VisaId,
                                Text = s.Slug
                            });
                        break;

                    case ReviewSectionModule.CountryCityPage:
                        query = _context.CommonCountryCityDynamicPage
                            .Where(s => s.StatusFlag && s.CountryEnum == countryOrigin && string.IsNullOrEmpty(search) ||
                                        s.Slug.ToLower().Equals(search.ToLower()))
                            .Select(s => new ServiceSlugDto
                            {
                                Id = s.Id,
                                Text = s.Slug
                            });
                        break;

                    case ReviewSectionModule.SeasonalDealsPage:
                        query = from sub in _context.SeasonalDealPageSubCategory
                                join cat in _context.SeasonalDealPageCategory
                                    on sub.CategoryId equals cat.Id
                                where cat.CountryEnum == countryOrigin && cat.StatusFlag == true && sub.StatusFlag == true &&
                                      (string.IsNullOrEmpty(search) || sub.Slug.ToLower().Equals(search.ToLower()))
                                select new ServiceSlugDto
                                {
                                    Id = sub.Id,
                                    Text = sub.Slug
                                };

                        break;

                    default:
                        return new ServiceSlugDto();
                }
            }

            if (query == null) return new ServiceSlugDto();

            return await query.FirstOrDefaultAsync();
        }

        public async Task<List<ServiceSlugDto>> GetServiceSlugsAsync(string search, int moduleType = 0, int countryOrigin = 0)
        {
            IQueryable<ServiceSlugDto>? query = null;

            bool? isIndia = countryOrigin == 1 ? true : (bool?)null;
            bool? isUae = countryOrigin == 2 ? true : (bool?)null;

            search = search?.Trim().ToLower();

            switch ((ReviewSectionModule)moduleType)
            {
                case ReviewSectionModule.Holiday:
                    query = _Holidaycontext.Package_Details
                        .Where(s => s.StatusFlag
                                    && (isIndia == null || s.IsIndia == isIndia)
                                    && (isUae == null || s.IsUAE == isUae)
                                    && (string.IsNullOrEmpty(search) || s.Slug.ToLower().StartsWith(search)))
                        .Select(s => new ServiceSlugDto
                        {
                            Id = s.PackageId,
                            Text = s.Slug
                        });
                    break;

                case ReviewSectionModule.Activity:
                    query = _activityDBContext.ActivitiesDetails
                        .Where(s => s.StatusFlag
                                    && (isUae == null )
                                    && (string.IsNullOrEmpty(search) || s.Slug.ToLower().StartsWith(search)))
                        .Select(s => new ServiceSlugDto
                        {
                            Id = s.ActivityId,
                            Text = s.Slug
                        });
                    break;

                case ReviewSectionModule.Staycation:
                    query = _staycationDBContext.Staycations
                        .Where(s => s.Status==true
                                    && (isUae == null)
                                    && (string.IsNullOrEmpty(search) || s.Slug.ToLower().StartsWith(search)))
                        .Select(s => new ServiceSlugDto
                        {
                            Id = s.StaycationId,
                            Text = s.Slug
                        });
                    break;

                case ReviewSectionModule.Visa:
                    query = _visaDBContext.VisaDetails
                        .Where(s => s.StatusFlag
                                    && (isUae == null)
                                    && (string.IsNullOrEmpty(search) || s.Slug.ToLower().StartsWith(search)))
                        .Select(s => new ServiceSlugDto
                        {
                            Id = s.VisaId,
                            Text = s.Slug
                        });
                    break;

                case ReviewSectionModule.CountryCityPage:
                    query = _context.CommonCountryCityDynamicPage
                        .Where(s => s.StatusFlag
                                    && (countryOrigin == 0 || s.CountryEnum == countryOrigin)
                                    && (string.IsNullOrEmpty(search) || s.Slug.ToLower().StartsWith(search)))
                        .Select(s => new ServiceSlugDto
                        {
                            Id = s.Id,
                            Text = s.Slug
                        });
                    break;

                case ReviewSectionModule.SeasonalDealsPage:
                    query = from sub in _context.SeasonalDealPageSubCategory
                            join cat in _context.SeasonalDealPageCategory
                                on sub.CategoryId equals cat.Id
                            where cat.StatusFlag
                                  && sub.StatusFlag
                                  && (countryOrigin == 0 || cat.CountryEnum == countryOrigin)
                                  && (string.IsNullOrEmpty(search) || sub.Slug.ToLower().StartsWith(search))
                            select new ServiceSlugDto
                            {
                                Id = sub.Id,
                                Text = sub.Slug
                            };
                    break;

                default:
                    {
                        var results = new List<ServiceSlugDto>();

                        var holiday = await _Holidaycontext.Package_Details
                            .Where(s => s.StatusFlag && (string.IsNullOrEmpty(search) || s.Slug.ToLower().StartsWith(search)))
                            .Select(s => new ServiceSlugDto { Id = s.PackageId, Text = s.Slug })
                            .ToListAsync();

                        var activity = await _activityDBContext.ActivitiesDetails
                            .Where(s => s.StatusFlag && (string.IsNullOrEmpty(search) || s.Slug.ToLower().StartsWith(search)))
                            .Select(s => new ServiceSlugDto { Id = s.ActivityId, Text = s.Slug })
                            .ToListAsync();

                        var staycation = await _staycationDBContext.Staycations
                            .Where(s => s.Status==true && (string.IsNullOrEmpty(search) || s.Slug.ToLower().StartsWith(search)))
                            .Select(s => new ServiceSlugDto { Id = s.StaycationId, Text = s.Slug })
                            .ToListAsync();

                        var visa = await _visaDBContext.VisaDetails
                            .Where(s => s.StatusFlag && (string.IsNullOrEmpty(search) || s.Slug.ToLower().StartsWith(search)))
                            .Select(s => new ServiceSlugDto { Id = s.VisaId, Text = s.Slug })
                            .ToListAsync();

                        var countryCity = await _context.CommonCountryCityDynamicPage
                            .Where(s => s.StatusFlag && (string.IsNullOrEmpty(search) || s.Slug.ToLower().StartsWith(search)))
                            .Select(s => new ServiceSlugDto { Id = s.Id, Text = s.Slug })
                            .ToListAsync();

                        var seasonalDeals = await (from sub in _context.SeasonalDealPageSubCategory
                                                   join cat in _context.SeasonalDealPageCategory
                                                   on sub.CategoryId equals cat.Id
                                                   where cat.StatusFlag && sub.StatusFlag &&
                                                         (string.IsNullOrEmpty(search) || sub.Slug.ToLower().StartsWith(search))
                                                   select new ServiceSlugDto { Id = sub.Id, Text = sub.Slug })
                                                  .ToListAsync();

                        // Merge all results
                        results.AddRange(holiday);
                        results.AddRange(activity);
                        results.AddRange(staycation);
                        results.AddRange(visa);
                        results.AddRange(countryCity);
                        results.AddRange(seasonalDeals);

                        // Order and take top 50
                        return results
                            .OrderBy(s => s.Text)
                            .Take(50)
                            .ToList();
                    }
                  
            }

            if (query == null) return new List<ServiceSlugDto>();

            return await query
                .OrderBy(s => s.Text)
                .Take(50)
                .ToListAsync();
        }

        public async Task<ReviewDTO> GETByIdReview(int id)
        {
            // First, get the review entity from the database
            var reviewEntity = await _context.Review
                .Where(r => r.ReviewId == id)
                .FirstOrDefaultAsync();

            if (reviewEntity == null)
                return new ReviewDTO();

            // Then, get the service slug asynchronously
            string serviceSlug = await GetServiceSlugsAsyncById(
                reviewEntity.ServiceId,
                (int)reviewEntity.ReviewSectionType,
                (int)reviewEntity.CountryEnum
            );

            // Map to DTO
            var reviewDto = new ReviewDTO
            {
                ReviewId = reviewEntity.ReviewId,
                UserName = reviewEntity.UserName,
                ReviewSectionType = reviewEntity.ReviewSectionType,
                CountryEnum = reviewEntity.CountryEnum,
                UserImageUrl = reviewEntity.UserImageUrl,
                ReviewedOn = reviewEntity.ReviewedOn,
                Rating = reviewEntity.Rating,
                ReviewText = reviewEntity.ReviewText,
                ReviewImages = reviewEntity.ReviewImages,
                CreatedBy = reviewEntity.CreatedBy,
                UpdatedBy = reviewEntity.UpdatedBy,
                UpdatedOn = reviewEntity.UpdatedOn,
                ServiceId = reviewEntity.ServiceId,
                ServiceSlug = serviceSlug,
                StatusFlag = reviewEntity.StatusFlag,
                IsPublish = reviewEntity.IsPublish
            };

            return reviewDto;
        }



        public async Task<ResponseModel> AddorEditReview(ReviewDTO model)
        {
            var response = new ResponseModel();

            try
            {
                if (model.ReviewId == 0)
                {
                    //  Create Mode
                    var entity = new Review
                    {
                        UserName = model.UserName,
                        UserImageUrl = model.UserImageUrl,
                        ReviewSectionType = model.ReviewSectionType,
                        CountryEnum = model.CountryEnum,
                        ReviewedOn = DateTime.Now,
                        Rating = model.Rating,
                        ReviewText = model.ReviewText,
                        ReviewImages = model.ReviewImages ?? new List<string>(),
                        CreatedBy = model.CreatedBy,
                        UpdatedBy = model.CreatedBy,
                        UpdatedOn = DateTime.Now,
                        ServiceId = model.ServiceId,
                        StatusFlag = true,
                        IsPublish = model.IsPublish
                    };

                    await _context.Review.AddAsync(entity);
                }
                else
                {
                    // Update Mode
                    var entity = await _context.Review.FirstOrDefaultAsync(x => x.ReviewId == model.ReviewId);

                    if (entity == null)
                    {
                        response.Status = StatusEnums.error.ToString();
                        response.Message = "Review not found.";
                        return response;
                    }

                    // Update existing fields
                    entity.UserName = model.UserName;
                    entity.UserImageUrl = model.UserImageUrl ?? entity.UserImageUrl;
                    entity.ReviewSectionType = model.ReviewSectionType;
                    entity.CountryEnum = model.CountryEnum;
                    entity.Rating = model.Rating;
                    entity.ReviewText = model.ReviewText;
                    entity.ReviewImages = model.ReviewImages ?? new List<string>();
                    entity.ServiceId = model.ServiceId;
                    entity.IsPublish = model.IsPublish;
                    entity.UpdatedBy = model.UpdatedBy;
                    entity.UpdatedOn = DateTime.Now;

                    _context.Review.Update(entity);
                }

                // Save changes
                await _context.SaveChangesAsync();

                response.Status = StatusEnums.success.ToString();
                response.Message = model.ReviewId == 0
                    ? "Review created successfully."
                    : "Review updated successfully.";
            }
            catch (Exception ex)
            {
                response.Status = StatusEnums.error.ToString();
                response.Message = $"Error: {ex.Message}";
            }

            return response;
        }

        public async Task<List<MissionStatement>> MissionstatementtList()
        {
            var result = await _context.MissionStatement.ToListAsync();

            return result;
        }

        public async Task<MissionStatement> GETByIdmissionstatement(int id)
        {
            var result = await _context.MissionStatement.FindAsync(id);
            return result;
        }
        public async Task<ResponseModel> CreateOrEditMissionStatement(MissionStatement model)
        {
            ResponseModel response = new ResponseModel();
            try
            {
                if (model.Id == 0)
                {
                    // Create Mode
                    model.CreatedOn = DateTime.Now;
                    _context.Add(model);
                }
                else
                {
                    // Update Mode
                    var result = await _context.MissionStatement.FirstOrDefaultAsync(x => x.Id == model.Id);
                    if (result != null)
                    {
                        result.Heading = model.Heading;
                        result.Content = model.Content;
                        result.ReviewSectionType = model.ReviewSectionType;
                        result.CountryEnum = model.CountryEnum;
                        result.IsLandingStatemnt = model.IsLandingStatemnt;
                        result.UpdatedBy = model.UpdatedBy;
                        result.UpdatedOn = DateTime.Now;
                        _context.Update(result);
                    }
                    else
                    {
                        response.Status = StatusEnums.error.ToString();
                        response.Message = "Statement not found.";
                        return response;
                    }
                }

                await _context.SaveChangesAsync(); // Save changes to database

                response.Status = StatusEnums.success.ToString();
                response.Message = "Operation successful";
            }
            catch (Exception ex)
            {
                response.Status = StatusEnums.error.ToString();
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<List<AccountMaster>> UserList()
        {
            var result = await _context.AccountMaster.ToListAsync();
            return result;
        }
        public ResponseModel UpdateUserStatus(int UserId, bool NewStatus)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var AccountMaster = _context.AccountMaster.Find(UserId);
                if (AccountMaster == null)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "User not found.";
                    return responseModel;
                }

                AccountMaster.IsActive = NewStatus;

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "User status changed successfully.";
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


        public ResponseModel GetDealsData()
        {
            ResponseModel rm = new();
            try
            {
                var deals = _context.Deals
            .Where(x => x.StatusFlag == true)
            .Include(d => d.ListFAQ.Where(f => f.StatusFlag == true))
            .OrderBy(d => d.Id)
            .ToList();

                rm.Data = deals.Select(d => new
                {
                    success = true,
                    data = deals.Select(d => new
                    {
                        d.Id,
                        d.PageName,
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
                rm.Status = StatusEnums.error.ToString();
                rm.Message = ex.Message;
            }
            return rm;
        }
        public ResponseModel SearchModuleData(string module)
        {
            ResponseModel rm = new();
            try
            {
                if (module == "Holiday")
                {
                    var result = _Holidaycontext.Package_Details.Where(x => x.StatusFlag == true).ToList();
                    rm.Data = result;
                }
                if (module == "Activity")
                {
                    var result = _activityDBContext.ActivitiesDetails.Where(x => x.StatusFlag == true).ToList();
                    rm.Data = result;
                }
                if (module == "Staycation")
                {
                    var result = _staycationDBContext.Staycations.Where(x => x.Status == true).ToList();
                    rm.Data = result;
                }
                if (module == "Visa")
                {
                    var result = _visaDBContext.VisaDetails.Where(x => x.StatusFlag == true).ToList();
                    rm.Data = result;
                }
                if (module == "Hotel")
                {
                    var result = _hotelDbContext.Hotels.Where(x => x.isDeals).ToList();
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

        public ResponseModel AddEditDeal(int Id, string PageName, string Type, string ExpirationDate, string PageSlug, int CountryEnum)
        {
            ResponseModel rm = new();
            try
            {
                //DateTime parsedExpirationDate;
                //if (!DateTime.TryParse(ExpirationDate, out parsedExpirationDate))
                //{
                //    parsedExpirationDate = DateTime.Now.AddMonths(1);
                //}
                DateTime parsedExpirationDate = DateTime.MinValue;

                if (!string.IsNullOrWhiteSpace(ExpirationDate) &&
                    ExpirationDate.ToLower() != "undefined" &&
                    DateTime.TryParse(ExpirationDate, out var tempDate))
                {
                    parsedExpirationDate = tempDate;
                }

                var result = new Deals
                {
                    Id = Id,
                    ExpirationDate = parsedExpirationDate,
                    PageName = PageName,
                    Type = Type,
                    PageSlug = PageSlug,
                    countryEnum = CountryEnum,
                    StatusFlag = true
                };
                var isExist = _context.Deals.Where(x => x.Id == Id).Any();
                if (!isExist)
                {
                    result.CreatedOn = DateTime.Now;
                    result.CreatedBy = GetCurrentUser();
                    _context.Deals.Add(result);
                }
                else
                {
                    result.UpdatedOn = DateTime.Now;
                    result.UpdatedBy = GetCurrentUser();
                    _context.Deals.Update(result);
                }

                _context.SaveChanges();
                rm.Status = StatusEnums.success.ToString();
                rm.Data = result.Id;
            }
            catch (Exception ex)
            {
                rm.Message = ex.Message;
                rm.Status = StatusEnums.error.ToString();
            }
            return rm;
        }

        public ResponseModel AddEditDealDetails(string Type, bool StatusFlag, string SelectedIds, int MappingPageId, int Id)
        {
            ResponseModel rm = new();
            try
            {
                if (Type == "Holiday")
                {
                    var result = new HolidayDeals
                    {
                        SelectedIds = SelectedIds,
                        MappingPageId = MappingPageId,
                        StatusFlag = true
                    };

                    var isExist = _Holidaycontext.HolidayDeals.Where(x => x.MappingPageId == MappingPageId).Any();
                    if (!isExist)
                    {
                        _Holidaycontext.HolidayDeals.Add(result);
                        _Holidaycontext.SaveChanges();
                    }
                    else
                    {
                        var Exist = _Holidaycontext.HolidayDeals.Where(x => x.MappingPageId == MappingPageId).FirstOrDefault();

                        Exist.SelectedIds = SelectedIds;
                        Exist.MappingPageId = MappingPageId;
                        Exist.StatusFlag = true;
                        _Holidaycontext.SaveChanges();
                    }
                }
                if (Type == "Activity")
                {
                    var result = new ActivitiesDeals
                    {
                        SelectedIds = SelectedIds,
                        MappingPageId = MappingPageId,
                        StatusFlag = true
                    };

                    var isExist = _activityDBContext.ActivityDeals.Where(x => x.MappingPageId == MappingPageId).Any();
                    if (!isExist)
                    {
                        _activityDBContext.ActivityDeals.Add(result);
                        _activityDBContext.SaveChanges();
                    }
                    else
                    {
                        var Exist = _activityDBContext.ActivityDeals.Where(x => x.MappingPageId == MappingPageId).FirstOrDefault();

                        Exist.SelectedIds = SelectedIds;
                        Exist.MappingPageId = MappingPageId;
                        Exist.StatusFlag = true;
                        _activityDBContext.SaveChanges();
                    }
                }
                if (Type == "Staycation")
                {
                    var result = new StaycationDeals
                    {
                        SelectedIds = SelectedIds,
                        MappingPageId = MappingPageId,
                        StatusFlag = true
                    };

                    var isExist = _staycationDBContext.StaycationDeals.Where(x => x.MappingPageId == MappingPageId).Any();
                    if (!isExist)
                    {
                        _staycationDBContext.StaycationDeals.Add(result);
                        _staycationDBContext.SaveChanges();
                    }
                    else
                    {
                        var Exist = _staycationDBContext.StaycationDeals.Where(x => x.MappingPageId == MappingPageId).FirstOrDefault();

                        Exist.SelectedIds = SelectedIds;
                        Exist.MappingPageId = MappingPageId;
                        Exist.StatusFlag = true;
                        _staycationDBContext.SaveChanges();
                    }
                }
                if (Type == "Visa")
                {
                    var result = new VisaDeals
                    {
                        SelectedIds = SelectedIds,
                        MappingPageId = MappingPageId,
                        StatusFlag = true
                    };

                    var isExist = _visaDBContext.VisaDeals.Where(x => x.MappingPageId == MappingPageId).Any();
                    if (!isExist)
                    {
                        _visaDBContext.VisaDeals.Add(result);
                        _visaDBContext.SaveChanges();
                    }
                    else
                    {
                        var Exist = _visaDBContext.VisaDeals.Where(x => x.MappingPageId == MappingPageId).FirstOrDefault();

                        Exist.SelectedIds = SelectedIds;
                        Exist.MappingPageId = MappingPageId;
                        Exist.StatusFlag = true;
                        _visaDBContext.SaveChanges();
                    }
                }
                if (Type == "Hotel")
                {
                    var result = new HotelDeals
                    {
                        SelectedIds = SelectedIds,
                        MappingPageId = MappingPageId,
                        StatusFlag = true
                    };

                    var isExist = _hotelDbContext.HotelDeals.Where(x => x.MappingPageId == MappingPageId).Any();
                    if (!isExist)
                    {
                        _hotelDbContext.HotelDeals.Add(result);
                        _hotelDbContext.SaveChanges();
                    }
                    else
                    {
                        var Exist = _hotelDbContext.HotelDeals.Where(x => x.MappingPageId == MappingPageId).FirstOrDefault();

                        Exist.SelectedIds = SelectedIds;
                        Exist.MappingPageId = MappingPageId;
                        Exist.StatusFlag = true;
                        _hotelDbContext.SaveChanges();
                    }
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

        public ResponseModel SaveDeal(Deals deal, string listFAQ = null)
        {
            ResponseModel rm = new();
            try
            {
                List<DealsFAQ> faqs = !string.IsNullOrEmpty(listFAQ)
            ? JsonConvert.DeserializeObject<List<DealsFAQ>>(listFAQ)
            : new List<DealsFAQ>();

                if (deal.Id == 0)
                {
                    if (deal.Type == "Image" || deal.Type == "Heading")
                    {
                        var existingSameTypeDeals = _context.Deals
                            .Where(x => x.Type == deal.Type && x.StatusFlag && x.countryEnum == deal.countryEnum)
                            .ToList();

                        foreach (var ex in existingSameTypeDeals)
                        {
                            ex.StatusFlag = false;
                        }
                        _context.SaveChanges();
                    }

                    _context.Deals.Add(deal);
                    _context.SaveChanges();

                    if (deal.Type == "FAQ" && faqs != null)
                    {
                        foreach (var faq in faqs)
                        {
                            faq.DealsId = deal.Id;
                            faq.StatusFlag = true;
                            faq.CreatedBy = GetCurrentUser();
                            faq.CreatedOn = DateTime.Now;
                        }
                        deal.ListFAQ = faqs;
                        _context.DealsFAQ.AddRange(faqs);
                    }
                }
                else
                {
                    var existingDeal = _context.Deals
                        .Include(d => d.ListFAQ)
                        .FirstOrDefault(d => d.Id == deal.Id);

                    if (existingDeal == null)
                    {
                        rm.Message = "Deal not found";
                        rm.Status = StatusEnums.error.ToString();
                        return rm;
                    }

                    existingDeal.PageName = deal.PageName;
                    existingDeal.PageSlug = deal.PageSlug;
                    existingDeal.Type = deal.Type;
                    existingDeal.ExpirationDate = deal.ExpirationDate;
                    existingDeal.countryEnum = deal.countryEnum;
                    existingDeal.UpdatedBy = GetCurrentUser();
                    existingDeal.UpdatedOn = DateTime.Now;

                    if (deal.Type == "Image")
                    {
                        existingDeal.ImagePath = deal.ImagePath;
                        existingDeal.ImageText = deal.ImageText;
                        existingDeal.ImageUrl = deal.ImageUrl;
                        existingDeal.AlternateText = deal.AlternateText;
                    }
                    else if (deal.Type == "Heading")
                    {
                        existingDeal.HeadingText = deal.HeadingText;
                        existingDeal.HeadingDetail = deal.HeadingDetail;
                    }

                    if (deal.Type == "FAQ" && faqs != null)
                    {
                        var faqsToRemove = existingDeal.ListFAQ
                            .Where(ef => !faqs.Any(df => df.Id == ef.Id))
                            .ToList();

                        foreach (var faq in faqsToRemove)
                        {
                            faq.StatusFlag = false;
                        }

                        foreach (var faq in faqs)
                        {
                            var existingFaq = existingDeal.ListFAQ
                                .FirstOrDefault(f => f.Id == faq.Id);

                            if (existingFaq != null)
                            {
                                existingFaq.Question = faq.Question;
                                existingFaq.Answer = faq.Answer;
                                existingFaq.StatusFlag = true;
                                existingFaq.UpdatedOn = DateTime.Now;
                                existingFaq.UpdatedBy = GetCurrentUser();
                            }
                            else
                            {
                                var newFaq = new DealsFAQ
                                {
                                    Question = faq.Question,
                                    Answer = faq.Answer,
                                    DealsId = existingDeal.Id,
                                    StatusFlag = true,
                                    CreatedBy = GetCurrentUser(),
                                    CreatedOn = DateTime.Now
                                };
                                existingDeal.ListFAQ.Add(newFaq);
                            }
                        }
                    }
                }

                _context.SaveChanges();

                rm.Status = StatusEnums.success.ToString();
                rm.Data = deal.Id;
            }
            catch (Exception ex)
            {
                rm.Message = ex.Message;
                rm.Status = StatusEnums.error.ToString();
            }
            return rm;
        }

        public ResponseModel RemoveDeal(int id)
        {
            ResponseModel rm = new();
            try
            {
                var deal = _context.Deals
                    .Include(d => d.ListFAQ)
                    .FirstOrDefault(d => d.Id == id);

                if (deal == null)
                {
                    rm.Message = "Deal not found";
                    rm.Status = StatusEnums.error.ToString();
                    return rm;
                }
                deal.StatusFlag = false;
                _context.SaveChanges();
                var isExist = _Holidaycontext.HolidayDeals.Where(x => x.MappingPageId == id).Any();
                if (isExist)
                {
                    var exist = _Holidaycontext.HolidayDeals.Where(x => x.MappingPageId == id).ToList();
                    foreach (var ex in exist)
                    {
                        ex.StatusFlag = false;
                    }
                    _Holidaycontext.SaveChanges();
                }
                var isactivityExist = _activityDBContext.ActivityDeals.Where(x => x.MappingPageId == id).Any();
                if (isactivityExist)
                {
                    var exist = _activityDBContext.ActivityDeals.Where(x => x.MappingPageId == id).ToList();
                    foreach (var ex in exist)
                    {
                        ex.StatusFlag = false;
                    }
                    _activityDBContext.SaveChanges();
                }
                var isstaycationExist = _staycationDBContext.StaycationDeals.Where(x => x.MappingPageId == id).Any();
                if (isstaycationExist)
                {
                    var exist = _staycationDBContext.StaycationDeals.Where(x => x.MappingPageId == id).ToList();
                    foreach (var ex in exist)
                    {
                        ex.StatusFlag = false;
                    }
                    _staycationDBContext.SaveChanges();
                }
                var isvisaExist = _visaDBContext.VisaDeals.Where(x => x.MappingPageId == id).Any();
                if (isvisaExist)
                {
                    var exist = _visaDBContext.VisaDeals.Where(x => x.MappingPageId == id).ToList();
                    foreach (var ex in exist)
                    {
                        ex.StatusFlag = false;
                    }
                    _visaDBContext.SaveChanges();
                }
                var isHotelExist = _hotelDbContext.HotelDeals.Where(x => x.MappingPageId == id).Any();
                if (isHotelExist)
                {
                    var exist = _hotelDbContext.HotelDeals.Where(x => x.MappingPageId == id).ToList();
                    foreach (var ex in exist)
                    {
                        ex.StatusFlag = false;
                    }
                    _hotelDbContext.SaveChanges();
                }
                rm.Status = StatusEnums.success.ToString();
                rm.Message = "Deal removed successfully";
            }
            catch (Exception ex)
            {
                rm.Message = ex.Message;
                rm.Status = StatusEnums.error.ToString();
            }
            return rm;
        }
        public ResponseModel GetSelectedIdFromModule(string Type, int id)
        {
            ResponseModel rm = new();
            try
            {
                if (Type == "Holiday")
                {
                    var result = _Holidaycontext.HolidayDeals.Where(x => x.StatusFlag == true && x.MappingPageId == id).ToList();
                    rm.Data = result;
                }
                if (Type == "Activity")
                {
                    var result = _activityDBContext.ActivityDeals.Where(x => x.StatusFlag == true && x.MappingPageId == id).ToList();
                    rm.Data = result;
                }
                if (Type == "Staycation")
                {
                    var result = _staycationDBContext.StaycationDeals.Where(x => x.StatusFlag == true && x.MappingPageId == id).ToList();
                    rm.Data = result;
                }
                if (Type == "Visa")
                {
                    var result = _visaDBContext.VisaDeals.Where(x => x.StatusFlag == true && x.MappingPageId == id).ToList();
                    rm.Data = result;
                }
                if (Type == "Hotel")
                {
                    var result = _hotelDbContext.HotelDeals.Where(x => x.StatusFlag && x.MappingPageId == id).ToList();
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
        #region Seasonal Deal Pages
        public ResponseModel SaveSeasonalDealPage(SeasonalDealPage model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                model.Title = model.Title?.Trim();
                model.Slug = GenerateSlug(model.Slug).ToLower().Trim();

                //// Check if CountryCityDynamicPage or Slug already exists
                //bool isDuplicate = _context.SeasonalDealPage
                //    .AsNoTracking()
                //    .Any(p => (p.Title.ToLower() == model.Title.ToLower()));

                //if (isDuplicate)
                //{
                //    responseModel.Status = StatusEnums.error.ToString();
                //    responseModel.Message = "Page Name already exists.";
                //    return responseModel;
                //}


                if (model.Id == 0) // Add Mode
                {
                    var newPage = new SeasonalDealPage
                    {
                        Title = model.Title,
                        Slug = model.Slug,
                        PageThumbnal = model.PageThumbnal == null ? "" : model.PageThumbnal,
                        AppPageThumbnal = model.AppPageThumbnal == null ? "" : model.AppPageThumbnal,
                        IsCommingSoon = model.IsCommingSoon,
                        IsExpire = model.IsExpire,
                        CountryEnum = model.CountryEnum,
                        PageThumbnailAlt = model.PageThumbnailAlt,
                        AppPageThumbnailAlt = model.AppPageThumbnailAlt,
                        StatusFlag = true,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now,
                        Module = model.Module
                    };

                    _context.SeasonalDealPage.Add(newPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _context.SeasonalDealPage
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Page not found";
                        return responseModel;
                    }

                    existingPackageCity.Title = model.Title;
                    existingPackageCity.PageThumbnal = model.PageThumbnal == null ? existingPackageCity.PageThumbnal : model.PageThumbnal;
                    existingPackageCity.AppPageThumbnal = model.AppPageThumbnal == null ? existingPackageCity.AppPageThumbnal : model.AppPageThumbnal;
                    existingPackageCity.IsCommingSoon = model.IsCommingSoon;
                    existingPackageCity.IsExpire = model.IsExpire;
                    existingPackageCity.CountryEnum = model.CountryEnum;
                    existingPackageCity.PageThumbnailAlt = model.PageThumbnailAlt;
                    existingPackageCity.AppPageThumbnailAlt = model.AppPageThumbnailAlt;
                    existingPackageCity.UpdatedBy = GetCurrentUser();
                    existingPackageCity.UpdatedOn = DateTime.Now;
                    existingPackageCity.Module = model.Module;
                }

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.Id == 0 ? "Page Added successfully" : "Page Updated successfully";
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
        public ResponseModel SeasonalDealPageBannerImages(SeasonalDealPageBannerImage model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.Id == 0) // Add Mode
                {
                    var newbannerPage = new SeasonalDealPageBannerImage
                    {
                        PageId = model.PageId,
                        Title = model.Title,
                        Subtitle = model.Subtitle,
                        SubtitleRemark = model.SubtitleRemark,
                        BackgroundImage = model.BackgroundImage,
                        BackgroundImageAlt = model.BackgroundImageAlt,
                        StatusFlag = true,
                        CreatedOn = DateTime.Now,
                        CreatedBy = GetCurrentUser()
                    };

                    _context.SeasonalDealPageBannerImage.Add(newbannerPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _context.SeasonalDealPageBannerImage
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Banner not found";
                        return responseModel;
                    }

                    existingPackageCity.Title = model.Title;
                    existingPackageCity.BackgroundImage = model.BackgroundImage == null ? existingPackageCity.BackgroundImage : model.BackgroundImage;
                    existingPackageCity.BackgroundImageAlt = model.BackgroundImageAlt;
                    existingPackageCity.Subtitle = model.Subtitle;
                    existingPackageCity.SubtitleRemark = model.SubtitleRemark;
                    existingPackageCity.UpdatedOn = DateTime.Now;
                    existingPackageCity.UpdatedBy = GetCurrentUser();
                }
                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.Id == 0 ? "Banner Added successfully" : "Banner Updated successfully";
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
        public ResponseModel SeasonalDealPageFAQ(SeasonalDealPageFAQ model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.Id == 0) // Add Mode
                {
                    var newRatingPage = new SeasonalDealPageFAQ
                    {
                        PageId = model.PageId,
                        Question = model.Question,
                        Answor = model.Answor,
                        StatusFlag = true,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now
                    };

                    _context.SeasonalDealPageFAQ.Add(newRatingPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _context.SeasonalDealPageFAQ
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "FAQs not found";
                        return responseModel;
                    }

                    existingPackageCity.Question = model.Question;
                    existingPackageCity.Answor = model.Answor;
                    existingPackageCity.UpdatedBy = GetCurrentUser();
                    existingPackageCity.UpdatedOn = DateTime.Now;
                }

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.Id == 0 ? "FAQs Added successfully" : "FAQs Updated successfully";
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
        public ResponseModel SeasonalDealPageFAQlist(SeasonalDealPageFAQEnt list)
        {
            var response = new ResponseModel();
            try
            {
                if (list.data == null)
                {
                    response.Status = StatusEnums.error.ToString();
                    response.Message = "FAQ list cannot be empty. Please enter at least one question and answer.";
                    return response;
                }
                var PageId = list.data.First().PageId;

                var existingfaq = _context.SeasonalDealPageFAQ
                   .Where(d => d.PageId == PageId && d.StatusFlag == true)
                   .ToList();

                foreach (var desc in existingfaq)
                {
                    if (!list.data.Any(d => d.Id == desc.Id))
                    {
                        desc.StatusFlag = false;
                    }
                }

                // Step 2: Merge (Insert/Update) FAQ
                foreach (var newDesc in list.data)
                {
                    var existingDesc = existingfaq.FirstOrDefault(d => d.Id == newDesc.Id);
                    if (existingDesc != null)
                    {
                        // Update existing record
                        existingDesc.Question = newDesc.Question;
                        existingDesc.Answor = newDesc.Answor;
                        existingDesc.StatusFlag = true;
                        existingDesc.UpdatedBy = GetCurrentUser();
                        existingDesc.UpdatedOn = DateTime.Now;
                        _context.SeasonalDealPageFAQ.Update(existingDesc);
                        _context.SaveChanges();
                    }
                    else
                    {
                        // Insert new record
                        SeasonalDealPageFAQ ent = new SeasonalDealPageFAQ();
                        ent.PageId = PageId;
                        ent.Question = newDesc.Question;
                        ent.Answor = newDesc.Answor;
                        ent.StatusFlag = true;
                        ent.CreatedOn = DateTime.Now;
                        ent.CreatedBy = GetCurrentUser();
                        _context.Add(ent);
                        _context.SaveChanges();
                    }
                }
                _context.SaveChanges();
                response.Status = "success";
                response.Data = list;
                response.Message = "FAQ added successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while adding/updating FAQ: " + ex.Message;

            }

            return response;
        }
        public ResponseModel SeasonalDealPageHeading(SeasonalDealPageHeading model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.Id == 0) // Add Mode
                {
                    var newHeadingPage = new SeasonalDealPageHeading
                    {
                        PageId = model.PageId,
                        Title = model.Title,
                        Description = model.Description,
                        StatusFlag = true,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now
                    };

                    _context.SeasonalDealPageHeading.Add(newHeadingPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _context.SeasonalDealPageHeading
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Heading not found";
                        return responseModel;
                    }

                    existingPackageCity.Title = model.Title;
                    existingPackageCity.Description = model.Description;
                    existingPackageCity.UpdatedBy = GetCurrentUser();
                    existingPackageCity.UpdatedOn = DateTime.Now;
                }

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.Id == 0 ? "Heading Added successfully" : "Heading Updated successfully";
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
        public ResponseModel SearchModuleDataByModule(string module)
        {
            ResponseModel rm = new();
            try
            {
                if (module == "Holiday" || module == "1")
                {
                    var result = _Holidaycontext.Package_Details
                    .Where(x => x.StatusFlag == true)
                    .Select(x => new ModuleSearchDto
                    {
                        Id = x.PackageId,
                        Name = x.PackageName
                        + (x.IsIndia ? " (IN)" : "")
                        + (x.IsUAE ? " (UAE)" : "")
                    })
                    .ToList();
                    rm.Data = result;
                }
                if (module == "Activity" || module == "2")
                {
                    var result = _activityDBContext.ActivitiesDetails.Where(x => x.StatusFlag == true)
                    .Select(x => new ModuleSearchDto
                    {
                        Id = x.ActivityId,
                        Name = x.ActivityName ?? ""
                    })
                    .ToList();
                    rm.Data = result;
                }
                if (module == "Staycation" || module == "3")
                {
                    var result = _staycationDBContext.Staycations.Where(x => x.Status == true)
                    .Select(x => new ModuleSearchDto
                    {
                        Id = x.StaycationId,
                        Name = x.StaycationName ?? ""
                    })
                    .ToList();
                    rm.Data = result;
                }
                if (module == "Visa" || module == "4")
                {
                    var result = _visaDBContext.VisaDetails.Where(x => x.StatusFlag == true)
                    .Select(x => new ModuleSearchDto
                    {
                        Id = x.VisaId,
                        Name = x.VisaName ?? ""
                    })
                    .ToList();
                    rm.Data = result;
                }
                if (module == "Hotel" || module == "5")
                {
                    var result = _hotelDbContext.Hotels.Where(x => x.isDeals)
                    .Select(x => new ModuleSearchDto
                    {
                        Id = x.Hid,
                        Name = x.Name ?? ""
                    })
                    .ToList();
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
        public ResponseModel SeasonalDealPagePackage(SeasonalDealPagePackage model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                // Removing Last comma 
                if (model.Data.EndsWith(","))
                {
                    model.Data = model.Data.Substring(0, model.Data.Length - 1);
                }

                if (model.Id == 0) // Add Mode
                {
                    var newHeadingPage = new SeasonalDealPagePackage
                    {
                        PageId = model.PageId,
                        Title = model.Title,
                        Type = model.Type,
                        Data = model.Data,
                        StatusFlag = true,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now
                    };

                    _context.SeasonalDealPagePackage.Add(newHeadingPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _context.SeasonalDealPagePackage
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Package not found";
                        return responseModel;
                    }

                    existingPackageCity.Title = model.Title;
                    existingPackageCity.Data = model.Data;
                    existingPackageCity.UpdatedBy = GetCurrentUser();
                    existingPackageCity.UpdatedOn = DateTime.Now;
                }

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.Id == 0 ? "Package Added successfully" : "Package Updated successfully";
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
        

        #endregion
        #region Things To Do Pages
        public ResponseModel ThingsToDoPageImages(ThingsToDoPageImages model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.Id == 0) // Add Mode
                {
                    var newImagePage = new ThingsToDoPageImages
                    {
                        Title = model.Title,
                        Slug = GenerateSlug(model.Slug),
                        ImagePath = model.ImagePath,
                        ImageLoction = model.ImageLoction,
                        Alt = model.Alt,
                        ThingsToDoPageId = model.ThingsToDoPageId,
                        StatusFlag = model.StatusFlag,
                        CreatedOn = DateTime.Now,
                        CreatedBy = GetCurrentUser()
                    };

                    _context.ThingsToDoPageImages.Add(newImagePage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _context.ThingsToDoPageImages
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Image not found";
                        return responseModel;
                    }

                    existingPackageCity.Title = model.Title;
                    existingPackageCity.Slug = GenerateSlug(model.Slug);
                    existingPackageCity.ImagePath = model.ImagePath == null ? existingPackageCity.ImagePath : model.ImagePath;
                    existingPackageCity.ImageLoction = model.ImageLoction;
                    existingPackageCity.Alt = model.Alt;
                    existingPackageCity.StatusFlag = model.StatusFlag;
                    existingPackageCity.UpdatedBy = GetCurrentUser();
                    existingPackageCity.UpdatedOn = DateTime.Now;
                    existingPackageCity.ThingsToDoPageId = model.ThingsToDoPageId;
                }
                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.Id == 0 ? "Image Added successfully" : "Image Updated successfully";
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
        public ResponseModel ThingsToDoPageWhatToDo(ThingsToDoPageWhatToDo model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.Id == 0) // Add Mode
                {
                    var newHeadingPage = new ThingsToDoPageWhatToDo
                    {
                        ThingsToDoPageId = model.ThingsToDoPageId,
                        Title = model.Title,
                        Description = model.Description,
                        StatusFlag = model.StatusFlag,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now
                    };

                    _context.ThingsToDoPageWhatToDo.Add(newHeadingPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _context.ThingsToDoPageWhatToDo
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "What To Do not found";
                        return responseModel;
                    }

                    existingPackageCity.Title = model.Title;
                    existingPackageCity.Description = model.Description;
                    existingPackageCity.StatusFlag = model.StatusFlag;
                    existingPackageCity.UpdatedBy = GetCurrentUser();
                    existingPackageCity.UpdatedOn = DateTime.Now;
                    existingPackageCity.ThingsToDoPageId = model.ThingsToDoPageId;
                }

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.Id == 0 ? "What To Do Added successfully" : "What To Do Updated successfully";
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
        public ResponseModel ThingsToDoPageActivity(ThingsToDoPageActivity model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.Id == 0) // Add Mode
                {
                    var newHeadingPage = new ThingsToDoPageActivity
                    {
                        ThingsToDoPageId = model.ThingsToDoPageId,
                        ActivityIds = model.ActivityIds,
                        StatusFlag = true,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now
                    };

                    _context.ThingsToDoPageActivity.Add(newHeadingPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _context.ThingsToDoPageActivity
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Activity not found";
                        return responseModel;
                    }

                    existingPackageCity.ThingsToDoPageId = model.ThingsToDoPageId;
                    existingPackageCity.ActivityIds = model.ActivityIds;
                    existingPackageCity.UpdatedBy = GetCurrentUser();
                    existingPackageCity.UpdatedOn = DateTime.Now;
                }

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.Id == 0 ? "Activity Added successfully" : "Activity Updated successfully";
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
        public ResponseModel ThingsToDoPageTrendingTourPackages(ThingsToDoPageTrendingTourPackages model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.Id == 0) // Add Mode
                {
                    var newHeadingPage = new ThingsToDoPageTrendingTourPackages
                    {
                        ThingsToDoPageId = model.ThingsToDoPageId,
                        Title = model.Title,
                        SubTitle = model.SubTitle,
                        Data = model.Data,
                        ViewAllLink = model.ViewAllLink,
                        StatusFlag = model.StatusFlag,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now
                    };

                    _context.ThingsToDoPageTrendingTourPackages.Add(newHeadingPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _context.ThingsToDoPageTrendingTourPackages
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Package not found";
                        return responseModel;
                    }

                    existingPackageCity.Title = model.Title;
                    existingPackageCity.SubTitle = model.SubTitle;
                    existingPackageCity.Data = model.Data;
                    existingPackageCity.ViewAllLink = model.ViewAllLink;
                    existingPackageCity.StatusFlag = model.StatusFlag;
                    existingPackageCity.ThingsToDoPageId = model.ThingsToDoPageId;
                    existingPackageCity.UpdatedBy = GetCurrentUser();
                    existingPackageCity.UpdatedOn = DateTime.Now;
                }

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.Id == 0 ? "Package Added successfully" : "Package Updated successfully";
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
        public ResponseModel ThingsToDoPageFAQ(ThingsToDoPageFAQ model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.Id == 0) // Add Mode
                {
                    var newHeadingPage = new ThingsToDoPageFAQ
                    {
                        ThingsToDoPageId = model.ThingsToDoPageId,
                        Question = model.Question,
                        Answor = model.Answor,
                        StatusFlag = model.StatusFlag,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now
                    };

                    _context.ThingsToDoPageFAQ.Add(newHeadingPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _context.ThingsToDoPageFAQ
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "FAQ not found";
                        return responseModel;
                    }

                    existingPackageCity.Question = model.Question;
                    existingPackageCity.Answor = model.Answor;
                    existingPackageCity.StatusFlag = model.StatusFlag;
                    existingPackageCity.ThingsToDoPageId = model.ThingsToDoPageId;
                    existingPackageCity.UpdatedBy = GetCurrentUser();
                    existingPackageCity.UpdatedOn = DateTime.Now;
                }

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.Id == 0 ? "FAQ Added successfully" : "FAQ Updated successfully";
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
        public ResponseModel ThingsToDoPageTopLandmarks(ThingsToDoPageTopLandmarks model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.Id == 0) // Add Mode
                {
                    var newHeadingPage = new ThingsToDoPageTopLandmarks
                    {
                        ThingsToDoPageId = model.ThingsToDoPageId,
                        Title = model.Title,
                        SubTitle = model.SubTitle,
                        StatusFlag = true,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now
                    };

                    _context.ThingsToDoPageTopLandmarks.Add(newHeadingPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _context.ThingsToDoPageTopLandmarks
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Top Landmark not found";
                        return responseModel;
                    }

                    existingPackageCity.Title = model.Title;
                    existingPackageCity.SubTitle = model.SubTitle;
                    existingPackageCity.ThingsToDoPageId = model.ThingsToDoPageId;
                    existingPackageCity.UpdatedBy = GetCurrentUser();
                    existingPackageCity.UpdatedOn = DateTime.Now;
                }

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.Id == 0 ? "Top Landmark Added successfully" : "Top Landmark Updated successfully";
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
        public ResponseModel ThingsToDoPageTopLandmarkData(ThingsToDoPageTopLandmarkData model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.Id == 0) // Add Mode
                {
                    var newHeadingPage = new ThingsToDoPageTopLandmarkData
                    {
                        TopLandmarkID = model.TopLandmarkID,
                        Name = model.Name,
                        Description = model.Description,
                        ImagePath = model.ImagePath,
                        URL = model.URL,
                        Alt = model.Alt,
                        StatusFlag = model.StatusFlag,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now
                    };

                    _context.ThingsToDoPageTopLandmarkData.Add(newHeadingPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _context.ThingsToDoPageTopLandmarkData
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Top Landmark Data not found";
                        return responseModel;
                    }

                    existingPackageCity.Name = model.Name;
                    existingPackageCity.Description = model.Description;
                    existingPackageCity.URL = model.URL;
                    existingPackageCity.Alt = model.Alt;
                    existingPackageCity.StatusFlag = model.StatusFlag;
                    existingPackageCity.ImagePath = model.ImagePath == null ? existingPackageCity.ImagePath : model.ImagePath;
                    existingPackageCity.UpdatedBy = GetCurrentUser();
                    existingPackageCity.UpdatedOn = DateTime.Now;
                }

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.Id == 0 ? "Top Landmark data Added successfully" : "Top Landmark data Updated successfully";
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
        public ResponseModel ThingsToDoPageNearby(ThingsToDoPageNearby model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.Id == 0) // Add Mode
                {
                    var newHeadingPage = new ThingsToDoPageNearby
                    {
                        ThingsToDoPageId = model.ThingsToDoPageId,
                        Title = model.Title,
                        SubTitle = model.SubTitle,
                        Data = model.Data,
                        StatusFlag = model.StatusFlag,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now
                    };

                    _context.ThingsToDoPageNearby.Add(newHeadingPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _context.ThingsToDoPageNearby
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Nearby not found";
                        return responseModel;
                    }

                    existingPackageCity.Title = model.Title;
                    existingPackageCity.SubTitle = model.SubTitle;
                    existingPackageCity.Data = model.Data;
                    existingPackageCity.StatusFlag = model.StatusFlag;
                    existingPackageCity.ThingsToDoPageId = model.ThingsToDoPageId;
                    existingPackageCity.UpdatedBy = GetCurrentUser();
                    existingPackageCity.UpdatedOn = DateTime.Now;
                }

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.Id == 0 ? "Nearby Added successfully" : "Nearby Updated successfully";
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
        public ResponseModel ThingsToDoPageExploreBeyond(ThingsToDoPageExploreBeyond model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.Id == 0) // Add Mode
                {
                    var newHeadingPage = new ThingsToDoPageExploreBeyond
                    {
                        ThingsToDoPageId = model.ThingsToDoPageId,
                        Title = model.Title,
                        SubTitle = model.SubTitle,
                        StatusFlag = true,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now
                    };

                    _context.ThingsToDoPageExploreBeyond.Add(newHeadingPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _context.ThingsToDoPageExploreBeyond
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Explore Beyond not found";
                        return responseModel;
                    }

                    existingPackageCity.Title = model.Title;
                    existingPackageCity.SubTitle = model.SubTitle;
                    existingPackageCity.ThingsToDoPageId = model.ThingsToDoPageId;
                    existingPackageCity.UpdatedBy = GetCurrentUser();
                    existingPackageCity.UpdatedOn = DateTime.Now;
                }

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.Id == 0 ? "Explore Beyond Added successfully" : "Explore Beyond Updated successfully";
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
        public ResponseModel ThingsToDoPageExploreBeyondData(ThingsToDoPageExploreBeyondData model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.Id == 0) // Add Mode
                {
                    var newHeadingPage = new ThingsToDoPageExploreBeyondData
                    {
                        ExploreBeyondId = model.ExploreBeyondId,
                        Name = model.Name,
                        Description = model.Description,
                        ImagePath = model.ImagePath,
                        URL = model.URL,
                        Alt = model.Alt,
                        StatusFlag = model.StatusFlag,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now
                    };

                    _context.ThingsToDoPageExploreBeyondData.Add(newHeadingPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _context.ThingsToDoPageExploreBeyondData
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Explore Beyond Data not found";
                        return responseModel;
                    }

                    existingPackageCity.Name = model.Name;
                    existingPackageCity.Description = model.Description;
                    existingPackageCity.URL = model.URL;
                    existingPackageCity.Alt = model.Alt;
                    existingPackageCity.StatusFlag = model.StatusFlag;
                    existingPackageCity.ImagePath = model.ImagePath == null ? existingPackageCity.ImagePath : model.ImagePath;
                    existingPackageCity.UpdatedBy = GetCurrentUser();
                    existingPackageCity.UpdatedOn = DateTime.Now;
                }

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.Id == 0 ? "Explore Beyond data Added successfully" : "Explore Beyond data Updated successfully";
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
        public ResponseModel GetCitiesByCountryId(int countryId)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var cities = _context.TP_CityMaster
                                     .Where(c => c.CountryID == countryId)
                                     .OrderBy(c => c.Name)
                                     .Select(c => new
                                     {
                                         c.Id,
                                         c.Name,
                                         c.Slug,
                                         c.Type
                                     })
                                     .ToList();

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Data = cities;
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }

            return responseModel;
        }
        #endregion


        public async Task<List<EnquiryLeadForm>> EnquiryList()
        {
            var result = await _context.EnquiryLeadForm.OrderByDescending(x => x.SubmittedDate).ToListAsync();
            return result;
        }
        public List<CartReminderVM> BirthdayRemindersList()
        {
            var result = from reminder in _context.BirthdayReminders
                         join user in _context.AccountMaster
                         on reminder.UserId equals user.UserId
                         select new CartReminderVM()
                         {
                             UserId = reminder.UserId,
                             FirstName = user.FirstName,
                             LastName = user.LastName,
                             EmailId = user.EmailId
                         };

            return result.ToList();
        }

        public List<CartReminderVM> CartRemindersList()
        {
            var result = from reminder in _context.CartReminders
                         join user in _context.AccountMaster
                         on reminder.UserId equals user.UserId
                         select new CartReminderVM()
                         {
                             UserId = reminder.UserId,
                             CartId = reminder.CartId,
                             FirstName = user.FirstName,
                             LastName = user.LastName,
                             EmailId = user.EmailId
                         };

            return result.ToList();
        }
        public ResponseModel SaveThingsToDoPage(ThingsToDoPage model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                model.Slug = GenerateSlug(model.Slug ?? model.Name)?.ToLower().Trim();

                // Check for duplicate Name or Slug in other records
                bool isDuplicate = _context.ThingsToDoPage
                    .AsNoTracking()
                    .Any(p =>
                        (p.Name.ToLower() == model.Name.ToLower() || p.Slug == model.Slug)
                        && p.Id != model.Id); // Exclude current record in update

                if (isDuplicate)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Page Name or Slug already exists.";
                    return responseModel;
                }

                if (model.Id == 0) // Add Mode
                {
                    var newPage = new ThingsToDoPage
                    {
                        Name = model.Name,
                        Alt = model.Alt,
                        Thumbnail = model.Thumbnail == null ? "" : model.Thumbnail,
                        Tags = model.Tags,
                        Slug = model.Slug,
                        ShortDescription = model.ShortDescription,
                        CountryEnum = model.CountryEnum,
                        CountryId = model.CountryId,
                        CityId = model.CityId,
                        Views = model.Views,
                        CreatedDate = DateTime.Now,
                        StatusFlag = model.StatusFlag,
                        HolidaysLink = model.HolidaysLink,
                        ActivitiesLink = model.ActivitiesLink,
                        StaycationsLink = model.StaycationsLink,
                        VisaLink = model.VisaLink,
                        DealLink = model.DealLink,
                        TravelUpdateLink = model.TravelUpdateLink,
                    };

                    _context.ThingsToDoPage.Add(newPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _context.ThingsToDoPage
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Page not found";
                        return responseModel;
                    }

                    existingPackageCity.Name = model.Name;
                    existingPackageCity.Alt = model.Alt;
                    existingPackageCity.Tags = model.Tags;
                    existingPackageCity.Slug = model.Slug;
                    existingPackageCity.Views = model.Views;
                    existingPackageCity.Thumbnail = model.Thumbnail == null ? existingPackageCity.Thumbnail : model.Thumbnail;
                    existingPackageCity.ShortDescription = model.ShortDescription;
                    existingPackageCity.CountryEnum = model.CountryEnum;
                    existingPackageCity.CountryId = model.CountryId;
                    existingPackageCity.CityId = model.CityId;
                    existingPackageCity.StatusFlag = model.StatusFlag;
                    existingPackageCity.HolidaysLink = model.HolidaysLink;
                    existingPackageCity.ActivitiesLink = model.ActivitiesLink;
                    existingPackageCity.StaycationsLink = model.StaycationsLink;
                    existingPackageCity.VisaLink = model.VisaLink;
                    existingPackageCity.DealLink = model.DealLink;
                    existingPackageCity.TravelUpdateLink = model.TravelUpdateLink;
                }

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.Id == 0 ? "Page Added successfully" : "Page Updated successfully";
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
        private static List<int> ParseIds(string? csv)
        {
            if (string.IsNullOrWhiteSpace(csv))
                return new List<int>();

            return csv
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .Select(x => int.TryParse(x.Trim(), out var id) ? id : 0)
                .Where(id => id > 0)
                .ToList();
        }

        public ResponseModel GetThingsToDoPageActivityByPageId(int PageId)
        {
            ResponseModel responseModel = new ResponseModel();

            // 🔹 Get page mapping data
            var result = _context.ThingsToDoPageActivity
                .AsNoTracking()
                .FirstOrDefault(pi => pi.ThingsToDoPageId == PageId && pi.StatusFlag);

            if (result == null)
            {
                responseModel.Status = "success";
                responseModel.Data = new List<object>();
                responseModel.Message = "No Activity Found";
                return responseModel;
            }

            // 🔹 Parse ActivityIds (CSV → List<int>)
            var activityIds = ParseIds(result.ActivityIds);

            if (!activityIds.Any())
            {
                responseModel.Status = "success";
                responseModel.Data = new List<object>();
                responseModel.Message = "No Activity Found";
                return responseModel;
            }

            // 🔹 Preload Activity Types lookup (many-to-many support)
            var activityTypeLookup = _activityDBContext.ActivitiesType
                .Where(t => t.StatusFlag)
                .AsNoTracking()
                .ToDictionary(t => t.ActivityTypeId, t => t.ActivityTypeName);

            // 🔹 Fetch activities
            var data = _activityDBContext.ActivitiesDetails
                .AsNoTracking()
                .Where(a => activityIds.Contains(a.ActivityId) && a.StatusFlag)
                .Select(p => new
                {
                    p.ActivityId,
                    p.ActivityName,
                    p.ShortDescription,
                    p.ReviewRemark,
                    p.Rating,
                    p.NoOfReviews,
                    p.Slug,
                    p.Duration,
                    p.TagOnThumbnail,
                    p.CutPricePercent,
                    p.Tag2OfCard,

                    // 🔹 NEW: CSV based ActivityTypes
                    p.ActivityTypesId,

                    ImagePath = _activityDBContext.ActivitiesImages
                        .Where(x => x.ActivityId == p.ActivityId &&
                                    x.IsFrontImage == 1 &&
                                    x.StatusFlag)
                        .Select(x => x.ImagePath)
                        .FirstOrDefault()
                })
                .ToList();

            // 🔹 Final projection (price + type resolution)
            var activityData = data.Select(activity =>
            {
                var (finalAmount, cutPrice, discountPercent) =
                    GetCutPrice(activity.ActivityId);

                // 🔹 Resolve multiple Activity Type names
                var highlightNames = ParseIds(activity.ActivityTypesId)
                    .Where(id => activityTypeLookup.ContainsKey(id))
                    .Select(id => activityTypeLookup[id])
                    .Distinct()
                    .ToList();

                return new
                {
                    activityId = activity.ActivityId,
                    activityName = activity.ActivityName,
                    activity.ShortDescription,
                    imagePath = string.IsNullOrEmpty(activity.ImagePath)
                        ? ""
                        : "https://blueberrydatastorage.blob.core.windows.net/adminpanel/" + activity.ImagePath,

                    activity.ReviewRemark,
                    activity.Rating,
                    activity.NoOfReviews,
                    activity.Slug,
                    activity.Duration,
                    activity.TagOnThumbnail,
                    activity.CutPricePercent,
                    activity.Tag2OfCard,

                    Highlight = highlightNames.Any()
                        ? string.Join(", ", highlightNames)
                        : "",

                    Price = finalAmount,
                    CutPrice = cutPrice,
                    DiscountPercent = discountPercent
                };
            }).ToList();

            responseModel.Data = activityData;
            responseModel.Status = "success";
            responseModel.Message = "Activity Detail";
            return responseModel;
        }



        //public ResponseModel GetThingsToDoPageActivityByPageId1(int PageId)
        //{
        //    ResponseModel responseModel = new ResponseModel();
        //    // Package data
        //    var result = _context.ThingsToDoPageActivity
        //                        .Where(pi => pi.ThingsToDoPageId == PageId && pi.StatusFlag).FirstOrDefault();


        //    var idList = new List<int>();

        //    if (!string.IsNullOrEmpty(result?.ActivityIds))
        //    {
        //        idList = result?.ActivityIds
        //            .Split(',', StringSplitOptions.RemoveEmptyEntries)
        //            .Select(id => int.TryParse(id.Trim(), out var val) ? val : 0)
        //            .Where(val => val > 0)
        //            .ToList();
        //    }

        //    var data = _activityDBContext.ActivitiesDetails.Where(a => idList.Contains(a.ActivityId)
        //       &&
        //       a.StatusFlag)
        //   .Select(p => new
        //   {
        //       activityId = p.ActivityId,
        //       imagePath = "https://blueberrydatastorage.blob.core.windows.net/adminpanel/" +
        //                   _activityDBContext.ActivitiesImages
        //                       .Where(x => x.ActivityId == p.ActivityId &&
        //                                   x.IsFrontImage == 1 &&
        //                                   x.StatusFlag)
        //                       .FirstOrDefault().ImagePath,
        //       activityName = p.ActivityName,
        //       NoOfReview = p.NoOfReviews,
        //       ReviewRemark = p.ReviewRemark,
        //       Rating = p.Rating,
        //       Slug = p.Slug,
        //       duration = p.Duration,
        //       tagOnThumbnail = p.TagOnThumbnail,
        //       cutPricePercent = p.CutPricePercent,
        //       tag2OfCard = p.Tag2OfCard,
        //       ShortDescription = p.ShortDescription,
        //       Highlight = _activityDBContext.ActivitiesType.FirstOrDefault(t => t.ActivityTypeId == p.ActivityTypeId && t.StatusFlag).ActivityTypeName,

        //   }).ToList();


        //    var activityData = data.Select(activity =>
        //    {
        //        var (finalAmount, cutPrice, discountPercent) = GetCutPrice(activity.activityId);

        //        return new
        //        {
        //            activity.activityId,
        //            activity.ShortDescription,
        //            activity.imagePath,
        //            activity.ReviewRemark,
        //            activity.Rating,
        //            activity.NoOfReview,
        //            activity.activityName,
        //            activity.Slug,
        //            activity.duration,
        //            activity.tagOnThumbnail,
        //            activity.cutPricePercent,
        //            activity.tag2OfCard,
        //            activity.Highlight,
        //            //activity.IsInstantConfirm,
        //            //activity.CancellationPolicy,
        //            //activity.includeType,
        //            //ActivitiesType = activity.activityType,
        //            Price = finalAmount,
        //            CutPrice = cutPrice,
        //            DiscountPercent = discountPercent
        //        };
        //    }).ToList();
        //    responseModel.Data = activityData;
        //    responseModel.Status = "success";
        //    responseModel.Message = "Activity Detail";
        //    return responseModel;
        //}
        public (decimal FinalAmount, decimal CutPrice, decimal DiscountPercent) GetCutPrice(int activityId)
        {
            decimal finalAmount = GetFinalMinPrice(activityId);
            decimal discountPercent = 0;
            decimal cutPrice = finalAmount;

            var activityData = _activityDBContext.ActivitiesDetails.FirstOrDefault(x => x.ActivityId == activityId);

            if (activityData != null && activityData.CutPricePercent > 0)
            {
                discountPercent = activityData.CutPricePercent;
                cutPrice = finalAmount / (1 - (discountPercent / 100));
                cutPrice = Math.Round(cutPrice, 2); // round to 2 decimal places
            }

            return (finalAmount, cutPrice, discountPercent);
        }
        public decimal GetFinalMinPrice(int activityId)
        {
            decimal minPrice = 0;

            var allOptions = _activityDBContext.ActivitiesBuyingPrice
                .Where(x => x.ActivityId == activityId && x.OptionId > 0 && x.AdultPrice > 0)
                .ToList();

            foreach (var buyOption in allOptions)
            {
                var markup = _activityDBContext.ActivitiesSellingPrice
                    .FirstOrDefault(s => s.ActivityId == activityId && s.OptionId == buyOption.OptionId)?.AdultMarkup ?? 0;

                var total = buyOption.AdultPrice + markup;

                if (minPrice == 0 || total < minPrice)
                {
                    minPrice = total;
                }
            }

            return minPrice;
        }

        #region RoleMaster

        public RoleMaster GetRoleMasterById(int id)
        {
            return _context.RoleMaster.FirstOrDefault(p => p.RoleId == id);
        }
        public List<RoleMaster> GetRoleMasterList()
        {
            try
            {
                return _context.RoleMaster.ToList();
            }
            catch (Exception)
            {
                return new List<RoleMaster>();
            }
        }

        public ResponseModel SaveRoleMasterData(RoleMaster model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.RoleId == 0) // Add Mode
                {
                    var newRole = new RoleMaster
                    {
                        RoleName = model.RoleName,
                        IsActive = true
                    };

                    _context.RoleMaster.Add(newRole);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _context.RoleMaster
                        .FirstOrDefault(p => p.RoleId == model.RoleId);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Role not found";
                        return responseModel;
                    }

                    existingPackageCity.RoleName = model.RoleName;
                }

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.RoleId == 0 ? "Role Added successfully" : "Role Updated successfully";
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
        public ResponseModel UpdateRoleMasterStatus(int Id, bool NewStatus)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var Packagetype = _context.RoleMaster.Find(Id);
                if (Packagetype == null)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Role not found.";
                    return responseModel;
                }

                Packagetype.IsActive = NewStatus;

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Role status changed successfully.";
                }
                catch (Exception ex)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Database error: " + ex.Message;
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

        #region EmployeeMaster

        public Employees GetEmployeeMasterById(int id)
        {
            return _context.Employees.FirstOrDefault(p => p.EmployeeId == id);
        }
        public List<Employees> GetEmployeeMasterList()
        {
            try
            {
                return _context.Employees.ToList();
            }
            catch (Exception)
            {
                return new List<Employees>();
            }
        }

        public ResponseModel SaveEmployeeMasterData(Employees model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.EmployeeId == 0) // Add Mode
                {
                    var newRole = new Employees
                    {
                        EmployeeName = model.EmployeeName,
                        EmployeeCode = model.EmployeeCode,
                        EmailId = model.EmailId,
                        AccessId = model.AccessId,
                        AccessName = model.AccessName,
                        UserName = model.UserName,
                        Password = model.Password,
                        IsActive = true
                    };

                    _context.Employees.Add(newRole);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _context.Employees
                        .FirstOrDefault(p => p.EmployeeId == model.EmployeeId);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Employee not found";
                        return responseModel;
                    }

                    existingPackageCity.EmployeeName = model.EmployeeName;
                    existingPackageCity.EmployeeCode = model.EmployeeCode;
                    existingPackageCity.EmailId = model.EmailId;
                    existingPackageCity.UserName = model.UserName;
                    existingPackageCity.Password = model.Password;
                    existingPackageCity.AccessId = model.AccessId;
                    existingPackageCity.AccessName = model.AccessName;
                }

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.EmployeeId == 0 ? "Employee Added successfully" : "Employee Updated successfully";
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
        public ResponseModel UpdateEmployeeMasterStatus(int Id, bool NewStatus)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var Packagetype = _context.Employees.Find(Id);
                if (Packagetype == null)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Employee not found.";
                    return responseModel;
                }

                Packagetype.IsActive = NewStatus;

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Employee status changed successfully.";
                }
                catch (Exception ex)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Database error: " + ex.Message;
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


        public ResponseModel SaveMappings(int roleId, List<int> accessIds)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                // Remove existing mappings for the role
                var existingMappings = _context.AccessRoleMapping.Where(x => x.RoleId == roleId);
                _context.AccessRoleMapping.RemoveRange(existingMappings);

                // Add new mappings
                foreach (var accessId in accessIds)
                {
                    _context.AccessRoleMapping.Add(new AccessRoleMapping
                    {
                        RoleId = roleId,
                        AccessId = accessId
                    });
                }

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Access Mapping Added successfully";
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

        #region FooterLikns
        public ResponseModel SaveFooterHeadings(FooterHeading model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                model.Title = model.Title?.Trim();

                if (model.Id == 0) // Add Mode
                {
                    var newPage = new FooterHeading
                    {
                        Title = model.Title,
                        CountryEnum = model.CountryEnum,
                        StatusFlag = true,
                        CreatedBy = model.CreatedBy,
                        CreatedOn = DateTime.Now
                    };

                    _context.FooterHeading.Add(newPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _context.FooterHeading.FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Data not found";
                        return responseModel;
                    }

                    existingPackageCity.Title = model.Title;
                    existingPackageCity.CountryEnum = model.CountryEnum;
                    existingPackageCity.UpdatedBy = model.UpdatedBy;
                    existingPackageCity.UpdatedOn = DateTime.Now;
                }

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.Id == 0 ? "Data Added successfully" : "Data Updated successfully";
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

        public ResponseModel SaveFooterHeadingLinks(FooterHeadingLinksVM list)
        {
            var response = new ResponseModel();
            try
            {
                if (list.data == null)
                {
                    response.Status = StatusEnums.error.ToString();
                    response.Message = "Links list cannot be empty. Please enter at least one Link.";
                    return response;
                }
                var PageId = list.data.First().HeadingId;

                var existingfaq = _context.FooterHeadingLinks
                   .Where(d => d.HeadingId == PageId && d.StatusFlag == true)
                   .ToList();

                foreach (var desc in existingfaq)
                {
                    if (!list.data.Any(d => d.Id == desc.Id))
                    {
                        desc.StatusFlag = false;
                    }
                }

                // Step 2: Merge (Insert/Update) FAQ
                foreach (var newDesc in list.data)
                {
                    var existingDesc = existingfaq.FirstOrDefault(d => d.Id == newDesc.Id);
                    if (existingDesc != null)
                    {
                        // Update existing record
                        existingDesc.Title = newDesc.Title;
                        existingDesc.Link = newDesc.Link ?? "";
                        existingDesc.StatusFlag = true;
                        existingDesc.UpdatedBy = list.userId;
                        existingDesc.UpdatedOn = DateTime.Now;
                        _context.FooterHeadingLinks.Update(existingDesc);
                        _context.SaveChanges();
                    }
                    else
                    {
                        // Insert new record
                        FooterHeadingLinks ent = new FooterHeadingLinks();
                        ent.HeadingId = PageId;
                        ent.Title = newDesc.Title;
                        ent.Link = newDesc.Link ?? "";
                        ent.StatusFlag = true;
                        ent.CreatedBy = list.userId;
                        ent.CreatedOn = DateTime.Now;
                        _context.Add(ent);
                        _context.SaveChanges();
                    }
                }
                _context.SaveChanges();
                response.Status = "success";
                response.Data = list;
                response.Message = "Links added successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while adding/updating FAQ: " + ex.Message;

            }

            return response;
        }

        #endregion
        public int GetCurrentUser()
        {
            var employeeIdStr = _contextAccessor?.HttpContext?.Session.GetString("EmployeeId");

            if (int.TryParse(employeeIdStr, out int userId))
            {
                return userId;
            }
            return 0;
        }
        public ResponseModel CreateOrUpdateSeasonalDealPart2(SeasonalDealPagePart2DetailEnt model)
        {
            ResponseModel res = new ResponseModel();
            try
            {
                if (string.IsNullOrEmpty(model.CountryEnum))
                {
                    res.Status = StatusEnums.error.ToString();
                    res.Message = "Country origin not empty";
                    return res;
                }
                if (string.IsNullOrEmpty(model.Module))
                {
                    res.Status = StatusEnums.error.ToString();
                    res.Message = "Module not empty";
                    return res;
                }

                //var existingSlug = _context.SeasonalDealPageCategory.FirstOrDefault(p =>
                //    p.PageName == model.PageName && p.CountryEnum != Convert.ToInt16(model.CountryEnum));

                ////var existingSlug = _Dbcontext.Package_Details.FirstOrDefault(p => p.Slug == package.Slug && p.PackageId != package.PackageId);
                //if (existingSlug != null)
                //{
                //    res.Status = StatusEnums.error.ToString();
                //    res.Message = "Page already exists.";
                //    return res;
                //}

                if (model.PageId == 0) // New package
                {
                    SeasonalDealPageCategory data = new SeasonalDealPageCategory
                    {
                        PageName = model.PageName,
                        CountryEnum = Convert.ToInt16(model.CountryEnum),
                        Module = Convert.ToInt16(model.Module),
                        WebPageThumbnail = model.WebPageThumbnail,
                        WebPageThumbnailAlt = model.WebPageThumbnailAlt,
                        AppPageThumbnail = model.AppPageThumbnail,
                        AppPageThumbnailAlt = model.AppPageThumbnailAlt,
                        IsComingSoon = model.IsComingSoon,
                        IsExpire = model.IsExpire,
                        BannerAlt = model.BannerAlt,
                        BannerImage = model.BannerImage,
                        MobileBannerAlt = model.MobileBannerAlt,
                        MobileBannerImage = model.MobileBannerImage,
                        StatusFlag = true,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now,
                        Priority = model.Priority,
                        FooterHeading= model.FooterHeading,
                    };

                    _context.SeasonalDealPageCategory.Add(data);
                    _context.SaveChanges();

                    res.Status = StatusEnums.success.ToString();
                    res.Data = new { PageId = data.Id };
                    res.Message = "Page added successfully.";
                }
                else // Update existing package
                {
                    var existingPackage = _context.SeasonalDealPageCategory.FirstOrDefault(p => p.Id == model.PageId);
                    if (existingPackage != null)
                    {
                        existingPackage.PageName = model.PageName;
                        existingPackage.CountryEnum = Convert.ToInt16(model.CountryEnum);
                        existingPackage.Module = Convert.ToInt16(model.Module);
                        existingPackage.WebPageThumbnail = string.IsNullOrEmpty(model.WebPageThumbnail) ? existingPackage.WebPageThumbnail : model.WebPageThumbnail;
                        existingPackage.WebPageThumbnailAlt = model.WebPageThumbnailAlt;
                        existingPackage.AppPageThumbnail = string.IsNullOrEmpty(model.AppPageThumbnail) ? existingPackage.AppPageThumbnail : model.AppPageThumbnail;
                        existingPackage.AppPageThumbnailAlt = model.AppPageThumbnailAlt;
                        existingPackage.IsComingSoon = model.IsComingSoon;
                        existingPackage.IsExpire = model.IsExpire;
                        existingPackage.BannerImage = string.IsNullOrEmpty(model.BannerImage) ? existingPackage.BannerImage : model.BannerImage;
                        existingPackage.BannerAlt = model.BannerAlt;
                        existingPackage.MobileBannerImage = string.IsNullOrEmpty(model.MobileBannerImage) ? existingPackage.MobileBannerImage : model.MobileBannerImage;
                        existingPackage.MobileBannerAlt = model.MobileBannerAlt;
                        existingPackage.UpdatedBy = GetCurrentUser();
                        existingPackage.UpdatedOn = DateTime.Now;
                        existingPackage.Priority = model.Priority;
                        existingPackage.FooterHeading = model.FooterHeading;

                        _context.SaveChanges();

                        res.Status = StatusEnums.success.ToString();
                        res.Data = new { PageId = model.PageId };
                        res.Message = "Page updated successfully.";
                    }
                    else
                    {
                        res.Status = StatusEnums.error.ToString();
                        res.Message = "Page not found.";
                    }
                }
            }
            catch (Exception ex)
            {
                res.Status = StatusEnums.error.ToString();
                res.Message = ex.Message;
            }
            return res;
        }
        public async Task<SeasonalDealPagePart2DetailEnt?> GetSeasonalDealPagePart2DetailByIdAsync(int pageid)
        {
            return await _context.SeasonalDealPageCategory
                .Where(p => p.Id == pageid)
                .Select(p => new SeasonalDealPagePart2DetailEnt
                {
                    PageId = p.Id,
                    PageName = p.PageName,
                    WebPageThumbnail = string.IsNullOrEmpty(p.WebPageThumbnail) ? "" : "https://blueberrydatastorage.blob.core.windows.net/" + p.WebPageThumbnail,
                    WebPageThumbnailAlt = p.WebPageThumbnailAlt,
                    AppPageThumbnail = string.IsNullOrEmpty(p.WebPageThumbnail) ? "" : "https://blueberrydatastorage.blob.core.windows.net/" + p.AppPageThumbnail,
                    AppPageThumbnailAlt = p.AppPageThumbnailAlt,
                    Module = p.Module.ToString(),
                    IsComingSoon = p.IsComingSoon,
                    IsExpire = p.IsExpire,
                    CountryEnum = p.CountryEnum.ToString(),
                    StatusFlag = p.StatusFlag,
                    BannerImage = string.IsNullOrEmpty(p.BannerImage) ? "" : "https://blueberrydatastorage.blob.core.windows.net/" + p.BannerImage,
                    BannerAlt = p.BannerAlt,
                    MobileBannerImage = string.IsNullOrEmpty(p.MobileBannerImage) ? "" : "https://blueberrydatastorage.blob.core.windows.net/" + p.MobileBannerImage,
                    MobileBannerAlt = p.MobileBannerAlt,
                    Priority = p.Priority,
                    FooterHeading=p.FooterHeading
                })
                .FirstOrDefaultAsync(); // Use async version
        }
        public async Task<(List<SeasonalDealPart2ListItem> PageList, int TotalPage)> GetSeasonalDealPagePart2List(SSeasonalDealPart2List data)
        {
            var resultList = _context.SeasonalDealPageCategory
                .Select(p => new SeasonalDealPagePart2DetailEnt
                {
                    PageId = p.Id,
                    PageName = p.PageName,
                    WebPageThumbnail = string.IsNullOrEmpty(p.WebPageThumbnail) ? "" : "https://blueberrydatastorage.blob.core.windows.net/" + p.WebPageThumbnail,
                    WebPageThumbnailAlt = p.WebPageThumbnailAlt,
                    AppPageThumbnail = string.IsNullOrEmpty(p.WebPageThumbnail) ? "" : "https://blueberrydatastorage.blob.core.windows.net/" + p.AppPageThumbnail,
                    AppPageThumbnailAlt = p.AppPageThumbnailAlt,
                    Module = p.Module.ToString(),
                    IsComingSoon = p.IsComingSoon,
                    IsExpire = p.IsExpire,
                    CountryEnum = p.CountryEnum.ToString(),
                    StatusFlag = p.StatusFlag,
                    BannerImage = string.IsNullOrEmpty(p.BannerImage) ? "" : "https://blueberrydatastorage.blob.core.windows.net/" + p.BannerImage,
                    BannerAlt = p.BannerAlt,
                    MobileBannerImage = string.IsNullOrEmpty(p.MobileBannerImage) ? "" : "https://blueberrydatastorage.blob.core.windows.net/" + p.MobileBannerImage,
                    MobileBannerAlt = p.MobileBannerAlt,
                })
                .ToList();

            // Filter by
            if (data.CountryOrigin != 0)
            {
                resultList = resultList.Where(p => p.CountryEnum == data.CountryOrigin.ToString()).ToList();
            }
            if (data.Module != 0)
            {
                resultList = resultList.Where(p => p.Module == data.Module.ToString()).ToList();
            }
            if (data.PageStatus == 1)
            {
                resultList = resultList.Where(p => p.StatusFlag == true).ToList();
            }
            else if (data.PageStatus == 2)
            {
                resultList = resultList.Where(p => p.StatusFlag == false).ToList();
            }

            // Filter by SearchText Start with same name 
            if (!string.IsNullOrEmpty(data.SearchText))
            {
                //  resultList = resultList.Where(p => p.package.PackageName.StartsWith(data.SearchText, StringComparison.OrdinalIgnoreCase)).ToList();
                resultList = resultList
    .Where(p => !string.IsNullOrEmpty(p.PageName) &&
                (p.PageName.StartsWith(data.SearchText, StringComparison.OrdinalIgnoreCase)))
    .ToList();
            }


            int totalRecords = resultList.Count();
            int totalPages = (int)Math.Ceiling((double)totalRecords / data.PageSize);

            var paginatedData = resultList
                .OrderByDescending(p => p.PageId)
                .Skip((data.PageId - 1) * data.PageSize)
                .Take(data.PageSize)
                .ToList();

            var packages = paginatedData
                .Select(p => new SeasonalDealPart2ListItem
                {

                    PageId = p.PageId,
                    PageName = p.PageName,
                    WebPageThumbnail = p.WebPageThumbnail,
                    WebPageThumbnailAlt = p.WebPageThumbnailAlt,
                    AppPageThumbnail = p.AppPageThumbnail,
                    AppPageThumbnailAlt = p.AppPageThumbnailAlt,
                    BannerImage = p.BannerImage,
                    BannerAlt = p.BannerAlt,
                    MobileBannerImage = p.MobileBannerImage,
                    MobileBannerAlt = p.MobileBannerAlt,
                    Expire = p.IsExpire ? "Yes" : "No",
                    ComingSoon = p.IsComingSoon ? "Yes" : "No",
                    Status = p.StatusFlag ? "Active" : "Inactive",
                    CountryEnum = (p.CountryEnum == "1" ? CountryOriginEnum.India.ToString() : (p.CountryEnum == "2" ? CountryOriginEnum.UAE.ToString() : "")),
                    Module = (p.Module == "1" ? ProjectModule.Holiday.ToString() : (p.Module == "2" ? ProjectModule.Activity.ToString() : (p.Module == "3" ? ProjectModule.Staycation.ToString() : (p.Module == "4" ? ProjectModule.Visa.ToString() : ""))))
                })
                .ToList();

            return (packages, totalPages);
        }
        public ResponseModel UpdateSeasonalDealPagePart2Status(int PageId, bool NewStatus)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var package = _context.SeasonalDealPageCategory.Find(PageId);
                if (package == null)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Page not found.";
                    return responseModel;
                }

                package.StatusFlag = NewStatus;
                package.UpdatedOn = DateTime.Now;
                package.UpdatedBy = GetCurrentUser();
                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Page status changed successfully.";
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
        public ResponseModel SaveSeasonalDealSubCategory(SeasonalDealPageSubCategory model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                model.Slug = GenerateSlug(model.Slug).ToLower().Trim();
                if (model.Id == 0)
                {
                    // Insert new record
                    var newModel = new SeasonalDealPageSubCategory
                    {
                        Id = model.Id,
                        CategoryId = model.CategoryId,
                        Module = model.Module,
                        Slug = model.Slug,
                        Title = model.Title,
                        SubTitle = model.SubTitle,
                        SubtitleRemark = model.SubtitleRemark,
                        HeadingTitle = model.HeadingTitle,
                        HeadingDescription = model.HeadingDescription,
                        Data = model.Data,
                        StatusFlag = true,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now
                    };

                    _context.SeasonalDealPageSubCategory.Add(newModel);
                }
                else
                {
                    var existingCityMap = _context.SeasonalDealPageSubCategory
                        .FirstOrDefault(cm => cm.Id == model.Id);

                    if (existingCityMap != null)
                    {
                        existingCityMap.Slug = model.Slug;
                        existingCityMap.Title = model.Title;
                        existingCityMap.SubTitle = model.SubTitle;
                        existingCityMap.SubtitleRemark = model.SubtitleRemark;
                        existingCityMap.Data = model.Data;
                        existingCityMap.Module = model.Module;
                        existingCityMap.CategoryId = model.CategoryId;
                        existingCityMap.HeadingTitle = model.HeadingTitle;
                        existingCityMap.HeadingDescription = model.HeadingDescription;
                        existingCityMap.UpdatedOn = DateTime.Now;
                        existingCityMap.UpdatedBy = GetCurrentUser();
                    }
                    else
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Sub Category not found.";
                        return responseModel;
                    }
                }

                _context.SaveChanges();
                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = model.Id == 0
                    ? "Sub Category added successfully."
                    : "Sub Category updated successfully.";
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "An error occurred while processing the request. " + ex.Message;
            }

            return responseModel;
        }
        public ResponseModel UpdateSeasonalDealPageSubCategoryStatus(int id, bool NewStatus)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var package = _context.SeasonalDealPageSubCategory.Find(id);
                if (package == null)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Data not found.";
                    return responseModel;
                }

                package.StatusFlag = NewStatus;
                package.UpdatedOn = DateTime.Now;
                package.UpdatedBy = GetCurrentUser();
                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Data status changed successfully.";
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
        public List<SeasonalDealPageSubCategory> SeasonalDealPageSubCategoryList()
        {


            var result = from sub in _context.SeasonalDealPageSubCategory
                         join cat in _context.SeasonalDealPageCategory
                         on sub.CategoryId equals cat.Id
                         select new SeasonalDealPageSubCategory()
                         {
                             Id = sub.Id,
                             CategoryId = sub.CategoryId,
                             Module = sub.Module,
                             Data = sub.Data,
                             StatusFlag = sub.StatusFlag,
                             Slug = sub.Slug,
                             HeadingTitle = sub.HeadingTitle,
                             HeadingDescription = sub.HeadingDescription,
                             CategoryName = cat.PageName + (cat.CountryEnum == 1 ? "(India)" : (cat.CountryEnum == 2 ? "(UAE)" : "")),
                         };

            return result.ToList();
        }
        public ResponseModel SeasonalDealSubCategoryFAQList(SeasonalDealSubCategoryFAQEnt list)
        {
            var response = new ResponseModel();
            try
            {
                if (list.data == null)
                {
                    response.Status = StatusEnums.error.ToString();
                    response.Message = "FAQ list cannot be empty. Please enter at least one question and answer.";
                    return response;
                }
                var SubCategoryId = list.data.First().SubCategoryId;

                var existingfaq = _context.SeasonalDealPageSubCategoryFAQ
                   .Where(d => d.SubCategoryId == SubCategoryId && d.StatusFlag == true)
                   .ToList();

                foreach (var desc in existingfaq)
                {
                    if (!list.data.Any(d => d.Id == desc.Id))
                    {
                        desc.StatusFlag = false;
                    }
                }

                // Step 2: Merge (Insert/Update) FAQ
                foreach (var newDesc in list.data)
                {
                    var existingDesc = existingfaq.FirstOrDefault(d => d.Id == newDesc.Id);
                    if (existingDesc != null)
                    {
                        // Update existing record
                        existingDesc.Question = newDesc.Question;
                        existingDesc.Answor = newDesc.Answor;
                        existingDesc.StatusFlag = true;
                        existingDesc.UpdatedBy = GetCurrentUser();
                        existingDesc.UpdatedOn = DateTime.Now;
                        _context.SeasonalDealPageSubCategoryFAQ.Update(existingDesc);
                        _context.SaveChanges();
                    }
                    else
                    {
                        // Insert new record
                        SeasonalDealPageSubCategoryFAQ ent = new SeasonalDealPageSubCategoryFAQ();
                        ent.SubCategoryId = SubCategoryId;
                        ent.Question = newDesc.Question;
                        ent.Answor = newDesc.Answor;
                        ent.StatusFlag = true;
                        ent.CreatedOn = DateTime.Now;
                        ent.CreatedBy = GetCurrentUser();
                        _context.Add(ent);
                        _context.SaveChanges();
                    }
                }
                _context.SaveChanges();
                response.Status = "success";
                response.Data = list;
                response.Message = "FAQ added successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while adding/updating FAQ: " + ex.Message;

            }

            return response;
        }

        #region Banner Img App
        public ResponseModel GetCitiesByCountryIdAndModule(int countryId, int module)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                List<TP_CityMaster> cities = new List<TP_CityMaster>();
                if (module == (int)BannerType.Holiday)
                {
                    cities = _Holidaycontext.Package_CityMaster
                                    .Where(c => c.CountryId == countryId)
                                    .OrderBy(c => c.CityName)
                                    .Select(c => new TP_CityMaster
                                    {
                                        Id = c.CityId,
                                        Name = c.CityName
                                    })
                                    .ToList();
                }
                if (module == (int)BannerType.Activity)
                {
                    cities = _activityDBContext.ActivitiesCity
                                    .Where(c => c.CountryId == countryId)
                                    .OrderBy(c => c.CityName)
                                    .Select(c => new TP_CityMaster
                                    {
                                        Id = c.CityId,
                                        Name = c.CityName
                                    })
                                    .ToList();
                }
                if (module == (int)BannerType.Staycation)
                {
                    cities = _staycationDBContext.Staycation_CityMaster
                                    .Where(c => c.CountryId == countryId)
                                    .OrderBy(c => c.CityName)
                                    .Select(c => new TP_CityMaster
                                    {
                                        Id = c.CityId,
                                        Name = c.CityName
                                    })
                                    .ToList();
                }
                if (module == (int)BannerType.Homepage)
                {
                    cities = _context.TP_CityMaster
                                     .Where(c => c.CountryID == countryId)
                                     .OrderBy(c => c.Name)
                                     .Select(c => new TP_CityMaster
                                     {
                                         Id = c.Id,
                                         Name = c.Name
                                     })
                                     .ToList();
                }

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Data = cities;
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }

            return responseModel;
        }
        public async Task<IEnumerable<BannerImageApp>> GetAllBannerImagesApp()
        {
            return await _context.BannerImageApp.ToListAsync();
        }

        public async Task<BannerImageApp> GetBannerImagesAppById(int? id)
        {
            return await _context.BannerImageApp.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<ResponseModel> AddOrUpdateBannerImageApp(BannerImageApp bannerImage, BlobStorageService blobStorageService, bool isNew)
        {
            ResponseModel model = new ResponseModel();
            try
            {
                BannerImageApp existingBanner = null;

                if (!isNew)
                {
                    existingBanner = await _context.BannerImageApp.FindAsync(bannerImage.Id);
                    if (existingBanner == null)
                    {
                        model.Status = StatusEnums.error.ToString();
                        model.Message = "Banner image not found.";
                        return model;
                    }
                }

                if (isNew)
                {
                    bannerImage.CreatedDate = DateTime.Now;
                    bannerImage.CreatedBy = GetCurrentUser();
                    _context.BannerImageApp.Add(bannerImage);
                }
                else
                {
                    existingBanner.Module = bannerImage.Module;
                    existingBanner.CountryEnum = bannerImage.CountryEnum;
                    if (!string.IsNullOrEmpty(bannerImage.BannerImageURL))
                        existingBanner.BannerImageURL = bannerImage.BannerImageURL;
                    existingBanner.BannerImageAlt = bannerImage.BannerImageAlt;
                    existingBanner.RedirectionModule = bannerImage.RedirectionModule;
                    existingBanner.RedirectionTo = bannerImage.RedirectionTo;
                    existingBanner.TypeId = bannerImage.TypeId;
                    existingBanner.CountryId = bannerImage.CountryId;
                    existingBanner.CityId = bannerImage.CityId;
                    existingBanner.Slug = bannerImage.Slug;
                    existingBanner.Url = bannerImage.Url;
                    existingBanner.IsActive = bannerImage.IsActive;
                    existingBanner.UpdatedBy = GetCurrentUser();
                    existingBanner.UpdatedDate = DateTime.Now;
                }

                await _context.SaveChangesAsync();
                model.Status = StatusEnums.success.ToString();
                model.Message = isNew ? "Banner image added successfully." : "Banner image updated successfully.";
            }
            catch (Exception ex)
            {
                model.Status = StatusEnums.error.ToString();
                model.Message = ex.Message;
            }
            return model;
        }

        #endregion


        public async Task<List<ExitPageEnquiry>> ExitPageEnquiryList()
        {
            var result = await _context.ExitPageEnquiry.OrderByDescending(x => x.CreatedDate).ToListAsync();
            return result;
        }

        #region Country/City wise Pages For Holiday
        
        public ResponseModel CountryCityDynamicPageBannerImages(CommonCountryCityDynamicPageBannerImages model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.Id == 0) // Add Mode
                {
                    var newbannerPage = new CommonCountryCityDynamicPageBannerImages
                    {
                        PageId = model.PageId,
                        Title = model.Title,
                        imageURL = model.imageURL,
                        BannerType = model.BannerType,
                        imageAlt = model.imageAlt,
                        ButtonURL = model.ButtonURL,
                        ButtonTitle = model.ButtonTitle,
                        statusflag = true,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now,
                    };

                    _context.CommonCountryCityDynamicPageBannerImages.Add(newbannerPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _context.CommonCountryCityDynamicPageBannerImages
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Banner not found";
                        return responseModel;
                    }

                    existingPackageCity.BannerType = model.BannerType;
                    existingPackageCity.Title = model.Title;
                    existingPackageCity.imageURL = string.IsNullOrEmpty(model.imageURL) ? existingPackageCity.imageURL : model.imageURL;
                    existingPackageCity.imageAlt = model.imageAlt;
                    existingPackageCity.ButtonURL = model.ButtonURL;
                    existingPackageCity.ButtonTitle = model.ButtonTitle;
                    existingPackageCity.UpdatedBy = GetCurrentUser();
                    existingPackageCity.UpdatedOn = DateTime.Now;
                }

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.Id == 0 ? "Banner Added successfully" : "Banner Updated successfully";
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
        public ResponseModel CountryCityDynamicPageRaating(CommonCountryCityDynamicPageRaating model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (!decimal.TryParse(model.TripAdvisorRating, out decimal trip) || trip < 0.1m || trip > 5 ||
        !decimal.TryParse(model.TrustpilotRating, out decimal trust) || trust < 0.1m || trust > 5 ||
        !decimal.TryParse(model.GoogleRating, out decimal goog) || goog < 0.1m || goog > 5 ||
        !decimal.TryParse(model.ReviewsRating, out decimal rev) || rev < 0.1m || rev > 5)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "All ratings must be decimals between 0.1 and 5.";
                    return responseModel;
                }
                if (model.Id == 0) // Add Mode
                {
                    var newRatingPage = new CommonCountryCityDynamicPageRaating
                    {
                        PageId = model.PageId,
                        ReviewsRating = model.ReviewsRating,
                        TrustpilotRating = model.TrustpilotRating,
                        TripAdvisorRating = model.TripAdvisorRating,
                        GoogleRating = model.GoogleRating,
                        statusflag = true,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now,
                    };

                    _context.CommonCountryCityDynamicPageRaating.Add(newRatingPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _context.CommonCountryCityDynamicPageRaating
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Rating not found";
                        return responseModel;
                    }

                    existingPackageCity.ReviewsRating = model.ReviewsRating;
                    existingPackageCity.TrustpilotRating = model.TrustpilotRating;
                    existingPackageCity.TripAdvisorRating = model.TripAdvisorRating;
                    existingPackageCity.GoogleRating = model.GoogleRating;
                    existingPackageCity.UpdatedBy = GetCurrentUser();
                    existingPackageCity.UpdatedOn = DateTime.Now;
                }

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.Id == 0 ? "Rating Added successfully" : "Rating Updated successfully";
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
        public ResponseModel CountryCityDynamicPageHeading(CommonCountryCityDynamicPageHeading model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.Id == 0) // Add Mode
                {
                    var newHeadingPage = new CommonCountryCityDynamicPageHeading
                    {
                        PageId = model.PageId,
                        Title = model.Title,
                        Description = model.Description,
                        statusflag = true,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now,
                    };

                    _context.CommonCountryCityDynamicPageHeading.Add(newHeadingPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _context.CommonCountryCityDynamicPageHeading
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Heading not found";
                        return responseModel;
                    }

                    existingPackageCity.Title = model.Title;
                    existingPackageCity.Description = model.Description;
                    existingPackageCity.UpdatedBy = GetCurrentUser();
                    existingPackageCity.UpdatedOn = DateTime.Now;
                }

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.Id == 0 ? "Heading Added successfully" : "Heading Updated successfully";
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
        public ResponseModel CountryCityDynamicPagePackage(CommonCountryCityDynamicPagePackage model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                //model.Title = model.Title?.Trim();
                //model.Slug = GenerateSlug(model.Slug).ToLower().Trim();

                // Check if CommonCountryCityDynamicPage or Slug already exists
                //bool isDuplicate = _Dbcontext.CommonCountryCityDynamicPagePackage
                //    .AsNoTracking()
                //    .Any(p => (p.PageId == model.PageId && p.statusflag == true));

                //if (isDuplicate)
                //{
                //    responseModel.Status = StatusEnums.error.ToString();
                //    responseModel.Message = "Package already exists.";
                //    return responseModel;
                //}


                if (model.Id == 0) // Add Mode
                {
                    var newHeadingPage = new CommonCountryCityDynamicPagePackage
                    {
                        PageId = model.PageId,
                        Title = model.Title,
                        Data = model.Data,
                        statusflag = true,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now,
                    };

                    _context.CommonCountryCityDynamicPagePackage.Add(newHeadingPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _context.CommonCountryCityDynamicPagePackage
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Package not found";
                        return responseModel;
                    }

                    existingPackageCity.Title = model.Title;
                    existingPackageCity.Data = model.Data;
                    existingPackageCity.UpdatedBy = GetCurrentUser();
                    existingPackageCity.UpdatedOn = DateTime.Now;
                }

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.Id == 0 ? "Package Added successfully" : "Package Updated successfully";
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
        public List<CommonCountryCityDynamicPageFAQ> GetPageFAQs(int pageId)
        {
            List<CommonCountryCityDynamicPageFAQ> fAQs = new List<CommonCountryCityDynamicPageFAQ>();
            fAQs = _context.CommonCountryCityDynamicPageFAQ.Where(f => f.PageId == pageId && f.StatusFlag == true).ToList();

            return fAQs;
        }
        public ResponseModel SaveFAQs(List<CommonCountryCityDynamicPageFAQ> faqs)
        {
            var response = new ResponseModel();
            try
            {
                var PageId = faqs.First().PageId;

                var existingfaq = _context.CommonCountryCityDynamicPageFAQ
                   .Where(d => d.PageId == PageId && d.StatusFlag == true)
                   .ToList();

                foreach (var desc in existingfaq)
                {
                    if (!faqs.Any(d => d.Id == desc.Id))
                    {
                        desc.StatusFlag = false;
                    }
                }

                // Step 2: Merge (Insert/Update) FAQ
                foreach (var newDesc in faqs)
                {
                    var existingDesc = existingfaq.FirstOrDefault(d => d.Id == newDesc.Id);
                    if (existingDesc != null)
                    {
                        // Update existing record
                        existingDesc.Question = newDesc.Question;
                        existingDesc.Answer = newDesc.Answer;
                        existingDesc.StatusFlag = true;
                        existingDesc.UpdatedBy = GetCurrentUser();
                        existingDesc.UpdatedOn = DateTime.Now;
                        _context.CommonCountryCityDynamicPageFAQ.Update(existingDesc);
                        _context.SaveChanges();
                    }
                    else
                    {
                        // Insert new record
                        CommonCountryCityDynamicPageFAQ ent = new CommonCountryCityDynamicPageFAQ();
                        ent.PageId = PageId;
                        ent.Question = newDesc.Question;
                        ent.Answer = newDesc.Answer;
                        ent.StatusFlag = true;
                        ent.CreatedOn = DateTime.Now;
                        ent.CreatedBy = GetCurrentUser();
                        _context.Add(ent);
                        _context.SaveChanges();
                    }
                }
                _context.SaveChanges();
                response.Status = "success";
                response.Data = faqs;
                response.Message = "FAQ added successfully.";
                //return (true, "FAQs saved successfully!");
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while adding/updating FAQ: " + ex.Message;
                // return (false, ex.Message);
            }
            return response;
        }

        #endregion


        #region Country/City wise Pages New
        public ResponseModel GetCountryCityPagesList(int moduleId, int countryEnum)
        {
            ResponseModel rm = new();

            try
            {
                var pageList = _context.CommonCountryCityDynamicPage
                    .Where(x =>x.Module == moduleId &&
                                x.CountryEnum == countryEnum)
                    .Select(c => new
                    {
                        c.Id,
                        c.CountryEnum,
                        c.PageType,
                        c.Name,
                        c.StatusFlag,
                        c.Module
                    })
                    .OrderBy(x => x.Name)
                    .ToList();

                rm.Data = pageList;
                rm.Status = StatusEnums.success.ToString();
            }
            catch (Exception ex)
            {
                rm.Status = StatusEnums.error.ToString();
                rm.Message = ex.Message;
            }

            return rm;
        }

        public ResponseModel GetCountryCityPageByPageId(int id)
        {
            ResponseModel rm = new();
            try
            {
                rm.Data = _context.CommonCountryCityDynamicPage.Where(x => x.Id == id).FirstOrDefault();
                rm.Status = StatusEnums.success.ToString();
            }
            catch (Exception ex)
            {
                rm.Message = ex.Message;
                rm.Status = StatusEnums.error.ToString();
            }
            return rm;
        }
        public static string GenerateSlug(string OldSlug)
        {
            if (string.IsNullOrWhiteSpace(OldSlug))
                return string.Empty;

            // Convert to lowercase
            string slug = OldSlug.ToLower();

            // Replace special characters with '-'
            slug = Regex.Replace(slug, @"[^a-z0-9\s-]", "");

            // Replace spaces and multiple hyphens with a single '-'
            slug = Regex.Replace(slug, @"\s+", "-").Trim('-');

            return slug;
        }
        public ResponseModel SaveCountryCityPagePage(CommonCountryCityDynamicPageDTO model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                model.Name = model.Name?.Trim();
                model.Slug = GenerateSlug(model.Slug).ToLower().Trim();

                // Check if CommonCountryCityDynamicPage or Slug already exists
                bool isDuplicate = _context.CommonCountryCityDynamicPage.AsNoTracking()
                    .Any(p => (p.Slug== model.Slug && p.CountryEnum == model.CountryEnum && p.PageType == model.PageType && p.Id != model.Id));

                if (isDuplicate)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Slug already exists.";
                    return responseModel;
                }


                if (model.Id == 0) // Add Mode
                {
                    var newPage = new CommonCountryCityDynamicPage
                    {
                        Name = model.Name ?? "",
                        Slug = model.Slug,
                        CountryEnum = model.CountryEnum,
                        PageType = model.PageType,
                        Module = model.Module,
                        StatusFlag = model.StatusFlag,
                        FooterHeading = model.FooterHeading,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now,
                    };

                    _context.CommonCountryCityDynamicPage.Add(newPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _context.CommonCountryCityDynamicPage
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Page not found";
                        return responseModel;
                    }
                    existingPackageCity.Slug = model.Slug;
                    existingPackageCity.Name = model.Name ?? "";
                    existingPackageCity.CountryEnum = model.CountryEnum;
                    existingPackageCity.PageType = model.PageType;
                    existingPackageCity.Module = model.Module;
                    existingPackageCity.FooterHeading = model.FooterHeading;
                    existingPackageCity.StatusFlag = model.StatusFlag;
                    existingPackageCity.UpdatedBy = GetCurrentUser();
                    existingPackageCity.UpdatedOn = DateTime.Now;
                }

                try
                {
                    _context.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.Id == 0 ? "Page Added successfully" : "Page Updated successfully";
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

        public List<CountryCityPageTopBannerDTO> GetTopBannerByPageId(int pageId)
        {
            return _context.CountryCityPageTopBanner
                .Where(x => x.PageId == pageId && x.StatusFlag)
                .Select(x => new CountryCityPageTopBannerDTO
                {
                    Id = x.Id,
                    PageId = x.PageId,
                    MediaType = x.MediaType,
                    WebImageUrl =   x.WebImageUrl,
                    WebAltTag = x.WebAltTag,
                    MobileImageUrl = x.MobileImageUrl,
                    MobileAltTag = x.MobileAltTag,
                    VideoIframe = x.VideoIframe,
                    MobileVideoIframe = x.MobileVideoIframe,
                    StatusFlag = x.StatusFlag
                })
                .ToList();
        }
        public CountryCityPageTopBannerDTO GetTopBannerByBannerId(int id)
        {
            return _context.CountryCityPageTopBanner
                .Where(x => x.Id == id && x.StatusFlag)
                .Select(x => new CountryCityPageTopBannerDTO
                {
                    Id = x.Id,
                    PageId = x.PageId,
                    MediaType = x.MediaType,
                    WebImageUrl = x.WebImageUrl,
                    WebAltTag = x.WebAltTag,
                    MobileImageUrl = x.MobileImageUrl,
                    MobileAltTag = x.MobileAltTag,
                    VideoIframe = x.VideoIframe,
                    MobileVideoIframe = x.MobileVideoIframe,
                    StatusFlag = x.StatusFlag
                })
                .FirstOrDefault() ?? new CountryCityPageTopBannerDTO();
        }

        public ResponseModel SaveTopBannerList(List<CountryCityPageTopBannerDTO> list)
        {
            try
            {
                if (list == null || list.Count == 0)
                {
                    return new ResponseModel
                    {
                        Status = StatusEnums.error.ToString(),
                        Message = "No banners data received."
                    };
                }

                int pageId = list.First().PageId;
                int userId = GetCurrentUser();

                // Fetch all existing banners for this PageId
                var existingList = _context.CountryCityPageTopBanner.Where(x => x.PageId == pageId && x.StatusFlag).ToList();

                HashSet<int> incomingIds = list.Where(x => x.Id > 0).Select(x => x.Id).ToHashSet();

                foreach (var old in existingList)
                {
                    if (!incomingIds.Contains(old.Id))
                    {
                        old.StatusFlag = false;
                        old.UpdatedBy = userId;
                        old.UpdatedOn = DateTime.Now;
                    }
                }
                _context.SaveChanges();

                foreach (var dto in list)
                {
                    CountryCityPageTopBanner entity;

                    if (dto.Id > 0)
                    {
                        entity = existingList.First(x => x.Id == dto.Id);

                        entity.MediaType = dto.MediaType;
                        entity.WebImageUrl = dto.WebImageUrl;
                        entity.WebAltTag = dto.WebAltTag;
                        entity.MobileImageUrl = dto.MobileImageUrl;
                        entity.MobileAltTag = dto.MobileAltTag;
                        entity.VideoIframe = dto.VideoIframe;
                        entity.MobileVideoIframe = dto.MobileVideoIframe;
                        entity.StatusFlag = true;

                        entity.UpdatedBy = userId;
                        entity.UpdatedOn = DateTime.Now;
                    }
                    else
                    {
                        // INSERT RECORD
                        entity = new CountryCityPageTopBanner
                        {
                            PageId = dto.PageId,
                            MediaType = dto.MediaType,
                            WebImageUrl = dto.WebImageUrl,
                            WebAltTag = dto.WebAltTag,
                            MobileImageUrl = dto.MobileImageUrl,
                            MobileAltTag = dto.MobileAltTag,
                            VideoIframe = dto.VideoIframe,
                            MobileVideoIframe = dto.MobileVideoIframe,
                            StatusFlag = true,
                            CreatedBy = userId,
                            CreatedOn = DateTime.Now
                        };

                        _context.CountryCityPageTopBanner.Add(entity);
                    }
                }

                // SAVE
                _context.SaveChanges();

                return new ResponseModel
                {
                    Status = StatusEnums.success.ToString(),
                    Message = "Top banner saved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseModel { Status = StatusEnums.error.ToString(), Message = ex.Message };
            }
        }

        public List<CountryCityPageMidBannerDTO> GetMidBannerByPageId(int pageId)
        {
            return _context.CountryCityPageMidBanner
                .Where(x => x.PageId == pageId && x.StatusFlag)
                .Select(x => new CountryCityPageMidBannerDTO
                {
                    Id = x.Id,
                    PageId = x.PageId,
                    WebImageUrl = x.WebImageUrl,
                    WebAltTag = x.WebAltTag,
                    WebRedirectUrl = x.WebRedirectUrl,
                    MobileImageUrl = x.MobileImageUrl,
                    MobileAltTag = x.MobileAltTag,
                    MobileRedirectRoute = x.MobileRedirectRoute,
                    StatusFlag = x.StatusFlag
                })
                .ToList();
        }

        public CountryCityPageMidBannerDTO GetMidBannerByBannerId(int id)
        {
            return _context.CountryCityPageMidBanner
                .Where(x => x.Id == id && x.StatusFlag)
                .Select(x => new CountryCityPageMidBannerDTO
                {
                    Id = x.Id,
                    PageId = x.PageId,
                    WebImageUrl = x.WebImageUrl,
                    WebAltTag = x.WebAltTag,
                    WebRedirectUrl = x.WebRedirectUrl,
                    MobileImageUrl = x.MobileImageUrl,
                    MobileAltTag = x.MobileAltTag,
                    MobileRedirectRoute = x.MobileRedirectRoute,
                    StatusFlag = x.StatusFlag
                })
                .FirstOrDefault() ?? new CountryCityPageMidBannerDTO();
        }

        public ResponseModel SaveMidBannerList(List<CountryCityPageMidBannerDTO> list)
        {
            try
            {
                if (list == null || list.Count == 0)
                {
                    return new ResponseModel
                    {
                        Status = StatusEnums.error.ToString(),
                        Message = "No mid banners received."
                    };
                }

                int pageId = list.First().PageId;
                int userId = GetCurrentUser();

                var existingList = _context.CountryCityPageMidBanner.Where(x => x.PageId == pageId && x.StatusFlag).ToList();

                HashSet<int> incomingIds = list.Where(x => x.Id > 0).Select(x => x.Id).ToHashSet();

                foreach (var old in existingList)
                {
                    if (!incomingIds.Contains(old.Id))
                    {
                        old.StatusFlag = false;
                        old.UpdatedBy = userId;
                        old.UpdatedOn = DateTime.Now;
                        _context.SaveChanges();
                    }
                }

                foreach (var dto in list)
                {
                    CountryCityPageMidBanner entity;

                    if (dto.Id > 0)
                    {
                        entity = existingList.First(x => x.Id == dto.Id);

                        entity.WebImageUrl = dto.WebImageUrl;
                        entity.WebAltTag = dto.WebAltTag;
                        entity.WebRedirectUrl = dto.WebRedirectUrl;

                        entity.MobileImageUrl = dto.MobileImageUrl;
                        entity.MobileAltTag = dto.MobileAltTag;
                        entity.MobileRedirectRoute = dto.MobileRedirectRoute;

                        entity.StatusFlag = true;
                        entity.UpdatedBy = userId;
                        entity.UpdatedOn = DateTime.Now;
                    }
                    else
                    {
                        entity = new CountryCityPageMidBanner
                        {
                            PageId = dto.PageId,

                            WebImageUrl = dto.WebImageUrl,
                            WebAltTag = dto.WebAltTag,
                            WebRedirectUrl = dto.WebRedirectUrl,

                            MobileImageUrl = dto.MobileImageUrl,
                            MobileAltTag = dto.MobileAltTag,
                            MobileRedirectRoute = dto.MobileRedirectRoute,

                            StatusFlag = true,
                            CreatedBy = userId,
                            CreatedOn = DateTime.Now
                        };

                        _context.CountryCityPageMidBanner.Add(entity);
                    }
                }

                // SAVE CHANGES
                _context.SaveChanges();

                return new ResponseModel
                {
                    Status = StatusEnums.success.ToString(),
                    Message = "Mid banner saved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseModel
                {
                    Status = StatusEnums.error.ToString(),
                    Message = ex.Message
                };
            }
        }

        public object GetServiceListByPageId(int pageId)
        {
            var existing = _context.CountryCityPageService.Where(x => x.PageId == pageId && x.StatusFlag).ToList();

            List<CountryCityPageServiceDTO> serviceList = new List<CountryCityPageServiceDTO>();

            for (int slot = 1; slot <= 5; slot++)
            {
                var record = existing.FirstOrDefault(x => x.Position == slot);

                if (record != null)
                {
                    serviceList.Add(new CountryCityPageServiceDTO
                    {
                        Id = record.Id,
                        PageId = record.PageId,
                        Position = record.Position,
                        TitleFirst = record.TitleFirst,
                        TitleLast = record.TitleLast,
                        IconUrl = record.IconUrl,
                        Description = record.Description,
                        Data = record.Data,
                        StatusFlag = record.StatusFlag
                    });
                }
                else
                {
                    serviceList.Add(new CountryCityPageServiceDTO
                    {
                        Id = 0,
                        PageId = pageId,
                        Position = slot,
                        TitleFirst = "",
                        TitleLast = "",
                        IconUrl = "",
                        Description = "",
                        Data = "",
                        StatusFlag = false
                    });
                }
            }

            // ========= FETCH PAGE DETAILS =========
            var pageInfo = _context.CommonCountryCityDynamicPage.AsNoTracking()
                .Where(x => x.Id == pageId).Select(x => new { x.Module, x.CountryEnum }).FirstOrDefault();

            if (pageInfo == null)
            {
                return new
                {
                    Services = serviceList.OrderBy(x=>x.Position).ToList(),
                    ExtraList = new List<SelectListItem>(),
                    ExtraType = ""
                };
            }

            // ========= GET EXTRA LIST BASED ON MODULE =========

            List<SelectListItem> extraList = new List<SelectListItem>();
            string extraType = "";

            if (pageInfo.CountryEnum == 1)
            {
                extraList = GetHolidayList(pageInfo.CountryEnum);
                extraType = "holiday";
            }
            else
            {
                switch (pageInfo.Module)
                {
                    case 1:
                        extraList = GetHolidayList(pageInfo.CountryEnum);
                        extraType = "holiday";
                        break;

                    case 2:
                        extraList = GetActivityList();
                        extraType = "activity";
                        break;

                    case 3:
                        extraList = GetStaycationList();
                        extraType = "staycation";
                        break;
                }
            }

            // ========= RETURN COMBINED RESPONSE =========
            return new
            {
                Services = serviceList.OrderBy(x => x.Position).ToList(),
                ExtraList = extraList,   // holidays / activity / staycation
                ExtraType = extraType
            };
        }

        public List<SelectListItem> GetHolidayList(int CountryEnum = 1)
        {
            bool IN = CountryEnum == 1;
            bool UAE = CountryEnum == 2;

            var data = _Holidaycontext.Package_Details
                .AsNoTracking()
                .Where(d => d.StatusFlag && d.IsUAE == UAE && d.IsIndia == IN)
                .Select(d => new SelectListItem
                {
                    Value = d.PackageId.ToString(),
                    Text = d.PackageName + (IN ? " (IN)" : " (UAE)")
                })
                .ToList();

            return data;
        }
        public List<SelectListItem> GetActivityList()
        {
            var data = _activityDBContext.ActivitiesDetails
                .AsNoTracking()
                .Where(d => d.StatusFlag)
                .OrderBy(d => d.ActivityName)
                .Select(d => new SelectListItem
                {
                    Value = d.ActivityId.ToString(),
                    Text = d.ActivityName
                })
                .ToList();
            return data;
        }
        public  List<SelectListItem> GetStaycationList()
        {
            var data = _staycationDBContext.Staycations
                .AsNoTracking()
                .Where(d => d.Status == true)
                .OrderBy(d => d.StaycationName)
                .Select(d => new SelectListItem
                {
                    Value = d.StaycationId.ToString(),
                    Text = d.StaycationName
                })
                .ToList();
            return data;
        }

        public ResponseModel SaveServiceList(List<CountryCityPageServiceDTO> list)
        {
            try
            {
                if (list == null || list.Count == 0)
                {
                    return new ResponseModel
                    {
                        Status = StatusEnums.error.ToString(),
                        Message = "No Service List data received."
                    };
                }

                int pageId = list.First().PageId;
                int userId = GetCurrentUser();

                var existing = _context.CountryCityPageService.Where(x => x.PageId == pageId && x.StatusFlag).ToList();

                var incomingIds = list.Where(x => x.Id > 0).Select(x => x.Id).ToHashSet();

                // Mark deleted
                foreach (var rec in existing)
                {
                    if (!incomingIds.Contains(rec.Id))
                    {
                        rec.StatusFlag = false;
                        rec.UpdatedBy = userId;
                        rec.UpdatedOn = DateTime.Now;
                    }
                }
                _context.SaveChanges();

                foreach (var dto in list)
                {
                    if (dto.Id > 0)
                    {
                        // UPDATE
                        var entity = existing.First(x => x.Id == dto.Id);
                        entity.Position = dto.Position;
                        entity.TitleFirst = dto.TitleFirst;
                        entity.TitleLast = dto.TitleLast;
                        entity.IconUrl = dto.IconUrl;
                        entity.Description = dto.Description;
                        entity.Data = dto.Data;
                        entity.StatusFlag = true;
                        entity.UpdatedBy = userId;
                        entity.UpdatedOn = DateTime.Now;
                    }
                    else
                    {
                        // INSERT
                        var entity = new CountryCityPageService
                        {
                            PageId = dto.PageId,
                            Position = dto.Position,
                            TitleFirst = dto.TitleFirst,
                            TitleLast = dto.TitleLast,
                            IconUrl = dto.IconUrl,
                            Description = dto.Description,
                            Data = dto.Data,
                            StatusFlag = true,
                            CreatedBy = userId,
                            CreatedOn = DateTime.Now
                        };

                        _context.CountryCityPageService.Add(entity);
                    }
                }

                _context.SaveChanges();

                return new ResponseModel
                {
                    Status = "success",
                    Message = "Service list saved successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseModel { Status = "error", Message = ex.Message };
            }
        }
        public CountryCityPageHeadingDTO GetCountryCityPageHeadingData(int pageId)
        {
            var entity = _context.CommonCountryCityDynamicPageHeading
                         .AsNoTracking()
                         .FirstOrDefault(x => x.PageId == pageId && x.statusflag);

            if (entity == null)
                return null;

            return new CountryCityPageHeadingDTO
            {
                Id = entity.Id,
                PageId = entity.PageId,
                Title = entity.Title,
                Description = entity.Description
            };
        }

        public ResponseModel CountryCityDynamicPageHeadingNew(CommonCountryCityDynamicPageHeading model)
        {
            ResponseModel response = new ResponseModel();
            try
            {
                if (model.PageId <= 0)
                {
                    response.Status = StatusEnums.error.ToString();
                    response.Message = "Invalid PageId.";
                    return response;
                }

                int userId = GetCurrentUser();

                var existingHeadings = _context.CommonCountryCityDynamicPageHeading
                    .Where(x => x.PageId == model.PageId && x.Id != model.Id && x.statusflag == true)
                    .ToList();

                foreach (var item in existingHeadings)
                {
                    item.statusflag = false;
                    item.UpdatedBy = userId;
                    item.UpdatedOn = DateTime.Now;
                }
                _context.SaveChanges();


                if (model.Id == 0)
                {
                    var entity = new CommonCountryCityDynamicPageHeading
                    {
                        PageId = model.PageId,
                        Title = model.Title ?? "",
                        Description = model.Description ?? "",
                        statusflag = true,
                        CreatedBy = userId,
                        CreatedOn = DateTime.Now,
                        UpdatedBy = userId,
                        UpdatedOn = DateTime.Now
                    };

                    _context.CommonCountryCityDynamicPageHeading.Add(entity);
                }
                else
                {
                    var entity = _context.CommonCountryCityDynamicPageHeading
                        .FirstOrDefault(x => x.Id == model.Id);

                    if (entity == null)
                    {
                        response.Status = StatusEnums.error.ToString();
                        response.Message = "Heading not found.";
                        return response;
                    }

                    entity.Title = model.Title ?? "";
                    entity.Description = model.Description ?? "";
                    entity.statusflag = true;
                    entity.UpdatedBy = userId;
                    entity.UpdatedOn = DateTime.Now;
                }

                _context.SaveChanges();

                response.Status = StatusEnums.success.ToString();
                response.Message = model.Id == 0 ? "Heading added successfully." : "Heading updated successfully.";
            }
            catch (Exception ex)
            {
                response.Status = StatusEnums.error.ToString();
                response.Message = "Error: " + ex.Message;
            }

            return response;
        }


        public CountryCityPageRatingDTO GetCountryCityPageRatingNew(int pageId)
        {
            var entity = _context.CommonCountryCityDynamicPageRaating
                .FirstOrDefault(x => x.PageId == pageId && x.statusflag);

            if (entity == null)
                return null;

            return new CountryCityPageRatingDTO
            {
                Id = entity.Id,
                PageId = entity.PageId,
                TripAdvisorRating = entity.TripAdvisorRating,
                TrustpilotRating = entity.TrustpilotRating,
                GoogleRating = entity.GoogleRating,
                ReviewsRating = entity.ReviewsRating,
                StatusFlag = entity.statusflag
            };
        }

        public ResponseModel CountryCityDynamicPageRatingNew(CommonCountryCityDynamicPageRaating model)
        {
            ResponseModel response = new ResponseModel();

            try
            {
                // Validate inputs
                if (!decimal.TryParse(model.TripAdvisorRating, out decimal trip) || trip < 0.1m || trip > 5 ||
                    !decimal.TryParse(model.TrustpilotRating, out decimal trust) || trust < 0.1m || trust > 5 ||
                    !decimal.TryParse(model.GoogleRating, out decimal google) || google < 0.1m || google > 5 ||
                    !decimal.TryParse(model.ReviewsRating, out decimal reviews) || reviews < 0.1m || reviews > 5)
                {
                    response.Status = StatusEnums.error.ToString();
                    response.Message = "Ratings must be in range 0.1 to 5.";
                    return response;
                }

                int userId = GetCurrentUser();

                if (model.Id == 0)
                {
                    // ADD
                    var entity = new CommonCountryCityDynamicPageRaating
                    {
                        PageId = model.PageId,
                        TripAdvisorRating = model.TripAdvisorRating,
                        TrustpilotRating = model.TrustpilotRating,
                        GoogleRating = model.GoogleRating,
                        ReviewsRating = model.ReviewsRating,
                        statusflag = true,
                        CreatedBy = userId,
                        CreatedOn = DateTime.Now,
                        UpdatedBy = userId,
                        UpdatedOn = DateTime.Now
                    };

                    _context.CommonCountryCityDynamicPageRaating.Add(entity);
                }
                else
                {
                    // EDIT
                    var entity = _context.CommonCountryCityDynamicPageRaating
                        .FirstOrDefault(x => x.Id == model.Id);

                    if (entity == null)
                    {
                        response.Status = StatusEnums.error.ToString();
                        response.Message = "Rating not found.";
                        return response;
                    }

                    entity.TripAdvisorRating = model.TripAdvisorRating;
                    entity.TrustpilotRating = model.TrustpilotRating;
                    entity.GoogleRating = model.GoogleRating;
                    entity.ReviewsRating = model.ReviewsRating;
                    entity.statusflag = true;

                    entity.UpdatedBy = userId;
                    entity.UpdatedOn = DateTime.Now;
                }

                _context.SaveChanges();

                response.Status = StatusEnums.success.ToString();
                response.Message = model.Id == 0 ? "Rating added successfully." : "Rating updated successfully.";
            }
            catch (Exception ex)
            {
                response.Status = StatusEnums.error.ToString();
                response.Message = "Error: " + ex.Message;
            }

            return response;
        }

        public List<CommonCountryCityDynamicPageFAQ> GetPageFAQsNew(int pageId)
        {
            return _context.CommonCountryCityDynamicPageFAQ.AsNoTracking()
                .Where(f => f.PageId == pageId && f.StatusFlag).OrderBy(f => f.Id).ToList();
        }
        public ResponseModel SaveFAQsNew(List<CommonCountryCityDynamicPageFAQ> faqs)
        {
            var response = new ResponseModel();

            try
            {
                if (faqs == null || faqs.Count == 0)
                {
                    response.Status = StatusEnums.error.ToString();
                    response.Message = "No FAQ data received.";
                    return response;
                }

                int pageId = faqs.First().PageId;
                int userId = GetCurrentUser();

                var existingFaqs = _context.CommonCountryCityDynamicPageFAQ
                    .Where(d => d.PageId == pageId && d.StatusFlag)
                    .ToList();

                // 1) Soft delete removed items
                var incomingIds = faqs
                    .Where(f => f.Id > 0)
                    .Select(f => f.Id)
                    .ToHashSet();

                foreach (var old in existingFaqs)
                {
                    if (!incomingIds.Contains(old.Id))
                    {
                        old.StatusFlag = false;
                        old.UpdatedBy = userId;
                        old.UpdatedOn = DateTime.Now;
                    }
                }

                // 2) Insert / update
                foreach (var newFaq in faqs)
                {
                    if (newFaq.Id > 0)
                    {
                        // Update
                        var entity = existingFaqs.FirstOrDefault(f => f.Id == newFaq.Id);
                        if (entity != null)
                        {
                            entity.Question = newFaq.Question;
                            entity.Answer = newFaq.Answer;
                            entity.StatusFlag = true;
                            entity.UpdatedBy = userId;
                            entity.UpdatedOn = DateTime.Now;
                        }
                    }
                    else
                    {
                        // Insert
                        var entity = new CommonCountryCityDynamicPageFAQ
                        {
                            PageId = pageId,
                            Question = newFaq.Question,
                            Answer = newFaq.Answer,
                            StatusFlag = true,
                            CreatedBy = userId,
                            CreatedOn = DateTime.Now
                        };

                        _context.CommonCountryCityDynamicPageFAQ.Add(entity);
                    }
                }

                _context.SaveChanges();

                response.Status = StatusEnums.success.ToString();
                response.Message = "FAQs saved successfully.";
                response.Data = null;
            }
            catch (Exception ex)
            {
                response.Status = StatusEnums.error.ToString();
                response.Message = "An error occurred while adding/updating FAQ: " + ex.Message;
                response.Data = null;
            }

            return response;
        }
        public List<CountryCityPagePopularDestinationsDTO> GetPopularDestinationList(int pageId)
        {
            return _context.CountryCityPagePopularDestinations
                .Where(x => x.PageId == pageId && x.StatusFlag)
                .Select(x => new CountryCityPagePopularDestinationsDTO
                {
                    Id = x.Id,
                    PageId = x.PageId,
                    ImageUrl = x.ImageUrl,
                    AltTag = x.AltTag,
                    WebRedirectUrl = x.WebRedirectUrl,
                    MobileRedirectRoute = x.MobileRedirectRoute,
                    Name = x.Name,
                    SubName = x.SubName,
                    StatusFlag = x.StatusFlag
                })
                .ToList();
        }

        public CountryCityPagePopularDestinationsDTO GetPopularDestinationById(int id)
        {
            return _context.CountryCityPagePopularDestinations
                .Where(x => x.Id == id)
                .Select(x => new CountryCityPagePopularDestinationsDTO
                {
                    Id = x.Id,
                    PageId = x.PageId,
                    ImageUrl = x.ImageUrl,
                    AltTag = x.AltTag,
                    WebRedirectUrl = x.WebRedirectUrl,
                    MobileRedirectRoute = x.MobileRedirectRoute,
                    Name = x.Name,
                    SubName = x.SubName,
                    StatusFlag = x.StatusFlag
                })
                .FirstOrDefault() ?? new CountryCityPagePopularDestinationsDTO();
        }
        public ResponseModel SavePopularDestination(CountryCityPagePopularDestinationsDTO dto)
        {
            ResponseModel res = new ResponseModel();
            int userId = GetCurrentUser();

            try
            {
                CountryCityPagePopularDestinations entity;

                if (dto.Id > 0)
                {
                    entity = _context.CountryCityPagePopularDestinations.First(x => x.Id == dto.Id);

                    // Update
                    entity.AltTag = dto.AltTag;
                    entity.WebRedirectUrl = dto.WebRedirectUrl;
                    entity.MobileRedirectRoute = dto.MobileRedirectRoute;
                    entity.Name = dto.Name;
                    entity.SubName = dto.SubName;
                    entity.StatusFlag = true;

                    if (!string.IsNullOrEmpty(dto.ImageUrl))
                        entity.ImageUrl = dto.ImageUrl;

                    entity.UpdatedBy = userId;
                    entity.UpdatedOn = DateTime.Now;
                }
                else
                {
                    // Insert
                    entity = new CountryCityPagePopularDestinations
                    {
                        PageId = dto.PageId,
                        AltTag = dto.AltTag,
                        WebRedirectUrl = dto.WebRedirectUrl,
                        MobileRedirectRoute = dto.MobileRedirectRoute,
                        Name = dto.Name,
                        SubName = dto.SubName,
                        ImageUrl = dto.ImageUrl,
                        StatusFlag = true,
                        CreatedBy = userId,
                        CreatedOn = DateTime.Now
                    };

                    _context.CountryCityPagePopularDestinations.Add(entity);
                }

                _context.SaveChanges();

                res.Status = "success";
                res.Message = dto.Id > 0 ? "Updated Successfully" : "Added Successfully";
            }
            catch (Exception ex)
            {
                res.Status = "error";
                res.Message = ex.Message;
            }

            return res;
        }

        public ResponseModel DeletePopularDestination(int id)
        {
            ResponseModel res = new ResponseModel();

            try
            {
                var entity = _context.CountryCityPagePopularDestinations.FirstOrDefault(x => x.Id == id);

                if (entity == null)
                {
                    res.Status = StatusEnums.error.ToString();
                    res.Message = "Record not found";
                    return res;
                }

                entity.StatusFlag = false;
                entity.UpdatedBy = GetCurrentUser();
                entity.UpdatedOn = DateTime.Now;

                _context.SaveChanges();

                res.Status = StatusEnums.success.ToString();
                res.Message = "Destination deleted successfully";
            }
            catch (Exception ex)
            {
                res.Status = StatusEnums.error.ToString();
                res.Message = ex.Message;
            }

            return res;
        }



        #endregion

        public async Task<(VersionControlIOS?, VersionControlAndroid?, GoogleApiLiveStatus?)> GetVersionAndSettings()
        {
            try
            {
                var iOSVersion = await _context.VersionControlIOS.Where(x => x.StatusFlag)
                    .OrderByDescending(x => x.IOSPublishDate).FirstOrDefaultAsync();

                var androidVersion = await _context.VersionControlAndroid.Where(x => x.StatusFlag)
                    .OrderByDescending(x => x.AndroidPublishDate).FirstOrDefaultAsync();

                var googleApiStatus = await _context.GoogleApiLiveStatus.Where(x => x.StatusFlag)
                    .OrderByDescending(x => x.UpdatedAt).FirstOrDefaultAsync();

                return (iOSVersion, androidVersion, googleApiStatus);
            }
            catch (Exception ex)
            {
                return (null, null, null);
            }
        }

        public async Task<ResponseModel> PublishNewVersionAsync(string version, string description, string deviceType, string secretKey)
        {
            try
            {
                // Generate expected secret key
                string expectedSecretKey = DateTime.Now.ToString("ddMMyyyy");

                if (secretKey != expectedSecretKey)
                {
                    return new ResponseModel { Status = StatusEnums.error.ToString(), Message = "Secret Key does not match." };
                }

                if (string.Equals(deviceType, "Android", StringComparison.OrdinalIgnoreCase))
                {
                    // Check if version already exists
                    var existingAndroid = await _context.VersionControlAndroid
                        .FirstOrDefaultAsync(x => x.AndroidVersion == version);

                    if (existingAndroid != null)
                    {
                        return new ResponseModel
                        {
                            Status = StatusEnums.error.ToString(),
                            Message = $"{version} already published on {existingAndroid.AndroidPublishDate:dd-MMM-yyyy hh:mm tt}"
                        };
                    }

                    // Deactivate previous active version
                    var activeAndroidVersions = await _context.VersionControlAndroid
                        .Where(x => x.StatusFlag)
                        .ToListAsync();

                    foreach (var item in activeAndroidVersions)
                        item.StatusFlag = false;

                    // Insert new version
                    var newAndroidVersion = new VersionControlAndroid
                    {
                        AndroidVersion = version,
                        AndroidPublishDate = DateTime.Now,
                        Description = description,
                        StatusFlag = true
                    };

                    _context.VersionControlAndroid.Add(newAndroidVersion);
                    await _context.SaveChangesAsync();

                    return new ResponseModel { Status = StatusEnums.success.ToString(), Message = "Android version published successfully." };
                }
                else if (string.Equals(deviceType, "IOS", StringComparison.OrdinalIgnoreCase))
                {
                    // Check if version already exists
                    var existingIOS = await _context.VersionControlIOS
                        .FirstOrDefaultAsync(x => x.IOSVersion == version);

                    if (existingIOS != null)
                    {
                        return new ResponseModel
                        {
                            Status = StatusEnums.error.ToString(),
                            Message = $"{version} already published on {existingIOS.IOSPublishDate:dd-MMM-yyyy hh:mm tt}"
                        };
                    }

                    // Deactivate previous active version
                    var activeIOSVersions = await _context.VersionControlIOS
                        .Where(x => x.StatusFlag)
                        .ToListAsync();

                    foreach (var item in activeIOSVersions)
                        item.StatusFlag = false;

                    // Insert new version
                    var newIOSVersion = new VersionControlIOS
                    {
                        IOSVersion = version,
                        IOSPublishDate = DateTime.Now,
                        Description = description,
                        StatusFlag = true
                    };

                    _context.VersionControlIOS.Add(newIOSVersion);
                    await _context.SaveChangesAsync();

                    return new ResponseModel { Status = StatusEnums.success.ToString(), Message = "iOS version published successfully." };
                }
                else
                {
                    return new ResponseModel { Status = StatusEnums.error.ToString(), Message = "Invalid device type. Use 'Android' or 'IOS'." };
                }
            }
            catch (Exception ex)
            {
                return new ResponseModel { Status = StatusEnums.error.ToString(), Message = "An error occurred: " + ex.Message };
            }
        }
        public async Task<ResponseModel> PublishNewGoogleAPILiveStatusAsync(bool liveStatus, string secretKey)
        {
            try
            {
                // Generate expected secret key
                string expectedSecretKey = DateTime.Now.ToString("ddMMyyyy");

                if (secretKey != expectedSecretKey)
                {
                    return new ResponseModel
                    {
                        Status = StatusEnums.error.ToString(),
                        Message = "Secret Key does not match."
                    };
                }

                // Deactivate previous active record
                var activeRecords = await _context.GoogleApiLiveStatus
                    .Where(x => x.StatusFlag)
                    .ToListAsync();

                foreach (var record in activeRecords)
                    record.StatusFlag = false;

                // Insert new record
                var newStatus = new GoogleApiLiveStatus
                {
                    LiveStatus = liveStatus,
                    StatusFlag = true,
                    UpdatedAt = DateTime.Now
                };

                _context.GoogleApiLiveStatus.Add(newStatus);
                await _context.SaveChangesAsync();

                return new ResponseModel
                {
                    Status = StatusEnums.success.ToString(),
                    Message = "New Google API Live Status published successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseModel
                {
                    Status = StatusEnums.error.ToString(),
                    Message = "An error occurred: " + ex.Message
                };
            }
        }

        #region Referal
        public async Task<ResponseModel> GetAllAsync()
        {
            var response = new ResponseModel();
            try
            {
                var list = await _context.ReferalTopEarners
                                         .OrderByDescending(x => x.CreatedDate)
                                         .ToListAsync();

                response.Status = "Success";
                response.Data = list;
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = ex.Message;
            }

            return response;
        }

        public async Task<ResponseModel> GetByIdAsync(int id)
        {
            var response = new ResponseModel();
            try
            {
                var item = await _context.ReferalTopEarners.FindAsync(id);

                if (item == null)
                {
                    response.Status = "Error";
                    response.Message = "Record not found!";
                }
                else
                {
                    response.Status = "Success";
                    response.Data = item;
                }
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = ex.Message;
            }

            return response;
        }

        public async Task<ResponseModel> SaveAsync(ReferalTopEarners model)
        {
            var response = new ResponseModel();

            try
            {
                // Only check count when adding new record
                if (model.Id == 0)
                {
                    int count = await _context.ReferalTopEarners.Where(r=> r.CountryEnum == model.CountryEnum).CountAsync();

                    if (count >= 10)
                    {
                        response.Status = "Error";
                        response.Message = "Only 10 referral top earners are allowed.";
                        return response;
                    }

                    await _context.ReferalTopEarners.AddAsync(model);
                }
                else
                {
                    _context.ReferalTopEarners.Update(model);
                }

                await _context.SaveChangesAsync();

                response.Status = "Success";
                response.Data = model;
                response.Message = model.Id == 0 ? "Saved Successfully!" : "Updated Successfully!";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = ex.Message;
            }

            return response;
        }


        public async Task<ResponseModel> DeleteAsync(int id)
        {
            var response = new ResponseModel();
            try
            {
                var item = await _context.ReferalTopEarners.FindAsync(id);
                if (item == null)
                {
                    response.Status = "Error";
                    response.Message = "Not found!";
                    return response;
                }

                _context.ReferalTopEarners.Remove(item);
                await _context.SaveChangesAsync();

                response.Status = "Success";
                response.Message = "Record deleted";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = ex.Message;
            }

            return response;
        }

        public async Task<ResponseModel> ToggleStatusAsync(int id)
        {
            var response = new ResponseModel();
            try
            {
                var entity = await _context.ReferalTopEarners.FindAsync(id);
                if (entity == null)
                {
                    response.Status = "Error";
                    response.Message = "Not found!";
                    return response;
                }

                entity.StatusFlag = !entity.StatusFlag;
                await _context.SaveChangesAsync();

                response.Status = "Success";
                response.Message = "Status updated!";
                response.Data = entity;
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = ex.Message;
            }

            return response;
        }
        #endregion
        public async Task<ResponseModel> CaptureGetAllAsync()
        {
            var response = new ResponseModel();
            try
            {
                var list = await _context.CaptureMoments
                    .OrderByDescending(x => x.CreatedDate)
                    .ToListAsync();

                response.Status = "Success";
                response.Data = list;
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = ex.Message;
            }
            return response;
        }
        public async Task<ResponseModel> CaptureGetByModuleAsync(ProjectModule module)
        {
            var response = new ResponseModel();
            try
            {
                var list = await _context.CaptureMoments
                    .Where(x => x.Module == module)
                    .OrderByDescending(x => x.CreatedDate)
                    .ToListAsync();

                response.Status = "Success";
                response.Data = list;
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = ex.Message;
            }
            return response;
        }


        public async Task<ResponseModel> CaptureGetByIdAsync(int id)
        {
            var response = new ResponseModel();
            try
            {
                var obj = await _context.CaptureMoments.FindAsync(id);

                response.Status = obj != null ? "Success" : "Error";
                response.Data = obj;
                response.Message = obj == null ? "Not found!" : "";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<ResponseModel> CaptureSaveAsync(CaptureMoments model)
        {
            var response = new ResponseModel();
            try
            {
                if (model.Id == 0)
                    await _context.CaptureMoments.AddAsync(model);
                else
                    _context.CaptureMoments.Update(model);

                await _context.SaveChangesAsync();

                response.Status = "Success";
                response.Data = model;
                response.Message = model.Id == 0 ? "Created Successfully!" : "Updated Successfully!";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<ResponseModel> CaptureDeleteAsync(int id)
        {
            var response = new ResponseModel();
            try
            {
                var obj = await _context.CaptureMoments.FindAsync(id);
                if (obj == null)
                {
                    response.Status = "Error";
                    response.Message = "Not found!";
                    return response;
                }

                _context.CaptureMoments.Remove(obj);
                await _context.SaveChangesAsync();

                response.Status = "Success";
                response.Message = "Deleted Successfully!";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<ResponseModel> CaptureToggleStatusAsync(int id)
        {
            var response = new ResponseModel();
            try
            {
                var obj = await _context.CaptureMoments.FindAsync(id);
                if (obj == null)
                {
                    response.Status = "Error";
                    response.Message = "Not found!";
                    return response;
                }

                obj.StatusFlag = !obj.StatusFlag;
                await _context.SaveChangesAsync();

                response.Status = "Success";
                response.Data = obj;
                response.Message = "Status Updated!";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = ex.Message;
            }
            return response;
        }
        // Get All Experiences
        public async Task<ResponseModel> GetAllExperiencesAsync()
        {
            var response = new ResponseModel();
            try
            {
                var list = await _context.CustomerExperiences
                    .OrderByDescending(x => x.CreatedDate)
                    .ToListAsync();

                response.Status = "Success";
                response.Data = list;
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = ex.Message;
            }

            return response;
        }

        // Get Single Experience
        public async Task<ResponseModel> GetExperienceByIdAsync(int id)
        {
            var response = new ResponseModel();
            try
            {
                var data = await _context.CustomerExperiences.FindAsync(id);
                response.Status = "Success";
                response.Data = data;
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = ex.Message;
            }
            return response;
        }

        // Update Status
        public async Task<ResponseModel> UpdateExperienceStatusAsync(int id, int status)
        {
            var response = new ResponseModel();
            try
            {
                var entity = await _context.CustomerExperiences.FindAsync(id);
                if (entity == null)
                {
                    response.Status = "Error";
                    response.Message = "Not Found!";
                    return response;
                }

                entity.Status = status;
                await _context.SaveChangesAsync();

                response.Status = "Success";
                response.Message = "Status Updated!";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = ex.Message;
            }
            return response;
        }

        // Get Media By Experience Id
        public async Task<ResponseModel> GetExperienceMediaByIdAsync(int experienceId)
        {
            var response = new ResponseModel();
            try
            {
                var list = await _context.ExperienceMedias
                    .Where(x => x.ExperienceId == experienceId)
                    .OrderByDescending(x => x.CreatedDate)
                    .ToListAsync();

                response.Status = "Success";
                response.Data = list;
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = ex.Message;
            }
            return response;
        }

        // Save/Create Experience
        public async Task<ResponseModel> SaveExperienceAsync(CustomerExperience model)
        {
            var response = new ResponseModel();
            try
            {
                if (model.Id == 0)
                    await _context.CustomerExperiences.AddAsync(model);
                else
                    _context.CustomerExperiences.Update(model);

                await _context.SaveChangesAsync();

                response.Status = "Success";
                response.Data = model;
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = ex.Message;
            }
            return response;
        }

        // Save Experience Media
        public async Task<ResponseModel> SaveExperienceMediaAsync(List<ExperienceMedia> mediaList)
        {
            var response = new ResponseModel();
            try
            {
                await _context.ExperienceMedias.AddRangeAsync(mediaList);
                await _context.SaveChangesAsync();

                response.Status = "Success";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = ex.Message;
            }
            return response;
        }

        // Delete Media
        public async Task<ResponseModel> DeleteExperienceMediaAsync(int id)
        {
            var response = new ResponseModel();
            try
            {
                var media = await _context.ExperienceMedias.FindAsync(id);
                if (media == null)
                {
                    response.Status = "Error";
                    response.Message = "Not found!";
                    return response;
                }

                _context.ExperienceMedias.Remove(media);
                await _context.SaveChangesAsync();

                response.Status = "Success";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = ex.Message;
            }
            return response;
        }
        public async Task<ResponseModel> EngageGetPagedAsync(string search, EngageModule? moduleType, int page, int pageSize)
        {
            var response = new ResponseModel();
            try
            {
                var query = _context.EngagePopups.AsQueryable();

                if (!string.IsNullOrWhiteSpace(search))
                    query = query.Where(x => x.Title.Contains(search));

                if (moduleType.HasValue)
                    query = query.Where(x => x.ModuleType == moduleType.Value);

                var list = await query
                    .OrderByDescending(x => x.Id)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                response.Status = "Success";
                response.Data = list;
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = ex.Message;
            }

            return response;
        }

        public async Task<ResponseModel> EngageGetByIdAsync(int id)
        {
            var response = new ResponseModel();
            try
            {
                var data = await _context.EngagePopups.FindAsync(id);
                response.Status = "Success";
                response.Data = data;
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<ResponseModel> EngageSaveAsync(EngagePopup model)
        {
            var response = new ResponseModel();
            try
            {
                if (model.Id == 0)
                    _context.EngagePopups.Add(model);
                else
                    _context.Entry(model).State = EntityState.Modified;


                await _context.SaveChangesAsync();

                response.Status = "Success";
                response.Data = model;
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<ResponseModel> EngageToggleStatusAsync(int id)
        {
            var response = new ResponseModel();
            try
            {
                var item = await _context.EngagePopups.FindAsync(id);
                item.StatusFlag = !item.StatusFlag;
                await _context.SaveChangesAsync();

                response.Status = "Success";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = ex.Message;
            }
            return response;
        }

        public async Task<ResponseModel> EngageDeleteAsync(int id)
        {
            var response = new ResponseModel();
            try
            {
                var item = await _context.EngagePopups.FindAsync(id);
                _context.EngagePopups.Remove(item);
                await _context.SaveChangesAsync();

                response.Status = "Success";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = ex.Message;
            }
            return response;
        }

    }
}
