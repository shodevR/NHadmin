using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Wordprocessing;
using Humanizer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Azure;
using Mono.TextTemplating;
using NHBackendMigration.Constant;
using NHBackendMigration.Constant;
using NHBackendMigration.Controllers;
using NHBackendMigration.Interface;
using NHBackendMigration.Migrations.ActivitiesDb;
using NHBackendMigration.Migrations.HolidayDb;
using NHBackendMigration.Migrations.StaycationDB;
using NHBackendMigration.Models;
using NHBackendMigration.Services;
using NHBackendMigration.ViewModel;
using NuGet.Protocol;
using System.Diagnostics;
using System.IO.Hashing;
using System.IO.Packaging;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Text.RegularExpressions;
using System.Threading.Tasks.Dataflow;
using static System.Reflection.Metadata.BlobBuilder;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NHBackendMigration.Repository
{
    public class ActivitiesRepository : IActivitiesRepository
    {
        private readonly ActivitiesDbContext _Dbcontext;
        private readonly CommonDbContext _context;
        public readonly IConfiguration _configuration;
        public readonly IHttpContextAccessor _contextAccessor;
        private readonly BlobStorageService _blobService;
        private const string CDN_BASE_URL = "https://blueberry.azureedge.net/";
        private readonly string _folderName = "nhmigration";

        public ActivitiesRepository(ActivitiesDbContext dbcontext, CommonDbContext context, IConfiguration configuration, IHttpContextAccessor contextAccessor, BlobStorageService blobService)
        {
            _Dbcontext = dbcontext;
            _context = context;
            _configuration = configuration;
            _contextAccessor = contextAccessor;
            _blobService = blobService;
        }

        public int GetCurrentUserId()
        {
            return Convert.ToInt32(_contextAccessor?.HttpContext?.Session.GetString("EmployeeId"));
        }


        #region MasterActivityType
        public ResponseModel GetActivitiesTypeForDropDown()
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                var ActivitiesType = _Dbcontext.ActivitiesType
               .Where(p => p.StatusFlag == true).OrderByDescending(p => p.ActivityTypeId)
               .Select(c => new ActivitiesTypeDTO
               {
                   ActivityTypeId = c.ActivityTypeId,
                   ActivityTypeName = c.ActivityTypeName,
                   Slug = c.Slug

               })
               .ToList();

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Data = ActivitiesType;
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;
        }
        public ResponseModel GetActivitiesType()
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                var ActivitiesType = _Dbcontext.ActivitiesType
               .Select(c => new ActivitiesTypeDTO
               {
                   ActivityTypeId = c.ActivityTypeId,
                   ActivityTypeName = c.ActivityTypeName,
                   Slug = c.Slug,
                   ImagePath = c.ImagePath,
                   ImageLogoPath = c.ImageLogoPath

               })
               .ToList();

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Data = ActivitiesType;
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;
        }



        private string CreateActivitiesTypeSlug(string Slug)
        {

            if (string.IsNullOrWhiteSpace(Slug))
                return string.Empty;

            // Replace special characters with '-'
            string urlSlug = ReplaceSpecialCharacters(Slug, '-');
            urlSlug = urlSlug.ToLower();

            string generatedUrlSlug = urlSlug;
            int index = 1;

            // Check if slug exists in the database and append an index if needed
            while (_Dbcontext.ActivitiesType.Any(p => p.Slug == urlSlug))
            {
                urlSlug = $"{generatedUrlSlug}-{index}";
                index++;
            }
            return urlSlug;
        }
        public ResponseModel SaveActivitiesType(ActivitiesTypeDTO model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                // Check if the provided slug already exists for a different package
                bool existingActivityTypeName = _Dbcontext.ActivitiesType.Any(a => a.ActivityTypeName == model.ActivityTypeName && a.ActivityTypeId != model.ActivityTypeId);
                if (existingActivityTypeName)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Activity Type Name already exists.";
                    return responseModel;
                }

                // Check if the provided slug already exists for a different package
                bool existingSlug = _Dbcontext.ActivitiesType.Any(a => a.Slug == model.Slug && a.ActivityTypeId != model.ActivityTypeId);
                if (existingSlug)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Slug already exists for another Activities Type.";
                    return responseModel;
                }

                if (model.ActivityTypeId == 0)
                {
                    var newActivitiesActivityType = new ActivitiesType
                    {
                        ActivityTypeName = model.ActivityTypeName,
                        Slug = string.IsNullOrWhiteSpace(model.Slug) ? CreateActivitiesTypeSlug(model.ActivityTypeName) : model.Slug, // Generate slug only if empty 
                        ImagePath = model.ImagePath ?? "",
                        ImageLogoPath = model.ImageLogoPath ?? "",
                        StatusFlag = true,
                        CreatedBy = GetCurrentUserId(),
                        CreatedOn = DateTime.Now
                    };

                    _Dbcontext.ActivitiesType.Add(newActivitiesActivityType);
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Activity Type Added successfully";
                }
                else
                {
                    var existingActivitiesActivityType = _Dbcontext.ActivitiesType.FirstOrDefault(p => p.ActivityTypeId == model.ActivityTypeId);

                    if (existingActivitiesActivityType == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Activity Type not found";
                        return responseModel;
                    }

                    existingActivitiesActivityType.ActivityTypeName = model.ActivityTypeName;
                    existingActivitiesActivityType.Slug = string.IsNullOrWhiteSpace(model.Slug) ? CreateActivitiesTypeSlug(model.ActivityTypeName) : model.Slug;
                    existingActivitiesActivityType.ImagePath = model.ImagePath ?? "";
                    existingActivitiesActivityType.ImageLogoPath = model.ImageLogoPath ?? "";
                    existingActivitiesActivityType.UpdatedBy = GetCurrentUserId();
                    existingActivitiesActivityType.UpdatedOn = DateTime.Now;
                    _Dbcontext.SaveChanges();

                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Activities Type Updated successfully";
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

        #region MasterCancellationPolicy
        public ResponseModel GetCancellationPolicy()
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                var CancellationPolicy = _Dbcontext.ActivitiesCancellationPolicy
               .Select(c => new ActivitiesCancellationPolicyDTO
               {
                   CancellationPolicyId = c.CancellationPolicyId,
                   CancellationPolicyName = c.CancellationPolicyName,
                   CPDescription = c.CPDescription ?? "",
                   ImagePath = c.ImagePath

               })
               .ToList();

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Data = CancellationPolicy;
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;
        }
        public ResponseModel SaveCancellationPolicy(ActivitiesCancellationPolicyDTO model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                // Check if the provided Cancellation Policy already exists for a different
                bool existingPolicyName = _Dbcontext.ActivitiesCancellationPolicy.Any(c => c.CancellationPolicyName == model.CancellationPolicyName && c.CancellationPolicyId != model.CancellationPolicyId);

                if (existingPolicyName)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Activities Cancellation Policy already exists.";
                    return responseModel;
                }

                if (model.CancellationPolicyId == 0) // Add Mode
                {
                    var newCancellation = new ActivitiesCancellationPolicy
                    {
                        CancellationPolicyName = model.CancellationPolicyName,
                        StatusFlag = true,
                        CPDescription = model.CPDescription ?? "",
                        ImagePath = model.ImagePath,
                        CreatedBy = GetCurrentUserId(),
                        CreatedOn = DateTime.Now
                    };
                    _Dbcontext.ActivitiesCancellationPolicy.Add(newCancellation);
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Activities Cancellation Policy added successfully.";
                }
                else // Edit Mode
                {
                    var existingCancellation = _Dbcontext.ActivitiesCancellationPolicy.FirstOrDefault(p => p.CancellationPolicyId == model.CancellationPolicyId);
                    if (existingCancellation == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Activities Cancellation Policy not found.";
                        return responseModel;
                    }

                    existingCancellation.CancellationPolicyName = model.CancellationPolicyName;
                    existingCancellation.CPDescription = model.CPDescription ?? "";
                    existingCancellation.ImagePath = model.ImagePath ?? "";
                    existingCancellation.UpdatedBy = GetCurrentUserId();
                    existingCancellation.UpdatedOn = DateTime.Now;

                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Activities Cancellation Policy updated successfully.";
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;
        }

        #endregion

        #region MasterIncludes
        public ResponseModel GetIncludesType()
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                var IncludesType = _Dbcontext.ActivitiesIncludesType
               .Select(c => new ActivitiesIncludesTypeDTO
               {
                   IncludesTypeId = c.IncludesTypeId,
                   IncludesTypeName = c.IncludesTypeName,
                   ImagePath = c.IncludesImagePath,
                   StatusFlag = c.StatusFlag
               })
               .ToList();

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Data = IncludesType;
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;
        }
        
        public ResponseModel ToggleIncludesStatus(int id, bool status)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                var includeType = _Dbcontext.ActivitiesIncludesType.FirstOrDefault(c => c.IncludesTypeId == id);
                if (includeType != null)
                {
                    includeType.StatusFlag = status;
                    _Dbcontext.SaveChanges();

                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Status updated successfully";
                }
                else
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Record not found";
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }

            return responseModel;
        }
        public ResponseModel SaveIncludesType(ActivitiesIncludesTypeDTO model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                // Check if IncludesTypeName already exists in IncludesType table
                bool isDuplicate = _Dbcontext.ActivitiesIncludesType
                    .Any(p => p.IncludesTypeName == model.IncludesTypeName && p.IncludesTypeId != model.IncludesTypeId);

                if (isDuplicate)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Activities Includes already exists.";
                    return responseModel;
                }

                if (model.IncludesTypeId == 0) // Add Mode
                {
                    var newCancellation = new ActivitiesIncludesType
                    {
                        IncludesTypeName = model.IncludesTypeName,
                        StatusFlag = true,
                        IncludesImagePath = model.ImagePath ?? "",
                        CreatedBy = GetCurrentUserId(),
                        CreatedOn = DateTime.Now
                    };
                    _Dbcontext.ActivitiesIncludesType.Add(newCancellation);
                    _Dbcontext.SaveChanges();

                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Activities Includes added successfully.";
                }
                else
                {
                    var existingCancellation = _Dbcontext.ActivitiesIncludesType.FirstOrDefault(p => p.IncludesTypeId == model.IncludesTypeId);
                    if (existingCancellation == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Activities Includes not found.";
                        return responseModel;
                    }

                    existingCancellation.IncludesImagePath = model.ImagePath ?? "";
                    existingCancellation.IncludesTypeName = model.IncludesTypeName;
                    existingCancellation.UpdatedOn = DateTime.Now;
                    existingCancellation.UpdatedBy = GetCurrentUserId();
                    _Dbcontext.SaveChanges();


                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Activities Includes updated successfully.";
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;
        }
        #endregion

        #region MasterTransfer
        public ResponseModel GetActivitiesTransfersMaster()
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                var ActivitiesTransfersMaster = _Dbcontext.ActivitiesTransfersMaster
               .Select(c => new ActivitiesTransfersMasterDTO
               {
                   TransferId = c.TransferId,
                   TransferName = c.TransferName,
                   IsPriceAllowed = c.IsPriceAllowed,
                   IsPaxAllowed = c.IsPaxAllowed,
               })
               .ToList();

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Data = ActivitiesTransfersMaster;
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;
        }

        public ResponseModel SaveActivitiesTransfersMaster(ActivitiesTransfersMasterDTO model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                // Check if TransferName already exists in ActivitiesTransfersMaster table
                bool isDuplicate = _Dbcontext.ActivitiesTransfersMaster
                    .Any(p => p.TransferName == model.TransferName && p.TransferId != model.TransferId);

                if (isDuplicate)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Activities Transfer already exists.";
                    return responseModel;
                }

                if (model.IsPriceAllowed == false && model.IsPaxAllowed == true)
                {
                    model.IsPriceAllowed = false;
                    model.IsPaxAllowed = false;
                }

                if (model.TransferId == 0) // Add Mode
                {
                    var newCancellation = new ActivitiesTransfersMaster
                    {
                        TransferName = model.TransferName,
                        IsPriceAllowed = model.IsPriceAllowed,
                        IsPaxAllowed = model.IsPaxAllowed,
                        StatusFlag = true,
                        CreatedBy = GetCurrentUserId(),
                        CreatedOn = DateTime.Now
                    };
                    _Dbcontext.ActivitiesTransfersMaster.Add(newCancellation);
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Activities Transfer added successfully.";
                }
                else // Edit Mode
                {
                    var existingCancellation = _Dbcontext.ActivitiesTransfersMaster.FirstOrDefault(p => p.TransferId == model.TransferId);
                    if (existingCancellation == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Activities Transfer not found.";
                        return responseModel;
                    }

                    existingCancellation.TransferName = model.TransferName;
                    existingCancellation.IsPriceAllowed = model.IsPriceAllowed;
                    existingCancellation.IsPaxAllowed = model.IsPaxAllowed;
                    existingCancellation.UpdatedBy = GetCurrentUserId();
                    existingCancellation.UpdatedOn = DateTime.Now;
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Activities Transfer updated successfully.";
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;
        }

        #endregion

        #region MasterState / MasterCity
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
        public ResponseModel GetActivitiesStates(int CountryId)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                var stateMaster = _Dbcontext.ActivitiesStates
                .Where(c => c.CountryId == CountryId)
                .Select(c => new ActivitiesStatesDTO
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
        public ResponseModel SaveActivitiesState(ActivitiesStatesDTO model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                // Check if the provided slug already exists for a different 
                bool existingStateName = _Dbcontext.ActivitiesStates.Any(a => a.Name == model.Name && a.Id != model.Id && a.CountryId == model.CountryId);
                if (existingStateName)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "State Name already exists.";
                    return responseModel;
                }

                // Check if the provided slug already exists for a different package
                bool existingSlug = _Dbcontext.ActivitiesStates.Any(a => a.Slug == model.Slug && a.Id != model.Id && a.CountryId == model.CountryId);
                if (existingSlug)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Slug already exists for State.";
                    return responseModel;
                }

                if (model.Id == 0) // Add Mode
                {
                    var newActivitiesState = new ActivitiesStates
                    {
                        Name = model.Name,
                        Slug = string.IsNullOrWhiteSpace(model.Slug) ? CreateActivitiesStateSlug(model.Name, model.CountryId) : model.Slug, // Generate slug only if empty 
                        CountryId = model.CountryId,
                        //Type = model.Type,
                        StatusFlag = true,
                        CreatedBy = GetCurrentUserId(),
                        CreatedOn = DateTime.Now
                    };
                    _Dbcontext.ActivitiesStates.Add(newActivitiesState);
                    _Dbcontext.SaveChanges();

                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Activities State Added successfully";
                }
                else // Edit Mode
                {
                    var existingActivitiesState = _Dbcontext.ActivitiesStates.FirstOrDefault(p => p.Id == model.Id && p.CountryId == model.CountryId);
                    if (existingActivitiesState == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Activities State not found";
                        return responseModel;
                    }

                    existingActivitiesState.Name = model.Name;
                    existingActivitiesState.Slug = string.IsNullOrWhiteSpace(model.Slug) ? CreateActivitiesStateSlug(model.Name, model.CountryId) : model.Slug; // Generate slug only if empty 
                    //existingActivitiesState.Type = model.Type;
                    existingActivitiesState.CountryId = model.CountryId;
                    existingActivitiesState.UpdatedBy = GetCurrentUserId();
                    existingActivitiesState.UpdatedOn = DateTime.Now;

                    _Dbcontext.SaveChanges();

                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Activities State Updated successfully";
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;
        }
        private string CreateActivitiesStateSlug(string Slug, int CountyId)
        {

            if (string.IsNullOrWhiteSpace(Slug))
                return string.Empty;

            // Replace special characters with '-'
            string urlSlug = ReplaceSpecialCharacters(Slug, '-');
            urlSlug = urlSlug.ToLower();

            string generatedUrlSlug = urlSlug;
            int index = 1;

            // Check if slug exists in the database and append an index if needed
            while (_Dbcontext.ActivitiesStates.Any(a => a.Slug == urlSlug && a.CountryId == CountyId))
            {
                urlSlug = $"{generatedUrlSlug}-{index}";
                index++;
            }
            return urlSlug;
        }
        public List<ActivitiesCityDTO> getCityByStId(int countryId, int stateId)
        {
            List<ActivitiesCityDTO> cityList = _Dbcontext.ActivitiesCity
                .Where(c => c.CountryId == countryId)
                .OrderBy(c => c.CityName)
                .Select(c => new ActivitiesCityDTO
                {
                    CityId = c.CityId,
                    CityName = c.CityName,
                    Slug = c.Slug,
                    StateId = c.StateId,
                    CountryId = c.CountryId,
                    ImagePath = c.ImagePath
                })
                .ToList();

            if (stateId != 0)
            {
                cityList = cityList.Where(x => x.StateId == stateId).ToList();
            }

            return cityList;
        }
        public ResponseModel SaveActivitiesCityMaster(ActivitiesCityDTO model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                // Check if the provided slug already exists for a different 
                bool existingCityName = _Dbcontext.ActivitiesCity.Any(a => a.CityName == model.CityName && a.CityId != model.CityId && a.CountryId == model.CountryId && a.StateId == model.StateId);
                if (existingCityName)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "City Name already exists.";
                    return responseModel;
                }

                // Check if the provided slug already exists for a different 
                bool existingSlug = _Dbcontext.ActivitiesCity.Any(a => a.Slug == model.Slug && a.CityId != model.CityId && a.CountryId == model.CountryId && a.StateId == model.StateId);
                if (existingSlug)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Slug already exists for City.";
                    return responseModel;
                }

                if (model.CityId == 0) // Add Mode
                {
                    var newActivitiesCity = new ActivitiesCity
                    {
                        CityName = model.CityName,
                        Slug = string.IsNullOrWhiteSpace(model.Slug) ? CreateActivitiesCitrySlug(model.CityName, model.CountryId, model.StateId) : model.Slug, // Generate slug only if empty 
                        CountryId = model.CountryId,
                        StateId = model.StateId,
                        StatusFlag = true,
                        ImagePath = model.ImagePath ?? "",
                        CreatedBy = GetCurrentUserId(),
                        CreatedOn = DateTime.Now
                    };

                    _Dbcontext.ActivitiesCity.Add(newActivitiesCity);
                    _Dbcontext.SaveChanges();

                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Activities City Added successfully";
                    return responseModel;
                }
                else // Edit Mode
                {
                    var existingActivitiesCity = _Dbcontext.ActivitiesCity
                        .FirstOrDefault(p => p.CityId == model.CityId && p.CountryId == model.CountryId && p.StateId == model.StateId);

                    if (existingActivitiesCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Activities City not found";
                        return responseModel;
                    }


                    existingActivitiesCity.CityName = model.CityName;
                    existingActivitiesCity.Slug = string.IsNullOrWhiteSpace(model.Slug) ? CreateActivitiesCitrySlug(model.CityName, model.CountryId, model.StateId) : model.Slug;
                    existingActivitiesCity.CountryId = model.CountryId;
                    existingActivitiesCity.StateId = model.StateId;
                    existingActivitiesCity.ImagePath = model.ImagePath ?? "";
                    existingActivitiesCity.UpdatedBy = GetCurrentUserId();
                    existingActivitiesCity.UpdatedOn = DateTime.Now;
                    _Dbcontext.SaveChanges();


                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Activities City Updated successfully";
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
        private string CreateActivitiesCitrySlug(string Slug, int CountyId, int StateId)
        {

            if (string.IsNullOrWhiteSpace(Slug))
                return string.Empty;

            // Replace special characters with '-'
            string urlSlug = ReplaceSpecialCharacters(Slug, '-');
            urlSlug = urlSlug.ToLower();

            string generatedUrlSlug = urlSlug;
            int index = 1;

            // Check if slug exists in the database and append an index if needed
            while (_Dbcontext.ActivitiesCity.Any(a => a.Slug == urlSlug && a.CountryId == CountyId && a.StateId == StateId))
            {
                urlSlug = $"{generatedUrlSlug}-{index}";
                index++;
            }
            return urlSlug;
        }

        #endregion

        #region Activity:-Create / Update

        public List<SelectListItem> GetCountriesList()
        {
            return Commonbase.GetCountry().Select(u => new SelectListItem
            {
                Text = u.Name,
                Value = u.ID.ToString()
            }).ToList();
        }
        public List<SelectListItem> CancellationPolicies()
        {
            return _Dbcontext.ActivitiesCancellationPolicy.Select(u => new SelectListItem
            {
                Text = u.CancellationPolicyName,
                Value = u.CancellationPolicyId.ToString()
            }).ToList();
        }
        public List<SelectListItem> ActivitiesType()
        {
            return _Dbcontext.ActivitiesType.Select(u => new SelectListItem
            {
                Value = u.ActivityTypeId.ToString(),
                Text = u.ActivityTypeName.ToString()
            }).ToList();
        }
        public bool GetActivityAvalableOrnot(int activityId)
        {
            // Check if the package exists
            bool status = _Dbcontext.ActivitiesDetails.Any(a => a.ActivityId == activityId);
            return status;
        }
        public ActivitiesDetailDTO GetActivitiesById(int activityId)
        {

            var activity = _Dbcontext.ActivitiesDetails.FirstOrDefault(x => x.ActivityId == activityId);
            if (activity != null)
            {
                ActivitiesDetailDTO data = new ActivitiesDetailDTO
                {
                    ActivityId = activity.ActivityId,
                    ActivityName = activity.ActivityName,
                    CountryId = activity.CountryId,
                    StateId = activity.StateId,
                    CityId = activity.CityId,
                    //ActivityTypeId = activity.ActivityTypeId,
                    CancellationPolicyId = activity.CancellationPolicyId,
                    IsInstantConfirm = activity.IsInstantConfirm,
                    Duration = activity.Duration,
                    Slug = activity.Slug,
                    ChildAge = activity.ChildAge,
                    InfantAge = activity.InfantAge,
                    ChildNotAllowed = activity.ChildNotAllowed,
                    InfantNotAllowed = activity.InfantNotAllowed,
                    CutPricePercent = activity.CutPricePercent,
                    TagOnThumbnail = activity.TagOnThumbnail,
                    Tag2OfCard = activity.Tag2OfCard,
                    Rating = activity.Rating,
                    ReviewRemark = activity.ReviewRemark,
                    NoOfReviews = activity.NoOfReviews,
                    StatusFlag = activity.StatusFlag,
                    ShortDescription = activity.ShortDescription,
                    IsMorning = activity.IsMorning,
                    IsAfternoon = activity.IsAfternoon,
                    IsEveningNight = activity.IsEveningNight,
                    CountdownDate=activity.CountdownDate,
                    IsCountdownShow=activity.IsCountdownShow,
                    ActivityTypesId=activity.ActivityTypesId,
                    GrandTotalTag = activity.GrandTotalTag,
                    DiscountTag = activity.DiscountTag,
                    CouponTag = activity.CouponTag,
                    SeatsLeftTag = activity.SeatsLeftTag,
                    SmartGroup=activity.SmartGroup,
                    SmartType=activity.SmartType,
                    SmartExperience=activity.SmartExperience,
                    SmartAddOn=activity.SmartAddOn,
                    CountdownTag=activity.CountdownTag



                };
                return data;
            }
            else
            {
                return new ActivitiesDetailDTO();
            }


        }


        // Method to replace special characters
        private string ReplaceSpecialCharacters(string input, char replacement)
        {
            if (string.IsNullOrEmpty(input))
                return string.Empty;

            // Replace any non-alphanumeric characters with the specified replacement character
            return Regex.Replace(input, @"[^a-zA-Z0-9]+", replacement.ToString());
        }
        private string CreateActivityURLSlug(string productName)
        {

            if (string.IsNullOrWhiteSpace(productName))
                return string.Empty;

            // Replace special characters with '-'
            string urlSlug = ReplaceSpecialCharacters(productName, '-');
            urlSlug = urlSlug.ToLower();

            string generatedUrlSlug = urlSlug;
            int index = 1;

            // Check if slug exists in the database and append an index if needed
            while (_Dbcontext.ActivitiesDetails.Any(p => p.Slug == urlSlug))
            {
                urlSlug = $"{generatedUrlSlug}-{index}";
                index++;
            }

            return urlSlug;

        }
        public ResponseModel CreateOrUpdateActivity(ActivitiesDetailDTO activitiesDetail)
        {
            ResponseModel response = new ResponseModel();
            try
            {
                // Check if the provided slug already exists for a different 
                bool existingSlug = _Dbcontext.ActivitiesDetails.Any(a => a.Slug == activitiesDetail.Slug && a.ActivityId != activitiesDetail.ActivityId);
                if (existingSlug)
                {
                    response.Status = StatusEnums.error.ToString();
                    response.Message = "Slug already exists for another activities.";
                    return response;
                }

                if (!activitiesDetail.InfantNotAllowed)
                {
                    activitiesDetail.InfantAge = "";
                }
                if (!activitiesDetail.ChildNotAllowed)
                {
                    activitiesDetail.ChildAge = "";
                }
                if (!activitiesDetail.IsCountdownShow)
                {
                    activitiesDetail.CountdownDate = null;
                }
                if (activitiesDetail.ActivityId == 0)
                {
                    ActivitiesDetails data = new ActivitiesDetails
                    {
                        ActivityName = activitiesDetail.ActivityName,
                        CountryId = activitiesDetail.CountryId,
                        StateId = activitiesDetail.StateId,
                        CityId = activitiesDetail.CityId,
                        //ActivityTypeId = activitiesDetail.ActivityTypeId,
                        Duration = activitiesDetail.Duration,
                        CancellationPolicyId = activitiesDetail.CancellationPolicyId,
                        Slug = string.IsNullOrWhiteSpace(activitiesDetail.Slug) ? CreateActivityURLSlug(activitiesDetail.ActivityName) : activitiesDetail.Slug, // Generate slug only if empty
                        ChildNotAllowed = activitiesDetail.ChildNotAllowed,
                        ChildAge = activitiesDetail.ChildAge,
                        InfantNotAllowed = activitiesDetail.InfantNotAllowed,
                        InfantAge = activitiesDetail.InfantAge,
                        CutPricePercent = activitiesDetail.CutPricePercent,
                        TagOnThumbnail = activitiesDetail.TagOnThumbnail,
                        Tag2OfCard = activitiesDetail.Tag2OfCard,
                        IsInstantConfirm = activitiesDetail.IsInstantConfirm,
                        NoOfReviews = activitiesDetail.NoOfReviews,
                        Rating = activitiesDetail.Rating,
                        ReviewRemark = activitiesDetail.ReviewRemark,
                        ShortDescription = activitiesDetail.ShortDescription,
                        StatusFlag = true,
                        CreatedOn = DateTime.Now,
                        CreatedBy = GetCurrentUserId(),
                        IsMorning=activitiesDetail.IsMorning,
                        IsAfternoon = activitiesDetail.IsAfternoon,
                        IsEveningNight = activitiesDetail.IsEveningNight,
                        IsCountdownShow = activitiesDetail.IsCountdownShow,
                        CountdownDate = activitiesDetail.CountdownDate,
                        ActivityTypesId=activitiesDetail.ActivityTypesId,
                        GrandTotalTag = activitiesDetail.GrandTotalTag,
                        DiscountTag = activitiesDetail.DiscountTag,
                        CouponTag = activitiesDetail.CouponTag,
                        SeatsLeftTag = activitiesDetail.SeatsLeftTag,
                        SmartAddOn = activitiesDetail.SmartAddOn,
                        SmartType = activitiesDetail.SmartType,
                        SmartExperience= activitiesDetail.SmartExperience,
                        SmartGroup = activitiesDetail.SmartGroup,
                        CountdownTag=activitiesDetail.CountdownTag
                    };
                    _Dbcontext.ActivitiesDetails.Add(data);
                    _Dbcontext.SaveChanges();
                    response.Data = data.ActivityId;
                    response.Status = StatusEnums.success.ToString();
                    response.Message = "Activity Created successfully.";
                }
                else
                {
                    var existingActivities = _Dbcontext.ActivitiesDetails.FirstOrDefault(x => x.ActivityId == activitiesDetail.ActivityId);
                    if (existingActivities == null)
                    {
                        response.Status = StatusEnums.error.ToString();
                        response.Message = "Activity not found.";
                        return response;
                    }
                    existingActivities.ActivityName = activitiesDetail.ActivityName;
                    existingActivities.CountryId = activitiesDetail.CountryId;
                    existingActivities.CityId = activitiesDetail.CityId;
                    //existingActivities.ActivityTypeId = activitiesDetail.ActivityTypeId;
                    existingActivities.ShortDescription = activitiesDetail.ShortDescription;
                    existingActivities.Duration = activitiesDetail.Duration;
                    existingActivities.NoOfReviews = activitiesDetail.NoOfReviews;
                    existingActivities.Rating = activitiesDetail.Rating;
                    existingActivities.ReviewRemark = activitiesDetail.ReviewRemark;
                    existingActivities.Slug = string.IsNullOrWhiteSpace(activitiesDetail.Slug) ? CreateActivityURLSlug(activitiesDetail.ActivityName) : activitiesDetail.Slug; // Generate slug only if empty
                    existingActivities.CancellationPolicyId = activitiesDetail.CancellationPolicyId;
                    existingActivities.IsInstantConfirm = activitiesDetail.IsInstantConfirm;
                    existingActivities.ChildAge = activitiesDetail.ChildAge;
                    existingActivities.InfantAge = activitiesDetail.InfantAge;
                    existingActivities.ChildNotAllowed = activitiesDetail.ChildNotAllowed;
                    existingActivities.InfantNotAllowed = activitiesDetail.InfantNotAllowed;
                    existingActivities.CutPricePercent = activitiesDetail.CutPricePercent;
                    existingActivities.TagOnThumbnail = activitiesDetail.TagOnThumbnail;
                    existingActivities.Tag2OfCard = activitiesDetail.Tag2OfCard;
                    existingActivities.StateId = activitiesDetail.StateId;
                    existingActivities.UpdatedBy = GetCurrentUserId();
                    existingActivities.UpdatedOn = DateTime.Now;
                    existingActivities.IsMorning = activitiesDetail.IsMorning;
                    existingActivities.IsAfternoon = activitiesDetail.IsAfternoon;
                    existingActivities.IsEveningNight = activitiesDetail.IsEveningNight;
                    existingActivities.IsCountdownShow = activitiesDetail.IsCountdownShow;
                    existingActivities.CountdownDate = activitiesDetail.CountdownDate;
                    existingActivities.ActivityTypesId = activitiesDetail.ActivityTypesId;
                    existingActivities.GrandTotalTag = activitiesDetail.GrandTotalTag;
                    existingActivities.DiscountTag = activitiesDetail.DiscountTag;
                    existingActivities.CouponTag = activitiesDetail.CouponTag;
                    existingActivities.SeatsLeftTag = activitiesDetail.SeatsLeftTag;
                    existingActivities.SmartType = activitiesDetail.SmartType;
                    existingActivities.SmartGroup = activitiesDetail.SmartGroup;
                    existingActivities.SmartAddOn = activitiesDetail.SmartAddOn;
                    existingActivities.SmartExperience = activitiesDetail.SmartExperience;
                    existingActivities.CountdownTag = activitiesDetail.CountdownTag;


                    _Dbcontext.SaveChanges();
                    response.Data = existingActivities.ActivityId;
                    response.Status = StatusEnums.success.ToString();
                    response.Message = "Activity updated successfully.";
                }

            }
            catch (Exception ex)
            {

                response.Status = StatusEnums.error.ToString();
                response.Message = ex.Message;
            }
            return response;
        }

        #endregion

        #region Activity Description
        public ActivitiesDescriptionsDTO GetActivitiesDescription(int activityId)
        {
            var desc = _Dbcontext.ActivitiesDescriptions
                .Where(x => x.ActivityId == activityId && x.StatusFlag)
                .Select(c => new ActivitiesDescriptionsDTO
                {
                    DescriptionId = c.Id,
                    ActivityId = c.ActivityId,
                    HighlightsDescription = c.HighlightsDescription,
                    AdditionalInformation = c.AdditionalInformation,
                    TermsAndConditions = c.TermsAndConditions,
                    HowToRedeem = c.HowToRedeem,
                    CancellationPolicies = c.CancellationPolicies,
                    DisciplinaryMeasures = c.DisciplinaryMeasures,
                    FAQs = c.FAQs,
                    ImportantInformation = c.ImportantInformation,
                    ItineraryDescription = c.ItineraryDescription
                })
                .FirstOrDefault();

            if (desc == null)
            {
                // Return an empty DTO with defaults
                return new ActivitiesDescriptionsDTO
                {
                    ActivityId = activityId,
                    DescriptionId = 0,
                    HighlightsDescription = "",
                    AdditionalInformation = "",
                    TermsAndConditions = "",
                    HowToRedeem = "",
                    CancellationPolicies = "",
                    DisciplinaryMeasures = "",
                    FAQs = "",
                    ImportantInformation = "",
                    ItineraryDescription = ""
                };
            }

            return desc;
        }


        public ResponseModel CreateOrUpdateDescription(ActivitiesDescriptionsDTO descriptions)
        {
            ResponseModel response = new ResponseModel();
            try
            {
                if (descriptions.DescriptionId == 0)
                {
                    var newDescription = new ActivitiesDescriptions
                    {
                        ActivityId = descriptions.ActivityId,
                        HighlightsDescription = descriptions.HighlightsDescription ?? "",
                        AdditionalInformation = descriptions.AdditionalInformation ?? "",
                        TermsAndConditions = descriptions.TermsAndConditions ?? "",
                        HowToRedeem = descriptions.HowToRedeem ?? "",
                        CancellationPolicies = descriptions.CancellationPolicies ?? "",
                        DisciplinaryMeasures = descriptions.DisciplinaryMeasures ?? "",
                        FAQs = descriptions.FAQs ?? "",
                        ImportantInformation = descriptions.ImportantInformation ?? "",
                        ItineraryDescription = descriptions.ItineraryDescription ?? "",
                        StatusFlag = true,
                        CreatedBy = GetCurrentUserId(),
                        CreatedOn = DateTime.Now
                    };

                    _Dbcontext.ActivitiesDescriptions.Add(newDescription);
                    _Dbcontext.SaveChanges();

                    response.Status = StatusEnums.success.ToString();
                    response.Message = "Description created successfully.";
                    response.Data = descriptions.ActivityId;
                    return response;
                }

                var existingDescription = _Dbcontext.ActivitiesDescriptions
                    .FirstOrDefault(a => a.ActivityId == descriptions.ActivityId && a.Id == descriptions.DescriptionId);

                if (existingDescription == null)
                {
                    response.Status = StatusEnums.error.ToString();
                    response.Message = "Description not found.";
                    response.Data = descriptions.ActivityId;
                    return response;
                }

                existingDescription.HighlightsDescription = descriptions.HighlightsDescription ?? "";
                existingDescription.AdditionalInformation = descriptions.AdditionalInformation ?? "";
                existingDescription.TermsAndConditions = descriptions.TermsAndConditions ?? "";
                existingDescription.HowToRedeem = descriptions.HowToRedeem ?? "";
                existingDescription.CancellationPolicies = descriptions.CancellationPolicies ?? "";
                existingDescription.DisciplinaryMeasures = descriptions.DisciplinaryMeasures ?? "";
                existingDescription.FAQs = descriptions.FAQs ?? "";
                existingDescription.ImportantInformation = descriptions.ImportantInformation ?? "";
                existingDescription.ItineraryDescription = descriptions.ItineraryDescription ?? "";
                existingDescription.UpdatedBy = GetCurrentUserId();
                existingDescription.UpdatedOn = DateTime.Now;

                _Dbcontext.SaveChanges();

                response.Status = StatusEnums.success.ToString();
                response.Message = "Description updated successfully.";
                response.Data = descriptions.ActivityId;
            }
            catch (Exception ex)
            {
                response.Status = StatusEnums.error.ToString();
                response.Message = ex.Message;
                response.Data = descriptions.ActivityId;
            }

            return response;
        }


        #endregion

        #region ActivityIncludes
        public List<ActivitiesMapIncludedDTO> GetActivityIncludesMap(int ActivityId)
        {
            var result = new List<ActivitiesMapIncludedDTO>();

            // Get all active include types from master
            var includesTypesMaster = _Dbcontext.ActivitiesIncludesType.Where(it => it.StatusFlag).ToList();

            // Get all mappings for the given activity
            var includesMappings = _Dbcontext.ActivitiesMapIncluded.Where(am => am.ActivityId == ActivityId && am.StatusFlag).ToList();

            foreach (var include in includesTypesMaster)
            {
                var mapping = includesMappings.FirstOrDefault(m => m.IncludesTypeId == include.IncludesTypeId);

                var dto = new ActivitiesMapIncludedDTO
                {
                    IncludesTypeId = include.IncludesTypeId,
                    IncludeName = include.IncludesTypeName,
                    ActivityId = ActivityId,
                    IsActiveOnList = mapping != null && mapping.IsActiveOnList,
                    IsActiveOnDetails = mapping != null && mapping.IsActiveOnDetails
                };

                result.Add(dto);
            }

            return result;
        }

        public ResponseModel SaveActivityIncludesMap(List<ActivitiesMapIncludedDTO> activityMappIncludes)
        {
            var responseModel = new ResponseModel();

            try
            {
                int activityId = activityMappIncludes[0].ActivityId;
                responseModel.Data = activityId;
                // Fetch existing mappings for this activity
                var existingMappings = _Dbcontext.ActivitiesMapIncluded.Where(A => A.ActivityId == activityId && A.StatusFlag).ToList();

                foreach (var dto in activityMappIncludes)
                {
                    var existing = existingMappings.FirstOrDefault(x => x.IncludesTypeId == dto.IncludesTypeId);

                    if (existing != null)
                    {
                        // Update existing mapping
                        existing.IsActiveOnList = dto.IsActiveOnList;
                        existing.IsActiveOnDetails = dto.IsActiveOnDetails;
                        existing.StatusFlag = true;
                    }
                    else
                    {
                        // Add new mapping
                        _Dbcontext.ActivitiesMapIncluded.Add(new Models.ActivitiesMapIncluded
                        {
                            ActivityId = dto.ActivityId,
                            IncludesTypeId = dto.IncludesTypeId,
                            IsActiveOnList = dto.IsActiveOnList,
                            IsActiveOnDetails = dto.IsActiveOnDetails,
                            StatusFlag = true
                        });
                    }
                }
                // Mark other mappings as inactive (if not in the submitted list)
                var submittedIds = activityMappIncludes.Select(x => x.IncludesTypeId).ToHashSet();
                foreach (var mapping in existingMappings)
                {
                    if (!submittedIds.Contains(mapping.IncludesTypeId))
                    {
                        mapping.IsActiveOnList = false;
                        mapping.IsActiveOnDetails = false;
                        mapping.StatusFlag = false;
                    }
                }

                _Dbcontext.SaveChanges();

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "Includes updated successfully.";
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Error: " + ex.Message;
            }

            return responseModel;
        }

        #endregion

        #region ActivityOptions
        public List<ActivitiesOptionsDTO> GetActivitiesOptionList(int ActivityId)
        {
            var listOptions = _Dbcontext.ActivitiesOptions.Where(x => x.ActivityId == ActivityId && x.StatusFlag).ToList();

            if (!listOptions.Any())
            {
                // Return a list with one empty DTO
                return new List<ActivitiesOptionsDTO>
                {
                    new ActivitiesOptionsDTO
                    {
                        OptionId=0,
                        ActivityId = ActivityId,
                        OptionsTypeId = 1,
                        OptionName = "",
                        OptionDescription = "",
                        IsMultipleTimeSlot = false,
                        StartTime = new TimeSpan(09, 0, 0),
                        Duration = "",
                        StatusFlag = true
                    }
                };
            }

            return listOptions.Select(x => new ActivitiesOptionsDTO
            {
                OptionId = x.OptionId,
                OptionsTypeId = x.OptionsTypeId,
                OptionDescription = x.OptionDescription,
                OptionName = x.OptionName,
                ActivityId = ActivityId,
                IsMultipleTimeSlot = x.IsMultipleTimeSlot,
                Duration = x.Duration,
                StartTime = x.IsMultipleTimeSlot ? new TimeSpan(09, 0, 0) : x.StartTime,
                StatusFlag = x.StatusFlag
            }).ToList();
        }

        public ResponseModel AddUpdateOptions(List<ActivitiesOptionsDTO> activitiesOptions)
        {
            var responseModel = new ResponseModel();

            try
            {
                if (activitiesOptions == null || activitiesOptions.Count == 0)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "No options provided.";
                    return responseModel;
                }

                int activityId = activitiesOptions[0].ActivityId;
                responseModel.Data = activityId;

                var existingOptions = _Dbcontext.ActivitiesOptions
                    .Where(x => x.ActivityId == activityId && x.StatusFlag)
                    .ToList();

                foreach (var dto in activitiesOptions)
                {
                    if (dto.IsMultipleTimeSlot)
                    {
                        dto.StartTime = null;
                    }

                    var existing = existingOptions.FirstOrDefault(x => x.OptionId == dto.OptionId && x.StatusFlag);

                    if (existing != null)
                    {
                        // If switching from multiple to single time slot, deactivate all old Activities Time slot
                        if (existing.IsMultipleTimeSlot && !dto.IsMultipleTimeSlot)
                        {
                            var existingTimeslot = _Dbcontext.ActivitiesTimeslot
                                .Where(x => x.OptionId == dto.OptionId && x.ActivityId == activityId && x.StatusFlag)
                                .ToList();

                            foreach (var slot in existingTimeslot)
                            {
                                slot.StatusFlag = false;

                            }
                        }

                        // Update existing option
                        existing.OptionName = dto.OptionName;
                        existing.OptionDescription = dto.OptionDescription ?? "";
                        existing.OptionsTypeId = dto.OptionsTypeId;
                        existing.StartTime = dto.StartTime;
                        existing.Duration = dto.Duration;
                        existing.IsMultipleTimeSlot = dto.IsMultipleTimeSlot;
                        existing.UpdatedOn = DateTime.Now;
                        existing.UpdatedBy = GetCurrentUserId();
                    }
                    else
                    {
                        // Add new option
                        _Dbcontext.ActivitiesOptions.Add(new ActivitiesOptions
                        {
                            ActivityId = dto.ActivityId,
                            OptionName = dto.OptionName,
                            OptionDescription = dto.OptionDescription ?? "",
                            OptionsTypeId = dto.OptionsTypeId,
                            StartTime = dto.StartTime,
                            Duration = dto.Duration,
                            IsMultipleTimeSlot = dto.IsMultipleTimeSlot,
                            StatusFlag = true,
                            CreatedBy = GetCurrentUserId(),
                            CreatedOn = DateTime.Now
                        });
                    }
                }

                // Deactivate removed options
                var submittedOptionIds = activitiesOptions.Select(x => x.OptionId).ToHashSet();
                var removedOptions = existingOptions.Where(x => !submittedOptionIds.Contains(x.OptionId)).ToList();

                var removedOptionIds = removedOptions.Select(x => x.OptionId).ToHashSet();

                // Deactivate removed options
                foreach (var option in removedOptions)
                {
                    option.StatusFlag = false;
                }

                // Soft delete associated Operating Hours
                var operatingHoursToDeactivate = _Dbcontext.ActivitiesOperatingHours
                    .Where(x => removedOptionIds.Contains(x.OptionId) && x.ActivityId == activityId && x.StatusFlag)
                    .ToList();

                foreach (var hr in operatingHoursToDeactivate)
                {
                    hr.StatusFlag = false;
                }

                // Soft delete associated Time slot
                var TimeslotToDeactivate = _Dbcontext.ActivitiesTimeslot
                                .Where(x => removedOptionIds.Contains(x.OptionId) && x.ActivityId == activityId && x.StatusFlag).ToList();

                foreach (var ts in TimeslotToDeactivate)
                {
                    ts.StatusFlag = false;
                }


                //Soft delete associated Buying Prices and related Selling Prices
                var buyingToDeactivate = _Dbcontext.ActivitiesBuyingPrice
                    .Where(x => removedOptionIds.Contains(x.OptionId) && x.ActivityId == activityId && x.StatusFlag)
                    .ToList();

                foreach (var bp in buyingToDeactivate)
                {
                    bp.StatusFlag = false;

                    var sellingToDeactivate = _Dbcontext.ActivitiesSellingPrice
                        .Where(s =>
                            s.OptionId == bp.OptionId &&
                            s.ActivityId == bp.ActivityId &&
                            s.SlabId == bp.SlabId &&
                            s.TransferId == bp.TransferId &&
                            s.Type == bp.Type &&
                            s.FromPax == bp.FromPax &&
                            s.ToPax == bp.ToPax &&
                            s.StatusFlag)
                        .ToList();

                    foreach (var sp in sellingToDeactivate)
                    {
                        sp.StatusFlag = false;
                    }
                }

                _Dbcontext.SaveChanges();

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "Options updated successfully.";
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Error: " + ex.Message;
            }

            return responseModel;
        }

        public List<ActivitiesOperatingHoursDTO> GetOptionOperatingHours(int ActivityId, int OptionId)
        {
            var result = new List<ActivitiesOperatingHoursDTO>();
            var OptionOperatingHours = _Dbcontext.ActivitiesOperatingHours.Where(x => x.OptionId == OptionId && x.ActivityId == ActivityId && x.StatusFlag).ToList();
            var days = _Dbcontext.ActivitiesOptionDays.ToList();
            if (OptionOperatingHours.Count > 0)
            {
                foreach (var OperatingHours in OptionOperatingHours)
                {
                    var day = days.FirstOrDefault(d => d.ID == OperatingHours.DayId);
                    var dto = new ActivitiesOperatingHoursDTO
                    {
                        OperatingHoursId = OperatingHours.OperatingHoursId,
                        OptionId = OperatingHours.OptionId,
                        ActivityId = OperatingHours.ActivityId,
                        DayId = OperatingHours.DayId,
                        DayName = day != null ? day.DaysName : "",
                        OpenTime = OperatingHours.OpenTime,
                        CloseTime = OperatingHours.CloseTime,
                        IsClosed = OperatingHours.IsClosed,
                        StatusFlag = OperatingHours.StatusFlag
                    };
                    result.Add(dto);
                }
            }
            else
            {
                foreach (var day in days)
                {
                    var dto = new ActivitiesOperatingHoursDTO
                    {
                        OperatingHoursId = 0,
                        OptionId = OptionId,
                        ActivityId = ActivityId,
                        DayId = day.ID,
                        DayName = day.DaysName,
                        OpenTime = new TimeSpan(09, 0, 0),
                        CloseTime = new TimeSpan(18, 0, 0),
                        IsClosed = false,
                        StatusFlag = true
                    };

                    result.Add(dto);
                }
            }

            return result;
        }

        public ResponseModel SaveOptionOperatingHours(List<ActivitiesOperatingHoursDTO> activitiesOperatingHours)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                if (activitiesOperatingHours == null || !activitiesOperatingHours.Any())
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "No slot data provided.";
                    return responseModel;
                }

                int optionId = activitiesOperatingHours.First().OptionId;
                int activityId = activitiesOperatingHours.First().ActivityId;
                responseModel.Data = activityId;

                if (optionId == 0)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "No slot data provided.";
                    return responseModel;
                }

                var existingOperatingHours = _Dbcontext.ActivitiesOperatingHours.Where(x => x.OptionId == optionId && x.ActivityId == activityId).ToList();

                foreach (var newSlot in activitiesOperatingHours)
                {
                    int dayId = newSlot.DayId;
                    if (dayId == 0)
                        continue;

                    if (newSlot.IsClosed)
                    {
                        newSlot.OpenTime = null;
                        newSlot.CloseTime = null;
                    }

                    var existing = existingOperatingHours.FirstOrDefault(s => s.OptionId == optionId && s.ActivityId == activityId &&
                        s.DayId == dayId && s.OperatingHoursId == newSlot.OperatingHoursId && s.StatusFlag);

                    if (existing != null)
                    {
                        existing.OpenTime = newSlot.OpenTime;
                        existing.CloseTime = newSlot.CloseTime;
                        existing.IsClosed = newSlot.IsClosed;
                        existing.StatusFlag = true;
                        existing.UpdatedBy = GetCurrentUserId();
                        existing.UpdatedOn = DateTime.Now;
                    }
                    else
                    {
                        _Dbcontext.ActivitiesOperatingHours.Add(new ActivitiesOperatingHours
                        {
                            OptionId = optionId,
                            ActivityId = activityId,
                            DayId = dayId,
                            OpenTime = newSlot.OpenTime,
                            CloseTime = newSlot.CloseTime,
                            IsClosed = newSlot.IsClosed,
                            StatusFlag = true,
                            CreatedBy = GetCurrentUserId(),
                            CreatedOn = DateTime.Now
                        });
                    }
                }

                // Deactivate old Operating Hours not in the updated list
                var updatedOperatingHoursId = activitiesOperatingHours
                    .Where(x => x.OperatingHoursId > 0)
                    .Select(x => x.OperatingHoursId)
                    .ToHashSet();

                foreach (var old in existingOperatingHours)
                {
                    if (!updatedOperatingHoursId.Contains(old.OperatingHoursId))
                    {
                        old.IsClosed = true;
                        old.StatusFlag = false;
                    }
                }

                _Dbcontext.SaveChanges();

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "Slots updated successfully";
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }

            return responseModel;
        }

        public List<ActivitiesTimeslotDTO> GetOptionTimeSlots(int ActivityId, int OptionId)
        {
            var result = new List<ActivitiesTimeslotDTO>();
            var timeslots = _Dbcontext.ActivitiesTimeslot.Where(x => x.ActivityId == ActivityId && x.OptionId == OptionId && x.StatusFlag).ToList();

            if (timeslots.Any())
            {
                foreach (var slot in timeslots)
                {
                    var dto = new ActivitiesTimeslotDTO
                    {
                        TimeslotId = slot.TimeslotId,
                        OptionId = slot.OptionId,
                        ActivityId = slot.ActivityId,
                        Sunday = slot.Sunday,
                        Monday = slot.Monday,
                        Tuesday = slot.Tuesday,
                        Wednesday = slot.Wednesday,
                        Thursday = slot.Thursday,
                        Friday = slot.Friday,
                        Saturday = slot.Saturday,
                        StartTime = slot.StartTime,
                        StatusFlag = slot.StatusFlag
                    };

                    result.Add(dto);
                }
            }
            else
            {
                // Return default dummy time slot
                var defaultSlot = new ActivitiesTimeslotDTO
                {
                    TimeslotId = 0,
                    OptionId = OptionId,
                    ActivityId = ActivityId,
                    Sunday = true,
                    Monday = true,
                    Tuesday = true,
                    Wednesday = true,
                    Thursday = true,
                    Friday = true,
                    Saturday = true,
                    StartTime = new TimeSpan(09, 0, 0),
                    StatusFlag = true
                };

                result.Add(defaultSlot);
            }

            return result;
        }

        public ResponseModel SaveOptionTimeSlots(List<ActivitiesTimeslotDTO> timeslotData)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                if (timeslotData == null || !timeslotData.Any())
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "No time slot data provided.";
                    return responseModel;
                }

                int optionId = timeslotData.First().OptionId;
                int activityId = timeslotData.First().ActivityId;
                responseModel.Data = activityId;

                if (optionId == 0)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Invalid option ID.";
                    return responseModel;
                }

                // Fetch related ActivitiesOptions and update if needed
                var existingOption = _Dbcontext.ActivitiesOptions.FirstOrDefault(x => x.ActivityId == activityId && x.OptionId == optionId && x.StatusFlag);

                if (existingOption != null && existingOption.IsMultipleTimeSlot == false)
                {
                    existingOption.IsMultipleTimeSlot = true;
                    existingOption.StartTime = null;
                    existingOption.UpdatedOn = DateTime.Now;
                    existingOption.UpdatedBy = GetCurrentUserId();
                    _Dbcontext.SaveChanges();
                }

                // Get existing timeslots for this option
                var existingSlots = _Dbcontext.ActivitiesTimeslot.Where(x => x.ActivityId == activityId && x.OptionId == optionId && x.StatusFlag).ToList();

                // Process incoming time slots
                foreach (var newSlot in timeslotData)
                {


                    if (newSlot.TimeslotId == 0)
                    {
                        _Dbcontext.ActivitiesTimeslot.Add(new ActivitiesTimeslot
                        {
                            ActivityId = activityId,
                            OptionId = optionId,
                            StartTime = newSlot.StartTime,
                            Sunday = newSlot.Sunday,
                            Monday = newSlot.Monday,
                            Tuesday = newSlot.Tuesday,
                            Wednesday = newSlot.Wednesday,
                            Thursday = newSlot.Thursday,
                            Friday = newSlot.Friday,
                            Saturday = newSlot.Saturday,
                            StatusFlag = true
                        });


                    }
                    else
                    {
                        var existing = existingSlots.FirstOrDefault(x => x.TimeslotId == newSlot.TimeslotId &&
                        x.OptionId == optionId && x.ActivityId == activityId && x.StatusFlag);
                        if (existing != null)
                        {
                            existing.StartTime = newSlot.StartTime;
                            existing.Sunday = newSlot.Sunday;
                            existing.Monday = newSlot.Monday;
                            existing.Tuesday = newSlot.Tuesday;
                            existing.Wednesday = newSlot.Wednesday;
                            existing.Thursday = newSlot.Thursday;
                            existing.Friday = newSlot.Friday;
                            existing.Saturday = newSlot.Saturday;
                        }
                    }
                }

                // Soft-delete timeslots not present in updated list
                var incomingIds = timeslotData
                    .Where(x => x.TimeslotId > 0)
                    .Select(x => x.TimeslotId)
                    .ToHashSet();

                foreach (var oldSlot in existingSlots)
                {
                    if (!incomingIds.Contains(oldSlot.TimeslotId))
                    {
                        oldSlot.StatusFlag = false;
                    }
                }

                _Dbcontext.SaveChanges();

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "Time slots saved successfully.";
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }

            return responseModel;
        }



        #endregion

        #region ActivityTransfers
        public List<ActivitiesTransfersDTO> GetActivityTransfersMapList(int ActivityId)
        {
            var transferList = new List<ActivitiesTransfersDTO>();

            // Get all active transfers from master
            var transferMasterList = _Dbcontext.ActivitiesTransfersMaster.Where(t => t.StatusFlag).ToList();

            // Get existing mappings for the given activity
            var transferMappings = _Dbcontext.ActivitiesTransfers.Where(at => at.ActivityId == ActivityId && at.StatusFlag).ToList();

            foreach (var master in transferMasterList)
            {
                var mapping = transferMappings.FirstOrDefault(m => m.TransferId == master.TransferId);

                var dto = new ActivitiesTransfersDTO
                {
                    ActivitiesTransfersId = mapping?.ActivitiesTransfersId ?? 0,
                    TransferId = master.TransferId,
                    TransferName = master.TransferName,
                    ActivityId = ActivityId,
                    IsActive = mapping != null && mapping.IsActive,
                    StatusFlag = true
                };

                transferList.Add(dto);
            }

            return transferList;
        }
        public ResponseModel SaveActivityTransfersMap(List<ActivitiesTransfersDTO> activitiesTransfers)
        {
            var responseModel = new ResponseModel();

            try
            {
                if (activitiesTransfers == null || activitiesTransfers.Count == 0)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "No transfer data provided.";
                    return responseModel;
                }

                int activityId = activitiesTransfers[0].ActivityId;
                responseModel.Data = activityId;

                // Fetch existing mappings for this activity
                var existingMappings = _Dbcontext.ActivitiesTransfers.Where(x => x.ActivityId == activityId && x.StatusFlag).ToList();

                foreach (var dto in activitiesTransfers)
                {
                    var existing = existingMappings.FirstOrDefault(x => x.TransferId == dto.TransferId);
                    if (existing != null)
                    {
                        // Update existing
                        existing.IsActive = dto.IsActive;
                        existing.StatusFlag = true;
                    }
                    else
                    {
                        // Add new mapping
                        _Dbcontext.ActivitiesTransfers.Add(new ActivitiesTransfers
                        {
                            ActivityId = dto.ActivityId,
                            TransferId = dto.TransferId,
                            IsActive = dto.IsActive,
                            StatusFlag = true
                        });
                    }
                }

                // Deactivate mappings not included in submitted list
                var submittedTransfersIds = activitiesTransfers.Where(x => x.IsActive).Select(x => x.TransferId).ToHashSet();
                var removedTransfers = existingMappings.Where(x => !submittedTransfersIds.Contains(x.TransferId)).ToList();
                var removedTransfersIds = removedTransfers.Select(x => x.TransferId).ToHashSet();

                foreach (var Transfers in removedTransfers)
                {
                    Transfers.IsActive = false;
                    Transfers.StatusFlag = false;
                }

                //Soft delete associated Buying Prices and related Selling Prices
                var buyingToDeactivate = _Dbcontext.ActivitiesBuyingPrice
                    .Where(x => removedTransfersIds.Contains(x.TransferId) && x.ActivityId == activityId && x.StatusFlag).ToList();

                foreach (var bp in buyingToDeactivate)
                {
                    bp.StatusFlag = false;

                    var sellingToDeactivate = _Dbcontext.ActivitiesSellingPrice
                        .Where(s =>
                            s.OptionId == bp.OptionId &&
                            s.ActivityId == bp.ActivityId &&
                            s.SlabId == bp.SlabId &&
                            s.TransferId == bp.TransferId &&
                            s.Type == bp.Type &&
                            s.FromPax == bp.FromPax &&
                            s.ToPax == bp.ToPax &&
                            s.StatusFlag)
                        .ToList();

                    foreach (var sp in sellingToDeactivate)
                    {
                        sp.StatusFlag = false;
                    }
                }

                _Dbcontext.SaveChanges();

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "Transfers updated successfully.";
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Error: " + ex.Message;
            }

            return responseModel;
        }

        #endregion

        #region ActivityImages 
        public List<ActivitiesImagesDTO> GetActivitiesImages(int ActivityId)
        {
            try
            {
                var imageList = _Dbcontext.ActivitiesImages
                    .Where(img => img.StatusFlag && img.ActivityId == ActivityId)
                    .Select(img => new ActivitiesImagesDTO
                    {
                        ImageId = img.ImageId,
                        ActivityId = img.ActivityId,
                        ImagePath = img.ImagePath,
                        StatusFlag = img.StatusFlag,
                        IsFrontImage = img.IsFrontImage,
                        AlternateText = img.AlternateText,
                        IsHomeImage = img.IsHomeImage,
                        IsLandingPageImage = img.IsLandingPageImage,
                    })
                    .ToList();

                return imageList.Any() ? imageList : new List<ActivitiesImagesDTO>();
            }
            catch (Exception)
            {
                return new List<ActivitiesImagesDTO>();
            }
        }

        public ResponseModel SaveActivityImages(ActivitiesImagesDTO activityImages)
        {
            ResponseModel responseModel = new ResponseModel();
            _Dbcontext.ActivitiesImages.Add(new ActivitiesImages
            {
                ActivityId = activityImages.ActivityId,
                AlternateText = activityImages.AlternateText,
                ImagePath = activityImages.ImagePath,
                IsFrontImage = activityImages.IsFrontImage,
                StatusFlag = activityImages.StatusFlag,
                CreatedBy = GetCurrentUserId(),
                CreatedOn = DateTime.Now
            });
            _Dbcontext.SaveChanges();
            responseModel.Status = StatusEnums.success.ToString();
            responseModel.Message = "Images updated successfully.";
            return responseModel;
        }

        public ResponseModel ImageAction(int ImageId, string ImageAction, int ActivityId)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var image = _Dbcontext.ActivitiesImages
                    .FirstOrDefault(i => i.ImageId == ImageId && i.ActivityId == ActivityId && i.StatusFlag);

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
                            image.UpdatedBy = GetCurrentUserId();
                            image.UpdatedOn = DateTime.Now;
                            _Dbcontext.SaveChanges();

                            if (isFrontImage == 1)
                            {
                                var newFrontImage = _Dbcontext.ActivitiesImages.Where(i => i.ActivityId == ActivityId && i.StatusFlag && i.IsFrontImage == 0)
                                    .OrderBy(i => i.ImageId).FirstOrDefault();

                                if (newFrontImage != null)
                                {
                                    newFrontImage.IsFrontImage = 1;
                                    newFrontImage.UpdatedOn = DateTime.Now;
                                    newFrontImage.UpdatedBy = GetCurrentUserId();
                                    _Dbcontext.SaveChanges();
                                }
                            }

                            if (isFrontImage == 2)
                            {
                                var newBannerImage = _Dbcontext.ActivitiesImages.Where(i => i.ActivityId == ActivityId && i.StatusFlag && i.IsFrontImage == 0)
                                    .OrderBy(i => i.ImageId).FirstOrDefault();

                                if (newBannerImage != null)
                                {
                                    newBannerImage.IsFrontImage = 2;
                                    newBannerImage.UpdatedBy = GetCurrentUserId();
                                    newBannerImage.UpdatedOn = DateTime.Now;
                                    _Dbcontext.SaveChanges();
                                }
                            }

                            responseModel.Status = StatusEnums.success.ToString();
                            responseModel.Message = "Image deleted successfully!";
                        }
                        else if (action == "FRONTIMAGE")
                        {
                            var currentFrontImage = _Dbcontext.ActivitiesImages.FirstOrDefault(i => i.ActivityId == ActivityId && i.IsFrontImage == 1 && i.StatusFlag);

                            if (currentFrontImage != null)
                            {
                                currentFrontImage.IsFrontImage = 0;
                                currentFrontImage.UpdatedBy = GetCurrentUserId();
                                currentFrontImage.UpdatedOn = DateTime.Now;
                                _Dbcontext.SaveChanges();
                            }

                            if (image.IsFrontImage == 2)
                            {
                                var newBannerImage = _Dbcontext.ActivitiesImages.Where(i => i.ActivityId == ActivityId && i.StatusFlag && i.IsFrontImage == 0)
                                    .OrderBy(i => i.ImageId).FirstOrDefault();

                                if (newBannerImage != null)
                                {
                                    newBannerImage.IsFrontImage = 2;
                                    newBannerImage.UpdatedBy = GetCurrentUserId();
                                    newBannerImage.UpdatedOn = DateTime.Now;
                                    _Dbcontext.SaveChanges();
                                }
                            }

                            image.IsFrontImage = 1;
                            image.UpdatedBy = GetCurrentUserId();
                            image.UpdatedOn = DateTime.Now;
                            _Dbcontext.SaveChanges();

                            responseModel.Status = StatusEnums.success.ToString();
                            responseModel.Message = "Image set as Thumbnail image successfully!";
                        }
                        else if (action == "BANNERIMAGE")
                        {
                            var currentBannerImage = _Dbcontext.ActivitiesImages.FirstOrDefault(i => i.ActivityId == ActivityId && i.IsFrontImage == 2 && i.StatusFlag);

                            if (currentBannerImage != null)
                            {
                                currentBannerImage.IsFrontImage = 0;
                                currentBannerImage.UpdatedBy = GetCurrentUserId();
                                currentBannerImage.UpdatedOn = DateTime.Now;
                                _Dbcontext.SaveChanges();
                            }

                            if (image.IsFrontImage == 1)
                            {
                                var newFrontImage = _Dbcontext.ActivitiesImages.Where(i => i.ActivityId == ActivityId && i.StatusFlag && i.IsFrontImage == 0)
                                    .OrderBy(i => i.ImageId).FirstOrDefault();

                                if (newFrontImage != null)
                                {
                                    newFrontImage.IsFrontImage = 1;
                                    newFrontImage.UpdatedBy = GetCurrentUserId();
                                    newFrontImage.UpdatedOn = DateTime.Now;
                                    _Dbcontext.SaveChanges();
                                }
                            }


                            // Finally, set the selected image as the banner image
                            image.IsFrontImage = 2;
                            image.UpdatedBy = GetCurrentUserId();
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
        public ResponseModel ImageAction2(int ImageId, string ImageAction, int ActivityId)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var image = _Dbcontext.ActivitiesImages
                    .FirstOrDefault(i => i.ImageId == ImageId && i.ActivityId == ActivityId && i.StatusFlag);

                if (image == null)
                {
                    return new ResponseModel
                    {
                        Status = StatusEnums.error.ToString(),
                        Message = "Image not found!"
                    };
                }

                string action = ImageAction.ToUpperInvariant();


                using (var transaction = _Dbcontext.Database.BeginTransaction())
                {
                    try
                    {

                        if (action == "HOMEBANNERIMAGE")
                        {
                            var currentBannerImage = _Dbcontext.ActivitiesImages.FirstOrDefault(i => i.ActivityId == ActivityId && i.IsHomeImage && i.StatusFlag);

                            if (currentBannerImage != null)
                            {
                                currentBannerImage.IsHomeImage = false;
                                currentBannerImage.UpdatedBy = GetCurrentUserId();
                                currentBannerImage.UpdatedOn = DateTime.Now;
                                _Dbcontext.SaveChanges();
                            }


                            image.IsHomeImage = true;
                            image.UpdatedBy = GetCurrentUserId();
                            image.UpdatedOn = DateTime.Now;
                            _Dbcontext.SaveChanges();

                            responseModel.Status = StatusEnums.success.ToString();
                            responseModel.Message = "Image set as Home Page Banner image successfully!";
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
        public ResponseModel ImageAction3(int ImageId, string ImageAction, int ActivityId)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var image = _Dbcontext.ActivitiesImages
                    .FirstOrDefault(i => i.ImageId == ImageId && i.ActivityId == ActivityId && i.StatusFlag);

                if (image == null)
                {
                    return new ResponseModel
                    {
                        Status = StatusEnums.error.ToString(),
                        Message = "Image not found!"
                    };
                }

                string action = ImageAction.ToUpperInvariant();


                using (var transaction = _Dbcontext.Database.BeginTransaction())
                {
                    try
                    {

                        if (action == "LANDINGBANNERIMAGE")
                        {
                            var currentBannerImage = _Dbcontext.ActivitiesImages.FirstOrDefault(i => i.ActivityId == ActivityId && i.IsLandingPageImage && i.StatusFlag);

                            if (currentBannerImage != null)
                            {
                                currentBannerImage.IsLandingPageImage = false;
                                currentBannerImage.UpdatedBy = GetCurrentUserId();
                                currentBannerImage.UpdatedOn = DateTime.Now;
                                _Dbcontext.SaveChanges();
                            }


                            image.IsLandingPageImage = true;
                            image.UpdatedBy = GetCurrentUserId();
                            image.UpdatedOn = DateTime.Now;
                            _Dbcontext.SaveChanges();

                            responseModel.Status = StatusEnums.success.ToString();
                            responseModel.Message = "Image set as Landing Page Banner image successfully!";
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

        public ResponseModel UpdateAlternateText(ActivitiesImagesDTO model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                var existingImage = _Dbcontext.ActivitiesImages
                    .FirstOrDefault(i => i.ActivityId == model.ActivityId && i.StatusFlag && i.ImageId == model.ImageId);

                if (existingImage != null)
                {
                    existingImage.AlternateText = model.AlternateText;
                    existingImage.UpdatedBy = GetCurrentUserId();
                    existingImage.UpdatedOn = DateTime.Now;
                    _Dbcontext.SaveChanges();

                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Image Alternate Text update successfully!";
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
                responseModel.Message = "Failed to save update Alternate Text. Error: " + ex.Message;
            }
            return responseModel;
        }

        #endregion

        #region Activity:- Inclusion / Exclusion
        public List<ActivitiesInclusionExclusionDTO> GetActivityInclusionExclusionList(int ActivityId)
        {
            var listOptions = _Dbcontext.ActivitiesInclusionExclusion.Where(x => x.ActivityId == ActivityId && x.Status == true).ToList();
            if (listOptions.Any())
            {
                return listOptions.Select(x => new ActivitiesInclusionExclusionDTO
                {
                    InclusionExclusionId = x.InclusionExclusionId,
                    ActivityId = x.ActivityId,
                    ExclusionName = x.ExclusionName ?? "",
                    InclusionName = x.InclusionName ?? "",
                    Status = x.Status
                }).ToList();
            }
            else
            {
                // Return a single empty/default record
                return new List<ActivitiesInclusionExclusionDTO>();
            }
        }

        public ResponseModel SaveActivityInclusionExclusion(List<ActivitiesInclusionExclusionDTO> inclusions)
        {
            var responseModel = new ResponseModel();

            try
            {
                if (inclusions == null || inclusions.Count == 0)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "No inclusion or exclusion data provided.";
                    return responseModel;
                }

                int activityId = inclusions[0].ActivityId;
                responseModel.Data = activityId;

                // Fetch existing active records
                var existingRecords = _Dbcontext.ActivitiesInclusionExclusion.Where(x => x.ActivityId == activityId && x.Status == true).ToList();

                var updatedIds = new HashSet<int>();

                foreach (var dto in inclusions)
                {
                    var existing = existingRecords.FirstOrDefault(x => x.InclusionExclusionId == dto.InclusionExclusionId);

                    if (existing != null)
                    {
                        existing.InclusionName = dto.InclusionName;
                        existing.ExclusionName = dto.ExclusionName;
                        existing.UpdatedBy = GetCurrentUserId();
                        existing.UpdatedOn = DateTime.Now;
                        updatedIds.Add(existing.InclusionExclusionId);
                    }
                    else
                    {
                        var newItem = new ActivitiesInclusionExclusion
                        {
                            ActivityId = dto.ActivityId,
                            InclusionName = dto.InclusionName,
                            ExclusionName = dto.ExclusionName,
                            Status = true,
                            CreatedBy = GetCurrentUserId(),
                            CreatedOn = DateTime.Now
                        };
                        _Dbcontext.ActivitiesInclusionExclusion.Add(newItem);
                    }
                }

                // Deactivate those not submitted
                foreach (var record in existingRecords)
                {
                    if (!updatedIds.Contains(record.InclusionExclusionId))
                    {
                        record.Status = false;
                        record.UpdatedBy = GetCurrentUserId();
                        record.UpdatedOn = DateTime.Now;
                    }
                }

                _Dbcontext.SaveChanges();
                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "Activity inclusions and exclusions updated successfully!";
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "An error occurred: " + ex.Message;
            }

            return responseModel;
        }

        #endregion

        #region Activity Buying Price / Slab
        public bool IsOptionOrTransferAdded(int activityId)
        {
            bool hasOptions = _Dbcontext.ActivitiesOptions.Any(o => o.ActivityId == activityId && o.StatusFlag);

            // If no options, return false immediately
            if (!hasOptions)
                return false;

            return true;
        }
        public List<ActivitiesSlabDTO> GetActivitiesSlabList(int ActivityId)
        {
            return _Dbcontext.ActivitiesSlab
                .Where(x => x.ActivityId == ActivityId && x.StatusFlag)
                .Select(y => new ActivitiesSlabDTO
                {
                    ActivityId = y.ActivityId,
                    SlabId = y.SlabId,
                    SlabName = y.SlabName,
                    FromDate = y.FromDate,
                    ToDate = y.ToDate,
                    BookingFromDate = y.BookingFromDate,
                    BookingToDate = y.BookingToDate,
                    StatusFlag = y.StatusFlag
                }).ToList();
        }

        public List<ActivitiesBuyingPricesDTO> GetActivityBuyingPriceList(int ActivityId, int SlabId)
        {
            var result = new List<ActivitiesBuyingPricesDTO>();

            //get active trancferId from Transfer Master
            var activeTransferMasterId = _Dbcontext.ActivitiesTransfersMaster.Where(t => t.StatusFlag).Select(t => t.TransferId).ToHashSet();

            // get selected transfer witch is active in Transfer Master
            var selectedTransfer = _Dbcontext.ActivitiesTransfers.Where(t => activeTransferMasterId.Contains(t.TransferId) && t.ActivityId == ActivityId && t.StatusFlag && t.IsActive).ToList();
            var selectedTransfersId = selectedTransfer.Select(t => t.TransferId).ToHashSet();

            //get price if avalable in buyingprice for selected transfer
            var buyingPricesWithTransfer = _Dbcontext.ActivitiesBuyingPrice.Where(x => selectedTransfersId.Contains(x.TransferId) && x.ActivityId == ActivityId && x.SlabId == SlabId && x.StatusFlag).ToList();

            foreach (var transfers in selectedTransfer)
            {
                bool hasTransferData = true;
                var dto = new ActivitiesBuyingPricesDTO
                {
                    BuyingId = 0,
                    ActivityId = ActivityId,
                    SlabId = SlabId,
                    TransferId = transfers.TransferId,
                    OptionId = 0,
                    Type = "Transfer",
                    AdultPrice = 0,
                    ChildPrice = 0,
                    FromPax = 1,
                    ToPax = 2,
                    TransferName = "",
                    OptionName = "",
                    IsPriceAllowed = true,
                    IsPaxAllowed = false
                };

                foreach (var tprice in buyingPricesWithTransfer)
                {
                    var dto1 = new ActivitiesBuyingPricesDTO
                    {
                        BuyingId = 0,
                        ActivityId = ActivityId,
                        SlabId = SlabId,
                        TransferId = transfers.TransferId,
                        OptionId = 0,
                        Type = "Transfer",
                        AdultPrice = 0,
                        ChildPrice = 0,
                        FromPax = 1,
                        ToPax = 2,
                        TransferName = "",
                        OptionName = "",
                        IsPriceAllowed = true,
                        IsPaxAllowed = false
                    };

                    if (tprice.TransferId == transfers.TransferId)
                    {
                        hasTransferData = false;
                        dto1.BuyingId = tprice.BuyingId;
                        dto1.AdultPrice = tprice.AdultPrice;
                        dto1.ChildPrice = tprice.ChildPrice;
                        dto1.FromPax = tprice.FromPax;
                        dto1.ToPax = tprice.ToPax;


                        // Try to get Transfer name from  Transfer Master
                        var transferMaster = _Dbcontext.ActivitiesTransfersMaster.FirstOrDefault(t => t.TransferId == transfers.TransferId && t.StatusFlag);
                        if (transferMaster != null)
                        {
                            dto1.TransferName = transferMaster.TransferName;
                            dto1.IsPriceAllowed = transferMaster.IsPriceAllowed;
                            dto1.IsPaxAllowed = transferMaster.IsPaxAllowed;
                        }
                        result.Add(dto1);
                    }
                }

                if (hasTransferData)
                {
                    // Try to get Transfer name from  Transfer Master
                    var transferMaster = _Dbcontext.ActivitiesTransfersMaster.FirstOrDefault(t => t.TransferId == transfers.TransferId && t.StatusFlag);
                    if (transferMaster != null)
                    {
                        dto.TransferName = transferMaster.TransferName;
                        dto.IsPriceAllowed = transferMaster.IsPriceAllowed;
                        dto.IsPaxAllowed = transferMaster.IsPaxAllowed;
                    }
                    if (dto.IsPaxAllowed == false)
                    {
                        dto.FromPax = 0;
                        dto.ToPax = 0;
                    }
                    if (dto.IsPaxAllowed == false && dto.IsPriceAllowed == false)
                    {
                        continue;
                    }
                    else
                    {
                        result.Add(dto);
                    }


                }

            }

            var activeOptionsId = _Dbcontext.ActivitiesOptions.Where(o => o.StatusFlag && o.ActivityId == ActivityId).Select(o => o.OptionId).ToHashSet();

            var buyingPricesWithOption = _Dbcontext.ActivitiesBuyingPrice.Where(x => activeOptionsId.Contains(x.OptionId) && x.ActivityId == ActivityId && x.SlabId == SlabId && x.StatusFlag).ToList();


            var activeOptionsData = _Dbcontext.ActivitiesOptions.Where(o => o.StatusFlag && o.ActivityId == ActivityId).ToList();
            foreach (var option in activeOptionsData)
            {
                var dto = new ActivitiesBuyingPricesDTO
                {
                    BuyingId = 0,
                    ActivityId = ActivityId,
                    SlabId = SlabId,
                    TransferId = 0,
                    OptionId = option.OptionId,
                    Type = "Option",
                    AdultPrice = 0,
                    ChildPrice = 0,
                    FromPax = 0,
                    ToPax = 0,
                    TransferName = "",
                    OptionName = option.OptionName,
                    IsPriceAllowed = true,
                    IsPaxAllowed = false
                };
                var opWithPr = buyingPricesWithOption.FirstOrDefault(f => f.ActivityId == ActivityId && f.OptionId == option.OptionId && f.SlabId == SlabId && f.StatusFlag);

                if (opWithPr != null)
                {
                    dto.BuyingId = opWithPr.BuyingId;
                    dto.AdultPrice = opWithPr.AdultPrice;
                    dto.ChildPrice = opWithPr.ChildPrice;
                }
                result.Add(dto);
            }
            return result.OrderByDescending(x => x.TransferId).ThenBy(x => x.OptionId).ToList();
        }
        public ResponseModel SaveActivitySlab(ActivitiesSlabDTO data)
        {
            var responseModel = new ResponseModel();

            try
            {
                if (data.SlabId > 0)
                {
                    // Try to find an existing active slab
                    var existingSlab = _Dbcontext.ActivitiesSlab.FirstOrDefault(s => s.SlabId == data.SlabId && s.ActivityId == data.ActivityId && s.StatusFlag);

                    if (existingSlab != null)
                    {
                        // Update the existing slab
                        existingSlab.SlabName = data.SlabName;
                        existingSlab.FromDate = data.FromDate;
                        existingSlab.ToDate = data.ToDate;
                        existingSlab.BookingFromDate = data.BookingFromDate;
                        existingSlab.BookingToDate = data.BookingToDate;
                        existingSlab.UpdatedBy = GetCurrentUserId();
                        existingSlab.UpdatedOn = DateTime.Now;

                        _Dbcontext.SaveChanges();

                        responseModel.Status = StatusEnums.success.ToString();
                        responseModel.Message = "Slab updated successfully!";
                        responseModel.Data = existingSlab.ActivityId;
                    }
                    else
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Slab not found for update!";
                    }
                }
                else
                {
                    // Check for duplicate slab
                    bool isDuplicate = _Dbcontext.ActivitiesSlab.Any(s =>
                        s.ActivityId == data.ActivityId &&
                        s.SlabName == data.SlabName &&
                        s.FromDate == data.FromDate &&
                        s.ToDate == data.ToDate &&
                        s.BookingFromDate == data.BookingFromDate &&
                        s.BookingToDate == data.BookingToDate &&
                        s.StatusFlag
                    );

                    if (isDuplicate)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "A slab with the same details already exists for this activity!";
                        return responseModel;
                    }

                    // Insert a new slab
                    var newSlab = new ActivitiesSlab
                    {
                        SlabName = data.SlabName,
                        FromDate = data.FromDate,
                        ToDate = data.ToDate,
                        ActivityId = data.ActivityId,
                        BookingFromDate = data.BookingFromDate,
                        BookingToDate = data.BookingToDate,
                        StatusFlag = true,
                        CreatedBy = GetCurrentUserId(),
                        CreatedOn = DateTime.Now
                    };

                    _Dbcontext.ActivitiesSlab.Add(newSlab);
                    _Dbcontext.SaveChanges();

                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Slab saved successfully!";
                    responseModel.Data = newSlab.ActivityId;
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Failed to save slab. Error: " + ex.Message;
            }

            return responseModel;
        }
        public ResponseModel DeleteActivitySlab(int slabId)
        {
            var response = new ResponseModel();
            try
            {
                var slab = _Dbcontext.ActivitiesSlab.FirstOrDefault(s => s.SlabId == slabId && s.StatusFlag);
                if (slab == null)
                {
                    response.Status = StatusEnums.error.ToString();
                    response.Message = "Slab not found or already deleted.";
                    return response;
                }
                slab.StatusFlag = false;
                slab.UpdatedOn = DateTime.Now;
                slab.UpdatedBy = GetCurrentUserId();

                _Dbcontext.SaveChanges();
                response.Status = StatusEnums.success.ToString();
                response.Message = "Slab deleted successfully.";
            }
            catch (Exception ex)
            {
                response.Status = StatusEnums.error.ToString();
                response.Message = "Error deleting slab: " + ex.Message;
            }
            return response;
        }
        public ResponseModel SaveActivityBuyingPrice(List<ActivitiesBuyingPricesDTO> buyingPriceViewModel)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (buyingPriceViewModel == null || buyingPriceViewModel.Count == 0)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "No buying price data provided.";
                    return responseModel;
                }

                int activityId = buyingPriceViewModel.First().ActivityId;
                int slabId = buyingPriceViewModel.First().SlabId;

                var existingRecords = _Dbcontext.ActivitiesBuyingPrice
                    .Where(x => x.ActivityId == activityId && x.SlabId == slabId && x.StatusFlag)
                    .ToList();

                foreach (var dto in buyingPriceViewModel)
                {
                    if (dto.BuyingId == 0)
                    {
                        var newEntity = new ActivitiesBuyingPrice
                        {
                            ActivityId = dto.ActivityId,
                            SlabId = dto.SlabId,
                            TransferId = dto.TransferId,
                            OptionId = dto.OptionId,
                            Type = dto.Type,
                            AdultPrice = dto.AdultPrice,
                            ChildPrice = dto.ChildPrice,
                            FromPax = dto.FromPax,
                            ToPax = dto.ToPax,
                            StatusFlag = true,
                            CreatedBy = GetCurrentUserId(),
                            CreatedOn = DateTime.Now
                        };

                        _Dbcontext.ActivitiesBuyingPrice.Add(newEntity);
                    }
                    else
                    {
                        var match = existingRecords.FirstOrDefault(x =>
                            x.BuyingId == dto.BuyingId &&
                            x.SlabId == dto.SlabId &&
                            x.ActivityId == dto.ActivityId);

                        if (match != null)
                        {
                            match.AdultPrice = dto.AdultPrice;
                            match.ChildPrice = dto.ChildPrice;
                            match.FromPax = dto.FromPax;
                            match.ToPax = dto.ToPax;
                            match.StatusFlag = true; // re-enable if previously deleted
                            match.UpdatedBy = GetCurrentUserId();
                            match.UpdatedOn = DateTime.Now;
                        }
                        else
                        {
                            responseModel.Status = StatusEnums.error.ToString();
                            responseModel.Message = "One or more submitted records could not be matched for update.";
                            responseModel.Data = slabId;
                        }
                    }
                }

                var submittedIds = buyingPriceViewModel
                    .Where(x => x.ActivityId == activityId && x.SlabId == slabId)
                    .Select(x => x.BuyingId)
                    .ToHashSet();

                foreach (var old in existingRecords)
                {
                    if (!submittedIds.Contains(old.BuyingId))
                    {
                        old.StatusFlag = false;
                        old.UpdatedBy = GetCurrentUserId();
                        old.UpdatedOn = DateTime.Now;

                        // ❗ Soft delete associated selling prices
                        var relatedSellingPrices = _Dbcontext.ActivitiesSellingPrice.Where(s =>
                            s.ActivityId == old.ActivityId &&
                            s.SlabId == old.SlabId &&
                            s.TransferId == old.TransferId &&
                            s.OptionId == old.OptionId &&
                            s.Type == old.Type &&
                            s.FromPax == old.FromPax &&
                            s.ToPax == old.ToPax &&
                            s.StatusFlag).ToList();

                        foreach (var sPrice in relatedSellingPrices)
                        {
                            sPrice.StatusFlag = false;
                            sPrice.UpdatedBy = GetCurrentUserId();
                            sPrice.UpdatedOn = DateTime.Now;
                        }
                    }
                }

                _Dbcontext.SaveChanges();

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "Activity buying price updated successfully.";
                responseModel.Data = slabId;
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Error: " + ex.Message;
            }

            return responseModel;
        }


        #endregion

        #region Activity Selling Price
        public bool IsBuyingPriceAdded(int activityId)
        {
            bool hasBuying = _Dbcontext.ActivitiesBuyingPrice.Any(b => b.ActivityId == activityId && b.StatusFlag);
            // If no Buying, return false immediately
            if (!hasBuying)
                return false;

            return true;
        }

        public List<ActivitiesSellingPricesDTO> GetActivitySellingPriceList(int ActivityId, int SlabId)
        {
            var result = new List<ActivitiesSellingPricesDTO>();

            // Step 1: Get all valid buying prices for this activity & slab
            var buyingPrices = _Dbcontext.ActivitiesBuyingPrice
                .Where(x => x.ActivityId == ActivityId && x.SlabId == SlabId && x.StatusFlag)
                .ToList();

            if (!buyingPrices.Any())
                return result;

            // Step 2: Get all active Transfers and active Transfer Masters
            var activeTransfers = _Dbcontext.ActivitiesTransfers
                .Where(t => t.ActivityId == ActivityId && t.IsActive && t.StatusFlag)
                .ToList();
            var activeTransferIds = activeTransfers.Select(t => t.TransferId).ToHashSet();

            var activeTransferMasters = _Dbcontext.ActivitiesTransfersMaster
                .Where(t => t.StatusFlag)
                .ToDictionary(t => t.TransferId, t => t);

            // Step 3: Get all active options
            var activeOptions = _Dbcontext.ActivitiesOptions
                .Where(o => o.StatusFlag && o.ActivityId == ActivityId)
                .ToDictionary(o => o.OptionId, o => o);

            // Step 4: Get all selling prices
            var sellingPrices = _Dbcontext.ActivitiesSellingPrice
                .Where(x => x.ActivityId == ActivityId && x.SlabId == SlabId && x.StatusFlag)
                .ToList();

            foreach (var buying in buyingPrices)
            {
                // Skip Transfer if not mapped in ActivitiesTransfers or master is inactive
                if (buying.Type == "Transfer" &&
                    (!activeTransferIds.Contains(buying.TransferId) ||
                     !activeTransferMasters.ContainsKey(buying.TransferId)))
                {
                    continue;
                }

                // Skip Option if option is not active
                if (buying.Type == "Option" &&
                    (buying.OptionId == 0 || !activeOptions.ContainsKey(buying.OptionId)))
                {
                    continue;
                }

                var matchingSelling = sellingPrices.FirstOrDefault(sp =>
                    sp.ActivityId == buying.ActivityId &&
                    sp.SlabId == buying.SlabId &&
                    sp.OptionId == buying.OptionId &&
                    sp.TransferId == buying.TransferId &&
                    sp.Type == buying.Type &&
                    sp.FromPax == buying.FromPax &&
                    sp.ToPax == buying.ToPax &&
                    sp.StatusFlag);

                var dto = new ActivitiesSellingPricesDTO
                {
                    SellingId = matchingSelling?.SellingId ?? 0,
                    ActivityId = buying.ActivityId,
                    SlabId = buying.SlabId,
                    OptionId = buying.OptionId,
                    TransferId = buying.TransferId,
                    Type = buying.Type,
                    AdultPrice = buying.AdultPrice,
                    ChildPrice = buying.ChildPrice,
                    AdultMarkup = matchingSelling?.AdultMarkup ?? 0,
                    ChildMarkup = matchingSelling?.ChildMarkup ?? 0,
                    FromPax = buying.FromPax,
                    ToPax = buying.ToPax,
                    MarkupType = matchingSelling?.MarkupType ?? "Percentage",
                    StatusFlag = true,
                    IsPriceAllowed = true,
                    IsPaxAllowed = false
                };

                // Set Transfer details
                if (buying.TransferId > 0 && activeTransferMasters.TryGetValue(buying.TransferId, out var transfer))
                {
                    dto.TransferName = transfer.TransferName;
                    dto.IsPriceAllowed = transfer.IsPriceAllowed;
                    dto.IsPaxAllowed = transfer.IsPaxAllowed;
                }

                // Set Option details
                if (buying.OptionId > 0 && activeOptions.TryGetValue(buying.OptionId, out var option))
                {
                    dto.OptionName = option.OptionName;
                }

                result.Add(dto);
            }

            return result.OrderByDescending(x => x.TransferId).ThenBy(x => x.OptionId).ToList();
        }


        public ResponseModel SaveActivitySellingPrice(List<ActivitiesSellingPricesDTO> sellingPriceList)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (sellingPriceList == null || sellingPriceList.Count == 0)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "No selling price data provided.";
                    return responseModel;
                }

                int activityId = sellingPriceList.First().ActivityId;
                int slabId = sellingPriceList.First().SlabId;

                // Get related buying prices to derive base fields
                var buyingPrices = _Dbcontext.ActivitiesBuyingPrice.Where(x => x.ActivityId == activityId && x.SlabId == slabId && x.StatusFlag).ToList();

                if (buyingPrices == null || buyingPrices.Count == 0)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "No matching buying prices found for the given activity and slab.";
                    return responseModel;
                }

                var existingRecords = _Dbcontext.ActivitiesSellingPrice.Where(x => x.ActivityId == activityId && x.SlabId == slabId && x.StatusFlag).ToList();

                foreach (var dto in sellingPriceList)
                {
                    // Match the corresponding buying price based on shared attributes
                    var buyingMatch = buyingPrices.FirstOrDefault(b =>
                        b.ActivityId == dto.ActivityId &&
                        b.SlabId == dto.SlabId &&
                        b.TransferId == dto.TransferId &&
                        b.OptionId == dto.OptionId &&
                        b.Type == dto.Type &&
                        b.FromPax == dto.FromPax &&
                        b.ToPax == dto.ToPax);

                    if (buyingMatch == null)
                        continue;

                    if (dto.SellingId == 0)
                    {
                        var newEntity = new ActivitiesSellingPrice
                        {
                            ActivityId = buyingMatch.ActivityId,
                            SlabId = buyingMatch.SlabId,
                            TransferId = buyingMatch.TransferId,
                            OptionId = buyingMatch.OptionId,
                            Type = buyingMatch.Type,
                            FromPax = buyingMatch.FromPax,
                            ToPax = buyingMatch.ToPax,
                            AdultMarkup = dto.AdultMarkup,
                            ChildMarkup = dto.ChildMarkup,
                            MarkupType = dto.MarkupType,
                            StatusFlag = true,
                            CreatedBy = GetCurrentUserId(),
                            CreatedOn = DateTime.Now
                        };

                        _Dbcontext.ActivitiesSellingPrice.Add(newEntity);
                    }
                    else
                    {
                        var existing = existingRecords.FirstOrDefault(x =>
                            x.SellingId == dto.SellingId &&
                            x.ActivityId == dto.ActivityId &&
                            x.SlabId == dto.SlabId);

                        if (existing != null)
                        {
                            // Update only markup-related values
                            existing.AdultMarkup = dto.AdultMarkup;
                            existing.ChildMarkup = dto.ChildMarkup;
                            existing.MarkupType = dto.MarkupType;
                            existing.StatusFlag = true;
                            existing.UpdatedOn = DateTime.Now;
                            existing.UpdatedBy = GetCurrentUserId();
                        }
                        else
                        {
                            responseModel.Status = StatusEnums.error.ToString();
                            responseModel.Message = "Some submitted selling records could not be matched for update.";
                            responseModel.Data = slabId;
                            return responseModel;
                        }
                    }
                }

                // Soft delete logic: disable records not in submission
                var submittedIds = sellingPriceList
                    .Where(x => x.ActivityId == activityId && x.SlabId == slabId)
                    .Select(x => x.SellingId)
                    .ToHashSet();

                foreach (var old in existingRecords)
                {
                    if (!submittedIds.Contains(old.SellingId))
                    {
                        old.StatusFlag = false;
                        old.UpdatedBy = GetCurrentUserId();
                        old.UpdatedOn = DateTime.Now;
                    }
                }

                _Dbcontext.SaveChanges();

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "Activity selling price saved successfully.";
                responseModel.Data = slabId;
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Unexpected error: " + ex.Message;
            }

            return responseModel;
        }


        #endregion


        //need to work
        #region Activity List 
        public List<ActivitiesDetailsDTO> GetActivitiesList()
        {
            //var countrydata = _context.TP_CountryMaster.ToList();
            //var result = _Dbcontext.ActivitiesDetails.Select(x => new ActivitiesDetailsDTO
            //{
            //    ActivityId = x.ActivityId,
            //    ActivityName = x.ActivityName,
            //    CountryId = x.CountryId,
            //    StateName = _Dbcontext.ActivitiesStates.Where(y => y.Id == x.StateId).FirstOrDefault().Name,
            //    CityName = _Dbcontext.ActivitiesCity.Where(y => (y.CountryId == 101 && y.StateId == x.StateId && y.CityId == x.CityId) || (y.CountryId == x.CountryId && y.CityId == x.CityId)).FirstOrDefault().CityName,
            //    TourType = _Dbcontext.ActivitiesType.Where(y => y.ActivityTypeId == x.ActivityTypeId).FirstOrDefault().ActivityTypeName,
            //    Status = x.StatusFlag == true ? "Active" : "InActive"
            //}).ToList();

            //var data = (from activity in result
            //            join country in countrydata
            //            on activity.CountryId equals country.ID
            //            orderby activity.ActivityId descending
            //            select new ActivitiesDetailsDTO
            //            {
            //                CountryName = country.Name,
            //                ActivityId = activity.ActivityId,
            //                ActivityName = activity.ActivityName,
            //                CityName = activity.CityName,
            //                StateName = activity.StateName,
            //                Status = activity.Status,
            //                TourType = activity.TourType
            //            }).ToList();

            //return data;
            return null;
        }


        public (List<ActivityListItemDTO> PackageList, int TotalPage) GetActivityList(SearchActivityListDTO data)
        {
            // Fetch country data from another DbContext
            var countryData = _context.TP_CountryMaster.ToList();

            // Fetch package type data
            var activityTypeData = _Dbcontext.ActivitiesType.ToList();

            var query = (from activity in _Dbcontext.ActivitiesDetails
                         join city in _Dbcontext.ActivitiesCity on activity.CityId equals city.CityId
                         join state in _Dbcontext.ActivitiesStates on city.StateId equals state.Id into stateJoin
                         from state in stateJoin.DefaultIfEmpty()
                         where (data.CountryId == 0 || city.CountryId == data.CountryId)
                            && (data.CityId == 0 || city.CityId == data.CityId)
                            && (data.StateId == 0 || state.Id == data.StateId)
                         group new { activity, city, state } by activity.ActivityId into grouped
                         select grouped.FirstOrDefault());

            var resultList = query.AsEnumerable().ToList();

            //  Now apply PackageType filter in memory
            if (data.PackageType > 0)
            {
                resultList = resultList.Where(p =>
                    !string.IsNullOrEmpty(p.activity.ActivityTypesId) &&
                    p.activity.ActivityTypesId.Split(',')
                        .Select(id => int.TryParse(id, out var parsedId) ? parsedId : 0)
                        .Any(parsedId => parsedId == data.PackageType)
                ).ToList();
            }


            // If no data found, return empty list
            if (!resultList.Any())
            {
                return (new List<ActivityListItemDTO>(), 0);
            }

            // Filter by PackageStatus
            if (data.PackageStatus == 1)
            {
                resultList = resultList.Where(p => p.activity.StatusFlag == true).ToList();
            }
            else if (data.PackageStatus == 2)
            {
                resultList = resultList.Where(p => p.activity.StatusFlag == false).ToList();
            }

            // Filter by PackageStatus
            if (!string.IsNullOrEmpty(data.SearchText))
            {
                resultList = resultList.Where(p => !string.IsNullOrEmpty(p.activity.ActivityName) && !string.IsNullOrEmpty(p.activity.Slug) && (p.activity.ActivityName.StartsWith(data.SearchText, StringComparison.OrdinalIgnoreCase) || p.activity.Slug.StartsWith(data.SearchText, StringComparison.OrdinalIgnoreCase))).ToList();
            }

            int totalRecords = resultList.Count();
            int totalPages = (int)Math.Ceiling((double)totalRecords / data.PageSize);

            var paginatedData = resultList
                .OrderByDescending(p => p.activity.ActivityId)
                .Skip((data.PageId - 1) * data.PageSize)
                .Take(data.PageSize)
                .ToList();

            var Activities = paginatedData
                .Select(p => new ActivityListItemDTO
                {
                    PackageId = p.activity.ActivityId,
                    PackageName = p.activity.ActivityName,
                    CountryName = countryData.FirstOrDefault(c => c.ID == p.city.CountryId)?.Name ?? "Unknown",
                    CityName = p.city.CityName + (p.state != null ? ", (" + p.state.Name + ")" : ""),

                    // Convert comma-separated ActivityTypesId into comma-separated ActivityTypeName
                    PackageTypeName = string.Join(", ",
                        p.activity.ActivityTypesId.Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(id => int.TryParse(id, out var parsedId)
                                        ? activityTypeData.FirstOrDefault(t => t.ActivityTypeId == parsedId)?.ActivityTypeName
                                        : null)
                        .Where(name => !string.IsNullOrEmpty(name))),

                    Status = p.activity.StatusFlag ? "Active" : "Inactive",
                    Slug = p.activity.Slug,
                })
                .ToList();

            return (Activities, totalPages);
        }



        //public (List<ActivityListItemDTO> PackageList, int TotalPage) GetActivityList(SearchActivityListDTO data)
        //{
        //    // Fetch country data from another DbContext
        //    var countryData = _context.TP_CountryMaster.ToList();

        //    // Fetch package type data
        //    var activityTypeData = _Dbcontext.ActivitiesType.ToList();

        //    // Query to get unique package IDs
        //    var query = (from activity in _Dbcontext.ActivitiesDetails
        //                 join city in _Dbcontext.ActivitiesCity on activity.CityId equals city.CityId
        //                 join state in _Dbcontext.ActivitiesStates on city.StateId equals state.Id into stateJoin
        //                 from state in stateJoin.DefaultIfEmpty()
        //                 where (data.CountryId == 0 || city.CountryId == data.CountryId)
        //                    && (data.CityId == 0 || city.CityId == data.CityId)
        //                    && (data.StateId == 0 || state.Id == data.StateId)
        //                    && (data.PackageType == 0 || activity.ActivityTypeId == data.PackageType)
        //                 group new { activity, city, state } by activity.ActivityId into grouped
        //                 select grouped.FirstOrDefault());






        //    var resultList = query.ToList();

        //    // If no data found, return empty list
        //    if (!resultList.Any())
        //    {
        //        return (new List<ActivityListItemDTO>(), 0);
        //    }

        //    // Filter by PackageStatus
        //    if (data.PackageStatus == 1)
        //    {
        //        resultList = resultList.Where(p => p.activity.StatusFlag == true).ToList();
        //    }
        //    else if (data.PackageStatus == 2)
        //    {
        //        resultList = resultList.Where(p => p.activity.StatusFlag == false).ToList();
        //    }

        //    // Filter by SearchText Start with same name 
        //    if (!string.IsNullOrEmpty(data.SearchText))
        //    {
        //        resultList = resultList.Where(p => !string.IsNullOrEmpty(p.activity.ActivityName) && !string.IsNullOrEmpty(p.activity.Slug) && (p.activity.ActivityName.StartsWith(data.SearchText, StringComparison.OrdinalIgnoreCase) || p.activity.Slug.StartsWith(data.SearchText, StringComparison.OrdinalIgnoreCase))).ToList();
        //    }


        //    int totalRecords = resultList.Count();
        //    int totalPages = (int)Math.Ceiling((double)totalRecords / data.PageSize);

        //    var paginatedData = resultList
        //        .OrderByDescending(p => p.activity.ActivityId)
        //        .Skip((data.PageId - 1) * data.PageSize)
        //        .Take(data.PageSize)
        //        .ToList();

        //    var Activities = paginatedData
        //        .Select(p => new ActivityListItemDTO
        //        {
        //            PackageId = p.activity.ActivityId,
        //            PackageName = p.activity.ActivityName,
        //            CountryName = countryData.FirstOrDefault(c => c.ID == p.city.CountryId)?.Name ?? "Unknown",
        //            CityName = p.city.CityName + (p.state != null ? ", (" + p.state.Name + ")" : ""),
        //            PackageTypeName = activityTypeData.FirstOrDefault(t => t.ActivityTypeId == p.activity.ActivityTypeId)?.ActivityTypeName ?? "Unknown",
        //            Status = p.activity.StatusFlag == true ? "Active" : "Inactive",
        //            Slug = p.activity.Slug,
        //        })
        //        .ToList();

        //    return (Activities, totalPages);
        //}

        public ResponseModel UpdateActivityStatus(int ActivityId, bool NewStatus)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var package = _Dbcontext.ActivitiesDetails.Find(ActivityId);
                if (package == null)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Activity not found.";
                    return responseModel;
                }

                package.StatusFlag = NewStatus;

                try
                {
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Activity status changed successfully.";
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


        //need to work
        #region Country/City wise Pages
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

        public ResponseModel SavePage(ActivitiesCountryCityDynamicPage model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                model.Name = model.Name?.Trim();
                model.Slug = GenerateSlug(model.Slug).ToLower().Trim();

                // Check if CountryCityDynamicPage or Slug already exists
                bool isDuplicate = _Dbcontext.ActivityCountryCityDynamicPage
                    .AsNoTracking()
                    .Any(p => (p.Name.ToLower() == model.Name.ToLower() || p.Slug.ToLower() == model.Slug));

                if (isDuplicate)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Page Name or Slug already exists.";
                    return responseModel;
                }

                if (model.Id == 0) // Add Mode
                {
                    var newPage = new ActivitiesCountryCityDynamicPage
                    {
                        Name = model.Name,
                        Slug = model.Slug,
                        StatusFlag = true,
                        CreatedBy = GetCurrentUserId(),
                        CreatedOn = DateTime.Now
                    };

                    _Dbcontext.ActivityCountryCityDynamicPage.Add(newPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _Dbcontext.ActivityCountryCityDynamicPage
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Page not found";
                        return responseModel;
                    }

                    existingPackageCity.Name = model.Name;
                    existingPackageCity.UpdatedOn = DateTime.Now;
                    existingPackageCity.UpdatedBy = GetCurrentUserId();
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
        public ResponseModel CountryCityDynamicPageBannerImages(ActivitiesCountryCityDynamicPageBannerImages model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.Id == 0) // Add Mode
                {
                    var newbannerPage = new ActivitiesCountryCityDynamicPageBannerImages
                    {
                        PageId = model.PageId,
                        Title = model.Title,
                        imageURL = model.imageURL,
                        imageAlt = model.imageAlt,
                        ButtonURL = model.ButtonURL,
                        ButtonTitle = model.ButtonTitle,
                        statusflag = true,
                        CreatedOn = DateTime.Now,
                        CreatedBy = GetCurrentUserId()
                    };

                    _Dbcontext.ActivityCountryCityDynamicPageBannerImages.Add(newbannerPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _Dbcontext.ActivityCountryCityDynamicPageBannerImages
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
                    existingPackageCity.UpdatedBy = GetCurrentUserId();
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
        public ResponseModel CountryCityDynamicPageRaating(ActivitiesCountryCityDynamicPageRaating model)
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
                    var newRatingPage = new ActivitiesCountryCityDynamicPageRaating
                    {
                        PageId = model.PageId,
                        ReviewsRating = model.ReviewsRating,
                        TrustpilotRating = model.TrustpilotRating,
                        TripAdvisorRating = model.TripAdvisorRating,
                        GoogleRating = model.GoogleRating,
                        statusflag = true,
                        CreatedBy = GetCurrentUserId(),
                        CreatedOn = DateTime.Now
                    };

                    _Dbcontext.ActivityCountryCityDynamicPageRaating.Add(newRatingPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _Dbcontext.ActivityCountryCityDynamicPageRaating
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
                    existingPackageCity.UpdatedOn = DateTime.Now;
                    existingPackageCity.UpdatedBy = GetCurrentUserId();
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
        public ResponseModel CountryCityDynamicPageHeading(ActivitiesCountryCityDynamicPageHeading model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.Id == 0) // Add Mode
                {
                    var newHeadingPage = new ActivitiesCountryCityDynamicPageHeading
                    {
                        PageId = model.PageId,
                        Title = model.Title,
                        Description = model.Description,
                        statusflag = true,
                        CreatedBy = GetCurrentUserId(),
                        CreatedOn = DateTime.Now
                    };

                    _Dbcontext.ActivityCountryCityDynamicPageHeading.Add(newHeadingPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _Dbcontext.ActivityCountryCityDynamicPageHeading
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Heading not found";
                        return responseModel;
                    }

                    existingPackageCity.Title = model.Title;
                    existingPackageCity.Description = model.Description;
                    existingPackageCity.UpdatedBy = GetCurrentUserId();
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
        public ResponseModel CountryCityDynamicPagePackage(ActivitiesCountryCityDynamicPagePackage model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.Id == 0) // Add Mode
                {
                    var newHeadingPage = new ActivitiesCountryCityDynamicPagePackage
                    {
                        PageId = model.PageId,
                        Title = model.Title,
                        Data = model.Data,
                        statusflag = true,
                        CreatedBy = GetCurrentUserId(),
                        CreatedOn = DateTime.Now
                    };

                    _Dbcontext.ActivityCountryCityDynamicPagePackage.Add(newHeadingPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _Dbcontext.ActivityCountryCityDynamicPagePackage
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Package not found";
                        return responseModel;
                    }

                    existingPackageCity.Title = model.Title;
                    existingPackageCity.Data = model.Data;
                    existingPackageCity.UpdatedBy = GetCurrentUserId();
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
        public List<ActivitiesCountryCityDynamicPageFAQ> GetPageFAQs(int pageId)
        {
            List<ActivitiesCountryCityDynamicPageFAQ> fAQs = new List<ActivitiesCountryCityDynamicPageFAQ>();
            fAQs = _Dbcontext.ActivityCountryCityDynamicPageFAQ.Where(f => f.PageId == pageId && f.StatusFlag == true).ToList();

            return fAQs;
        }
        public ResponseModel SaveFAQs(List<ActivitiesCountryCityDynamicPageFAQ> faqs)
        {
            var response = new ResponseModel();
            try
            {
                var PageId = faqs.First().PageId;

                var existingfaq = _Dbcontext.ActivityCountryCityDynamicPageFAQ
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
                        _Dbcontext.ActivityCountryCityDynamicPageFAQ.Update(existingDesc);
                        _Dbcontext.SaveChanges();
                    }
                    else
                    {
                        // Insert new record
                        ActivitiesCountryCityDynamicPageFAQ ent = new ActivitiesCountryCityDynamicPageFAQ();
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

        public ResponseModel GetFeaturedActivities()
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                var data = _Dbcontext.FeaturedActivities.FirstOrDefault();
                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "Featured Activities";
                responseModel.Data = data;
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Unexpected error: " + ex.Message;
            }
            return responseModel;
        }

        public ResponseModel SaveFeaturedActivities(FeaturedActivities model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.Id == 0) // Add Mode
                {
                    var newModel = new FeaturedActivities
                    {
                        ActivityIds = model.ActivityIds
                    };

                    _Dbcontext.FeaturedActivities.Add(newModel);
                }
                else // Edit Mode
                {
                    var existingdata = _Dbcontext.FeaturedActivities.FirstOrDefault(p => p.Id == model.Id);

                    if (existingdata == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Featured Activities not found";
                        return responseModel;
                    }

                    existingdata.ActivityIds = model.ActivityIds;
                }
                try
                {
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.Id == 0 ? "Featured Activities Added successfully" : "Featured Activities Updated successfully";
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

        public ResponseModel GetThingstodoActivity()
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                var data = _Dbcontext.ThingsToDoActivityPage.FirstOrDefault();
                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "ThingsToDo for Activity";
                responseModel.Data = data;
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Unexpected error: " + ex.Message;
            }
            return responseModel;
        }

        public ResponseModel SaveThingsToDoActivity(ThingsToDoActivityPage model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.Id == 0) // Add Mode
                {
                    var newModel = new ThingsToDoActivityPage
                    {
                        ThingsToDoIds = model.ThingsToDoIds
                    };

                    _Dbcontext.ThingsToDoActivityPage.Add(newModel);
                }
                else // Edit Mode
                {
                    var existingdata = _Dbcontext.ThingsToDoActivityPage.FirstOrDefault(p => p.Id == model.Id);

                    if (existingdata == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "ThingsToDo for Activity not found";
                        return responseModel;
                    }

                    existingdata.ThingsToDoIds = model.ThingsToDoIds;
                }
                try
                {
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.Id == 0 ? "ThingsToDo for Activity Added successfully" : "ThingsToDo for Activity Updated successfully";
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

        #region Smart Type

        public async Task<ResponseModel> GetAllTypesAsync()
        {
            var list = await _Dbcontext.SmartActivityType.ToListAsync();
            return new ResponseModel { Status = "Success ", Data = list };
        }

        public async Task<ResponseModel> GetTypeByIdAsync(int id)
        {
            var entity = await _Dbcontext.SmartActivityType.FindAsync(id);
            if (entity == null)
                return new ResponseModel { Status = "Error", Message = "Type not found" };

            return new ResponseModel { Status = "Success ", Data = entity };
        }

        public async Task<ResponseModel> SaveTypeAsync(SmartActivityType model, IFormFile? webFile, IFormFile? mobileFile)
        {
            SmartActivityType entity;

            if (model.Id > 0)
            {
                entity = await _Dbcontext.SmartActivityType.FindAsync(model.Id);
                if (entity == null)
                    return new ResponseModel { Status = "Error", Message = "Type not found" };
            }
            else
            {
                entity = new SmartActivityType();
                entity.IsActive = true;
            }

            entity.Name = model.Name;
            entity.AltText = model.AltText;
            entity.IsActive = model.IsActive;

            if (webFile != null && webFile.Length > 0)
            {
                string fileName = _folderName + $"/smart/type/{Guid.NewGuid()}{Path.GetExtension(webFile.FileName)}";
                using var stream = webFile.OpenReadStream();
                await _blobService.UploadFileAsync(stream, fileName, webFile.ContentType);
                entity.WebImage = CDN_BASE_URL + fileName;
            }

            if (mobileFile != null && mobileFile.Length > 0)
            {
                string fileName = _folderName + $"/smart/type/mobile/{Guid.NewGuid()}{Path.GetExtension(mobileFile.FileName)}";
                using var stream = mobileFile.OpenReadStream();
                await _blobService.UploadFileAsync(stream, fileName, mobileFile.ContentType);
                entity.MobileImage = CDN_BASE_URL + fileName;
            }

            if (model.Id == 0)
                await _Dbcontext.SmartActivityType.AddAsync(entity);

            await _Dbcontext.SaveChangesAsync();
            return new ResponseModel { Status = "Success ", Message = "Type saved successfully" };
        }

        public async Task<ResponseModel> ToggleTypeStatusAsync(int id)
        {
            var entity = await _Dbcontext.SmartActivityType.FindAsync(id);
            if (entity == null)
                return new ResponseModel { Status = "Error", Message = "Type not found" };

            entity.IsActive = !entity.IsActive;
            await _Dbcontext.SaveChangesAsync();

            return new ResponseModel { Status = "Success ", Message = "Status updated" };
        }

        public async Task<ResponseModel> DeleteTypeAsync(int id)
        {
            var entity = await _Dbcontext.SmartActivityType.FindAsync(id);
            if (entity == null)
                return new ResponseModel { Status = "Error", Message = "Type not found" };

            _Dbcontext.SmartActivityType.Remove(entity);
            await _Dbcontext.SaveChangesAsync();

            return new ResponseModel { Status = "Success ", Message = "Type deleted" };
        }

        #endregion

        #region Smart Group

        public async Task<ResponseModel> GetAllGroupsAsync()
        {
            var list = await _Dbcontext.SmartActivityGroup.ToListAsync();
            return new ResponseModel { Status = "Success ", Data = list };
        }

        public async Task<ResponseModel> GetGroupByIdAsync(int id)
        {
            var entity = await _Dbcontext.SmartActivityGroup.FindAsync(id);
            if (entity == null)
                return new ResponseModel { Status = "Error", Message = "Group not found" };

            return new ResponseModel { Status = "Success ", Data = entity };
        }

        public async Task<ResponseModel> SaveGroupAsync(SmartActivityGroup model, IFormFile? webFile, IFormFile? mobileFile)
        {
            SmartActivityGroup entity;

            if (model.Id > 0)
            {
                entity = await _Dbcontext.SmartActivityGroup.FindAsync(model.Id);
                if (entity == null)
                    return new ResponseModel { Status = "Error", Message = "Group not found" };
            }
            else
            {
                entity = new SmartActivityGroup();
                entity.IsActive = true;
            }

            entity.Name = model.Name;
            entity.AltText = model.AltText;
            entity.IsActive = model.IsActive;

            if (webFile != null && webFile.Length > 0)
            {
                string fileName = _folderName + $"/smart/group/{Guid.NewGuid()}{Path.GetExtension(webFile.FileName)}";
                using var stream = webFile.OpenReadStream();
                await _blobService.UploadFileAsync(stream, fileName, webFile.ContentType);
                entity.WebImage = CDN_BASE_URL + fileName;
            }

            if (mobileFile != null && mobileFile.Length > 0)
            {
                string fileName = _folderName + $"/smart/group/mobile/{Guid.NewGuid()}{Path.GetExtension(mobileFile.FileName)}";
                using var stream = mobileFile.OpenReadStream();
                await _blobService.UploadFileAsync(stream, fileName, mobileFile.ContentType);
                entity.MobileImage = CDN_BASE_URL + fileName;
            }

            if (model.Id == 0)
                await _Dbcontext.SmartActivityGroup.AddAsync(entity);

            await _Dbcontext.SaveChangesAsync();
            return new ResponseModel { Status = "Success ", Message = "Group saved successfully" };
        }

        public async Task<ResponseModel> ToggleGroupStatusAsync(int id)
        {
            var entity = await _Dbcontext.SmartActivityGroup.FindAsync(id);
            if (entity == null)
                return new ResponseModel { Status = "Error", Message = "Group not found" };

            entity.IsActive = !entity.IsActive;
            await _Dbcontext.SaveChangesAsync();

            return new ResponseModel { Status = "Success ", Message = "Status updated" };
        }

        public async Task<ResponseModel> DeleteGroupAsync(int id)
        {
            var entity = await _Dbcontext.SmartActivityGroup.FindAsync(id);
            if (entity == null)
                return new ResponseModel { Status = "Error", Message = "Group not found" };

            _Dbcontext.SmartActivityGroup.Remove(entity);
            await _Dbcontext.SaveChangesAsync();

            return new ResponseModel { Status = "Success ", Message = "Group deleted" };
        }

        #endregion

        #region Smart Experience

        public async Task<ResponseModel> GetAllExperienceAsync()
        {
            var list = await _Dbcontext.SmartActivityExperience.ToListAsync();
            return new ResponseModel { Status = "Success ", Data = list };
        }

        public async Task<ResponseModel> GetExperienceByIdAsync(int id)
        {
            var entity = await _Dbcontext.SmartActivityExperience.FindAsync(id);
            if (entity == null)
                return new ResponseModel { Status = "Error", Message = "Experience not found" };

            return new ResponseModel { Status = "Success ", Data = entity };
        }

        public async Task<ResponseModel> SaveExperienceAsync(SmartActivityExperience model)
        {
            SmartActivityExperience entity;

            if (model.Id > 0)
            {
                entity = await _Dbcontext.SmartActivityExperience.FindAsync(model.Id);
                if (entity == null)
                    return new ResponseModel { Status = "Error", Message = "Experience not found" };
            }
            else
            {
                entity = new SmartActivityExperience();
                entity.IsActive = true;
            }

            entity.Name = model.Name;
            entity.IsActive = model.IsActive;

            if (model.Id == 0)
                await _Dbcontext.SmartActivityExperience.AddAsync(entity);

            await _Dbcontext.SaveChangesAsync();
            return new ResponseModel { Status = "Success ", Message = "Experience saved successfully" };
        }

        public async Task<ResponseModel> ToggleExperienceStatusAsync(int id)
        {
            var entity = await _Dbcontext.SmartActivityExperience.FindAsync(id);
            if (entity == null)
                return new ResponseModel { Status = "Error", Message = "Experience not found" };

            entity.IsActive = !entity.IsActive;
            await _Dbcontext.SaveChangesAsync();

            return new ResponseModel { Status = "Success ", Message = "Status updated" };
        }

        public async Task<ResponseModel> DeleteExperienceAsync(int id)
        {
            var entity = await _Dbcontext.SmartActivityExperience.FindAsync(id);
            if (entity == null)
                return new ResponseModel { Status = "Error", Message = "Experience not found" };

            _Dbcontext.SmartActivityExperience.Remove(entity);
            await _Dbcontext.SaveChangesAsync();

            return new ResponseModel { Status = "Success ", Message = "Experience deleted" };
        }

        #endregion

        #region Smart AddOn

        public async Task<ResponseModel> GetAllAddOnAsync()
        {
            var list = await _Dbcontext.SmartActivityAddOn.ToListAsync();
            return new ResponseModel { Status = "Success ", Data = list };
        }

        public async Task<ResponseModel> GetAddOnByIdAsync(int id)
        {
            var entity = await _Dbcontext.SmartActivityAddOn.FindAsync(id);
            if (entity == null)
                return new ResponseModel { Status = "Error", Message = "AddOn not found" };

            return new ResponseModel { Status = "Success ", Data = entity };
        }

        public async Task<ResponseModel> SaveAddOnAsync(SmartActivityAddOn model)
        {
            SmartActivityAddOn entity;

            if (model.Id > 0)
            {
                entity = await _Dbcontext.SmartActivityAddOn.FindAsync(model.Id);
                if (entity == null)
                    return new ResponseModel { Status = "Error", Message = "AddOn not found" };
            }
            else
            {
                entity = new SmartActivityAddOn();
                entity.IsActive = true;
            }

            entity.Name = model.Name;
            entity.IsActive = model.IsActive;

            if (model.Id == 0)
                await _Dbcontext.SmartActivityAddOn.AddAsync(entity);

            await _Dbcontext.SaveChangesAsync();
            return new ResponseModel { Status = "Success ", Message = "AddOn saved successfully" };
        }

        public async Task<ResponseModel> ToggleAddOnStatusAsync(int id)
        {
            var entity = await _Dbcontext.SmartActivityAddOn.FindAsync(id);
            if (entity == null)
                return new ResponseModel { Status = "Error", Message = "AddOn not found" };

            entity.IsActive = !entity.IsActive;
            await _Dbcontext.SaveChangesAsync();

            return new ResponseModel { Status = "Success ", Message = "Status updated" };
        }

        public async Task<ResponseModel> DeleteAddOnAsync(int id)
        {
            var entity = await _Dbcontext.SmartActivityAddOn.FindAsync(id);
            if (entity == null)
                return new ResponseModel { Status = "Error", Message = "AddOn not found" };

            _Dbcontext.SmartActivityAddOn.Remove(entity);
            await _Dbcontext.SaveChangesAsync();

            return new ResponseModel { Status = "Success ", Message = "AddOn deleted" };
        }

        #endregion
        public async Task<List<SelectListItem>> GetSmartActivityTypeAsync()
        {
            var data = await _Dbcontext.SmartActivityType
                .Where(d => d.IsActive)
                .OrderBy(d => d.Name)
                .Select(d => new SelectListItem
                {
                    Value = d.Id.ToString(),
                    Text = d.Name
                })
                .ToListAsync();
            return data;
        }
        public async Task<List<SelectListItem>> GetSmartGroupAsync()
        {
            var data = await _Dbcontext.SmartActivityGroup
                .Where(d => d.IsActive)
                .OrderBy(d => d.Name)
                .Select(d => new SelectListItem
                {
                    Value = d.Id.ToString(),
                    Text = d.Name
                })
                .ToListAsync();
            return data;
        }
        public async Task<List<SelectListItem>> GetSmartExperienceAsync()
        {
            var data = await _Dbcontext.SmartActivityExperience
                .Where(d => d.IsActive)
                .OrderBy(d => d.Name)
                .Select(d => new SelectListItem
                {
                    Value = d.Id.ToString(),
                    Text = d.Name
                })
                .ToListAsync();
            return data;
        }
        public async Task<List<SelectListItem>> GetSmartAddOnsAsync()
        {
            var data = await _Dbcontext.SmartActivityAddOn
                .Where(d => d.IsActive)
                .OrderBy(d => d.Name)
                .Select(d => new SelectListItem
                {
                    Value = d.Id.ToString(),
                    Text = d.Name
                })
                .ToListAsync();
            return data;
        }

    }
}
