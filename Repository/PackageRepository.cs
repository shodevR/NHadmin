using Microsoft.AspNetCore.DataProtection.AuthenticatedEncryption.ConfigurationModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using NHBackendMigration.ViewModel;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Data.Common;
using NHBackendMigration.Models;
using NHBackendMigration.Interface;
using Azure;
using System.Data;
using NHBackendMigration.Constant;
using Microsoft.EntityFrameworkCore;
using NuGet.Packaging.Core;
using System.Text.RegularExpressions;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Blobs;
using Mono.TextTemplating;
using NuGet.Configuration;
using NuGet.Protocol.Core.Types;
using NHBackendMigration.Services;
using NHBackendMigration.Migrations;
using NHBackendAPIMigration.Services;
using DocumentFormat.OpenXml.Bibliography;
using System.ComponentModel;
using System.IO.Packaging;
using System.Linq;
using static NHBackendMigration.Models.VisaService;

namespace NHBackendMigration.Repository
{
    public class PackageRepository : IPackageRepository
    {
        private readonly string _connectionString;
        private readonly string _containerName = "adminpanel";
        private readonly string _folderName = "nhmigration";
        private readonly string _folderName2 = "nhmigration/Package/packageTypeIcon";
        private readonly HolidayDbContext _Dbcontext;
        private readonly CommonDbContext _context;
        public readonly IConfiguration _configuration;
        public readonly IHttpContextAccessor _contextAccessor;
        public string Commondbname = "";
        private readonly string baseUrl = "https://blueberry.azureedge.net/";
        private readonly ImageUploadService _imageUploadService;
        public PackageRepository(HolidayDbContext context, CommonDbContext commonDb, IConfiguration configuration, IHttpContextAccessor contextAccessor, ImageUploadService imageUploadService)
        {
            _Dbcontext = context;
            _context = commonDb;
            _configuration = configuration;
            _contextAccessor = contextAccessor;
            _connectionString = configuration.GetValue<string>("AzureStorage:ConnectionString");
            Commondbname = _configuration.GetValue<string>("NHCommonDbName");
            _imageUploadService = imageUploadService;
        }
        public int GetCurrentUserId()
        {
            return Convert.ToInt32(_contextAccessor?.HttpContext?.Session.GetString("EmployeeId"));
        }
        public static string GenerateSlug(string packageType)
        {
            if (string.IsNullOrWhiteSpace(packageType))
                return string.Empty;

            // Convert to lowercase
            string slug = packageType.ToLower();

            // Replace special characters with '-'
            slug = Regex.Replace(slug, @"[^a-z0-9\s-]", "");

            // Replace spaces and multiple hyphens with a single '-'
            slug = Regex.Replace(slug, @"\s+", "-").Trim('-');

            return slug;
        }

        public List<PackageStatesEnt> GetAllStates(int CountryId)
        {
            return _Dbcontext.Package_States
            .Where(c => c.StatusFlag == true && c.CountryId == CountryId)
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
        }
        public List<CountryMasterEnt> GetCountry()
        {
            return _context.TP_CountryMaster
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
        }
        public List<object> GetCitiesByCountryAndState(int countryId, int stateId = 0)
        {
            return _Dbcontext.Package_CityMaster
                .Where(c => c.CountryId == countryId
                    && (stateId == 0 || c.StateId == stateId)
                    && c.StatusFlag == true)
                .Select(c => new
                {
                    CityId = c.CityId,
                    CityName = c.CityName,
                    Slug = c.Slug,
                    Type = c.Type,
                    StateId = c.StateId,
                    CountryId = c.CountryId,
                    SlugPackage = c.SlugPackage,
                    ImageURL = c.ImageURL,
                    Alttag = c.Alttag,
                })
                .ToList<object>();
        }

        public ResponseModel GetPackageTypes()
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                var packageTypes = _Dbcontext.Package_Type
               .Where(p => p.StatusFlag == true)
               .Select(c => new Package_Type
               {
                   PackageTypeId = c.PackageTypeId,
                   PackageTypeName = c.PackageTypeName,
                   Icon = baseUrl + c.Icon,
                   Slug = c.Slug
               })
               .ToList();

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Data = packageTypes;
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;
        }
        public async Task<ResponseModel> Savepackagetype(PackageTypeEnt model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                model.Slug = GenerateSlug(model.PackageTypeName);

                // Check if PackageTypeName or Slug already exists
                bool isDuplicate = _Dbcontext.Package_Type
                    .Any(p => (p.PackageTypeName == model.PackageTypeName || p.Slug == model.Slug) && p.PackageTypeId != model.PackageTypeId);

                if (isDuplicate)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Package Type Name or Slug already exists.";
                    return responseModel;
                }
                string fileName = "";
                if (model.Icon != null)
                {
                    IFormFile File = model.Icon;

                    if (File != null && File.Length > 0)
                    {


                        string extension = Path.GetExtension(File.FileName);
                        fileName = $"{_folderName2}/packagetypeIcon_{Guid.NewGuid()}{extension}";
                        using var stream = File.OpenReadStream();
                        string filePath = await _imageUploadService.UploadFileAsync(stream, fileName, File.ContentType);

                    }






                }
                if (model.PackageTypeId == 0) // Add Mode
                {
                    var newPackageType = new Package_Type
                    {
                        PackageTypeName = model.PackageTypeName,
                        Slug = model.Slug,
                        Icon = fileName,
                        StatusFlag = true,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now
                    };
                    _Dbcontext.Package_Type.Add(newPackageType);
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Package Type Added successfully";
                }
                else // Edit Mode
                {
                    var existingPackageType = _Dbcontext.Package_Type.FirstOrDefault(p => p.PackageTypeId == model.PackageTypeId);
                    if (existingPackageType == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Package type not found";
                        return responseModel;
                    }

                    existingPackageType.PackageTypeName = model.PackageTypeName;
                    existingPackageType.Slug = model.Slug;
                    existingPackageType.UpdatedBy = GetCurrentUser();
                    existingPackageType.UpdatedOn = DateTime.Now;
                    if (model.Icon != null) existingPackageType.Icon = fileName;
                    _Dbcontext.Package_Type.Update(existingPackageType);
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Package Type Updated successfully";
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;
        }

        public Package_Type GetPackageTypeById(int id)
        {
            var packageType = _Dbcontext.Package_Type
              .Where(p => p.PackageTypeId == id)
              .Select(c => new Package_Type
              {
                  PackageTypeId = c.PackageTypeId,
                  PackageTypeName = c.PackageTypeName,
                  Icon = baseUrl + c.Icon
              })
              .FirstOrDefault();
            return packageType;
        }

        public ResponseModel GetCancellationPolicy()
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                var packageTypes = _Dbcontext.Package_Cancellation
               .Where(p => p.StatusFlag == true)
               .Select(c => new PackageCancellationEnt
               {
                   CancellationId = c.CancellationId,
                   CancellationName = c.CancellationName
               })
               .ToList();

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Data = packageTypes;
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;
        }

        public ResponseModel SaveCancellationPolicy(PackageCancellationEnt model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                // Check if CancellationName already exists in Package_Cancellation table
                bool isDuplicate = _Dbcontext.Package_Cancellation
                    .Any(p => p.CancellationName == model.CancellationName && p.CancellationId != model.CancellationId);

                if (isDuplicate)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Package Cancellation already exists.";
                    return responseModel;
                }

                if (model.CancellationId == 0) // Add Mode
                {
                    var newCancellation = new Package_Cancellation
                    {
                        CancellationName = model.CancellationName,
                        StatusFlag = true,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now
                    };
                    _Dbcontext.Package_Cancellation.Add(newCancellation);
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Package Cancellation added successfully.";
                }
                else // Edit Mode
                {
                    var existingCancellation = _Dbcontext.Package_Cancellation.FirstOrDefault(p => p.CancellationId == model.CancellationId);
                    if (existingCancellation == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Package Cancellation not found.";
                        return responseModel;
                    }

                    existingCancellation.CancellationName = model.CancellationName;
                    existingCancellation.CreatedBy = GetCurrentUser();
                    existingCancellation.CreatedOn = DateTime.Now;
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Package Cancellation updated successfully.";
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;
        }

        public PackageCancellationEnt GetCancellationPolicyById(int id)
        {
            var PackageCancellationEnt = _Dbcontext.Package_Cancellation
              .Where(p => p.CancellationId == id)
              .Select(c => new PackageCancellationEnt
              {
                  CancellationId = c.CancellationId,
                  CancellationName = c.CancellationName
              })
              .FirstOrDefault();
            return PackageCancellationEnt;
        }

        public async Task<PackageDetailEnt?> GetPackageDetailByIdAsync(int packageId)
        {
            return await _Dbcontext.Package_Details
                .Where(p => p.PackageId == packageId)
                .Select(p => new PackageDetailEnt
                {
                    PackageId = p.PackageId,
                    PackageName = p.PackageName,
                    Slug = p.Slug,
                    //TypeId = p.TypeId,
                    TypeIdList = p.TypeIdList,
                    CancellationPolicyId = p.CancellationPolicyId,
                    IsDynamicPackage = p.IsDynamicPackage,
                    Nights = p.Nights,
                    IsFlightIncluded = p.IsFlightIncluded,
                    IsHotelIncluded = p.IsHotelIncluded,
                    IsTransferIncluded = p.IsTransferIncluded,
                    IsMealsIncluded = p.IsMealsIncluded,
                    IsActivityIncluded = p.IsActivityIncluded,
                    IsVisaIncluded = p.IsVisaIncluded,
                    ShortDescription = p.ShortDescription,
                    Tnc = p.Tnc,
                    CancellationPolicy = p.CancellationPolicy,
                    Notes = p.Notes,
                    ConfirmationPolicy = p.ConfirmationPolicy,
                    InclusionPdf = p.InclusionPdf,
                    StatusFlag = p.StatusFlag,
                    IsSoldOut = p.IsSoldOut,
                    CutPrice = p.CutPrice,
                    IsCountdownShow = p.IsCountdownShow,
                    CountdownDate = p.CountdownDate,
                    TagOnThumbnail = p.TagOnThumbnail,
                    Tag2 = p.Tag2,
                    AvailableMonths = p.AvailableMonths,
                    CountryEnum = p.IsUAE == true ? "2" : "1",
                    FeatureIds = p.FeatureIds,
                    CouponTag = p.CouponTag,
                    SeatsLeftTag = p.SeatsLeftTag,
                    DiscountTag = p.DiscountTag,
                    GrandTotalTag = p.GrandTotalTag,
                    SmartExperience = p.SmartExperience,
                    SmartInterest = p.SmartInterest,
                    SmartTripType = p.SmartTripType,
                    CountdownTag=p.CountdownTag
                })
                .FirstOrDefaultAsync(); // Use async version
        }

        private string CreateHolidayURLSlug(string productName)
        {

            if (string.IsNullOrWhiteSpace(productName))
                return string.Empty;

            // Replace special characters with '-'
            string urlSlug = ReplaceSpecialCharacters(productName, '-');
            urlSlug = urlSlug.ToLower();

            string generatedUrlSlug = urlSlug;
            int index = 1;

            // Check if slug exists in the database and append an index if needed
            while (_Dbcontext.Package_Details.Any(p => p.Slug == urlSlug))
            {
                urlSlug = $"{generatedUrlSlug}-{index}";
                index++;
            }

            return urlSlug;

        }

        // Method to replace special characters
        private string ReplaceSpecialCharacters(string input, char replacement)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            // Replace any non-alphanumeric characters with the specified replacement character
            return Regex.Replace(input, @"[^a-zA-Z0-9]+", replacement.ToString());
        }

        public ResponseModel CreateOrUpdatePackage(PackageDetailEnt package)
        {
            ResponseModel res = new ResponseModel();
            try
            {
                // Check if the provided slug already exists for a different package
                bool isIndia = package.CountryEnum == "1";
                bool isUAE = package.CountryEnum == "2";

                var existingSlug = _Dbcontext.Package_Details.FirstOrDefault(p =>
                    p.Slug == package.Slug && p.PackageId != package.PackageId && ((isIndia && p.IsIndia) || (isUAE && p.IsUAE))
                );

                //var existingSlug = _Dbcontext.Package_Details.FirstOrDefault(p => p.Slug == package.Slug && p.PackageId != package.PackageId);
                if (existingSlug != null)
                {
                    res.Status = StatusEnums.error.ToString();
                    res.Message = "Slug already exists for another package.";
                    return res;
                }
                if (!package.IsCountdownShow)
                {
                    package.CountdownDate = null;
                }

                if (package.PackageId == 0) // New package
                {
                    Package_Details data = new Package_Details
                    {
                        PackageName = package.PackageName,
                        ShortDescription = package.ShortDescription,
                        IsFlightIncluded = package.IsFlightIncluded,
                        IsHotelIncluded = package.IsHotelIncluded,
                        IsMealsIncluded = package.IsMealsIncluded,
                        IsTransferIncluded = package.IsTransferIncluded,
                        IsActivityIncluded = package.IsActivityIncluded,
                        IsVisaIncluded = package.IsVisaIncluded,
                        IsSoldOut = package.IsSoldOut,
                        IsDynamicPackage = package.IsDynamicPackage,
                        IsCountdownShow = package.IsCountdownShow,
                        CountdownDate = package.CountdownDate,
                        Nights = package.Nights,
                        CutPrice = package.CutPrice,
                        TagOnThumbnail = package.TagOnThumbnail,
                        Tag2 = package.Tag2,
                        //TypeId = package.TypeId,
                        TypeIdList = package.TypeIdList,
                        CancellationPolicyId = package.CancellationPolicyId,
                        Tnc = package.Tnc,
                        CancellationPolicy = package.CancellationPolicy,
                        Notes = package.Notes,
                        ConfirmationPolicy = package.ConfirmationPolicy,
                        InclusionPdf = package.InclusionPdf,
                        Slug = string.IsNullOrWhiteSpace(package.Slug) ? CreateHolidayURLSlug(package.PackageName) : package.Slug, // Generate slug only if empty
                        StatusFlag = true,
                        AvailableMonths = package.AvailableMonths,
                        IsIndia = (package.CountryEnum == "1") ? true : false,
                        IsUAE = (package.CountryEnum == "2") ? true : false,
                        FeatureIds = package.FeatureIds,
                        GrandTotalTag = package.GrandTotalTag,
                        DiscountTag = package.DiscountTag,
                        CouponTag = package.CouponTag,
                        SeatsLeftTag = package.SeatsLeftTag,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now,
                        SmartExperience = package.SmartExperience,
                        SmartInterest = package.SmartInterest,
                        SmartTripType = package.SmartTripType,
                        CountdownTag = package.CountdownTag
                    };

                    _Dbcontext.Package_Details.Add(data);
                    _Dbcontext.SaveChanges();

                    res.Status = StatusEnums.success.ToString();
                    res.Data = new { PackageId = data.PackageId };
                    res.Message = "Package added successfully.";
                }
                else // Update existing package
                {
                    var existingPackage = _Dbcontext.Package_Details.FirstOrDefault(p => p.PackageId == package.PackageId);
                    if (existingPackage != null)
                    {
                        existingPackage.PackageName = package.PackageName;
                        existingPackage.ShortDescription = package.ShortDescription;
                        existingPackage.IsFlightIncluded = package.IsFlightIncluded;
                        existingPackage.IsHotelIncluded = package.IsHotelIncluded;
                        existingPackage.IsMealsIncluded = package.IsMealsIncluded;
                        existingPackage.IsTransferIncluded = package.IsTransferIncluded;
                        existingPackage.IsActivityIncluded = package.IsActivityIncluded;
                        existingPackage.IsVisaIncluded = package.IsVisaIncluded;
                        existingPackage.IsSoldOut = package.IsSoldOut;
                        existingPackage.IsDynamicPackage = package.IsDynamicPackage;
                        existingPackage.Nights = package.Nights;
                        existingPackage.CutPrice = package.CutPrice;
                        existingPackage.TagOnThumbnail = package.TagOnThumbnail;
                        existingPackage.Tag2 = package.Tag2;
                        //existingPackage.TypeId = package.TypeId;
                        existingPackage.TypeIdList = package.TypeIdList;
                        existingPackage.IsCountdownShow = package.IsCountdownShow;
                        existingPackage.CountdownDate = package.CountdownDate;
                        existingPackage.CancellationPolicyId = package.CancellationPolicyId;
                        existingPackage.Tnc = package.Tnc;
                        existingPackage.CancellationPolicy = package.CancellationPolicy;
                        existingPackage.Notes = package.Notes;
                        existingPackage.ConfirmationPolicy = package.ConfirmationPolicy;
                        existingPackage.InclusionPdf = package.InclusionPdf;
                        existingPackage.AvailableMonths = package.AvailableMonths;
                        existingPackage.Slug = string.IsNullOrWhiteSpace(package.Slug) ? CreateHolidayURLSlug(package.PackageName) : package.Slug; // Generate slug only if empty
                        existingPackage.IsIndia = (package.CountryEnum == "1") ? true : false;
                        existingPackage.IsUAE = (package.CountryEnum == "2") ? true : false;
                        existingPackage.FeatureIds = package.FeatureIds;
                        existingPackage.GrandTotalTag = package.GrandTotalTag;
                        existingPackage.DiscountTag = package.DiscountTag;
                        existingPackage.CouponTag = package.CouponTag;
                        existingPackage.SeatsLeftTag = package.SeatsLeftTag;
                        existingPackage.UpdatedBy = GetCurrentUser();
                        existingPackage.UpdatedOn = DateTime.Now;
                        existingPackage.SmartExperience = package.SmartExperience;
                        existingPackage.SmartInterest = package.SmartInterest;
                        existingPackage.SmartTripType = package.SmartTripType;
                        existingPackage.CountdownTag = package.CountdownTag;
                        _Dbcontext.SaveChanges();

                        res.Status = StatusEnums.success.ToString();
                        res.Data = new { PackageId = package.PackageId };
                        res.Message = "Package updated successfully.";
                    }
                    else
                    {
                        res.Status = StatusEnums.error.ToString();
                        res.Message = "Package not found.";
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

        public PackageDescriptionEnt GetPackageDescription(int packageId)
        {
            try
            {
                PackageDescriptionEnt package = new PackageDescriptionEnt();

                var pa = _Dbcontext.Package_Description
                    .Where(d => d.PackageId == packageId && d.StatusFlag == true)
                    .Select(p => new PackageCustomDescription
                    {
                        DescriptionId = p.DescriptionId,
                        DescriptionName = p.DescriptionName,
                        Description = p.Description
                    })
                    .ToList();

                package.PackageId = packageId;
                package.data = pa;

                return package;
            }
            catch (Exception ex)
            {
                // Log the exception (replace with your logging mechanism)
                //Console.WriteLine($"Error in GetPackageDescription: {ex.Message}");

                // Return an empty object to avoid null reference exceptions
                return new PackageDescriptionEnt
                {
                    PackageId = packageId,
                    data = new List<PackageCustomDescription>()
                };
            }
        }

        public ResponseModel AddDescription(PackageDescriptionEnt packageDescriptionEnt)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {

                var existingDescriptions = _Dbcontext.Package_Description
                    .Where(d => d.PackageId == packageDescriptionEnt.PackageId && d.StatusFlag == true)
                    .ToList();

                foreach (var desc in existingDescriptions)
                {
                    if (!packageDescriptionEnt.data.Any(d => d.DescriptionId == desc.DescriptionId))
                    {
                        desc.StatusFlag = false;
                    }
                }

                // Step 2: Merge (Insert/Update) descriptions
                foreach (var newDesc in packageDescriptionEnt.data)
                {
                    var existingDesc = existingDescriptions.FirstOrDefault(d => d.DescriptionId == newDesc.DescriptionId);
                    if (existingDesc != null)
                    {
                        // Update existing record
                        existingDesc.Description = newDesc.Description;
                        existingDesc.DescriptionName = newDesc.DescriptionName;
                        existingDesc.StatusFlag = true; // Ensure it's active
                        existingDesc.UpdatedOn = DateTime.Now;
                        existingDesc.UpdatedBy = GetCurrentUser();
                        _Dbcontext.Package_Description.Update(existingDesc);
                        _Dbcontext.SaveChanges();
                        responseModel.Status = StatusEnums.success.ToString();
                        responseModel.Message = "Description Updated successfully...";
                    }
                    else
                    {
                        // Insert new record
                        Package_Description ent = new Package_Description();
                        ent.PackageId = packageDescriptionEnt.PackageId;
                        ent.Description = newDesc.Description;
                        ent.DescriptionName = newDesc.DescriptionName;
                        ent.CreatedOn = DateTime.Now;
                        ent.CreatedBy = GetCurrentUser();
                        ent.StatusFlag = true;
                        _Dbcontext.Add(ent);
                        _Dbcontext.SaveChanges();
                        responseModel.Status = StatusEnums.success.ToString();
                        responseModel.Message = "Description added successfully...";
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
        public bool DeleteDescriptionById(int id)
        {
            var description = _Dbcontext.Package_Description.FirstOrDefault(d => d.DescriptionId == id);
            if (description == null) return false;

            description.StatusFlag = false;
            description.UpdatedOn = DateTime.Now;
            description.UpdatedBy = GetCurrentUser();
            _Dbcontext.SaveChanges();
            return true;
        }
        public ResponseModel GetPackageStates(int CountryId)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                var stateMaster = _Dbcontext.Package_States
                    .Where(c => c.CountryId == CountryId)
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

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Data = stateMaster;
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }

            return responseModel;
        }


        public ResponseModel SavePackageState(PackageStatesEnt model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                model.Slug = GenerateSlug(model.Name);

                // Check if PackageStateName or Slug already exists
                bool isDuplicate = _Dbcontext.Package_States
                    .Any(p => (p.Name == model.Name || p.Slug == model.Slug) && p.Id != model.Id);

                if (isDuplicate)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Package State Name or Slug already exists.";
                    return responseModel;
                }

                if (model.Id == 0) // Add Mode
                {
                    var newPackageState = new Package_States
                    {
                        Name = model.Name,
                        Slug = model.Slug,
                        //Type = model.Type,
                        CountryId = model.CountryId,
                        StatusFlag = true,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now
                    };
                    _Dbcontext.Package_States.Add(newPackageState);
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Package State Added successfully";
                }
                else // Edit Mode
                {
                    var existingPackageState = _Dbcontext.Package_States.FirstOrDefault(p => p.Id == model.Id && p.CountryId == model.CountryId);
                    if (existingPackageState == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Package State not found";
                        return responseModel;
                    }

                    existingPackageState.Name = model.Name;
                    existingPackageState.Slug = model.Slug;
                    //existingPackageState.Type = model.Type;
                    existingPackageState.CountryId = model.CountryId;
                    existingPackageState.UpdatedBy = GetCurrentUser();
                    existingPackageState.UpdatedOn = DateTime.Now;

                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Package State Updated successfully";
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;
        }

        public async Task<PackageStatesEnt?> GetPackageStateByIdAsync(int Id)
        {
            return await _Dbcontext.Package_States
                .Where(d => d.Id == Id)
                .Select(p => new PackageStatesEnt
                {
                    Id = p.Id,
                    Name = p.Name,
                    Slug = p.Slug,
                    //Type = p.Type,
                    CountryId = p.CountryId,
                    StatusFlag = p.StatusFlag,
                })
                .FirstOrDefaultAsync();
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

        public ResponseModel SavePackageCityMaster(PackageCityMasterEnt model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                model.CityName = model.CityName?.Trim();
                model.SlugPackage = model.SlugPackage;
                model.ImageURL = model.ImageURL;
                model.Alttag = model.Alttag;
                model.Slug = GenerateSlug(model.CityName).ToLower().Trim();
                model.Type = ToTitleCase(model.Type);

                // Check if PackageCityName or Slug already exists (Case-insensitive check)
                bool isDuplicate = _Dbcontext.Package_CityMaster
                    .AsNoTracking()
                    .Any(p => (p.CityName.ToLower() == model.CityName.ToLower() || p.Slug.ToLower() == model.Slug)
                        && p.CityId != model.CityId
                        && p.CountryId == model.CountryId);

                if (isDuplicate && model.Isedit == false)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Package City Name or Slug already exists.";
                    return responseModel;
                }

                if (model.CityId == 0 && model.Isedit == false)
                {
                    var newPackageCity = new Package_CityMaster
                    {
                        CityName = model.CityName,
                        Slug = model.Slug,
                        Type = model.Type,
                        CountryId = model.CountryId,
                        StateId = model.StateId,
                        SlugPackage = model.SlugPackage,
                        ImageURL = model.ImageURL,
                        Alttag = model.Alttag,
                        StatusFlag = true,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now
                    };

                    _Dbcontext.Package_CityMaster.Add(newPackageCity);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _Dbcontext.Package_CityMaster
                        .FirstOrDefault(p => p.CityId == model.CityId && p.CountryId == model.CountryId);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Package City not found";
                        return responseModel;
                    }

                    existingPackageCity.CityName = model.CityName;
                    existingPackageCity.Slug = model.Slug;
                    existingPackageCity.SlugPackage = model.SlugPackage;
                    existingPackageCity.ImageURL = model.ImageURL;
                    existingPackageCity.Alttag = model.Alttag;
                    existingPackageCity.Type = model.Type;
                    existingPackageCity.CountryId = model.CountryId;
                    existingPackageCity.StateId = model.StateId;
                    existingPackageCity.UpdatedBy = GetCurrentUser();
                    existingPackageCity.UpdatedOn = DateTime.Now;
                }

                try
                {
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.CityId == 0 ? "Package City Added successfully" : "Package City Updated successfully";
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
        public ResponseModel DeleteCityMaster(int CityId)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var cityMap = _Dbcontext.Package_CityMap
                                .Where(cm => cm.CityId == CityId && cm.StatusFlag == true).ToList();
                if (cityMap != null && cityMap.Count > 0)
                {
                    var PackageIds = "";
                    foreach (var c in cityMap)
                    {
                        if (!PackageIds.Contains(c.PackageId.ToString()))
                        {
                            PackageIds += c.PackageId + ",";
                        }
                    }
                    return new ResponseModel
                    {
                        Status = StatusEnums.error.ToString(),
                        Message = "City cannot be deleted as it is Mapped in Package City Map for Package ID(" + PackageIds.Trim(',') + "). To delete it first remove it from there!"
                    };
                }

                var city = _Dbcontext.Package_CityMaster
                    .FirstOrDefault(i => i.CityId == CityId);

                if (city == null)
                {
                    return new ResponseModel
                    {
                        Status = StatusEnums.error.ToString(),
                        Message = "Image not found!"
                    };
                }
                else
                {
                    // Mark StatusFlag as false to "soft delete" the image
                    city.StatusFlag = false;
                    city.UpdatedOn = DateTime.Now;
                    city.UpdatedBy = GetCurrentUser();
                    // Save changes to the database
                    _Dbcontext.SaveChanges();

                    return new ResponseModel
                    {
                        Status = StatusEnums.success.ToString(),
                        Message = "City deleted successfully."
                    };
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = $"Failed to perform deletion. Error: {ex.Message}";
            }

            return responseModel;
        }

        public List<PackageCityMapEnt> GetPackageCityMap(int packageId)
        {
            try
            {
                var packageCityMaps = _Dbcontext.Package_CityMap
                    .Where(pcm => pcm.PackageId == packageId && pcm.StatusFlag == true)
                    .ToList();

                if (!packageCityMaps.Any())
                {
                    return new List<PackageCityMapEnt>(); // Return empty list if no records found
                }

                var cityMasters = _Dbcontext.Package_CityMaster
                    .Where(cm => packageCityMaps.Select(p => p.CityId).Contains(cm.CityId))
                    .ToList();

                // Join data in-memory
                var result = (from pcm in packageCityMaps
                              join cm in cityMasters on pcm.CityId equals cm.CityId
                              select new PackageCityMapEnt
                              {
                                  CityName = cm.CityName,
                                  Nights = pcm.Nights,
                                  CityId = pcm.CityId,
                                  CityMapId = pcm.CityMapId,
                                  PackageId = pcm.PackageId
                              }).ToList();

                return result;
            }
            catch (Exception ex)
            {
                // Log the exception (if logging is set up)
                //Console.WriteLine($"Error in GetPackageCityMap: {ex.Message}");

                // Return empty list in case of an error
                return new List<PackageCityMapEnt>();
            }
        }

        public List<CityCountryPrefixEnt> GetCityCountryStatePrefix(string Prefix)
        {
            try
            {
                // Step 1: Fetch city and state data from _Dbcontext
                var cityStateData = (from city in _Dbcontext.Package_CityMaster
                                     join state in _Dbcontext.Package_States on city.StateId equals state.Id into stateJoin
                                     from state in stateJoin.DefaultIfEmpty() // Left Join
                                     where city.CityName.StartsWith(Prefix) && city.StatusFlag == true
                                     select new
                                     {
                                         CityId = city.CityId,
                                         CityName = city.CityName,
                                         StateId = city.StateId ?? 0,
                                         StateName = state != null ? state.Name : "",
                                         CountryId = city.CountryId
                                     }).ToList(); // Execute first query

                // Step 2: Fetch country data from _context
                var countryData = _context.TP_CountryMaster.ToList(); // Load countries separately

                // Step 3: Merge city-state data with country data in memory
                var result = cityStateData.Select(city => new CityCountryPrefixEnt
                {
                    CityId = city.CityId,
                    CityName = city.CityName,
                    StateId = city.StateId,
                    StateName = city.StateName,
                    CountryId = city.CountryId,
                    CountryName = countryData.FirstOrDefault(c => c.ID == city.CountryId)?.Name ?? "" // Match country in memory
                }).ToList();

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Database error: " + ex.Message);
                return new List<CityCountryPrefixEnt>(); // Return an empty list instead of crashing
            }
        }

        public ResponseModel SaveUpdatePackageCityMap(PackageCityMapEnt cityMapEnt)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (cityMapEnt.CityMapId == 0)
                {
                    // Insert new record
                    var newCityMap = new Package_CityMap
                    {
                        PackageId = cityMapEnt.PackageId,
                        CityId = cityMapEnt.CityId,
                        Nights = cityMapEnt.Nights,
                        StatusFlag = true,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now
                    };

                    _Dbcontext.Package_CityMap.Add(newCityMap);
                }
                else
                {
                    var existingCityMap = _Dbcontext.Package_CityMap
                        .FirstOrDefault(cm => cm.PackageId == cityMapEnt.PackageId
                                           && cm.CityMapId == cityMapEnt.CityMapId
                                           && cm.StatusFlag == true);

                    if (existingCityMap != null)
                    {
                        existingCityMap.CityId = cityMapEnt.CityId;
                        existingCityMap.Nights = cityMapEnt.Nights;
                        existingCityMap.UpdatedOn = DateTime.Now;
                        existingCityMap.UpdatedBy = GetCurrentUser();
                    }
                    else
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "City map not found.";
                        return responseModel;
                    }
                }

                _Dbcontext.SaveChanges();
                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = cityMapEnt.CityMapId == 0
                    ? "City map added successfully."
                    : "City map updated successfully.";
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "An error occurred while processing the request. " + ex.Message;
            }

            return responseModel;
        }

        public ResponseModel RemoveCityMap(PackageCityMapEnt cityMapRequest)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                var cityMap = _Dbcontext.Package_CityMap
                                 .FirstOrDefault(cm => cm.CityMapId == cityMapRequest.CityMapId && cm.PackageId == cityMapRequest.PackageId && cm.CityId == cityMapRequest.CityId && cm.StatusFlag == true);

                bool HotelmapAvailableInThis = _Dbcontext.Package_Hotels_Map
                    .Where(ph => ph.CityMapId == cityMapRequest.CityMapId
                              && ph.PackageId == cityMapRequest.PackageId)
                    .Any(ph => ph.StatusFlag);
                if (HotelmapAvailableInThis)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Hotels map found with this city so first remove Hotels then remove city.";
                    return responseModel;
                }

                if (cityMap != null)
                {
                    cityMap.StatusFlag = false;  // Soft delete
                    cityMap.UpdatedOn = DateTime.Now;
                    cityMap.UpdatedBy = GetCurrentUser();
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "City map removed successfully.";
                }
                else
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "City map not found.";
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "An error occurred while removing the city map. " + ex.Message;

            }

            return responseModel;
        }

        public List<PackageItineraryEnt> GetPackageItinerary(int packageId)
        {
            try
            {
                // Calculate total nights, ensuring null safety
                int totalNights = _Dbcontext.Package_CityMap
                                     .Where(p => p.StatusFlag == true && p.PackageId == packageId)
                                     .Sum(p => (int?)p.Nights) ?? 0;
                bool isFightIncluded = _Dbcontext.Package_Details
                                        .Where(p => p.StatusFlag == true && p.PackageId == packageId)
                                        .Select(p => p.IsFlightIncluded).FirstOrDefault();
                ;
                totalNights += 1; // Increment for total number of days

                // Generate the default list of days
                var nightsList = Enumerable.Range(1, totalNights)
                    .Select(dayNo => new PackageItineraryEnt
                    {
                        PackageId = packageId,
                        ItineraryId = 0,
                        Day = dayNo,
                        Title = string.Empty,
                        Description = string.Empty,
                        TransferTypeId = string.Empty,
                        MealsTypeId = string.Empty,
                        IsFlightIncluded = isFightIncluded,
                        FlightText = string.Empty,
                        TransferText = string.Empty,
                        HotelStayText = string.Empty,
                        ActivityText = string.Empty,
                        NoOfItineraryImages = 0,
                        NoOfItineraryActivityImages = 0
                    })
                    .ToList();

                // Fetch existing itinerary from the database
                var existingItinerary = _Dbcontext.Package_Itinerary
                    .Where(i => i.PackageId == packageId && i.StatusFlag == true)
                    .Select(i => new PackageItineraryEnt
                    {
                        PackageId = i.PackageId,
                        ItineraryId = i.ItineraryId,
                        Day = i.Day,
                        Title = i.Title ?? string.Empty,
                        Description = i.Description ?? string.Empty,
                        TransferTypeId = i.TransferTypeId ?? string.Empty,  // New Field
                        MealsTypeId = i.MealsTypeId ?? string.Empty,       // New Field
                        FlightText = i.FlightText ?? string.Empty,
                        TransferText = i.TransferText ?? string.Empty,
                        HotelStayText = i.HotelStayText ?? string.Empty,
                        ActivityText = i.ActivityText ?? string.Empty
                    })
                    .ToList();

                // Merge the default list with database data
                foreach (var night in nightsList)
                {
                    var itineraryData = existingItinerary.FirstOrDefault(i => i.Day == night.Day);
                    if (itineraryData != null)
                    {
                        night.ItineraryId = itineraryData.ItineraryId;
                        night.Title = itineraryData.Title;
                        night.Description = itineraryData.Description;
                        night.TransferTypeId = itineraryData.TransferTypeId;
                        night.MealsTypeId = itineraryData.MealsTypeId;
                        night.IsFlightIncluded = isFightIncluded;
                        night.FlightText = itineraryData.FlightText;
                        night.TransferText = itineraryData.TransferText;
                        night.HotelStayText = itineraryData.HotelStayText;
                        night.ActivityText = itineraryData.ActivityText;
                        night.NoOfItineraryImages = _Dbcontext.Package_Itinerary_Image
                                                   .Where(p => p.ItineraryId == itineraryData.ItineraryId && p.PackageId == itineraryData.PackageId && p.StatusFlag == true)
                                                   .Count();
                        night.NoOfItineraryActivityImages = _Dbcontext.Package_ItineraryActivity_Image
                                                   .Where(p => p.ItineraryId == itineraryData.ItineraryId && p.PackageId == itineraryData.PackageId && p.StatusFlag == true)
                                                   .Count();
                    }
                }

                return nightsList;
            }
            catch (Exception ex)
            {
                // Log the exception (replace with your logging mechanism)
                //Console.WriteLine($"Error in GetPackageItinerary: {ex.Message}");

                // Return an empty list to avoid failures
                return new List<PackageItineraryEnt>();
            }
        }

        public ResponseModel SavePackageItinerary(List<PackageItineraryEnt> itineraryData)
        {
            ResponseModel responseModel = new ResponseModel();

            if (itineraryData == null || !itineraryData.Any())
            {
                responseModel.Message = "No data provided.";
                return responseModel;
            }

            try
            {
                int packageId = itineraryData.First().PackageId;
                var newItineraryIds = itineraryData.Select(i => i.ItineraryId).ToHashSet(); // Use HashSet for fast lookups

                // Fetch existing itinerary for the package
                var existingItineraries = _Dbcontext.Package_Itinerary
                    .Where(i => i.PackageId == packageId && i.StatusFlag == true)
                    .ToList();

                bool isUpdated = false;
                bool isInserted = false;

                // Soft delete: Deactivate records that are NOT in the new list
                foreach (var existing in existingItineraries.Where(i => !newItineraryIds.Contains(i.ItineraryId)))
                {
                    existing.StatusFlag = false;
                    isUpdated = true;

                    // Also soft delete associated images
                    var associatedImages = _Dbcontext.Package_Itinerary_Image
                        .Where(img => img.ItineraryId == existing.ItineraryId && img.PackageId == packageId && img.StatusFlag == true)
                        .ToList();

                    foreach (var image in associatedImages)
                    {
                        image.StatusFlag = false;
                    }
                }

                foreach (var itinerary in itineraryData)
                {
                    var existingItinerary = existingItineraries.FirstOrDefault(i => i.ItineraryId == itinerary.ItineraryId && i.StatusFlag == true);

                    if (existingItinerary != null)
                    {
                        // Update existing record if changed
                        if (existingItinerary.Title != itinerary.Title ||
                            existingItinerary.Description != itinerary.Description ||
                            existingItinerary.TransferTypeId != itinerary.TransferTypeId ||
                            existingItinerary.MealsTypeId != itinerary.MealsTypeId ||
                            existingItinerary.FlightText != itinerary.FlightText ||
                            existingItinerary.TransferText != itinerary.TransferText ||
                            existingItinerary.HotelStayText != itinerary.HotelStayText ||
                            existingItinerary.ActivityText != itinerary.ActivityText
                            )
                        {
                            existingItinerary.Title = itinerary.Title;
                            existingItinerary.Description = itinerary.Description;
                            existingItinerary.TransferTypeId = itinerary.TransferTypeId;
                            existingItinerary.MealsTypeId = itinerary.MealsTypeId;
                            existingItinerary.FlightText = itinerary.FlightText;
                            existingItinerary.TransferText = itinerary.TransferText;
                            existingItinerary.HotelStayText = itinerary.HotelStayText;
                            existingItinerary.ActivityText = itinerary.ActivityText;
                            existingItinerary.UpdatedBy = GetCurrentUser();
                            existingItinerary.UpdatedOn = DateTime.Now;
                            isUpdated = true;
                        }
                    }
                    else
                    {
                        // Insert new record
                        _Dbcontext.Package_Itinerary.Add(new Package_Itinerary
                        {
                            PackageId = packageId,
                            Day = itinerary.Day,
                            Title = itinerary.Title,
                            Description = itinerary.Description,
                            TransferTypeId = itinerary.TransferTypeId,
                            MealsTypeId = itinerary.MealsTypeId,
                            StatusFlag = true,
                            FlightText = itinerary.FlightText,
                            TransferText = itinerary.TransferText,
                            HotelStayText = itinerary.HotelStayText,
                            ActivityText = itinerary.ActivityText,
                            CreatedBy = GetCurrentUser(),
                            CreatedOn = DateTime.Now
                        });
                        isInserted = true;
                    }
                }

                _Dbcontext.SaveChanges();

                // Set response message based on actions performed
                if (isUpdated && isInserted)
                {
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Updated & Added successfully.";
                }
                else if (isUpdated)
                {
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Updated successfully.";
                }
                else if (isInserted)
                {
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Added successfully.";
                }
                else
                {
                    responseModel.Message = "No changes made.";
                }
            }
            catch (Exception ex)
            {
                //Console.WriteLine($"Error in SavePackageItinerary: {ex.Message}");

                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "An error occurred while saving package itinerary. " + ex.Message;
            }

            return responseModel;
        }


        public List<PackageTransfersMapEnt> GetPackageTransfersMap(int packageId)
        {
            try
            {
                // Calculate total nights from Package_CityMap to determine total days
                int totalNights = _Dbcontext.Package_CityMap
                                     .Where(p => p.StatusFlag == true && p.PackageId == packageId)
                                     .Sum(p => (int?)p.Nights) ?? 0;

                totalNights += 1; // Increment for total number of days

                // Generate the default list of days
                var nightsList = Enumerable.Range(1, totalNights)
                    .Select(dayNo => new PackageTransfersMapEnt
                    {
                        PackageId = packageId,
                        TransfersMapId = 0,
                        Day = dayNo,
                        Title = string.Empty,
                        Description = string.Empty,
                        TransferTypeId = string.Empty
                    })
                    .ToList();

                // Fetch existing transfer data from the database
                var existingTransfers = _Dbcontext.Package_Transfers_Map
                    .Where(i => i.PackageId == packageId && i.StatusFlag == true)
                    .Select(i => new PackageTransfersMapEnt
                    {
                        PackageId = i.PackageId,
                        TransfersMapId = i.TransfersMapId,
                        Day = i.Day,
                        Title = i.Title ?? string.Empty,
                        Description = i.Description ?? string.Empty,
                        TransferTypeId = i.TransferTypeId ?? string.Empty
                    })
                    .ToList();

                // Merge the default list with database data
                foreach (var night in nightsList)
                {
                    var transferData = existingTransfers.FirstOrDefault(i => i.Day == night.Day);
                    if (transferData != null)
                    {
                        night.TransfersMapId = transferData.TransfersMapId;
                        night.Title = transferData.Title;
                        night.Description = transferData.Description;
                        night.TransferTypeId = transferData.TransferTypeId;
                    }
                }

                return nightsList;
            }
            catch (Exception ex)
            {
                // Log the exception (replace with your logging mechanism)
                // Console.WriteLine($"Error in GetPackageTransfersMap: {ex.Message}");

                // Return an empty list to avoid failures
                return new List<PackageTransfersMapEnt>();
            }
        }

        public ResponseModel SavePackageTransfersMap(List<PackageTransfersMapEnt> transfersData)
        {
            ResponseModel responseModel = new ResponseModel();

            if (transfersData == null || !transfersData.Any())
            {
                responseModel.Message = "No data provided.";
                return responseModel;
            }

            try
            {
                int packageId = transfersData.First().PackageId;
                var newTransfersIds = transfersData.Select(t => t.TransfersMapId).ToHashSet(); // Use HashSet for quick lookup

                // Fetch existing transfers for the package
                var existingTransfers = _Dbcontext.Package_Transfers_Map
                    .Where(t => t.PackageId == packageId && t.StatusFlag == true)
                    .ToList();

                bool isUpdated = false;
                bool isInserted = false;

                // Soft delete: Deactivate records that are NOT in the new list
                foreach (var existing in existingTransfers.Where(t => !newTransfersIds.Contains(t.TransfersMapId)))
                {
                    existing.StatusFlag = false;
                    isUpdated = true;
                }

                foreach (var transfer in transfersData)
                {
                    var existingTransfer = existingTransfers.FirstOrDefault(t => t.TransfersMapId == transfer.TransfersMapId && t.StatusFlag == true);

                    if (existingTransfer != null)
                    {
                        // Update existing record if changed
                        if (existingTransfer.Title != transfer.Title ||
                            existingTransfer.Description != transfer.Description ||
                            existingTransfer.TransferTypeId != transfer.TransferTypeId)
                        {
                            existingTransfer.Title = transfer.Title;
                            existingTransfer.Description = transfer.Description;
                            existingTransfer.TransferTypeId = transfer.TransferTypeId;
                            existingTransfer.UpdatedOn = DateTime.Now;
                            existingTransfer.UpdatedBy = GetCurrentUser();
                            isUpdated = true;
                        }
                    }
                    else
                    {
                        // Insert new record
                        _Dbcontext.Package_Transfers_Map.Add(new Package_Transfers_Map
                        {
                            PackageId = packageId,
                            Day = transfer.Day,
                            Title = transfer.Title,
                            Description = transfer.Description,
                            TransferTypeId = transfer.TransferTypeId,
                            StatusFlag = true,
                            CreatedBy = GetCurrentUser(),
                            CreatedOn = DateTime.Now
                        });
                        isInserted = true;
                    }
                }

                _Dbcontext.SaveChanges();

                // Set response message based on actions performed
                if (isUpdated && isInserted)
                {
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Updated & Added successfully.";
                }
                else if (isUpdated)
                {
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Updated successfully.";
                }
                else if (isInserted)
                {
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Added successfully.";
                }
                else
                {
                    responseModel.Message = "No changes made.";
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "An error occurred while saving package transfers. " + ex.Message;
            }

            return responseModel;
        }



        public ResponseModel SavePackageItineraryImage(PackageItineraryImageEnt model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                // Create a new package image entity
                Package_Itinerary_Image newImage = new Package_Itinerary_Image
                {
                    ItineraryId = model.ItineraryId,
                    PackageId = model.PackageId,
                    ImagePath = model.ImagePath,
                    StatusFlag = true,
                    AlternateText = model.AlternateText,
                    CreatedOn = DateTime.Now,
                    CreatedBy = GetCurrentUser()
                };
                _Dbcontext.Package_Itinerary_Image.Add(newImage);
                _Dbcontext.SaveChanges();

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "Image saved successfully!";
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "Failed to save image. " + ex;
            }
            return responseModel;
        }
        public ResponseModel SavePackageItineraryActivityImage(PackageItineraryActivityImageEnt model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                // Create a new package image entity
                Package_ItineraryActivity_Image newImage = new Package_ItineraryActivity_Image
                {
                    ItineraryId = model.ItineraryId,
                    PackageId = model.PackageId,
                    ImagePath = model.ImagePath,
                    StatusFlag = true,
                    AlternateText = model.AlternateText,
                    CreatedOn = DateTime.Now,
                    CreatedBy = GetCurrentUser()
                };
                _Dbcontext.Package_ItineraryActivity_Image.Add(newImage);
                _Dbcontext.SaveChanges();

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "Image saved successfully!";
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "Failed to save image. " + ex;
            }
            return responseModel;
        }

        public List<PackageItineraryImageEnt> GetPackageItineraryImages(int packageId, int itineraryId)
        {
            try
            {
                // Query the database for matching images
                var images = _Dbcontext.Package_Itinerary_Image
                                       .Where(p => p.PackageId == packageId && p.ItineraryId == itineraryId && p.StatusFlag)
                                       .Select(p => new PackageItineraryImageEnt
                                       {
                                           PackageItineraryImageId = p.PackageItineraryImageId,
                                           PackageId = p.PackageId,
                                           ItineraryId = p.ItineraryId,
                                           ImagePath = p.ImagePath,
                                           AlternateText = p.AlternateText,
                                           StatusFlag = p.StatusFlag,
                                       })
                                       .ToList();

                return images;
            }
            catch (Exception ex)
            {
                // Log the exception (optional)
                // Optionally, you can handle it more gracefully, e.g., return an empty list or a custom error response
                return new List<PackageItineraryImageEnt>();
            }
        }

        public List<PackageItineraryActivityImageEnt> GetPackageItineraryActivityImages(int packageId, int itineraryId)
        {
            try
            {
                // Query the database for matching images
                var images = _Dbcontext.Package_ItineraryActivity_Image
                                       .Where(p => p.PackageId == packageId && p.ItineraryId == itineraryId && p.StatusFlag)
                                       .Select(p => new PackageItineraryActivityImageEnt
                                       {
                                           PackageItineraryActivityImageId = p.PackageItineraryActivityImageId,
                                           PackageId = p.PackageId,
                                           ItineraryId = p.ItineraryId,
                                           ImagePath = p.ImagePath,
                                           AlternateText = p.AlternateText,
                                           StatusFlag = p.StatusFlag,
                                       })
                                       .ToList();

                return images;
            }
            catch (Exception ex)
            {
                // Log the exception (optional)
                // Optionally, you can handle it more gracefully, e.g., return an empty list or a custom error response
                return new List<PackageItineraryActivityImageEnt>();
            }
        }

        public ResponseModel UpdateItineraryImagesAlternateText(PackageItineraryImageEnt model)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var existingImage = _Dbcontext.Package_Itinerary_Image
                    .FirstOrDefault(i => i.PackageId == model.PackageId && i.StatusFlag && i.PackageItineraryImageId == model.PackageItineraryImageId && i.ItineraryId == model.ItineraryId);

                if (existingImage != null)
                {
                    existingImage.AlternateText = model.AlternateText;
                    existingImage.UpdatedBy = GetCurrentUser();
                    existingImage.UpdatedOn = DateTime.Now;
                    _Dbcontext.SaveChanges(); // Save changes only if an image is found

                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Image Alternate Text saved successfully!";
                }
                else
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Image not found!";
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Failed to save image Alternate Text. Error: " + ex.Message;
            }
            return responseModel;
        }

        public ResponseModel UpdateItineraryActivityImagesAlternateText(PackageItineraryActivityImageEnt model)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var existingImage = _Dbcontext.Package_ItineraryActivity_Image
                    .FirstOrDefault(i => i.PackageId == model.PackageId && i.StatusFlag && i.PackageItineraryActivityImageId == model.PackageItineraryActivityImageId && i.ItineraryId == model.ItineraryId);

                if (existingImage != null)
                {
                    existingImage.AlternateText = model.AlternateText;
                    existingImage.UpdatedOn = DateTime.Now;
                    existingImage.UpdatedBy = GetCurrentUser();
                    _Dbcontext.SaveChanges(); // Save changes only if an image is found

                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Image Alternate Text saved successfully!";
                }
                else
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Image not found!";
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Failed to save image Alternate Text. Error: " + ex.Message;
            }
            return responseModel;
        }

        public ResponseModel ItineraryImagesDelete(int packageItineraryImageId, int ItineraryId, int PackageId)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var image = _Dbcontext.Package_Itinerary_Image
                    .FirstOrDefault(i => i.PackageItineraryImageId == packageItineraryImageId && i.PackageId == PackageId && i.StatusFlag && i.ItineraryId == ItineraryId);

                if (image == null)
                {
                    return new ResponseModel
                    {
                        Status = StatusEnums.error.ToString(),
                        Message = "Image not found!"
                    };
                }
                else
                {
                    // Mark StatusFlag as false to "soft delete" the image
                    image.StatusFlag = false;
                    image.UpdatedOn = DateTime.Now;
                    image.UpdatedBy = GetCurrentUser();
                    // Save changes to the database
                    _Dbcontext.SaveChanges();

                    return new ResponseModel
                    {
                        Status = StatusEnums.success.ToString(),
                        Message = "Image deleted successfully."
                    };
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = $"Failed to perform deletion. Error: {ex.Message}";
            }

            return responseModel;
        }

        public ResponseModel ItineraryActivityImagesDelete(int packageItineraryActivityImageId, int ItineraryId, int PackageId)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var image = _Dbcontext.Package_ItineraryActivity_Image
                    .FirstOrDefault(i => i.PackageItineraryActivityImageId == packageItineraryActivityImageId && i.PackageId == PackageId && i.StatusFlag && i.ItineraryId == ItineraryId);

                if (image == null)
                {
                    return new ResponseModel
                    {
                        Status = StatusEnums.error.ToString(),
                        Message = "Image not found!"
                    };
                }
                else
                {
                    // Mark StatusFlag as false to "soft delete" the image
                    image.StatusFlag = false;
                    image.UpdatedOn = DateTime.Now;
                    image.UpdatedBy = GetCurrentUser();
                    // Save changes to the database
                    _Dbcontext.SaveChanges();

                    return new ResponseModel
                    {
                        Status = StatusEnums.success.ToString(),
                        Message = "Image deleted successfully."
                    };
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = $"Failed to perform deletion. Error: {ex.Message}";
            }

            return responseModel;
        }


        public List<PackageImageEnt> GetPackageImages(int packageId)
        {
            try
            {
                return _Dbcontext.Package_Image
                    .Where(img => img.StatusFlag && img.PackageId == packageId)
                    .Select(img => new PackageImageEnt
                    {
                        ImageId = img.PackageImageId,
                        PackageId = img.PackageId,
                        Path = img.ImagePath,
                        StatusFlag = img.StatusFlag,
                        IsFrontImage = img.IsFrontImage,
                        AlternateText = img.AlternateText
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                return new List<PackageImageEnt>(); // Return an empty list in case of an error
            }
        }

        public ResponseModel SavePackageImage(PackageImageEnt model)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                // Check if there are any active images for the package
                bool hasExistingImages = _Dbcontext.Package_Image
                    .Any(img => img.PackageId == model.PackageId && img.StatusFlag);

                // Create a new package image entity
                Package_Image newImage = new Package_Image
                {
                    PackageId = model.PackageId,
                    ImagePath = model.Path,
                    StatusFlag = true,
                    IsFrontImage = hasExistingImages ? 0 : 1,
                    AlternateText = model.AlternateText,
                    CreatedBy = GetCurrentUser(),
                    CreatedOn = DateTime.Now
                };

                _Dbcontext.Package_Image.Add(newImage);
                _Dbcontext.SaveChanges();

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "Image saved successfully!";
            }
            catch (Exception ex)
            {

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "Failed to save image. " + ex;
            }

            return responseModel;
        }

        public ResponseModel UpdateAlternateText(PackageImageEnt model)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var existingImage = _Dbcontext.Package_Image
                    .FirstOrDefault(i => i.PackageId == model.PackageId && i.StatusFlag && i.PackageImageId == model.ImageId);

                if (existingImage != null)
                {
                    existingImage.AlternateText = model.AlternateText;
                    existingImage.CreatedOn = DateTime.Now;
                    existingImage.CreatedBy = GetCurrentUser();
                    _Dbcontext.SaveChanges(); // Save changes only if an image is found

                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Image Alternate Text saved successfully!";
                }
                else
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Image not found!";
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Failed to save image Alternate Text. Error: " + ex.Message;
            }
            return responseModel;
        }

        public ResponseModel ImageAction(int ImageId, string ImageAction, int PackageId)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var image = _Dbcontext.Package_Image
                    .FirstOrDefault(i => i.PackageImageId == ImageId && i.PackageId == PackageId && i.StatusFlag);

                if (image == null)
                {
                    return new ResponseModel
                    {
                        Status = StatusEnums.error.ToString(),
                        Message = "Image not found!"
                    };
                }

                string action = ImageAction.ToUpperInvariant();
                int isFrontImage = image.IsFrontImage;

                using (var transaction = _Dbcontext.Database.BeginTransaction())
                {
                    try
                    {
                        if (action == "DELETE")
                        {
                            image.StatusFlag = false;
                            image.UpdatedBy = GetCurrentUser();
                            image.UpdatedOn = DateTime.Now;
                            _Dbcontext.SaveChanges();

                            if (isFrontImage == 1)
                            {
                                var newFrontImage = _Dbcontext.Package_Image
                                    .Where(i => i.PackageId == PackageId && i.StatusFlag && i.IsFrontImage == 0)
                                    .OrderBy(i => i.PackageImageId)
                                    .FirstOrDefault();

                                if (newFrontImage != null)
                                {
                                    newFrontImage.IsFrontImage = 1;
                                    newFrontImage.UpdatedBy = GetCurrentUser();
                                    newFrontImage.UpdatedOn = DateTime.Now;
                                    _Dbcontext.SaveChanges();
                                }
                            }

                            responseModel.Status = StatusEnums.success.ToString();
                            responseModel.Message = "Image deleted successfully!";
                        }
                        else if (action == "FRONTIMAGE")
                        {
                            var currentFrontImage = _Dbcontext.Package_Image
                                .FirstOrDefault(i => i.PackageId == PackageId && i.IsFrontImage == 1 && i.StatusFlag);

                            if (currentFrontImage != null)
                            {
                                currentFrontImage.IsFrontImage = 0;
                                currentFrontImage.UpdatedBy = GetCurrentUser();
                                currentFrontImage.UpdatedOn = DateTime.Now;
                                _Dbcontext.SaveChanges();
                            }

                            image.IsFrontImage = 1;
                            image.UpdatedBy = GetCurrentUser();
                            image.UpdatedOn = DateTime.Now;
                            _Dbcontext.SaveChanges();

                            responseModel.Status = StatusEnums.success.ToString();
                            responseModel.Message = "Image set as Thumbnail image successfully!";
                        }
                        else if (action == "FRONTIMAGEMOB")
                        {
                            var currentFrontImagemob = _Dbcontext.Package_Image
                                .FirstOrDefault(i => i.PackageId == PackageId && i.IsFrontImage == 3 && i.StatusFlag);

                            if (currentFrontImagemob != null)
                            {
                                currentFrontImagemob.IsFrontImage = 0;
                                currentFrontImagemob.UpdatedBy = GetCurrentUser();
                                currentFrontImagemob.UpdatedOn = DateTime.Now;
                                _Dbcontext.SaveChanges();
                            }

                            image.IsFrontImage = 3;
                            image.UpdatedBy = GetCurrentUser();
                            image.UpdatedOn = DateTime.Now;
                            _Dbcontext.SaveChanges();

                            responseModel.Status = StatusEnums.success.ToString();
                            responseModel.Message = "Image set as Mobile Thumbnail image successfully!";
                        }
                        else if (action == "BANNERIMAGE")
                        {
                            // Check if the image being set as banner was previously the front image
                            bool wasFrontImage = (image.IsFrontImage == 1);

                            // Reset the current banner image
                            var currentBannerImage = _Dbcontext.Package_Image
                                .FirstOrDefault(i => i.PackageId == PackageId && i.IsFrontImage == 2 && i.StatusFlag);

                            if (currentBannerImage != null)
                            {
                                currentBannerImage.IsFrontImage = 0;
                            }

                            // If the image was previously a front image, assign a new front image first
                            if (wasFrontImage)
                            {
                                var newFrontImage = _Dbcontext.Package_Image
                                    .Where(i => i.PackageId == PackageId && i.StatusFlag && i.IsFrontImage == 0)
                                    .OrderBy(i => i.PackageImageId)
                                    .FirstOrDefault();

                                if (newFrontImage != null)
                                {
                                    newFrontImage.IsFrontImage = 1;
                                    newFrontImage.UpdatedBy = GetCurrentUser();
                                    newFrontImage.UpdatedOn = DateTime.Now;
                                    _Dbcontext.SaveChanges();
                                }
                            }

                            // Finally, set the selected image as the banner image
                            image.IsFrontImage = 2;
                            image.UpdatedBy = GetCurrentUser();
                            image.UpdatedOn = DateTime.Now;
                            _Dbcontext.SaveChanges();

                            responseModel.Status = StatusEnums.success.ToString();
                            responseModel.Message = "Image set as banner image successfully!";
                        }
                        else
                        {
                            responseModel.Status = StatusEnums.error.ToString();
                            responseModel.Message = "Invalid action specified!";
                        }

                        transaction.Commit();
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = $"Failed to perform {ImageAction}. Error: {ex.Message}";
            }

            return responseModel;
        }
        public bool GetPackageIsDynamicPackage(int packageId)
        {
            // Fetch Package Details isDynamicPackage
            return _Dbcontext.Package_Details
                .Where(pd => pd.PackageId == packageId)
                .Select(pd => pd.IsDynamicPackage)
                .FirstOrDefault();

        }

        public bool GetPackageAvalableOrnot(int packageId)
        {
            // Check if the package exists
            bool status = _Dbcontext.Package_Details.Any(pd => pd.PackageId == packageId);
            return status;
        }

        public PackagePriceRootEnt GetPackagePrice(int packageId, int slabId = 0)
        {
            try
            {
                // Fetch Package Settings
                var setting = _Dbcontext.Package_Settings
                 .Where(ps => ps.PackageId == packageId && ps.StatusFlag && ps.SlabId == slabId)
                 .Select(ps => new PackageSettingsEnt
                 {
                     Child1From = ps.Child1From > 0 ? ps.Child1From : 2,
                     Child1To = ps.Child1To > 0 ? ps.Child1To : 5,
                     Child2From = ps.Child2From > 0 ? ps.Child2From : 6,
                     Child2To = ps.Child2To > 0 ? ps.Child2To : 11,
                     InfantFrom = ps.InfantFrom >= 0 ? ps.InfantFrom : 0,
                     InfantTo = ps.InfantTo > 0 ? ps.InfantTo : 1,

                     Child1Name = ps.Child1Name ?? "",
                     Child2Name = ps.Child2Name ?? "",
                     InfantName = ps.InfantName ?? "",

                     Child1Price = ps.Child1Price,
                     Child2Price = ps.Child2Price,
                     InfantPrice = ps.InfantPrice,

                     PackageId = ps.PackageId,
                     SettingId = ps.SettingId,
                 })
                 .FirstOrDefault() ?? new PackageSettingsEnt();

                // Ensure PackageId is correctly assigned
                setting.PackageId = setting.PackageId <= 0 ? packageId : setting.PackageId;



                // Fetch Package Prices
                var prices = _Dbcontext.Package_Price
                    .Where(pp => pp.PackageId == packageId && pp.StatusFlag && pp.SlabId == slabId)
                    .Select(pp => new PackagePriceEnt
                    {
                        PriceId = pp.PriceId,
                        OptionName = pp.OptionName,
                        FromAdult = pp.FromAdult,
                        ToAdult = pp.ToAdult,
                        Price = pp.Price
                    })
                    .ToList();

                // Fetch Package Occupancy
                var occupancy = _Dbcontext.Package_Occupancy
                    .Where(po => po.PackageId == packageId && po.StatusFlag)
                    .Select(po => new PackageOccupancyEnt
                    {
                        OccupancyId = po.OccupancyId,
                        Adult = po.Adult,
                        Child1 = po.Child1,
                        Child2 = po.Child2,
                        Infant = po.Infant,
                        MaxPax = po.MaxPax
                    })
                    .ToList();

                // Fetch Package Details isDynamicPackage
                var isDynamicPackage = _Dbcontext.Package_Details
                    .Where(pd => pd.PackageId == packageId)
                    .Select(pd => pd.IsDynamicPackage)
                    .FirstOrDefault();

                // Create the final object
                return new PackagePriceRootEnt
                {
                    Setting = setting,
                    Price = prices,
                    Occupancy = occupancy,
                    IsDynamicPackage = isDynamicPackage,
                    SlabId = slabId
                };
            }
            catch (Exception ex)
            {
                //Console.WriteLine(ex.Message);
                return null;
            }
        }

        public ResponseModel SaveDynamicSlab(PackageDynamicSlabEnt data)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var existingSlab = _Dbcontext.Package_Slab
                    .FirstOrDefault(s => s.SlabId == data.SlabId && s.PackageId == data.PackageId && s.StatusFlag);

                if (existingSlab != null) // Update existing slab
                {
                    existingSlab.SlabName = data.SlabName;
                    existingSlab.FromDate = data.FromDate;
                    existingSlab.ToDate = data.ToDate;
                    existingSlab.UpdatedOn = DateTime.Now;
                    existingSlab.UpdatedBy = GetCurrentUser();

                    _Dbcontext.SaveChanges();

                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Slab updated successfully!";
                    responseModel.Data = existingSlab.SlabId;
                }
                else if (data.SlabId == 0) // Insert new slab
                {
                    var newSlab = new Package_Slab
                    {
                        SlabName = data.SlabName,
                        FromDate = data.FromDate,
                        ToDate = data.ToDate,
                        PackageId = data.PackageId,
                        StatusFlag = true,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now
                    };

                    _Dbcontext.Package_Slab.Add(newSlab);
                    _Dbcontext.SaveChanges();

                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Slab saved successfully!";
                    responseModel.Data = newSlab.SlabId;
                }
                else
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Slab not found!";
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Failed to save slab. Error: " + ex.Message;
            }

            return responseModel;
        }

        public List<PackageDynamicSlabEnt> GetPackageDynamicSlabs(int packageId)
        {
            return _Dbcontext.Package_Slab
                .Where(ps => ps.PackageId == packageId && ps.StatusFlag)
                .Select(ps => new PackageDynamicSlabEnt
                {
                    SlabId = ps.SlabId,
                    SlabName = ps.SlabName,
                    FromDate = ps.FromDate,
                    ToDate = ps.ToDate,
                    PackageId = packageId
                })
                .ToList() ?? new List<PackageDynamicSlabEnt>();
        }

        public ResponseModel DeleteDynamicSlab(PackageDynamicSlabEnt data)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                var existingSlab = _Dbcontext.Package_Slab
                    .FirstOrDefault(s => s.SlabId == data.SlabId && s.PackageId == data.PackageId && s.StatusFlag);

                if (existingSlab != null)
                {
                    existingSlab.StatusFlag = false;

                    var existingSlabPrices = _Dbcontext.Package_Price
                        .Where(p => p.SlabId == data.SlabId && p.PackageId == data.PackageId && p.StatusFlag)
                        .ToList(); // Fetch all matching records (if multiple exist)

                    foreach (var price in existingSlabPrices)
                    {
                        price.StatusFlag = false;
                        price.UpdatedOn = DateTime.Now;
                        price.UpdatedBy = GetCurrentUser();
                    }

                    _Dbcontext.SaveChanges(); // Save changes once for better performance

                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Slab deleted successfully!";
                    responseModel.Data = existingSlab.SlabId;
                }
                else
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Slab not found!";
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Failed to delete slab. Error: " + ex.Message;
            }

            return responseModel;
        }

        public ResponseModel SavePackagePrice(PackagePriceRootEnt request)
        {
            ResponseModel responseModel = new ResponseModel();
            using (var transaction = _Dbcontext.Database.BeginTransaction())
            {
                try
                {
                    if (request == null)
                    {
                        responseModel.Message = "Invalid request";
                        responseModel.Status = StatusEnums.error.ToString();
                        return responseModel;
                    }

                    int packageId = request.Setting.PackageId;
                    int slabId = request.SlabId;
                    var optionsPrice = request.Price ?? new List<PackagePriceEnt>();
                    var occupancy = request.Occupancy ?? new List<PackageOccupancyEnt>();
                    var settings = request.Setting;

                    //if (request.IsDynamicPackage == false)
                    //{
                    //    int count = _Dbcontext.Package_Date
                    //        .Count(pd => pd.Date > DateTime.Now && pd.PackageId == packageId && pd.StatusFlag);
                    //    if (count == 0)
                    //    {
                    //        responseModel.Message = "Package Date not avalable Invalid request...";
                    //        responseModel.Status = StatusEnums.error.ToString();
                    //        return responseModel;
                    //    }
                    //}


                    // Check if the package settings exist
                    var existingSetting = _Dbcontext.Package_Settings
                        .FirstOrDefault(ps => ps.PackageId == packageId && ps.StatusFlag && ps.SlabId == slabId && ps.SettingId == settings.SettingId);

                    if (existingSetting != null)
                    {
                        // Update existing package setting
                        existingSetting.Child1From = settings.Child1From;
                        existingSetting.Child1To = settings.Child1To;
                        existingSetting.Child2From = settings.Child2From;
                        existingSetting.Child2To = settings.Child2To;
                        existingSetting.InfantFrom = settings.InfantFrom;
                        existingSetting.InfantTo = settings.InfantTo;
                        existingSetting.Child1Name = settings.Child1Name;
                        existingSetting.Child2Name = settings.Child2Name;
                        existingSetting.InfantName = settings.InfantName;
                        existingSetting.Child1Price = settings.Child1Price;
                        existingSetting.Child2Price = settings.Child2Price;
                        existingSetting.InfantPrice = settings.InfantPrice;
                        existingSetting.UpdatedBy = GetCurrentUser();
                        existingSetting.UpdatedOn = DateTime.Now;
                    }
                    else
                    {
                        // Insert new package setting
                        var newSetting = new Package_Settings
                        {
                            PackageId = packageId,
                            SlabId = slabId,
                            StatusFlag = true,
                            Child1From = settings.Child1From,
                            Child1To = settings.Child1To,
                            Child2From = settings.Child2From,
                            Child2To = settings.Child2To,
                            InfantFrom = settings.InfantFrom,
                            InfantTo = settings.InfantTo,
                            Child1Name = settings.Child1Name,
                            Child2Name = settings.Child2Name,
                            InfantName = settings.InfantName,
                            Child1Price = settings.Child1Price,
                            Child2Price = settings.Child2Price,
                            InfantPrice = settings.InfantPrice,
                            CreatedOn = DateTime.Now,
                            CreatedBy = GetCurrentUser()
                        };
                        _Dbcontext.Package_Settings.Add(newSetting);
                    }

                    // Update package prices - Set status to false for removed prices
                    var existingPrices = _Dbcontext.Package_Price
                        .Where(pp => pp.PackageId == packageId && pp.SlabId == slabId && pp.StatusFlag)
                        .ToList();

                    foreach (var price in existingPrices)
                    {
                        if (!optionsPrice.Any(o => o.PriceId == price.PriceId))
                        {
                            price.StatusFlag = false;
                            price.UpdatedOn = DateTime.Now;
                            price.UpdatedBy = GetCurrentUser();
                        }
                    }

                    // Upsert package prices
                    foreach (var option in optionsPrice)
                    {
                        var existingPrice = existingPrices.FirstOrDefault(p => p.PriceId == option.PriceId);
                        if (existingPrice != null)
                        {
                            existingPrice.OptionName = option.OptionName;
                            existingPrice.FromAdult = option.FromAdult;
                            existingPrice.ToAdult = option.ToAdult;
                            existingPrice.Price = option.Price;
                            existingPrice.UpdatedOn = DateTime.Now;
                            existingPrice.UpdatedBy = GetCurrentUser();
                        }
                        else
                        {
                            var newPrice = new Package_Price
                            {
                                PackageId = packageId,
                                SlabId = slabId,
                                StatusFlag = true,
                                OptionName = option.OptionName,
                                FromAdult = option.FromAdult,
                                ToAdult = option.ToAdult,
                                Price = option.Price,
                                CreatedBy = GetCurrentUser(),
                                CreatedOn = DateTime.Now
                            };
                            _Dbcontext.Package_Price.Add(newPrice);
                        }
                    }

                    // Update package occupancy - Set status to false for removed occupancies
                    var existingOccupancies = _Dbcontext.Package_Occupancy
                        .Where(po => po.PackageId == packageId && po.StatusFlag)
                        .ToList();

                    foreach (var occupancyRecord in existingOccupancies)
                    {
                        if (!occupancy.Any(o => o.OccupancyId == occupancyRecord.OccupancyId))
                        {
                            occupancyRecord.StatusFlag = false;
                            occupancyRecord.UpdatedOn = DateTime.Now;
                            occupancyRecord.UpdatedBy = GetCurrentUser();
                        }
                    }

                    // Upsert package occupancy
                    foreach (var occ in occupancy)
                    {
                        var existingOcc = existingOccupancies.FirstOrDefault(o => o.OccupancyId == occ.OccupancyId);
                        if (existingOcc != null)
                        {
                            existingOcc.Adult = occ.Adult;
                            existingOcc.Child1 = occ.Child1;
                            existingOcc.Child2 = occ.Child2;
                            existingOcc.Infant = occ.Infant;
                            existingOcc.MaxPax = occ.MaxPax;
                            existingOcc.UpdatedOn = DateTime.Now;
                            existingOcc.UpdatedBy = GetCurrentUser();
                        }
                        else
                        {
                            var newOcc = new Package_Occupancy
                            {
                                PackageId = packageId,
                                StatusFlag = true,
                                Adult = occ.Adult,
                                Child1 = occ.Child1,
                                Child2 = occ.Child2,
                                Infant = occ.Infant,
                                MaxPax = occ.MaxPax,
                                CreatedOn = DateTime.Now,
                                CreatedBy = GetCurrentUser()
                            };
                            _Dbcontext.Package_Occupancy.Add(newOcc);
                        }
                    }

                    _Dbcontext.SaveChanges(); // Save all changes at once
                    transaction.Commit(); // Commit the transaction

                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Package price saved successfully.";
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Error: " + ex.ToString();
                }
            }

            return responseModel;
        }

        public List<PackageDateEnt> GetPackageSlabs(int packageId)
        {
            return _Dbcontext.Package_Date
                .Where(pd => pd.PackageId == packageId && pd.StatusFlag)
                .Select(pd => new PackageDateEnt
                {
                    Date = pd.Date, // Keep as DateTime, but convert in Controller
                    DateId = pd.DateId
                })
            .ToList();
        }


        public ResponseModel SavePackageSlabs(PackageDateEnt slab)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                // First, check if another slab with the same date and package already exists
                var duplicateSlab = _Dbcontext.Package_Date.FirstOrDefault(pd =>
                    pd.PackageId == slab.PackageId &&
                    pd.Date == slab.Date &&
                    pd.StatusFlag == true &&
                    pd.DateId != slab.DateId);

                if (duplicateSlab != null)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "This date already exists.";
                    return responseModel;
                }

                // Now continue as usual
                var existingSlab = _Dbcontext.Package_Date
                    .FirstOrDefault(pd => pd.DateId == slab.DateId && pd.PackageId == slab.PackageId && pd.StatusFlag);

                if (existingSlab == null && slab.DateId == 0)
                {
                    // Insert new slab
                    var newSlab = new Package_Date
                    {
                        Date = slab.Date,
                        StatusFlag = true,
                        PackageId = slab.PackageId,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now
                    };

                    _Dbcontext.Package_Date.Add(newSlab);
                    _Dbcontext.SaveChanges();

                    responseModel.Message = "Slab added successfully.";
                }
                else if (existingSlab != null)
                {
                    // Update existing slab
                    existingSlab.Date = slab.Date;
                    existingSlab.UpdatedBy = GetCurrentUser();
                    existingSlab.UpdatedOn = DateTime.Now;
                    _Dbcontext.SaveChanges();

                    responseModel.Message = "Slab updated successfully.";
                }

                responseModel.Status = StatusEnums.success.ToString();
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Error: " + ex.Message;
            }

            return responseModel;
        }



        public ResponseModel GetAccommodationTypes()
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                var packageTypes = _Dbcontext.Package_Accommodation_Types
               .Where(p => p.StatusFlag == true)
               .Select(c => new PackageAccommodationTypesEnt
               {
                   AccommodationTypesId = c.AccommodationTypesId,
                   AccommodationTypesName = c.AccommodationTypesName
               })
               .ToList();

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Data = packageTypes;
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;
        }

        public ResponseModel SaveAccommodationTypes(PackageAccommodationTypesEnt model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                // Check if CancellationName already exists in Package_Accommodation_Types table
                bool isDuplicate = _Dbcontext.Package_Accommodation_Types
                    .Any(A => A.AccommodationTypesName == model.AccommodationTypesName && A.AccommodationTypesId != model.AccommodationTypesId && A.StatusFlag);

                if (isDuplicate)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Package Accommodation already exists.";
                    return responseModel;
                }

                if (model.AccommodationTypesId == 0) // Add Mode
                {
                    var newAccommodation = new Package_Accommodation_Types
                    {
                        AccommodationTypesName = model.AccommodationTypesName,
                        StatusFlag = true,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now
                    };
                    _Dbcontext.Package_Accommodation_Types.Add(newAccommodation);
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Package Accommodation added successfully.";
                }
                else // Edit Mode
                {
                    var existingAccommodation = _Dbcontext.Package_Accommodation_Types.FirstOrDefault(A => A.AccommodationTypesId == model.AccommodationTypesId && A.StatusFlag);
                    if (existingAccommodation == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Package Accommodation not found.";
                        return responseModel;
                    }

                    existingAccommodation.AccommodationTypesName = model.AccommodationTypesName;
                    existingAccommodation.UpdatedOn = DateTime.Now;
                    existingAccommodation.UpdatedBy = GetCurrentUser();
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Package Accommodation updated successfully.";
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;
        }

        public PackageAccommodationTypesEnt GetAccommodationTypesById(int id)
        {
            var PackageAccommodationTypesEnt = _Dbcontext.Package_Accommodation_Types
              .Where(A => A.AccommodationTypesId == id)
              .Select(c => new PackageAccommodationTypesEnt
              {
                  AccommodationTypesId = c.AccommodationTypesId,
                  AccommodationTypesName = c.AccommodationTypesName
              })
              .FirstOrDefault();
            return PackageAccommodationTypesEnt;
        }





        public ResponseModel GetTransferTypes()
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                var packageTransferTypes = _Dbcontext.Package_Transfer_Types
               .Where(p => p.StatusFlag == true)
               .Select(c => new PackageTransferTypesEnt
               {
                   TransferTypesId = c.TransferTypesId,
                   TransferTypesName = c.TransferTypesName
               })
               .ToList();

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Data = packageTransferTypes;
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;
        }

        public ResponseModel SaveTransferTypes(PackageTransferTypesEnt model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                // Check if CancellationName already exists in Package_Transfer_Types table
                bool isDuplicate = _Dbcontext.Package_Transfer_Types
                    .Any(A => A.TransferTypesName == model.TransferTypesName && A.TransferTypesId != model.TransferTypesId && A.StatusFlag);

                if (isDuplicate)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Package Transfer type already exists.";
                    return responseModel;
                }

                if (model.TransferTypesId == 0) // Add Mode
                {
                    var newTransfer = new Package_Transfer_Types
                    {
                        TransferTypesName = model.TransferTypesName,
                        StatusFlag = true,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now
                    };
                    _Dbcontext.Package_Transfer_Types.Add(newTransfer);
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Package Transfer Type added successfully.";
                }
                else // Edit Mode
                {
                    var existingTransfer = _Dbcontext.Package_Transfer_Types.FirstOrDefault(A => A.TransferTypesId == model.TransferTypesId && A.StatusFlag);
                    if (existingTransfer == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Package Transfer type not found.";
                        return responseModel;
                    }

                    existingTransfer.TransferTypesName = model.TransferTypesName;
                    existingTransfer.UpdatedOn = DateTime.Now;
                    existingTransfer.UpdatedBy = GetCurrentUser();
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Package  Transfer type updated successfully.";
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;
        }

        public PackageTransferTypesEnt GetTransferTypesById(int id)
        {
            var PackageTransferTypesEnt = _Dbcontext.Package_Transfer_Types
              .Where(A => A.TransferTypesId == id)
              .Select(c => new PackageTransferTypesEnt
              {
                  TransferTypesId = c.TransferTypesId,
                  TransferTypesName = c.TransferTypesName
              })
              .FirstOrDefault();
            return PackageTransferTypesEnt;
        }




        public List<PackageSightseeingEnt> GetPackageSightseeing(int packageId)
        {
            try
            {
                // Calculate total nights, ensuring null safety
                int totalNights = _Dbcontext.Package_CityMap
                                     .Where(p => p.StatusFlag == true && p.PackageId == packageId)
                                     .Sum(p => (int?)p.Nights) ?? 0;

                totalNights += 1; // Increment for total number of days

                // Generate the default list of days
                var nightsList = Enumerable.Range(1, totalNights)
                    .Select(dayNo => new PackageSightseeingEnt
                    {
                        PackageId = packageId,
                        SightseeingId = 0,
                        Day = dayNo,
                        Title = string.Empty,
                        Description = string.Empty,
                        TransferTypeId = string.Empty,
                        MealsTypeId = string.Empty
                    })
                    .ToList();

                // Fetch existing itinerary from the database
                var existingItinerary = _Dbcontext.Package_Sightseeing
                    .Where(i => i.PackageId == packageId && i.StatusFlag == true)
                    .Select(i => new PackageSightseeingEnt
                    {
                        PackageId = i.PackageId,
                        SightseeingId = i.SightseeingId,
                        Day = i.Day,
                        Title = i.Title ?? string.Empty,
                        Description = i.Description ?? string.Empty,
                        TransferTypeId = i.TransferTypeId ?? string.Empty,  // New Field
                        MealsTypeId = i.MealsTypeId ?? string.Empty          // New Field
                    })
                    .ToList();

                // Merge the default list with database data
                foreach (var night in nightsList)
                {
                    var itineraryData = existingItinerary.FirstOrDefault(i => i.Day == night.Day);
                    if (itineraryData != null)
                    {
                        night.SightseeingId = itineraryData.SightseeingId;
                        night.Title = itineraryData.Title;
                        night.Description = itineraryData.Description;
                        night.TransferTypeId = itineraryData.TransferTypeId;
                        night.MealsTypeId = itineraryData.MealsTypeId;
                    }
                }

                return nightsList;
            }
            catch (Exception ex)
            {
                // Log the exception (replace with your logging mechanism)
                //Console.WriteLine($"Error in GetPackage Sightseeing: {ex.Message}");

                // Return an empty list to avoid failures
                return new List<PackageSightseeingEnt>();
            }
        }

        public ResponseModel SavePackageSightseeing(List<PackageSightseeingEnt> sightseeingData)
        {
            ResponseModel responseModel = new ResponseModel();

            if (sightseeingData == null || !sightseeingData.Any())
            {
                responseModel.Message = "No data provided.";
                return responseModel;
            }

            try
            {
                int packageId = sightseeingData.First().PackageId;
                var newSightseeingIds = sightseeingData.Select(i => i.SightseeingId).ToHashSet(); // Use HashSet for fast lookups

                // Fetch existing sightseeing for the package
                var existingSightseeings = _Dbcontext.Package_Sightseeing
                    .Where(i => i.PackageId == packageId && i.StatusFlag == true)
                    .ToList();

                bool isUpdated = false;
                bool isInserted = false;

                // Soft delete: Deactivate records that are NOT in the new list
                foreach (var existing in existingSightseeings.Where(i => !newSightseeingIds.Contains(i.SightseeingId)))
                {
                    existing.StatusFlag = false;
                    isUpdated = true;

                    // Also soft delete associated images
                    var associatedImages = _Dbcontext.Package_Sightseeing_Image
                        .Where(img => img.SightseeingId == existing.SightseeingId && img.PackageId == packageId && img.StatusFlag == true)
                        .ToList();

                    foreach (var image in associatedImages)
                    {
                        image.StatusFlag = false;
                        image.UpdatedBy = GetCurrentUser();
                        image.UpdatedOn = DateTime.Now;
                    }
                }

                foreach (var sightseeing in sightseeingData)
                {
                    var existingsightseeing = existingSightseeings.FirstOrDefault(i => i.SightseeingId == sightseeing.SightseeingId && i.StatusFlag == true);

                    if (existingsightseeing != null)
                    {
                        // Update existing record if changed
                        if (existingsightseeing.Title != sightseeing.Title ||
                            existingsightseeing.Description != sightseeing.Description ||
                            existingsightseeing.TransferTypeId != sightseeing.TransferTypeId ||
                            existingsightseeing.MealsTypeId != sightseeing.MealsTypeId)
                        {
                            existingsightseeing.Title = sightseeing.Title;
                            existingsightseeing.Description = sightseeing.Description;
                            existingsightseeing.TransferTypeId = sightseeing.TransferTypeId;
                            existingsightseeing.MealsTypeId = sightseeing.MealsTypeId;
                            existingsightseeing.UpdatedBy = GetCurrentUser();
                            existingsightseeing.UpdatedOn = DateTime.Now;
                            isUpdated = true;
                        }
                    }
                    else
                    {
                        // Insert new record
                        _Dbcontext.Package_Sightseeing.Add(new Package_Sightseeing
                        {
                            PackageId = packageId,
                            Day = sightseeing.Day,
                            Title = sightseeing.Title,
                            Description = sightseeing.Description,
                            TransferTypeId = sightseeing.TransferTypeId,
                            MealsTypeId = sightseeing.MealsTypeId,
                            StatusFlag = true,
                            CreatedBy = GetCurrentUser(),
                            CreatedOn = DateTime.Now
                        });
                        isInserted = true;
                    }
                }

                _Dbcontext.SaveChanges();

                // Set response message based on actions performed
                if (isUpdated && isInserted)
                {
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Updated & Added successfully.";
                }
                else if (isUpdated)
                {
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Updated successfully.";
                }
                else if (isInserted)
                {
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Added successfully.";
                }
                else
                {
                    responseModel.Message = "No changes made.";
                }
            }
            catch (Exception ex)
            {
                //Console.WriteLine($"Error in SavePackageItinerary: {ex.Message}");

                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "An error occurred while saving package itinerary. " + ex.Message;
            }

            return responseModel;
        }



        public PackageInclusionExclusionRequestEnt GetPackageInclusionExclusion(int packageId)
        {
            try
            {
                PackageInclusionExclusionRequestEnt package = new PackageInclusionExclusionRequestEnt();

                var inclusions = _Dbcontext.Package_Inclusion_Exclusion
                    .Where(d => d.StatusFlag == true && d.PackageId == packageId)
                    .Select(p => new PackageInclusionExclusionEnt
                    {
                        InclusionId = p.InclusionExclusionId,
                        InclusionName = p.Inclusion ?? "",
                        ExclusionName = p.Exclusion ?? ""
                    })
                    .ToList();

                package.PackageId = packageId;
                package.Data = inclusions;

                return package;
            }
            catch (Exception ex)
            {
                // Log exception
                return new PackageInclusionExclusionRequestEnt
                {
                    PackageId = packageId,
                    Data = new List<PackageInclusionExclusionEnt>()
                };
            }
        }

        public ResponseModel AddInclusionExclusion(PackageInclusionExclusionRequestEnt packageInclusionExclusionEnt)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                var existingInclusions = _Dbcontext.Package_Inclusion_Exclusion
                    .Where(d => d.StatusFlag == true && d.PackageId == packageInclusionExclusionEnt.PackageId)
                    .ToList();

                // Soft delete records that are not in the new request
                foreach (var inc in existingInclusions)
                {
                    if (!packageInclusionExclusionEnt.Data.Any(d => d.InclusionId == inc.InclusionExclusionId))
                    {
                        inc.StatusFlag = false; // Soft delete
                        inc.UpdatedOn = DateTime.Now;
                        inc.UpdatedBy = GetCurrentUser();
                        _Dbcontext.Package_Inclusion_Exclusion.Update(inc);
                    }
                }
                _Dbcontext.SaveChanges(); // Save soft-delete changes

                foreach (var newInc in packageInclusionExclusionEnt.Data)
                {
                    var existingInc = existingInclusions.FirstOrDefault(d => d.InclusionExclusionId == newInc.InclusionId && d.StatusFlag);
                    if (existingInc != null)
                    {
                        // Update existing record
                        existingInc.Inclusion = newInc.InclusionName;
                        existingInc.Exclusion = newInc.ExclusionName;
                        existingInc.UpdatedBy = GetCurrentUser();
                        existingInc.UpdatedOn = DateTime.Now;
                        _Dbcontext.Package_Inclusion_Exclusion.Update(existingInc);
                    }
                    else
                    {
                        // Insert new record
                        Package_Inclusion_Exclusion entity = new Package_Inclusion_Exclusion
                        {
                            Inclusion = newInc.InclusionName,
                            Exclusion = newInc.ExclusionName,
                            PackageId = packageInclusionExclusionEnt.PackageId,
                            StatusFlag = true,
                            CreatedBy = GetCurrentUser(),
                            CreatedOn = DateTime.Now
                        };

                        _Dbcontext.Package_Inclusion_Exclusion.Add(entity);
                    }
                }

                _Dbcontext.SaveChanges(); // Save all changes once

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "Inclusion/Exclusion updated successfully...";
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }

            return responseModel;
        }




        public ResponseModel SavePackageSightseeingImage(PackageSightseeingImageEnt model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                // Create a new package image entity
                Package_Sightseeing_Image newImage = new Package_Sightseeing_Image
                {
                    SightseeingId = model.SightseeingId,
                    PackageId = model.PackageId,
                    ImagePath = model.ImagePath,
                    StatusFlag = true,
                    AlternateText = model.AlternateText,
                    CreatedBy = GetCurrentUser(),
                    CreatedOn = DateTime.Now
                };
                _Dbcontext.Package_Sightseeing_Image.Add(newImage);
                _Dbcontext.SaveChanges();

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "Image saved successfully!";
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "Failed to save image. " + ex;
            }
            return responseModel;
        }

        public List<PackageSightseeingImageEnt> GetPackageSightseeingImages(int packageId, int SightseeingId)
        {
            try
            {
                // Query the database for matching images
                var images = _Dbcontext.Package_Sightseeing_Image
                                       .Where(p => p.PackageId == packageId && p.SightseeingId == SightseeingId && p.StatusFlag)
                                       .Select(p => new PackageSightseeingImageEnt
                                       {
                                           PackageSightseeingImageId = p.PackageSightseeingImageId,
                                           PackageId = p.PackageId,
                                           SightseeingId = p.SightseeingId,
                                           ImagePath = p.ImagePath,
                                           AlternateText = p.AlternateText,
                                           StatusFlag = p.StatusFlag,
                                       })
                                       .ToList();

                return images;
            }
            catch (Exception ex)
            {
                // Log the exception (optional)
                // Optionally, you can handle it more gracefully, e.g., return an empty list or a custom error response
                return new List<PackageSightseeingImageEnt>();
            }
        }

        public ResponseModel UpdateSightseeingImagesAlternateText(PackageSightseeingImageEnt model)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var existingImage = _Dbcontext.Package_Sightseeing_Image
                    .FirstOrDefault(i => i.PackageId == model.PackageId && i.StatusFlag && i.PackageSightseeingImageId == model.PackageSightseeingImageId && i.SightseeingId == model.SightseeingId);

                if (existingImage != null)
                {
                    existingImage.AlternateText = model.AlternateText;
                    existingImage.UpdatedOn = DateTime.Now;
                    existingImage.UpdatedBy = GetCurrentUser();
                    _Dbcontext.SaveChanges(); // Save changes only if an image is found

                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Image Alternate Text saved successfully!";
                }
                else
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Image not found!";
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Failed to save image Alternate Text. Error: " + ex.Message;
            }
            return responseModel;
        }

        public ResponseModel SightseeingImagesDelete(int PackageSightseeingImageId, int SightseeingId, int PackageId)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var image = _Dbcontext.Package_Sightseeing_Image
                    .FirstOrDefault(i => i.PackageSightseeingImageId == PackageSightseeingImageId && i.PackageId == PackageId && i.StatusFlag && i.SightseeingId == SightseeingId);

                if (image == null)
                {
                    return new ResponseModel
                    {
                        Status = StatusEnums.error.ToString(),
                        Message = "Image not found!"
                    };
                }
                else
                {
                    // Mark StatusFlag as false to "soft delete" the image
                    image.StatusFlag = false;
                    image.UpdatedOn = DateTime.Now;
                    image.UpdatedBy = GetCurrentUser();

                    // Save changes to the database
                    _Dbcontext.SaveChanges();

                    return new ResponseModel
                    {
                        Status = StatusEnums.success.ToString(),
                        Message = "Image deleted successfully."
                    };
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = $"Failed to perform deletion. Error: {ex.Message}";
            }

            return responseModel;
        }



        public ResponseModel GetMealsTypes()
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                var packageMeals = _Dbcontext.Package_Meals_Types
               .Where(p => p.StatusFlag == true)
               .Select(c => new PackageMealsTypeEnt
               {
                   PackageMealId = c.PackageMealId,
                   PackageMealName = c.PackageMealName
               })
               .ToList();

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Data = packageMeals;
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;
        }

        public ResponseModel SaveMealsTypes(PackageMealsTypeEnt model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                // Check if CancellationName already exists in Package_Meals_Types table
                bool isDuplicate = _Dbcontext.Package_Meals_Types
                    .Any(A => A.PackageMealName == model.PackageMealName && A.PackageMealId != model.PackageMealId && A.StatusFlag);

                if (isDuplicate)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Package Meals type already exists.";
                    return responseModel;
                }

                if (model.PackageMealId == 0) // Add Mode
                {
                    var newMeals = new Package_Meals_Types
                    {
                        PackageMealName = model.PackageMealName,
                        StatusFlag = true,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now
                    };
                    _Dbcontext.Package_Meals_Types.Add(newMeals);
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Package Meals Type added successfully.";
                }
                else // Edit Mode
                {
                    var existingMeals = _Dbcontext.Package_Meals_Types.FirstOrDefault(A => A.PackageMealId == model.PackageMealId && A.StatusFlag);
                    if (existingMeals == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Package Transfer type not found.";
                        return responseModel;
                    }

                    existingMeals.PackageMealName = model.PackageMealName;
                    existingMeals.UpdatedBy = GetCurrentUser();
                    existingMeals.UpdatedOn = DateTime.Now;
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Package  Meals type updated successfully.";
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;
        }

        public PackageMealsTypeEnt GetMealsTypesById(int id)
        {
            var PackageMealsEnt = _Dbcontext.Package_Meals_Types
              .Where(A => A.PackageMealId == id)
              .Select(c => new PackageMealsTypeEnt
              {
                  PackageMealId = c.PackageMealId,
                  PackageMealName = c.PackageMealName
              })
              .FirstOrDefault();
            return PackageMealsEnt;
        }



        public ResponseModel SaveHotelsMap(PackageHotelsEnt model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.HotelMapId == 0)
                {
                    // Insert new hotel mapping
                    var newHotel = new Package_Hotels_Map
                    {
                        CityMapId = model.CityMapId,
                        SlabId = model.SlabId,
                        AccommodationTypesId = model.AccommodationTypesId,
                        PackageId = model.PackageId,
                        HotelName = model.HotelName,
                        StatusFlag = true,
                        HotelNote = model.HotelNote,
                        CheckInTime = model.CheckInTime,
                        CheckOutTime = model.CheckOutTime,
                        ForDays = model.ForDays,
                        Rating = model.Rating,
                        MealsTypeId = model.MealsTypeId,
                        TransferTypeId = model.TransferTypeId,
                        CreatedOn = DateTime.Now,
                        CreatedBy = GetCurrentUser(),
                    };

                    _Dbcontext.Package_Hotels_Map.Add(newHotel);
                    _Dbcontext.SaveChanges();

                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Hotel Map saved successfully!";
                }
                else
                {
                    // Update existing hotel mapping
                    var existingHotel = _Dbcontext.Package_Hotels_Map
                        .FirstOrDefault(h => h.HotelMapId == model.HotelMapId && h.PackageId == model.PackageId && h.StatusFlag);

                    if (existingHotel != null)
                    {
                        existingHotel.CityMapId = model.CityMapId;
                        existingHotel.SlabId = model.SlabId;
                        existingHotel.AccommodationTypesId = model.AccommodationTypesId;
                        existingHotel.PackageId = model.PackageId;
                        existingHotel.HotelName = model.HotelName;
                        existingHotel.HotelNote = model.HotelNote;
                        existingHotel.CheckInTime = model.CheckInTime;
                        existingHotel.CheckOutTime = model.CheckOutTime;
                        existingHotel.ForDays = model.ForDays;
                        existingHotel.Rating = model.Rating;
                        existingHotel.TransferTypeId = model.TransferTypeId;
                        existingHotel.UpdatedOn = DateTime.Now;
                        existingHotel.UpdatedBy = GetCurrentUser();

                        _Dbcontext.Package_Hotels_Map.Update(existingHotel);
                        _Dbcontext.SaveChanges();

                        responseModel.Status = StatusEnums.success.ToString();
                        responseModel.Message = "Hotel Map updated successfully!";
                    }
                    else
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Hotel Map not found!";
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


        public ResponseModel RemoveHotelsMap(PackageHotelsEnt model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                var existingHotel = _Dbcontext.Package_Hotels_Map
                    .FirstOrDefault(h => h.HotelMapId == model.HotelMapId && h.PackageId == model.PackageId && h.StatusFlag);

                if (existingHotel != null)
                {
                    // Soft delete the hotel mapping by updating StatusFlag to false
                    existingHotel.StatusFlag = false;
                    existingHotel.UpdatedOn = DateTime.Now;
                    existingHotel.UpdatedBy = GetCurrentUser();
                    _Dbcontext.Package_Hotels_Map.Update(existingHotel);



                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Hotel mapping removed successfully!";

                    // Soft delete all related images
                    var relatedImages = _Dbcontext.Package_Hotels_Image
                        .Where(i => i.HotelMapId == model.HotelMapId && i.PackageId == model.PackageId && i.StatusFlag)
                        .ToList();

                    if (relatedImages.Any())
                    {
                        foreach (var image in relatedImages)
                        {
                            image.StatusFlag = false;
                            image.UpdatedOn = DateTime.Now;
                            image.UpdatedBy = GetCurrentUser();
                        }
                        _Dbcontext.Package_Hotels_Image.UpdateRange(relatedImages);

                        responseModel.Message = "Hotel mapping and related images removed successfully!";
                    }

                    _Dbcontext.SaveChanges();


                }
                else
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Hotel Map not found!";
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = $"Error: {ex.Message}";
            }
            return responseModel;
        }


        public List<PackageHotelsEnt> GetHotelsMapList()
        {
            try
            {
                return _Dbcontext.Package_Hotels_Map
                    .Select(h => new PackageHotelsEnt
                    {
                        HotelMapId = h.HotelMapId,
                        CityMapId = h.CityMapId,
                        AccommodationTypesId = h.AccommodationTypesId,
                        PackageId = h.PackageId,
                        HotelName = h.HotelName,
                        HotelNote = h.HotelNote,
                        CheckInTime = h.CheckInTime,
                        CheckOutTime = h.CheckOutTime,
                        ForDays = h.ForDays,
                        Rating = h.Rating,
                        MealsTypeId = h.MealsTypeId,
                        TransferTypeId = h.TransferTypeId,
                        StatusFlag = h.StatusFlag
                    })
                    .ToList();
            }
            catch (Exception)
            {
                return new List<PackageHotelsEnt>(); // Return an empty list in case of error
            }
        }

        public List<PackageHotelsEnt2> GetHotelsMapListWithDetails(int PackageId)
        {
            try
            {
                var hotels = (from hotel in _Dbcontext.Package_Hotels_Map
                              where hotel.StatusFlag == true && hotel.PackageId == PackageId
                              join accommodation in _Dbcontext.Package_Accommodation_Types
                                  on hotel.AccommodationTypesId equals accommodation.AccommodationTypesId into accGroup
                              from acc in accGroup.DefaultIfEmpty()

                              join cityMap in _Dbcontext.Package_CityMap
                                  on hotel.CityMapId equals cityMap.CityMapId into cityGroup
                              from city in cityGroup.DefaultIfEmpty()
                              where city == null || city.StatusFlag == true && city.PackageId == PackageId

                              join cityMaster in _Dbcontext.Package_CityMaster
                                  on city.CityId equals cityMaster.CityId into cityMasterGroup
                              from cityM in cityMasterGroup.DefaultIfEmpty()

                              select new PackageHotelsEnt2
                              {
                                  HotelMapId = hotel.HotelMapId,
                                  CityMapId = hotel.CityMapId,
                                  CityNightName = cityM.CityName + " - " + city.Nights + " Nights",
                                  AccommodationTypesId = hotel.AccommodationTypesId,
                                  AccommodationName = acc.AccommodationTypesName ?? "",
                                  PackageId = hotel.PackageId,
                                  HotelName = hotel.HotelName,
                                  HotelNote = hotel.HotelNote,
                                  CheckInTime = hotel.CheckInTime,
                                  CheckOutTime = hotel.CheckOutTime,
                                  ForDays = hotel.ForDays,
                                  MealsTypeId = hotel.MealsTypeId,
                                  TransferTypeId = hotel.TransferTypeId,
                                  Rating = hotel.Rating,
                                  StatusFlag = hotel.StatusFlag,
                                  SlabId = hotel.SlabId,
                              }).ToList();

                return hotels;
            }
            catch (Exception)
            {
                return new List<PackageHotelsEnt2>(); // Return an empty list in case of an error
            }
        }


        public List<PackageHotelsImageEnt> GetPackageHotelMapImages(int packageId, int HotelMapId)
        {
            try
            {
                // Query the database for matching images
                var images = _Dbcontext.Package_Hotels_Image
                            .Where(p => p.PackageId == packageId && p.HotelMapId == HotelMapId && p.StatusFlag)
                            .Select(p => new PackageHotelsImageEnt
                            {
                                PackageHotelsImageId = p.PackageHotelsImageId,
                                PackageId = p.PackageId,
                                HotelMapId = p.HotelMapId,
                                ImagePath = p.ImagePath,
                                AlternateText = p.AlternateText,
                                StatusFlag = p.StatusFlag,
                            })
                            .ToList();

                return images;
            }
            catch (Exception ex)
            {
                // Log the exception (optional)
                // Optionally, you can handle it more gracefully, e.g., return an empty list or a custom error response
                return new List<PackageHotelsImageEnt>();
            }
        }

        public ResponseModel SavePackageHotelsImage(PackageHotelsImageEnt model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                // Create a new package image entity
                Package_Hotels_Image newImage = new Package_Hotels_Image
                {
                    HotelMapId = model.HotelMapId,
                    PackageId = model.PackageId,
                    ImagePath = model.ImagePath,
                    StatusFlag = true,
                    AlternateText = model.AlternateText,
                    CreatedBy = GetCurrentUser(),
                    CreatedOn = DateTime.Now,
                };

                _Dbcontext.Package_Hotels_Image.Add(newImage);
                _Dbcontext.SaveChanges();

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "Image saved successfully!";
            }
            catch (Exception ex)
            {

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "Failed to save image. " + ex;
            }

            return responseModel;
        }


        public ResponseModel UpdateHotelImagesAlternateText(PackageHotelsImageEnt model)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var existingImage = _Dbcontext.Package_Hotels_Image
                    .FirstOrDefault(i => i.PackageId == model.PackageId && i.StatusFlag && i.PackageHotelsImageId == model.PackageHotelsImageId && i.HotelMapId == model.HotelMapId);

                if (existingImage != null)
                {
                    existingImage.AlternateText = model.AlternateText;
                    existingImage.UpdatedBy = GetCurrentUser();
                    existingImage.UpdatedOn = DateTime.Now;
                    _Dbcontext.SaveChanges(); // Save changes only if an image is found

                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Image Alternate Text saved successfully!";
                }
                else
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Image not found!";
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Failed to save image Alternate Text. Error: " + ex.Message;
            }
            return responseModel;
        }

        public ResponseModel HotelImagesDelete(int HotelMapId, int PackageHotelsImageId, int PackageId)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var image = _Dbcontext.Package_Hotels_Image
                    .FirstOrDefault(i => i.PackageHotelsImageId == PackageHotelsImageId && i.PackageId == PackageId && i.StatusFlag && i.HotelMapId == HotelMapId);

                if (image == null)
                {
                    return new ResponseModel
                    {
                        Status = StatusEnums.error.ToString(),
                        Message = "Image not found!"
                    };
                }
                else
                {
                    // Mark StatusFlag as false to "soft delete" the image
                    image.StatusFlag = false;
                    image.UpdatedOn = DateTime.Now;
                    image.UpdatedBy = GetCurrentUser();

                    // Save changes to the database
                    _Dbcontext.SaveChanges();

                    return new ResponseModel
                    {
                        Status = StatusEnums.success.ToString(),
                        Message = "Image deleted successfully."
                    };
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = $"Failed to perform deletion. Error: {ex.Message}";
            }

            return responseModel;
        }





        public ResponseModel DeleteSlab(int slabId, int PackageId)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var slab = _Dbcontext.Package_Date.FirstOrDefault(pd => pd.DateId == slabId && pd.PackageId == PackageId && pd.StatusFlag);
                if (slab != null)
                {
                    slab.StatusFlag = false;
                    slab.UpdatedOn = DateTime.Now;
                    slab.UpdatedBy = GetCurrentUser();
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Slab deleted successfully.";
                }
                else
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Slab not found.";
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Error: " + ex.Message;
            }

            return responseModel;
        }

        //public (List<PackageListItem> PackageList, int TotalPage) GetPackageList(SPackageList data)
        //{
        //    // Fetch country data from another DbContext
        //    var countryData = _context.TP_CountryMaster.ToList();

        //    // Fetch package type data
        //    var packageTypeData = _Dbcontext.Package_Type.ToList();

        //    // Query to get unique package IDs
        //    var query = from package in _Dbcontext.Package_Details
        //                join cityMap in _Dbcontext.Package_CityMap on package.PackageId equals cityMap.PackageId
        //                join city in _Dbcontext.Package_CityMaster on cityMap.CityId equals city.CityId
        //                join state in _Dbcontext.Package_States on city.StateId equals state.Id into stateJoin
        //                from state in stateJoin.DefaultIfEmpty()
        //                where (data.CountryId == 0 || city.CountryId == data.CountryId)
        //                   && (data.CityId == 0 || city.CityId == data.CityId)
        //                   && (data.StateId == 0 || state.Id == data.StateId)
        //                   && (data.PackageType == 0 || package.TypeId == data.PackageType) // PackageType filter added
        //                   && (data.CountryOrigin == 1 ? package.IsIndia == true : (data.CountryOrigin == 2 ? package.IsUAE == true : data.CountryOrigin == 0)) // Package Origin filter added
        //                group new { package, city, state } by package.PackageId into grouped
        //                select grouped.FirstOrDefault();


        //    var resultList = query.ToList();

        //    // If no data found, return empty list
        //    if (!resultList.Any())
        //    {
        //        return (new List<PackageListItem>(), 0);
        //    }

        //    // Filter by PackageStatus
        //    if (data.PackageStatus == 1)
        //    {
        //        resultList = resultList.Where(p => p.package.StatusFlag == true).ToList();
        //    }
        //    else if (data.PackageStatus == 2)
        //    {
        //        resultList = resultList.Where(p => p.package.StatusFlag == false).ToList();
        //    }

        //    // Filter by SearchText canten in name 
        //    //if (!string.IsNullOrEmpty(data.SearchText))
        //    //{
        //    //    string searchTextLower = data.SearchText.ToLower();
        //    //    resultList = resultList.Where(p => p.package.PackageName.ToLower().Contains(searchTextLower)).ToList();
        //    //}


        //    // Filter by SearchText Start with same name 
        //    if (!string.IsNullOrEmpty(data.SearchText))
        //    {
        //        //  resultList = resultList.Where(p => p.package.PackageName.StartsWith(data.SearchText, StringComparison.OrdinalIgnoreCase)).ToList();
        //        resultList = resultList.Where(p => p.package != null &&
        //                    !string.IsNullOrEmpty(p.package.PackageName) && !string.IsNullOrEmpty(p.package.Slug) &&
        //                    (p.package.PackageName.StartsWith(data.SearchText, StringComparison.OrdinalIgnoreCase) 
        //                    || p.package.Slug.StartsWith(data.SearchText, StringComparison.OrdinalIgnoreCase))).ToList();
        //    }


        //    int totalRecords = resultList.Count();
        //    int totalPages = (int)Math.Ceiling((double)totalRecords / data.PageSize);

        //    var paginatedData = resultList
        //        .OrderByDescending(p => p.package.PackageId)
        //        .Skip((data.PageId - 1) * data.PageSize)
        //        .Take(data.PageSize)
        //        .ToList();

        //    var packages = paginatedData
        //        .Select(p => new PackageListItem
        //        {

        //            PackageId = p.package.PackageId,
        //            PackageName = p.package.PackageName,
        //            Slug = p.package.Slug,
        //            CountryName = countryData.FirstOrDefault(c => c.ID == p.city.CountryId)?.Name ?? "Unknown",
        //            CityName = p.city.CityName + (p.state != null ? ", (" + p.state.Name + ")" : ""),
        //            PackageTypeName = packageTypeData.FirstOrDefault(t => t.PackageTypeId == p.package.TypeId)?.PackageTypeName ?? "Unknown",
        //            Status = p.package.StatusFlag ? "Active" : "Inactive",
        //            CountryOrigin = (p.package.IsIndia == true ? CountryOriginEnum.India.ToString() : (p.package.IsUAE == true ? CountryOriginEnum.UAE.ToString() : ""))
        //        })
        //        .ToList();

        //    return (packages, totalPages);
        //}

        public (List<PackageListItem> PackageList, int TotalPage, int TotalPackages, int TotalCountries, int TotalCities) GetPackageList(SPackageList data)
        {
            var today = DateTime.Today;

            // 1. Preload lookup dictionaries instead of full lists
            var countryLookup = _context.TP_CountryMaster
                .AsNoTracking()
                .ToDictionary(c => c.ID, c => c.Name);

            var typeLookup = _Dbcontext.Package_Type
                .AsNoTracking()
                .ToDictionary(t => t.PackageTypeId, t => t.PackageTypeName);

            // 2. Precompute latest slabs efficiently
            var slabLookup = _Dbcontext.Package_Slab
                .Where(s => s.StatusFlag)
                .GroupBy(s => s.PackageId)
                .Select(g => new { g.Key, MaxToDate = g.Max(s => s.ToDate) })
                .AsEnumerable()
                .ToDictionary(x => x.Key, x => x.MaxToDate);

            // 3. Base query (use IQueryable until projection)


            var query =
                from p in _Dbcontext.Package_Details.AsNoTracking()

                    // City Map 
                join cm in _Dbcontext.Package_CityMap.AsNoTracking()
                    .Where(m => m.StatusFlag)
                    on p.PackageId equals cm.PackageId into cityMapJoin
                from cm in cityMapJoin.DefaultIfEmpty()

                    // City Master
                join city in _Dbcontext.Package_CityMaster.AsNoTracking()
                    .Where(c => c.StatusFlag)
                    on cm.CityId equals city.CityId into cityJoin
                from city in cityJoin.DefaultIfEmpty()

                    // State Master
                join state in _Dbcontext.Package_States.AsNoTracking()
                    .Where(s => s.StatusFlag)
                    on city.StateId equals state.Id into stateJoin
                from state in stateJoin.DefaultIfEmpty()

                where (data.CountryId == 0 || city.CountryId == data.CountryId)
                      && (data.CityId == 0 || city.CityId == data.CityId)
                      && (data.StateId == 0 || state.Id == data.StateId)
                      && (data.CountryOrigin == 0
                          || (data.CountryOrigin == 1 && p.IsIndia)
                          || (data.CountryOrigin == 2 && p.IsUAE))

                select new { p, city, state };





            // 4. Apply text search directly in DB
            if (!string.IsNullOrWhiteSpace(data.SearchText))
            {
                var search = data.SearchText.Trim().ToLower();
                query = query.Where(x =>
                    x.p.PackageName.ToLower().StartsWith(search)
                    || x.p.Slug.ToLower().StartsWith(search));
            }

            // 5. Materialize once
            var results = query.ToList();

            if (!results.Any())
                return (new List<PackageListItem>(), 0, 0, 0, 0);

            if (data.PackageType > 0)
            {
                results = results
                    .Where(x => ParseIds(x.p.TypeIdList).Contains(data.PackageType))
                    .ToList();
            }


            // 6. Map efficiently
            var packages = results.Select(x =>
            {
                var maxDate = slabLookup.TryGetValue(x.p.PackageId, out var val) ? val : (DateTime?)null;
                int isExpire = 0;
                if (maxDate.HasValue)
                {
                    if (maxDate <= today) isExpire = 1;
                    else if (maxDate <= today.AddDays(30)) isExpire = 2;
                }

                bool cityMissing = string.IsNullOrWhiteSpace(x.city?.CityName) ||
                                   !countryLookup.ContainsKey(x.city?.CountryId ?? -1);

                var countryName = x.city != null && countryLookup.TryGetValue(x.city.CountryId, out var cName)
                    ? cName : "Unknown";

                var typeNames = ParseIds(x.p.TypeIdList).Where(id => typeLookup.ContainsKey(id)).Select(id => typeLookup[id]).Distinct().ToList();

                return new PackageListItem
                {
                    PackageId = x.p.PackageId,
                    PackageName = x.p.PackageName,
                    Slug = x.p.Slug,
                    CountryName = countryName,
                    CityName = x.city?.CityName != null
                        ? x.city.CityName + (x.state != null ? ", (" + x.state.Name + ")" : "")
                        : "Unknown",
                    //PackageTypeName = typeLookup.TryGetValue(x.p.TypeId, out var typeName) ? typeName : "Unknown",
                    
                    PackageTypeName = typeNames.Any()? string.Join(", ", typeNames): "Unknown",


                    Status = x.p.StatusFlag ? "Active" : "Inactive",
                    IsSoldOut = x.p.IsSoldOut,
                    CountryOrigin = x.p.IsIndia ? "India" : (x.p.IsUAE ? "UAE" : ""),
                    IsExpire = isExpire,
                    InclusionPdf = x.p.InclusionPdf ?? "",
                    CityNotAdded = cityMissing
                };
            }).ToList();


            packages = packages.GroupBy(p => p.PackageId).Select(g => g.First()).ToList();

            // 7. Filtering logic
            if (data.PackageStatus == 1)
                packages = packages.Where(p => p.Status == "Active").ToList();
            else if (data.PackageStatus == 2)
                packages = packages.Where(p => p.Status == "Inactive").ToList();

            if (data.PackageFilter == 1)
                packages = packages.Where(p => p.IsExpire == 1).ToList();
            else if (data.PackageFilter == 2)
                packages = packages.Where(p => p.IsExpire == 2).ToList();
            else if (data.PackageFilter == 3)
                packages = packages.Where(p => p.CityNotAdded).ToList();
            else if (data.PackageFilter == 4)
                packages = packages.Where(p => p.IsSoldOut).ToList();
            else if (data.PackageFilter == 5)
                packages = packages.Where(p => string.IsNullOrEmpty(p.InclusionPdf)).ToList();

            // 8. Pagination
            int totalRecords = packages.Count;
            int totalPages = (int)Math.Ceiling(totalRecords / (double)data.PageSize);

            var paginated = packages
                .OrderByDescending(p => p.PackageId)
                .Skip((data.PageId - 1) * data.PageSize)
                .Take(data.PageSize)
                .ToList();

            // 9. Aggregates
            int totalCountries = packages
                .Where(p => !string.IsNullOrWhiteSpace(p.CountryName) && p.CountryName != "Unknown")
                .Select(p => p.CountryName)
                .Distinct()
                .Count();

            int totalCities = packages
                .Where(p => !string.IsNullOrWhiteSpace(p.CityName) && p.CityName != "Unknown")
                .Select(p => p.CityName)
                .Distinct()
                .Count();

            return (paginated, totalPages, totalRecords, totalCountries, totalCities);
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


        //public (List<PackageListItem> PackageList, int TotalPage, int TotalPackages, int TotalCountries, int TotalCities) GetPackageList(SPackageList data)
        //{
        //    var today = DateTime.Today;
        //    var slabData = _Dbcontext.Package_Slab
        //        .Where(s => s.StatusFlag)
        //        .GroupBy(s => s.PackageId)
        //        .Select(g => new
        //        {
        //            PackageId = g.Key,
        //            MaxToDate = g.Max(s => s.ToDate)
        //        }).ToList();

        //    var countryData = _context.TP_CountryMaster.ToList();
        //    var packageTypeData = _Dbcontext.Package_Type.ToList();

        //    var query = from package in _Dbcontext.Package_Details
        //                join cityMap in _Dbcontext.Package_CityMap on package.PackageId equals cityMap.PackageId into cityJoin
        //                from cityMap in cityJoin.DefaultIfEmpty()
        //                join city in _Dbcontext.Package_CityMaster on cityMap.CityId equals city.CityId into cityJoin2
        //                from city in cityJoin2.DefaultIfEmpty()
        //                join state in _Dbcontext.Package_States on city.StateId equals state.Id into stateJoin
        //                from state in stateJoin.DefaultIfEmpty()
        //                where (data.CountryId == 0 || city.CountryId == data.CountryId)
        //                   && (data.CityId == 0 || city.CityId == data.CityId)
        //                   && (data.StateId == 0 || state.Id == data.StateId)
        //                   && (data.PackageType == 0 || package.TypeId == data.PackageType)
        //                   && (data.CountryOrigin == 1 ? package.IsIndia == true :
        //                       (data.CountryOrigin == 2 ? package.IsUAE == true :
        //                       data.CountryOrigin == 0))
        //                group new { package, city, state } by package.PackageId into grouped
        //                select grouped.FirstOrDefault();

        //    var resultList = query.ToList();

        //    if (!resultList.Any())
        //        return (new List<PackageListItem>(), 0,0,0,0);


        //    if (!string.IsNullOrEmpty(data.SearchText))
        //    {
        //        string search = data.SearchText.Trim().ToLower();
        //        resultList = resultList.Where(p =>
        //            p.package != null &&
        //            !string.IsNullOrEmpty(p.package.PackageName) &&
        //            (p.package.PackageName.ToLower().StartsWith(search) ||
        //             (!string.IsNullOrEmpty(p.package.Slug) && p.package.Slug.ToLower().StartsWith(search)))
        //        ).ToList();
        //    }

        //    // Project with IsExpire flag
        //    var packages = resultList
        //        .Select(p =>
        //        {
        //            var maxDate = slabData.FirstOrDefault(s => s.PackageId == p.package.PackageId)?.MaxToDate;
        //            int isExpire = 0;
        //            bool cityNotAdded = false;
        //            if (maxDate.HasValue)
        //            {
        //                if (maxDate.Value <= today)
        //                    isExpire = 1;
        //                else if (maxDate.Value > today && maxDate.Value <= today.AddDays(30))
        //                    isExpire = 2;
        //            }

        //            if (string.IsNullOrEmpty(p.city?.CityName) || string.IsNullOrEmpty(countryData.FirstOrDefault(c => c.ID == p.city?.CountryId)?.Name))
        //            {
        //                cityNotAdded = true;
        //            }

        //            return new PackageListItem
        //            {
        //                PackageId = p.package.PackageId,
        //                PackageName = p.package.PackageName,
        //                Slug = p.package.Slug,
        //                CountryName = countryData.FirstOrDefault(c => c.ID == p.city?.CountryId)?.Name ?? "Unknown",
        //                CityName = p.city?.CityName + (p.state != null ? ", (" + p.state.Name + ")" : "") ?? "Unknown",
        //                PackageTypeName = packageTypeData.FirstOrDefault(t => t.PackageTypeId == p.package.TypeId)?.PackageTypeName ?? "Unknown",
        //                Status = p.package.StatusFlag ? "Active" : "Inactive",
        //                IsSoldOut = p.package.IsSoldOut,
        //                CountryOrigin = (p.package.IsIndia == true ? CountryOriginEnum.India.ToString() :
        //                                 (p.package.IsUAE == true ? CountryOriginEnum.UAE.ToString() : "")),
        //                IsExpire = isExpire,
        //                InclusionPdf=p.package.InclusionPdf ?? "",
        //                CityNotAdded= cityNotAdded
        //            };
        //        })
        //        .ToList();

        //    //Apply status
        //    if (data.PackageStatus == 1)
        //    {
        //        packages = packages.Where(p => p.Status == "Active").ToList();
        //    }
        //    else if (data.PackageStatus == 2)
        //    {
        //        packages = packages.Where(p => p.Status == "Inactive").ToList();
        //    }

        //    // Apply status filters
        //    if (data.PackageFilter == 1)
        //    {
        //        packages = packages.Where(p => p.IsExpire == 1).ToList();
        //    }
        //    else if (data.PackageFilter == 2)
        //    {
        //        packages = packages.Where(p => p.IsExpire == 2).ToList();
        //    }
        //    else if (data.PackageFilter == 3)
        //    {
        //        packages = packages.Where(p => p.CityNotAdded ).ToList();
        //    }
        //    else if (data.PackageFilter == 4)
        //    {
        //        packages = packages.Where(p => p.IsSoldOut == true).ToList();
        //    }
        //    else if (data.PackageFilter == 5)
        //    {
        //        packages = packages.Where(p => string.IsNullOrEmpty(p.InclusionPdf)).ToList();
        //    }


        //    int totalRecords = packages.Count();
        //    int totalPages = (int)Math.Ceiling((double)totalRecords / data.PageSize);
        //    var paginatedData = packages
        //        .OrderByDescending(p => p.PackageId)
        //        .Skip((data.PageId - 1) * data.PageSize)
        //        .Take(data.PageSize)
        //        .ToList();

        //    return (
        //        paginatedData,
        //        totalPages,
        //        totalRecords,
        //        packages
        //            .Where(x => !string.IsNullOrWhiteSpace(x.CountryName) && x.CountryName != "Unknown")
        //            .Select(x => x.CountryName)
        //            .Distinct()
        //            .Count(),
        //        packages
        //            .Where(x => !string.IsNullOrWhiteSpace(x.CityName) && x.CityName != "Unknown")
        //            .Select(x => x.CityName)
        //            .Distinct()
        //            .Count()
        //    );
        //}

        public async Task<ResponseModel> InActiveExpPackage()
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                var today = DateTime.Today;
                var slabData = _Dbcontext.Package_Slab.Where(s => s.StatusFlag).GroupBy(s => s.PackageId)
                    .Select(g => new
                    {
                        PackageId = g.Key,
                        MaxToDate = g.Max(s => s.ToDate)
                    }).ToList();

                var expiredPackageIds = slabData.Where(s => s.MaxToDate < today).Select(s => s.PackageId).ToList();

                if (expiredPackageIds.Any())
                {
                    var packagesToInactivate = _Dbcontext.Package_Details.Where(p => expiredPackageIds.Contains(p.PackageId) && p.StatusFlag).ToList();

                    if (packagesToInactivate.Any())
                    {
                        foreach (var package in packagesToInactivate)
                        {
                            package.StatusFlag = false;
                        }

                        await _Dbcontext.SaveChangesAsync();

                        var inactivatedIds = string.Join(",", packagesToInactivate.Select(p => p.PackageId));

                        responseModel.Status = StatusEnums.success.ToString();
                        responseModel.Data = inactivatedIds;
                        responseModel.Message = $"Inactivated {packagesToInactivate.Count} expired packages successfully. PackageIds: {inactivatedIds}";
                    }
                    else
                    {
                        responseModel.Status = StatusEnums.success.ToString();
                        responseModel.Data = "";
                        responseModel.Message = "No active packages found to inactivate, even though slabs are expired.";
                    }
                }
                else
                {
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Data = "";
                    responseModel.Message = "No expired packages found to inactivate.";
                }

            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Data = "";
                responseModel.Message = ex.Message;
            }
            return responseModel;
        }

        public ResponseModel UpdatePackageStatus(int PackageId, bool NewStatus)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var package = _Dbcontext.Package_Details.Find(PackageId);
                if (package == null)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Package not found.";
                    return responseModel;
                }

                package.StatusFlag = NewStatus;
                package.UpdatedOn = DateTime.Now;
                package.UpdatedBy = GetCurrentUser();
                try
                {
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Package status changed successfully.";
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
        public ResponseModel packageCityDetailsList()
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                var result = _Dbcontext.PackageCityDetail
           .FromSqlRaw($@"
                SELECT p.PackageCityDetailId, p.PackageType, p.BannerImage, p.BestTimeToVisit,
                       p.CityId, p.CountryId, p.CreatedDate, p.Status, p.slug,
                       c.Name AS CountryName, ct.Name AS CityName
                FROM PackageCityDetail p
                JOIN {Commondbname}..TP_CountryMaster c ON p.CountryId = c.ID
                JOIN {Commondbname}..TP_CityMaster ct ON p.CityId = ct.Id
            ").ToList();
                responseModel.Data = result;
            }
            catch (Exception ex)
            {

            }
            return responseModel;
        }
        public ResponseModel packageCityDetailsCreate(PackageCityDetail model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.PackageCityDetailId == 0) // Add Mode
                {
                    model.Status = true;
                    model.CreatedDate = DateTime.Now;
                    model.CreatedBy = GetCurrentUser();
                    _Dbcontext.PackageCityDetail.Add(model);
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Add successfully";
                }
                else // Edit Mode
                {
                    var existingPackageType = _Dbcontext.PackageCityDetail.FirstOrDefault(p => p.PackageCityDetailId == model.PackageCityDetailId);
                    if (existingPackageType == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Package city detail not found";
                        return responseModel;
                    }
                    existingPackageType.UpdatedBy = GetCurrentUser();
                    existingPackageType.UpdatedOn = DateTime.Now;
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "update successfully";
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;

        }

        public ResponseModel GetCreatedPackagesCountry()
        {
            ResponseModel model = new ResponseModel();
            try
            {
                SqlParameter[] para = new SqlParameter[] { };

                DbConnection db = new DbConnection();
                string connectionString = _configuration.GetConnectionString("HolidayConnection");

                var response = new List<Countryviewmodel>();
                var dataset = db.GetDataSet("GetCreatePackageCountryList", para, connectionString);

                if (dataset != null && dataset.Tables.Count > 0)
                {
                    response = dataset.Tables[0].AsEnumerable().Select(row => new Countryviewmodel
                    {
                        ID = row.Field<int>("ID"),
                        Name = row.Field<string>("Name")
                    }).ToList();

                    model.Data = response;
                    model.Message = "Data retrieved successfully.";
                }
                else
                {

                    model.Message = "No data found.";
                }
            }
            catch (Exception ex)
            {
                model.Message = ex.Message;
            }

            return model;
        }
        public ResponseModel GetCreatedPackagesCity(int CountryId)
        {
            ResponseModel model = new ResponseModel();
            try
            {
                SqlParameter[] para = new SqlParameter[] {
                     new SqlParameter("@CountryId", CountryId)
                };

                DbConnection db = new DbConnection();
                string connectionString = _configuration.GetConnectionString("HolidayConnection");

                var response = new List<Cityviewmodel>();
                var dataset = db.GetDataSet("GetCreatePackageCityList", para, connectionString);

                if (dataset != null && dataset.Tables.Count > 0)
                {
                    response = dataset.Tables[0].AsEnumerable().Select(row => new Cityviewmodel
                    {
                        ID = row.Field<int>("ID"),
                        Name = row.Field<string>("Name")
                    }).ToList();

                    model.Data = response;
                    model.Message = "Data retrieved successfully.";
                }
                else
                {

                    model.Message = "No data found.";
                }
            }
            catch (Exception ex)
            {
                model.Message = ex.Message;
            }

            return model;
        }

        public async Task<ResponseModel> GetAllDisc()
        {
            ResponseModel model = new ResponseModel();
            try
            {
                var result = await _Dbcontext.DiscoverOpt.ToListAsync();
                if (result.Any())
                {
                    model.Status = StatusEnums.success.ToString();
                    model.Message = "Data retrieved successfully.";
                    model.Data = result;
                }
                else
                {
                    model.Status = StatusEnums.error.ToString();
                    model.Message = "No records found.";
                }
            }
            catch (Exception ex)
            {
                model.Status = StatusEnums.error.ToString();
                model.Message = ex.Message;
            }
            return model;
        }

        public async Task<ResponseModel> GetDiscByIdAsync(int id)
        {
            ResponseModel model = new ResponseModel();
            try
            {
                var discoverOpt = await _Dbcontext.DiscoverOpt.FindAsync(id);
                if (discoverOpt != null)
                {
                    model.Status = StatusEnums.success.ToString();
                    model.Message = "Record found.";
                    model.Data = discoverOpt;
                }
                else
                {
                    model.Status = StatusEnums.error.ToString();
                    model.Message = "Record not found.";
                }
            }
            catch (Exception ex)
            {
                model.Status = StatusEnums.error.ToString();
                model.Message = ex.Message;
            }
            return model;
        }

        public ResponseModel DiscAddAsync(DiscoverOpt discoverOpt)
        {
            ResponseModel model = new ResponseModel();
            try
            {
                _Dbcontext.DiscoverOpt.AddAsync(discoverOpt);
                _Dbcontext.SaveChangesAsync();
                model.Status = StatusEnums.success.ToString();
                model.Message = "Record added successfully.";
                model.Data = discoverOpt;
            }
            catch (Exception ex)
            {
                model.Status = StatusEnums.error.ToString();
                model.Message = ex.Message;
            }
            return model;
        }

        public ResponseModel UpdateDiscAsync(DiscoverOpt discoverOpt)
        {
            ResponseModel model = new ResponseModel();
            try
            {
                _Dbcontext.DiscoverOpt.Update(discoverOpt);
                _Dbcontext.SaveChangesAsync();
                model.Status = StatusEnums.success.ToString();
                model.Message = "Record updated successfully.";
                model.Data = discoverOpt;
            }
            catch (Exception ex)
            {
                model.Status = StatusEnums.error.ToString();
                model.Message = ex.Message;
            }
            return model;
        }

        public async Task<ResponseModel> DeleteDiscAsync(int id)
        {
            ResponseModel model = new ResponseModel();
            try
            {
                var discoverOpt = await _Dbcontext.DiscoverOpt.FindAsync(id);
                if (discoverOpt != null)
                {
                    discoverOpt.UpdatedOn = DateTime.Now;
                    discoverOpt.UpdatedBy = GetCurrentUser();
                    _Dbcontext.DiscoverOpt.Remove(discoverOpt);
                    await _Dbcontext.SaveChangesAsync();
                    model.Status = StatusEnums.success.ToString();
                    model.Message = "Record deleted successfully.";
                }
                else
                {
                    model.Status = StatusEnums.error.ToString();
                    model.Message = "Record not found.";
                }
            }
            catch (Exception ex)
            {
                model.Status = StatusEnums.error.ToString();
                model.Message = ex.Message;
            }
            return model;
        }

        public ResponseModel CreatePage(Package_DynamicPage dynamicPage)
        {
            ResponseModel model = new ResponseModel();
            try
            {
                _Dbcontext.Package_DynamicPage.AddAsync(dynamicPage);
                _Dbcontext.SaveChangesAsync();
                model.Status = StatusEnums.success.ToString();
                model.Message = "Record added successfully.";
                model.Data = dynamicPage;
            }
            catch (Exception ex)
            {
                model.Status = StatusEnums.error.ToString();
                model.Message = ex.Message;
            }
            return model;
        }

        public async Task<ResponseModel> GetAllPage()
        {
            ResponseModel model = new ResponseModel();
            try
            {
                var result = await _Dbcontext.Package_DynamicPage.ToListAsync();
                if (result.Any())
                {
                    model.Status = StatusEnums.success.ToString();
                    model.Message = "Data retrieved successfully.";
                    model.Data = result;
                }
                else
                {
                    model.Status = StatusEnums.error.ToString();
                    model.Message = "No records found.";
                }
            }
            catch (Exception ex)
            {
                model.Status = StatusEnums.error.ToString();
                model.Message = ex.Message;
            }
            return model;
        }


        #region Country/City wise Pages For Holiday
        public ResponseModel SavePage(CountryCityDynamicPage model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                model.Name = model.Name?.Trim();
                model.Slug = GenerateSlug(model.Slug).ToLower().Trim();

                // Check if CountryCityDynamicPage or Slug already exists
                bool isDuplicate = _Dbcontext.CountryCityDynamicPage
                    .AsNoTracking()
                    .Any(p => (p.Name.ToLower() == model.Name.ToLower() && p.Slug.ToLower() == model.Slug.ToLower() && p.CountryEnum == model.CountryEnum));

                if (isDuplicate && model.Id <= 0)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Page Name or Slug already exists.";
                    return responseModel;
                }

                if (model.Id == 0) // Add Mode
                {
                    var newPage = new CountryCityDynamicPage
                    {
                        Name = model.Name,
                        Slug = model.Slug,
                        CountryEnum = model.CountryEnum,
                        StatusFlag = true,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now,
                    };

                    _Dbcontext.CountryCityDynamicPage.Add(newPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _Dbcontext.CountryCityDynamicPage
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Page not found";
                        return responseModel;
                    }

                    existingPackageCity.Name = model.Name;
                    existingPackageCity.CountryEnum = model.CountryEnum;
                    existingPackageCity.UpdatedBy = GetCurrentUser();
                    existingPackageCity.UpdatedOn = DateTime.Now;
                }

                try
                {
                    _Dbcontext.SaveChanges();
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
        public ResponseModel CountryCityDynamicPageBannerImages(CountryCityDynamicPageBannerImages model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.Id == 0) // Add Mode
                {
                    var newbannerPage = new CountryCityDynamicPageBannerImages
                    {
                        PageId = model.PageId,
                        Title = model.Title,
                        imageURL = model.imageURL,
                        imageAlt = model.imageAlt,
                        ButtonURL = model.ButtonURL,
                        ButtonTitle = model.ButtonTitle,
                        statusflag = true,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now,
                    };

                    _Dbcontext.CountryCityDynamicPageBannerImages.Add(newbannerPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _Dbcontext.CountryCityDynamicPageBannerImages
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Banner not found";
                        return responseModel;
                    }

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
                    _Dbcontext.SaveChanges();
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
        public ResponseModel CountryCityDynamicPageRaating(CountryCityDynamicPageRaating model)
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
                    var newRatingPage = new CountryCityDynamicPageRaating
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

                    _Dbcontext.CountryCityDynamicPageRaating.Add(newRatingPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _Dbcontext.CountryCityDynamicPageRaating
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
                    _Dbcontext.SaveChanges();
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
        public ResponseModel CountryCityDynamicPageHeading(CountryCityDynamicPageHeading model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.Id == 0) // Add Mode
                {
                    var newHeadingPage = new CountryCityDynamicPageHeading
                    {
                        PageId = model.PageId,
                        Title = model.Title,
                        Description = model.Description,
                        statusflag = true,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now,
                    };

                    _Dbcontext.CountryCityDynamicPageHeading.Add(newHeadingPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _Dbcontext.CountryCityDynamicPageHeading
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
                    _Dbcontext.SaveChanges();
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
        public ResponseModel CountryCityDynamicPagePackage(CountryCityDynamicPagePackage model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                //model.Title = model.Title?.Trim();
                //model.Slug = GenerateSlug(model.Slug).ToLower().Trim();

                // Check if CountryCityDynamicPage or Slug already exists
                //bool isDuplicate = _Dbcontext.CountryCityDynamicPagePackage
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
                    var newHeadingPage = new CountryCityDynamicPagePackage
                    {
                        PageId = model.PageId,
                        Title = model.Title,
                        Data = model.Data,
                        statusflag = true,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now,
                    };

                    _Dbcontext.CountryCityDynamicPagePackage.Add(newHeadingPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _Dbcontext.CountryCityDynamicPagePackage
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
                    _Dbcontext.SaveChanges();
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
        public List<CountryCityDynamicPageFAQ> GetPageFAQs(int pageId)
        {
            List<CountryCityDynamicPageFAQ> fAQs = new List<CountryCityDynamicPageFAQ>();
            fAQs = _Dbcontext.CountryCityDynamicPageFAQ.Where(f => f.PageId == pageId && f.StatusFlag == true).ToList();

            return fAQs;
        }
        public ResponseModel SaveFAQs(List<CountryCityDynamicPageFAQ> faqs)
        {
            var response = new ResponseModel();
            try
            {
                var PageId = faqs.First().PageId;

                var existingfaq = _Dbcontext.CountryCityDynamicPageFAQ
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
                        _Dbcontext.CountryCityDynamicPageFAQ.Update(existingDesc);
                        _Dbcontext.SaveChanges();
                    }
                    else
                    {
                        // Insert new record
                        CountryCityDynamicPageFAQ ent = new CountryCityDynamicPageFAQ();
                        ent.PageId = PageId;
                        ent.Question = newDesc.Question;
                        ent.Answer = newDesc.Answer;
                        ent.StatusFlag = true;
                        ent.CreatedOn = DateTime.Now;
                        ent.CreatedBy = GetCurrentUser();
                        _Dbcontext.Add(ent);
                        _Dbcontext.SaveChanges();
                    }
                }
                _Dbcontext.SaveChanges();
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

        public async Task<HolidayMaster?> GetHolidayMasterByIdAsync(int id)
        {
            return await _Dbcontext.HolidayMaster
                .Where(p => p.Id == id)
                .Select(p => new HolidayMaster
                {
                    Id = p.Id,
                    CountryEnum = p.CountryEnum,
                    CountryId = p.CountryId,
                    ImageURL = p.ImageURL,
                    Visa = p.Visa,
                    Slug = p.Slug,
                    Statusflag = p.Statusflag
                })
                .FirstOrDefaultAsync(); // Use async version
        }
        public List<CountryMasterEnt> GetCountryByPackageOrigan(bool IsIndia, bool IsUAE)
        {
            // Get distinct country IDs based on conditions
            var countryIds = (
                from p in _Dbcontext.Package_Details
                join pc in _Dbcontext.Package_CityMap on p.PackageId equals pc.PackageId into pcJoin
                from pc in pcJoin.DefaultIfEmpty()
                join pcm in _Dbcontext.Package_CityMaster on pc.CityId equals pcm.CityId into pcmJoin
                from pcm in pcmJoin.DefaultIfEmpty()
                where p.IsIndia == IsIndia
                      && p.IsUAE == IsUAE
                      && pc.StatusFlag == true
                      && p.StatusFlag == true
                group pcm by pcm.CountryId into g
                select g.Key
            ).ToList();

            // Fetch country details from master table
            var result = _context.TP_CountryMaster
                .Where(c => countryIds.Contains(c.ID))
                .Select(c => new CountryMasterEnt
                {
                    ID = c.ID,
                    Name = c.Name ?? string.Empty,
                    CountryCode = c.CountryCode ?? string.Empty,
                    Slug = c.Slug ?? string.Empty,
                    Nationality = c.Nationality ?? string.Empty,
                    MobileCode = c.MobileCode ?? 0
                })
                .ToList();

            return result;
        }

        public List<CountryMasterEnt> PackagecountrylistwithoutOrigin()
        {
            // Get distinct country IDs based on conditions
            var countryIds = (
                from p in _Dbcontext.Package_Details
                join pc in _Dbcontext.Package_CityMap on p.PackageId equals pc.PackageId into pcJoin
                from pc in pcJoin.DefaultIfEmpty()
                join pcm in _Dbcontext.Package_CityMaster on pc.CityId equals pcm.CityId into pcmJoin
                from pcm in pcmJoin.DefaultIfEmpty()
                where pc.StatusFlag == true
                      && p.StatusFlag == true
                group pcm by pcm.CountryId into g
                select g.Key
            ).ToList();

            // Fetch country details from master table
            var result = _context.TP_CountryMaster
                .Where(c => countryIds.Contains(c.ID))
                .Select(c => new CountryMasterEnt
                {
                    ID = c.ID,
                    Name = c.Name ?? string.Empty,
                    CountryCode = c.CountryCode ?? string.Empty,
                    Slug = c.Slug ?? string.Empty,
                    Nationality = c.Nationality ?? string.Empty,
                    MobileCode = c.MobileCode ?? 0
                })
                .ToList();

            return result;
        }
        public ResponseModel SaveHolidayMasterData(HolidayMaster model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.Id == 0) // Add Mode
                {
                    var newbannerPage = new HolidayMaster
                    {
                        CountryEnum = model.CountryEnum,
                        CountryId = model.CountryId,
                        ImageURL = model.ImageURL,
                        Slug = model.Slug,
                        Visa = model.Visa,
                        Statusflag = true,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now,
                    };

                    _Dbcontext.HolidayMaster.Add(newbannerPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _Dbcontext.HolidayMaster
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Holiday master not found";
                        return responseModel;
                    }

                    existingPackageCity.CountryEnum = model.CountryEnum;
                    existingPackageCity.CountryId = model.CountryId;
                    existingPackageCity.ImageURL = string.IsNullOrEmpty(model.ImageURL) ? existingPackageCity.ImageURL : model.ImageURL;
                    existingPackageCity.Slug = model.Slug;
                    existingPackageCity.Visa = model.Visa;
                    existingPackageCity.UpdatedOn = DateTime.Now;
                    existingPackageCity.UpdatedBy = GetCurrentUser();
                }

                try
                {
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.Id == 0 ? "Holiday Master Added successfully" : "Holiday Master Updated successfully";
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
        public List<HolidayMaster> GetHolidayMasterList()
        {
            try
            {
                return _Dbcontext.HolidayMaster.ToList();
            }
            catch (Exception)
            {
                return new List<HolidayMaster>(); // Return an empty list in case of error
            }
        }

        #region Package Feature
        public ResponseModel GetPackageFeatureById(int id)
        {
            var response = new ResponseModel();
            try
            {
                var facility = _Dbcontext.PackageFeature.FirstOrDefault(f => f.FeatureId == id);
                if (facility == null)
                {
                    response.Status = "Error";
                    response.Data = null;
                    response.Message = "Package Feature not found.";
                }
                else
                {
                    response.Status = "Success";
                    response.Data = facility;
                    response.Message = "Package Feature retrieved successfully.";
                }
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "Error retrieving Feature: " + ex.Message;
            }
            return response;
        }
        public ResponseModel AddOrUpdatePackageFeature(PackageFeature PackageFeature)
        {
            var response = new ResponseModel();
            string UpdatedFileName = "";
            try
            {
                // Check if PackageTypeName or Slug already exists

                PackageFeature.FeatureName = PackageFeature.FeatureName?.Trim();
                // Check if the entity already exists based on its ID
                if (PackageFeature.FeatureId == 0)
                {
                    bool isDuplicate = _Dbcontext.PackageFeature
                    .Any(p => (p.FeatureName == PackageFeature.FeatureName));

                    if (isDuplicate)
                    {
                        response.Status = StatusEnums.error.ToString();
                        response.Message = "Feature Name already exists.";
                        return response;
                    }
                    var newPackageFeature = new PackageFeature
                    {
                        FeatureName = PackageFeature.FeatureName,
                        Status = true,
                        Icon = "",
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now,
                    };

                    _Dbcontext.PackageFeature.Add(newPackageFeature);
                    _Dbcontext.SaveChanges();
                    newPackageFeature.Icon = PackageFeature.Icon.Replace("@ID", newPackageFeature.FeatureId.ToString());
                    _Dbcontext.SaveChanges();
                    UpdatedFileName = newPackageFeature.Icon;
                    // If the ID is 0, consider this a new entity and add it.
                    //_Dbcontext.PackageFeature.Add(PackageFeature);
                    response.Message = "Package Feature added successfully.";
                }
                else
                {
                    // Otherwise, try to find the existing record.
                    var existingType = _Dbcontext.PackageFeature.FirstOrDefault(st => st.FeatureId == PackageFeature.FeatureId);
                    if (existingType == null)
                    {
                        // If not found, treat it as a new entity.
                        _Dbcontext.PackageFeature.Add(PackageFeature);
                        response.Message = "Package Feature added successfully.";
                    }
                    else
                    {
                        // Update properties on the existing entity.
                        existingType.FeatureName = PackageFeature.FeatureName;
                        existingType.UpdatedOn = DateTime.Now;
                        existingType.UpdatedBy = GetCurrentUser();
                        //existingType.Icon = PackageFeature.Icon;
                        //existingType.Status = PackageFeature.Status;
                        if (PackageFeature.Icon != "")
                        {
                            existingType.Icon = PackageFeature.Icon;
                        }
                        // If there are additional properties to update, do so here.
                        response.Message = "Package Feature updated successfully.";
                    }
                    UpdatedFileName = PackageFeature.Icon;
                    // Persist changes in the database.
                    _Dbcontext.SaveChanges();
                }


                response.Status = "Success";
                response.Data = UpdatedFileName;
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while adding/updating the Package Feature: " + ex.Message;
            }

            return response;
        }


        public ResponseModel GetPackageFeature()
        {
            var response = new ResponseModel();
            try
            {
                // Retrieve all Package types from the PackageDBContext
                var PackageFeature = _Dbcontext.PackageFeature.Select(st => new PackageFeatureList
                {
                    FeatureId = st.FeatureId,  // Include other necessary columns
                    FeatureName = st.FeatureName,
                    Icon = st.Icon,
                    Status = st.Status ? "Active" : "In-Active"
                }).ToList();

                response.Status = "Success";
                response.Data = PackageFeature;
                response.Message = "Package Feature retrieved successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while retrieving the Package Feature: " + ex.Message;
            }

            return response;
        }

        public ResponseModel DeletePackageFeature(int id)
        {
            var response = new ResponseModel();
            try
            {
                // Find the Package type by its ID
                var PackageFeature = _Dbcontext.PackageFeature.FirstOrDefault(st => st.FeatureId == id);
                if (PackageFeature == null)
                {
                    response.Status = "Error";
                    response.Data = null;
                    response.Message = "Package Feature not found.";
                    return response;
                }

                // Remove the entity from the DbSet and save changes
                _Dbcontext.PackageFeature.Remove(PackageFeature);
                _Dbcontext.SaveChanges();

                response.Status = "Success";
                response.Data = PackageFeature;
                response.Message = "Package Feature deleted successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while deleting the Package Feature: " + ex.Message;
            }

            return response;
        }
        public PackageFeature GetPackageFeaturebyId(int id)
        {
            var PackageFeature = _Dbcontext.PackageFeature
              .Where(p => p.FeatureId == id)
              .Select(c => new PackageFeature
              {
                  FeatureId = c.FeatureId,
                  FeatureName = c.FeatureName,
                  Icon = c.Icon,
                  Status = c.Status
              })
              .FirstOrDefault();
            return PackageFeature;
        }
        public ResponseModel UpdatePackageFeatureStatus(int Id, bool NewStatus)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var Packagetype = _Dbcontext.PackageFeature.Find(Id);
                if (Packagetype == null)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Feature not found.";
                    return responseModel;
                }

                Packagetype.Status = NewStatus;
                Packagetype.UpdatedOn = DateTime.Now;
                Packagetype.UpdatedBy = GetCurrentUser();

                try
                {
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Feature status changed successfully.";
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
        public ResponseModel UpdateHolidayMasterStatus(int Id, bool NewStatus)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var Packagetype = _Dbcontext.HolidayMaster.Find(Id);
                if (Packagetype == null)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Holiday master not found.";
                    return responseModel;
                }

                Packagetype.Statusflag = NewStatus;
                Packagetype.UpdatedOn = DateTime.Now;
                Packagetype.UpdatedBy = GetCurrentUser();
                try
                {
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Holiday master status changed successfully.";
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
        #endregion Package Feature

        #region GetCurrentUser
        public int GetCurrentUser()
        {
            var employeeIdStr = _contextAccessor?.HttpContext?.Session.GetString("EmployeeId");

            if (int.TryParse(employeeIdStr, out int userId))
            {
                return userId;
            }
            return 0;
        }
        #endregion


        #region Best Time to Visit
        public Package_BestTimeToVisitMst GetBestTimeToVisitMstById(int id)
        {
            var packageType = _Dbcontext.Package_BestTimeToVisitMst
              .FirstOrDefault(p => p.Id == id);
            return packageType;
        }

        public ResponseModel SaveBestTimeToVisit(Package_BestTimeToVisitMst model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                bool isDuplicate = _Dbcontext.Package_BestTimeToVisitMst
                    .Any(p => p.Month == model.Month && p.CountryEnum == model.CountryEnum && p.Id != model.Id);

                if (isDuplicate)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Data already exists.";
                    return responseModel;
                }

                if (model.Id == 0) // Add Mode
                {
                    var newPackageType = new Package_BestTimeToVisitMst
                    {
                        CountryEnum = model.CountryEnum,
                        Month = model.Month,
                        CityIds = model.CityIds ?? string.Empty,
                    };
                    _Dbcontext.Package_BestTimeToVisitMst.Add(newPackageType);
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Data Added successfully";
                }
                else // Edit Mode
                {
                    var existingPackageType = _Dbcontext.Package_BestTimeToVisitMst.FirstOrDefault(p => p.Id == model.Id);
                    if (existingPackageType == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "data not found";
                        return responseModel;
                    }

                    existingPackageType.Month = model.Month;
                    existingPackageType.CountryEnum = model.CountryEnum;
                    existingPackageType.CityIds = model.CityIds ?? string.Empty;
                    _Dbcontext.Package_BestTimeToVisitMst.Update(existingPackageType);
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Data Updated successfully";
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;
        }

        public ResponseModel GetBestTimeToVisitMst()
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                //var packageTypes = _Dbcontext.Package_BestTimeToVisitMst.ToList();
                var cityMaster = _Dbcontext.Package_CityMaster.Where(x => x.StatusFlag).ToList();
                var bestTimes = _Dbcontext.Package_BestTimeToVisitMst
                    .AsEnumerable() // switch to in-memory to allow string split
                    .Select(x => new Package_BestTimeToVisitMst
                    {
                        Id = x.Id,
                        CountryEnum = x.CountryEnum,
                        Month = x.Month,
                        CityIds = x.CityIds,
                        CityNames = string.Join(", ",
                            x.CityIds
                             .Split(',', StringSplitOptions.RemoveEmptyEntries)
                             .Select(id => int.Parse(id))
                             .Join(cityMaster,
                                   cityId => cityId,
                                   city => city.CityId,
                                   (cityId, city) => city.CityName))
                    })
                    .ToList();

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Data = bestTimes;
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;
        }

        #endregion
    }
}
