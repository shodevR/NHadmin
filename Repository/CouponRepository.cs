using Humanizer;
using Microsoft.AspNetCore.DataProtection.AuthenticatedEncryption.ConfigurationModel;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.Blazor;
using NHBackendMigration.Constant;
using NHBackendMigration.Interface;
using NHBackendMigration.Models;
using NHBackendMigration.ViewModel;
using System.Data.Common;
using System.IO.Packaging;
using System.Reflection;
using System.Text.RegularExpressions;

namespace NHBackendMigration.Repository
{
    public class CouponRepository : ICouponRepository
    {
        private readonly CouponDbContext _CouponDbcontext;
        public readonly IConfiguration _configuration;
        public readonly IHttpContextAccessor _contextAccessor;
        private readonly CommonDbContext _commonContext;
        private readonly HolidayDbContext _Holidaycontext;
        private readonly ActivitiesDbContext _activityDBContext;
        private readonly StaycationDBContext _staycationDBContext;
        private readonly VisaDBContext _visaDBContext;
        public CouponRepository(CouponDbContext context, IConfiguration configuration, IHttpContextAccessor contextAccessor, HolidayDbContext _Holiday,
            ActivitiesDbContext _activityContext, StaycationDBContext _staycationContext, VisaDBContext _visaContext, CommonDbContext commonDb)
        {
            _CouponDbcontext = context;
            _configuration = configuration;
            _contextAccessor = contextAccessor;
            _commonContext = commonDb;
            _Holidaycontext = _Holiday;
            _activityDBContext = _activityContext;
            _staycationDBContext = _staycationContext;
            _visaDBContext = _visaContext;
        }

        public bool IsCouponAvalable(int couponId)
        {
            return _CouponDbcontext.Coupon.Any(x => x.Id == couponId);
        }

        public ResponseModel CreateOrUpdateCoupon(CouponEnt ent)
        {
            ResponseModel response = new();
            try
            {
                //Generate slug if empty OR sanitize input slug
                ent.CouponSlug = GenerateCouponSlug(ent.CouponSlug, ent.Name, ent.Id, ent.CountryEnum);

                if (ent.IsAutoApply)
                {
                    var existingAutoApply = _CouponDbcontext.Coupon.Where(x => x.IsAutoApply && x.Id != ent.Id).ToList();
                    foreach (var old in existingAutoApply)
                    {
                        old.IsAutoApply = false;
                        old.Hidden = false;

                        old.UpdatedOn = DateTime.Now;
                        old.UpdatedBy = GetCurrentUser();
                        _CouponDbcontext.Coupon.Update(old);
                    }
                    ent.Hidden = true;
                }
                if(ent.IsSpecialCoupon)
                {
                    ent.Hidden = true;
                    ent.UserIds = "";
                    ent.IsAutoApply = false;
                }
                var existingCouponCode = _CouponDbcontext.Coupon.Any(x => x.Id != ent.Id && x.Code == ent.Code);
                if (existingCouponCode)
                {
                    response.Status = StatusEnums.error.ToString();
                    response.Message = "Coupon code alredy in used by other Coupon.";
                    return response;
                }

                // INSERT
                if (ent.Id == 0)
                {
                    var newCoupon = new Coupon
                    {
                        Name = ent.Name,
                        CouponSlug = ent.CouponSlug,
                        Code = ent.Code,
                        Description = ent.Description,

                        // Discount Settings
                        DiscountCategory = ent.DiscountCategory,
                        DiscountType = ent.DiscountType,
                        Percentage = ent.Percentage,
                        MaxDiscount = ent.MaxDiscount,
                        MinSpend = ent.MinSpend,
                        

                        // Per-Person
                        PerAdultPercentage_Amount = ent.PerAdultPercentage_Amount,
                        PerAdultMaxDiscount = ent.PerAdultMaxDiscount,
                        PerAdultMinSpend = ent.PerAdultMinSpend,

                        PerChildPercentage_Amount = ent.PerChildPercentage_Amount,
                        PerChildMaxDiscount = ent.PerChildMaxDiscount,
                        PerChildMinSpend = ent.PerChildMinSpend,

                        // have to remove
                        Value = 0,
                        ModuleDetailIds = "",
                        MaxSpend = 0,

                        // Dates
                        AvailableFrom = ent.AvailableFrom,
                        ExpiryDate = ent.ExpiryDate,

                        // Mapping Fields
                        CategoryId = ent.CategoryId,
                        Module = ent.Module,
                        HolidayIds = ent.HolidayIds,
                        ActivityIds = ent.ActivityIds,
                        StaycationIds = ent.StaycationIds,
                        VisaIds = ent.VisaIds,
                        HotelIds = ent.HotelIds,
                        UserIds = ent.UserIds,

                        // Images
                        ImagePath = ent.ImagePath,
                        BannerImagePath = ent.BannerImagePath,
                        MobileImagePath = ent.MobileImagePath,
                        MobileBannerImagePath = ent.MobileBannerImagePath,

                        // UI
                        Offer_Heading = ent.Offer_Heading,
                        Offer_Description = ent.Offer_Description,
                        Offer_Button_URL = ent.Offer_Button_URL,

                        // Flags
                        IsActive = ent.IsActive,
                        ApplicableOn = ent.ApplicableOn,
                        ShowTimer = ent.ShowTimer,
                        Hidden = ent.Hidden,
                        IsAutoApply = ent.IsAutoApply,
                        IsSpecialCoupon = ent.IsSpecialCoupon,

                        // Others
                        CountryEnum = ent.CountryEnum,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now
                    };

                    _CouponDbcontext.Coupon.Add(newCoupon);
                    _CouponDbcontext.SaveChanges();
                    response.Status = StatusEnums.success.ToString();
                    response.Message = "Coupon created successfully.";

                    response.Data = newCoupon.Id;
                }
                else // UPDATE
                {
                    var existing = _CouponDbcontext.Coupon.FirstOrDefault(x => x.Id == ent.Id);

                    if (existing == null)
                    {
                        response.Status = StatusEnums.error.ToString();
                        response.Message = "Coupon not found.";
                        return response;
                    }

                    existing.Name = ent.Name;
                    existing.CouponSlug = ent.CouponSlug;
                    existing.Code = ent.Code;
                    existing.Description = ent.Description;

                    // Discount Settings
                    existing.DiscountCategory = ent.DiscountCategory;
                    existing.DiscountType = ent.DiscountType;

                    existing.Percentage = ent.Percentage;
                    existing.MaxDiscount = ent.MaxDiscount;
                    existing.MinSpend = ent.MinSpend;
                    
                    // Per Person
                    existing.PerAdultPercentage_Amount = ent.PerAdultPercentage_Amount;
                    existing.PerAdultMaxDiscount = ent.PerAdultMaxDiscount;
                    existing.PerAdultMinSpend = ent.PerAdultMinSpend;

                    existing.PerChildPercentage_Amount = ent.PerChildPercentage_Amount;
                    existing.PerChildMaxDiscount = ent.PerChildMaxDiscount;
                    existing.PerChildMinSpend = ent.PerChildMinSpend;


                    // Dates
                    existing.AvailableFrom = ent.AvailableFrom;
                    existing.ExpiryDate = ent.ExpiryDate;

                    // Mapping Fields
                    existing.CategoryId = ent.CategoryId;
                    existing.Module = ent.Module;
                    existing.HolidayIds = ent.HolidayIds;
                    existing.ActivityIds = ent.ActivityIds;
                    existing.StaycationIds = ent.StaycationIds;
                    existing.VisaIds = ent.VisaIds;
                    existing.HotelIds = ent.HotelIds;
                    existing.UserIds = ent.UserIds;

                    // Images
                    existing.ImagePath = ent.ImagePath;
                    existing.BannerImagePath = ent.BannerImagePath;
                    existing.MobileImagePath = ent.MobileImagePath;
                    existing.MobileBannerImagePath = ent.MobileBannerImagePath;

                    // UI
                    existing.Offer_Heading = ent.Offer_Heading;
                    existing.Offer_Description = ent.Offer_Description;
                    existing.Offer_Button_URL = ent.Offer_Button_URL;

                    // Flags
                    existing.IsActive = ent.IsActive;
                    existing.ApplicableOn = ent.ApplicableOn;
                    existing.ShowTimer = ent.ShowTimer;
                    existing.Hidden = ent.Hidden;
                    existing.IsAutoApply = ent.IsAutoApply;
                    existing.IsSpecialCoupon = ent.IsSpecialCoupon;

                    // Others
                    existing.CountryEnum = ent.CountryEnum;
                    existing.UpdatedBy = GetCurrentUser();
                    existing.UpdatedOn = DateTime.Now;

                    _CouponDbcontext.SaveChanges();
                    response.Status = StatusEnums.success.ToString();
                    response.Message = "Coupon updated successfully.";

                    response.Data = existing.Id;
                }
            }
            catch (Exception ex)
            {
                response.Status = StatusEnums.error.ToString();
                response.Message = ex.Message;
            }
            return response;
        }


        private string GenerateCouponSlug(string slugInput, string name, int couponId, int countryEnum)
        {
            // If slug input empty → create using name
            string baseSlug = string.IsNullOrWhiteSpace(slugInput) ? name : slugInput;

            baseSlug = ReplaceSpecialCharacters(baseSlug, '-').ToLower();

            string finalSlug = baseSlug;
            int index = 1;

            // Check duplicate slug for SAME COUNTRY only
            while (_CouponDbcontext.Coupon.Any(c =>
                c.CouponSlug == finalSlug &&
                c.Id != couponId &&
                c.CountryEnum == countryEnum))
            {
                finalSlug = $"{baseSlug}-{index}";
                index++;
            }

            return finalSlug;
        }

        private string ReplaceSpecialCharacters(string input, char replacement)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            return Regex.Replace(input, @"[^a-zA-Z0-9]+", replacement.ToString());
        }


        public CouponEnt GetCouponById(int couponId)
        {
            var data = _CouponDbcontext.Coupon.FirstOrDefault(x => x.Id == couponId);

            if (data == null)
                return new CouponEnt();

            return new CouponEnt
            {
                Id = data.Id,
                Name = data.Name,
                CouponSlug = data.CouponSlug,
                Code = data.Code,
                Description = data.Description,

                // Discount settings
                DiscountCategory = data.DiscountCategory,
                DiscountType = data.DiscountType,

                // Normal
                Percentage = data.Percentage ?? 0,
                MaxDiscount = data.MaxDiscount ?? 0,
                MinSpend = data.MinSpend ?? 0,
                MaxSpend = data.MaxSpend ?? 0,

                // Per Person
                PerAdultPercentage_Amount = data.PerAdultPercentage_Amount ?? 0,
                PerAdultMaxDiscount = data.PerAdultMaxDiscount ?? 0,
                PerAdultMinSpend = data.PerAdultMinSpend ?? 0,

                PerChildPercentage_Amount = data.PerChildPercentage_Amount ?? 0,
                PerChildMaxDiscount = data.PerChildMaxDiscount ?? 0,
                PerChildMinSpend = data.PerChildMinSpend ?? 0,

                // Other values
                Value = data.Value,
                Offer_Heading = data.Offer_Heading,
                Offer_Description = data.Offer_Description,
                Offer_Button_URL = data.Offer_Button_URL,
                ExpiryDate = data.ExpiryDate,
                AvailableFrom = data.AvailableFrom,
                CategoryId = data.CategoryId,
                Module = data.Module,
                HolidayIds = data.HolidayIds,
                ActivityIds = data.ActivityIds,
                StaycationIds = data.StaycationIds,
                VisaIds = data.VisaIds,
                HotelIds = data.HotelIds,

                ImagePath = data.ImagePath,
                BannerImagePath = data.BannerImagePath,
                MobileImagePath = data.MobileImagePath,
                MobileBannerImagePath = data.MobileBannerImagePath,
                ModuleDetailIds = data.ModuleDetailIds,
                UserIds = data.UserIds,

                CountryEnum = data.CountryEnum,
                ApplicableOn = data.ApplicableOn,
                ShowTimer = data.ShowTimer,
                Hidden = data.Hidden,
                IsAutoApply = data.IsAutoApply,
                IsSpecialCoupon = data.IsSpecialCoupon,
                IsActive=data.IsActive ?? 0
            };
        }
        public CouponImgEnt GetCouponImageById(int couponId)
        {
            var data = _CouponDbcontext.Coupon.FirstOrDefault(x => x.Id == couponId);

            if (data == null)
                return new CouponImgEnt();

            return new CouponImgEnt
            {
                ImagePath = data.ImagePath ?? "",
                BannerImagePath = data.BannerImagePath ?? "",
                MobileImagePath = data.MobileImagePath ?? "",
                MobileBannerImagePath = data.MobileBannerImagePath ?? "",
            };
        }

        public (List<CouponListItem> CouponList, int TotalPage, int TotalCoupon) GetCouponList(SCouponList data)
        {
            var today = DateTime.Today;
            var query = _CouponDbcontext.Coupon.AsNoTracking().Where(x => true);

            if (!string.IsNullOrWhiteSpace(data.SearchText))
            {
                string search = data.SearchText.Trim().ToLower();
                query = query.Where(x =>
                    (x.Name ?? "").ToLower().Contains(search) ||
                    (x.CouponSlug ?? "").ToLower() == search);
            }
            if (data.CountryOrigin > 0)
            {
                query = query.Where(x => x.CountryEnum == data.CountryOrigin);
            }

            var result = query.ToList();

            if (data.CategoriesType > 0)
            {
                result = result.Where(x =>
                    !string.IsNullOrWhiteSpace(x.CategoryId) &&
                    x.CategoryId.Split(',').Select(int.Parse).Contains(data.CategoriesType)
                ).ToList();
            }

            if (data.ModuleType > 0)
            {
                result = result.Where(x =>
                    !string.IsNullOrWhiteSpace(x.Module) &&
                    x.Module.Split(',').Select(int.Parse).Contains(data.ModuleType)
                ).ToList();
            }

            var coupons = result.Select(c =>
            {
                int isExpire = 0;
                if (c.ExpiryDate.HasValue)
                {
                    var expiry = c.ExpiryDate.Value.Date;

                    if (expiry < today) isExpire = 1;                         // Expired
                    else if (expiry <= today.AddDays(30)) isExpire = 2;       // Within 30 days
                }

                string country = c.CountryEnum == 1 ? "India" :
                                 c.CountryEnum == 2 ? "UAE" : "Other";

                return new CouponListItem
                {
                    CouponId = c.Id,
                    CouponName = c.Name ?? "",
                    CountryOrigin = country,
                    DiscountCategory = c.DiscountCategory,
                    ModuleType = string.Join(", ",
                        (c.Module ?? "")
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(id =>
                        {
                            if (int.TryParse(id, out int moduleId) &&
                                Enum.IsDefined(typeof(CouponsModuls), moduleId))
                            {
                                return Enum.GetName(typeof(CouponsModuls), moduleId);
                            }
                            return null;
                        })
                        .Where(name => !string.IsNullOrWhiteSpace(name))
                    ),
                    ExpiryDate = c.ExpiryDate.HasValue? c.ExpiryDate.Value.ToString("dd-MMM-yyyy") : "",
                    Status = c.IsActive == 1 ? "Active" : "Inactive",
                    CouponSlug=c.CouponSlug ?? "",
                    IsExpire = isExpire
                };

            }).ToList();

            if (data.CouponStatus == 1)        // Active
                coupons = coupons.Where(x => x.Status == "Active").ToList();
            else if (data.CouponStatus == 2)   // Inactive
                coupons = coupons.Where(x => x.Status == "Inactive").ToList();

            if (data.CouponFilter == 1)        // Expired
                coupons = coupons.Where(x => x.IsExpire == 1).ToList();
            else if (data.CouponFilter == 2)   // Expire within 30 days
                coupons = coupons.Where(x => x.IsExpire == 2).ToList();

            int totalCoupons = coupons.Count;
            int totalPages = (int)Math.Ceiling(totalCoupons / (double)data.PageSize);

            coupons = coupons
                .OrderByDescending(x => x.CouponId)
                .Skip((data.PageId - 1) * data.PageSize)
                .Take(data.PageSize)
                .ToList();

            return (coupons, totalPages, totalCoupons);
        }


        public ResponseModel UpdateCouponStatus(int couponId, int newStatus)
        {
            ResponseModel response = new();

            try
            {
                var coupon = _CouponDbcontext.Coupon.FirstOrDefault(x => x.Id == couponId);
                if (coupon == null)
                {
                    response.Status = StatusEnums.error.ToString();
                    response.Message = "Coupon not found.";
                    return response;
                }

                coupon.IsActive = newStatus;
                coupon.UpdatedBy = GetCurrentUser();
                coupon.UpdatedOn = DateTime.Now;

                _CouponDbcontext.SaveChanges();

                response.Status = StatusEnums.success.ToString();
                response.Message = $"Coupon {(newStatus == 1 ? "Activated" : "Deactivated")} successfully.";
            }
            catch (Exception ex)
            {
                response.Status = StatusEnums.error.ToString();
                response.Message = ex.Message;
            }

            return response;
        }

        public List<CategoryEnt> GetCategoryById(int CategoryId = 0)
        {
            if (CategoryId == 0)
            {
                return [.. _CouponDbcontext.Category
                       .Select(x => new CategoryEnt
                       {
                           Id = x.Id,
                           Name = x.Name,
                           IsActive = x.IsActive
                       })];
            }
            else
            {
                var data = _CouponDbcontext.Category.FirstOrDefault(x => x.Id == CategoryId);

                if (data == null)
                {
                    return [];
                }

                return
                [
                    new CategoryEnt
                    {
                        Id = data.Id,
                        Name = data.Name,
                        IsActive = data.IsActive
                    }
                ];
            }
        }

        public ResponseModel SaveCategory(CategoryEnt ent)
        {
            var response = new ResponseModel();
            try
            {
                if (string.IsNullOrWhiteSpace(ent.Name))
                {
                    response.Status = StatusEnums.error.ToString();
                    response.Message = "Category name cannot be empty.";
                    return response;
                }

                if (ent.Id == 0)
                {
                    var newCategory = new Category
                    {
                        Name = ent.Name.Trim(),
                        IsActive = ent.IsActive,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now
                    };
                    _CouponDbcontext.Category.Add(newCategory);
                    _CouponDbcontext.SaveChanges();

                    ent.Id = newCategory.Id;
                    response.Message = "Category created successfully.";
                }
                else
                {
                    var existing = _CouponDbcontext.Category.FirstOrDefault(x => x.Id == ent.Id);
                    if (existing == null)
                    {
                        response.Status = StatusEnums.error.ToString();
                        response.Message = "Category not found.";
                        return response;
                    }

                    existing.Name = ent.Name.Trim();
                    existing.IsActive = ent.IsActive;
                    existing.UpdatedBy = GetCurrentUser();
                    existing.UpdatedOn = DateTime.Now;
                    _CouponDbcontext.SaveChanges();

                    response.Message = "Category updated successfully.";
                }

                response.Status = StatusEnums.success.ToString();
                response.Data = ent.Id;
            }
            catch (Exception ex)
            {
                response.Status = StatusEnums.error.ToString();
                response.Message = ex.Message;
            }

            return response;
        }

        public List<CouponDetailEnt> GetCouponDescriptionByCouponId(int couponId)
        {
            var list = _CouponDbcontext.CouponDetail
                .Where(c => c.CouponId == couponId && c.StatusFlag)
                .Select(c => new CouponDetailEnt
                {
                    Id = c.Id,
                    CouponId = couponId,
                    FieldName = c.FieldName ?? "",
                    FieldValue = c.FieldValue ?? ""
                })
                .ToList();

            // If no records found → return 1 default empty row
            if (list == null || list.Count == 0)
            {
                list = new List<CouponDetailEnt>()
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

            return list;
        }

        public ResponseModel SaveCouponDescription(CouponDescriptionSaveModel model)
        {
            ResponseModel response = new ResponseModel();

            try
            {
                int couponId = model.CouponId;
                var existing = _CouponDbcontext.CouponDetail
                    .Where(x => x.CouponId == couponId && x.StatusFlag).ToList();

                foreach (var old in existing)
                {
                    if (!model.Data.Any(x => x.Id == old.Id))
                    {
                        old.StatusFlag = false;
                        old.UpdatedOn = DateTime.Now;
                        old.UpdatedBy = GetCurrentUser();
                        _CouponDbcontext.CouponDetail.Update(old);
                    }
                }

                _CouponDbcontext.SaveChanges();

                
                foreach (var item in model.Data)
                {
                    var exist = existing.FirstOrDefault(x => x.Id == item.Id && x.StatusFlag);

                    if (exist != null)
                    {
                        exist.FieldName = item.FieldName;
                        exist.FieldValue = item.FieldValue;
                        exist.UpdatedOn = DateTime.Now;
                        exist.UpdatedBy = GetCurrentUser();

                        _CouponDbcontext.CouponDetail.Update(exist);
                    }
                    else
                    {
                        var entity = new CouponDetail
                        {
                            CouponId = couponId,
                            FieldName = item.FieldName,
                            FieldValue = item.FieldValue,
                            StatusFlag = true,
                            CreatedBy = GetCurrentUser(),
                            CreatedOn = DateTime.Now
                        };

                        _CouponDbcontext.CouponDetail.Add(entity);
                    }
                }

                _CouponDbcontext.SaveChanges();

                response.Status = StatusEnums.success.ToString();
                response.Message = "Coupon description updated successfully.";
            }
            catch (Exception ex)
            {
                response.Status = StatusEnums.error.ToString();
                response.Message = ex.Message;
            }

            return response;
        }

        public int GetCurrentUser()
        {
            var employeeIdStr = _contextAccessor?.HttpContext?.Session.GetString("EmployeeId");

            if (int.TryParse(employeeIdStr, out int userId))
            {
                return userId;
            }
            return 0;
        }

        public async Task<List<SelectListItem>> GetUserListAsync()
        {
            var users = await _commonContext.AccountMaster
                .AsNoTracking()
                .Where(y => y.IsActive)
                .OrderBy(y => y.UserId)
                .Select(y => new SelectListItem
                {
                    Value = y.UserId.ToString(),
                    Text = $"Name: {(string.IsNullOrWhiteSpace(y.FirstName) ? "" : y.FirstName)} " +
                            $"{(string.IsNullOrWhiteSpace(y.LastName) ? "" : y.LastName)}, " +
                            $"EmailId: {(string.IsNullOrWhiteSpace(y.EmailId) ? "" : y.EmailId)}, " +
                            $"UserId: {y.UserId}"
                })
                .ToListAsync();

            return users;
        }
        public async Task<List<SelectListItem>> GetHolidayListAsync(int CountryEnum = 1)
        {
            bool IN = CountryEnum == 1;
            bool UAE = CountryEnum == 2;

            var data = await _Holidaycontext.Package_Details
                .AsNoTracking()
                .Where(d => d.StatusFlag && d.IsUAE == UAE && d.IsIndia == IN)
                .Select(d => new SelectListItem
                {
                   Value= d.PackageId.ToString(),
                    Text=  d.PackageName + (IN ? " (IN)" : " (UAE)")
                })
                .ToListAsync();

            return data;
        }
        public async Task<List<SelectListItem>> GetActivityListAsync()
        {
            var data = await _activityDBContext.ActivitiesDetails
                .AsNoTracking()
                .Where(d => d.StatusFlag)
                .OrderBy(d => d.ActivityName)
                .Select(d => new SelectListItem
                {
                   Value= d.ActivityId.ToString(),
                    Text=  d.ActivityName
                })
                .ToListAsync();
            return data;
        }
        public async Task<List<SelectListItem>> GetStaycationListAsync()
        {
            var data = await _staycationDBContext.Staycations
                .AsNoTracking()
                .Where(d => d.Status==true)
                .OrderBy(d => d.StaycationName)
                .Select(d => new SelectListItem
                {
                   Value= d.StaycationId.ToString(),
                    Text=  d.StaycationName
                })
                .ToListAsync();
            return data;
        }

        public async Task<List<SelectListItem>> GetVisaListAsync()
        {
            var data = await _visaDBContext.VisaDetails
                .AsNoTracking()
                .Where(d => d.StatusFlag)
                .OrderBy(d => d.VisaName)
                .Select(d => new SelectListItem
                {
                   Value= d.VisaId.ToString(),
                    Text=  d.VisaName
                })
                .ToListAsync();
            return data;
        }

        public StatementDetailDTO GetStatementDetail()
        {
            var data = _CouponDbcontext.StatementDetail
                .Where(s=> s.IsActive)
                .Select(c => new StatementDetailDTO
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description
                })
                .FirstOrDefault();
            return data ?? new StatementDetailDTO();
        }

        public ResponseModel SaveCouponStatement(StatementDetailDTO ent)
        {
            ResponseModel response = new ResponseModel();

            try
            {
                // Deactivate all existing active records
                var activeRecords = _CouponDbcontext.StatementDetail
                    .Where(s => s.IsActive)
                    .ToList();

                foreach (var s in activeRecords)
                {
                    s.IsActive = false;
                    s.UpdatedBy = GetCurrentUser();
                    s.UpdatedOn = DateTime.Now;
                }
                _CouponDbcontext.SaveChanges();

                // Insert new record
                var newEntity = new StatementDetail
                {
                    Title = ent.Title,
                    Description = ent.Description,
                    IsActive = true,
                    CreatedBy = GetCurrentUser(),
                    CreatedOn = DateTime.Now
                };

                _CouponDbcontext.StatementDetail.Add(newEntity);
                _CouponDbcontext.SaveChanges();

                response.Status = StatusEnums.success.ToString();
                response.Message = "Statement saved successfully.";
                response.Data = newEntity.Id;
            }
            catch (Exception ex)
            {
                response.Status = StatusEnums.error.ToString();
                response.Message = ex.Message;
            }

            return response;
        }


    }
}
