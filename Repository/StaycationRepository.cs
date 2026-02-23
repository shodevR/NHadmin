using Azure.Core;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using NHBackendMigration.Constant;
using NHBackendMigration.Interface;
using NHBackendMigration.Migrations.StaycationDB;
using NHBackendMigration.Models;
using NHBackendMigration.Services;
using NHBackendMigration.ViewModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

namespace NHBackendMigration.Repository
{
    public class StaycationRepository : IStaycationRepository
    {
        private readonly StaycationDBContext _Dbcontext;
        private readonly CommonDbContext _context;
        public readonly IConfiguration _configuration;
        public readonly IHttpContextAccessor _contextAccessor;
        private readonly BlobStorageService _blobStorageService;


        public StaycationRepository(StaycationDBContext stcontext, CommonDbContext commonDb, IConfiguration configuration, IHttpContextAccessor contextAccessor, BlobStorageService blobStorageService)
        {
            _Dbcontext = stcontext;
            _context = commonDb;
            _configuration = configuration;
            _contextAccessor = contextAccessor;
            _blobStorageService = blobStorageService;
        }
        #region Staycation List
        //public ResponseModel StaycationList(SStaycationList sStaycationList)
        //{
        //    ResponseModel responseModel = new ResponseModel();
        //    try
        //    {
        //        // Ensure PageSize is not zero
        //        //if (sStaycationList.PageSize <= 0)
        //        //{
        //        //    throw new ArgumentException("PageSize must be greater than zero.");
        //        //}

        //        SqlParameter[] para = new SqlParameter[]
        //        {
        //            new SqlParameter("@PageSize", sStaycationList.PageSize),
        //            new SqlParameter("@PageId", sStaycationList.PageId),

        //            new SqlParameter("@SearchText", sStaycationList.SearchText ?? ""),
        //            new SqlParameter("@CountryId", sStaycationList.CountryId),
        //            new SqlParameter("@StateId", sStaycationList.StateId),
        //            new SqlParameter("@CityId", sStaycationList.CityId),
        //            new SqlParameter("@StaycationType", sStaycationList.StaycationType),
        //            new SqlParameter("@StaycationStatus", sStaycationList.StaycationStatus),
        //                };

        //        DbConnection db = new DbConnection();
        //        string connectionString = _configuration.GetConnectionString("StaycationConnection");
        //        var response = new StaycationListResponse();
        //        var dataset = db.GetDataSet("SPB_StaycationList", para, connectionString);
        //        if (dataset != null )//&& dataset.Tables.Count > 1)
        //        {
        //            if (sStaycationList.PageSize > 0)
        //            {
        //                response.TotalStaycations = dataset.Tables[0].Rows.Count;
        //                // Convert first table to List<PackageListModel>
        //                response.Staycations = dataset.Tables[0].AsEnumerable().Select(row => new StaycationListModel
        //                {
        //                    StaycationId = row.Field<int>("StaycationId"),
        //                    StaycationName = row.Field<string>("StaycationName"),
        //                    CountryName = row.Field<string>("CountryName"),
        //                    CityName = row.Field<string>("CityName"),
        //                    StaycationTypeName = row.Field<string>("StaycationTypeName"),
        //                    Status = row.Field<string>("Status"),
        //                    Slug = row.Field<string>("Slug"),
        //                    IsExpire = row.Field<int>("IsExpire")

        //                    //SupplierName = row.Field<string>("SupplierName")
        //                }).OrderByDescending(p => p.StaycationId)
        //                 .Skip((sStaycationList.PageId - 1) * sStaycationList.PageSize)
        //                 .Take(sStaycationList.PageSize)
        //                 .ToList();

        //                // Get total pages from the second table
        //                response.TotalPage = dataset.Tables[1].Rows[0].Field<int>("TotalPage");
        //                responseModel.Data = response;
        //            }
        //            else
        //            {
        //                response.TotalStaycations = dataset.Tables[0].Rows.Count;
        //                response.Staycations = dataset.Tables[0].AsEnumerable().Select(row => new StaycationListModel
        //                {
        //                    StaycationId = row.Field<int>("StaycationId"),
        //                    StaycationName = row.Field<string>("StaycationName"),
        //                    CountryName = row.Field<string>("CountryName"),
        //                    CityName = row.Field<string>("CityName"),
        //                    StaycationTypeName = row.Field<string>("StaycationTypeName"),
        //                    Status = row.Field<string>("Status"),
        //                    Slug = row.Field<string>("Slug"),
        //                    IsExpire = row.Field<int>("IsExpire")
        //                    //SupplierName = row.Field<string>("SupplierName")
        //                }).OrderByDescending(p => p.StaycationId)
        //                 .ToList();
        //                responseModel.Data = response;
        //            }
        //        }
        //    }
        //    catch (SqlException ex)
        //    {
        //        responseModel.Message = "Database error: " + ex.Message;
        //    }
        //    catch (Exception ex)
        //    {
        //        responseModel.Message = "Unexpected error: " + ex.Message;
        //    }
        //    return responseModel;
        //}

        public async Task<ResponseModel> InActiveExpStaycation()
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                var today = DateTime.Today;

                var slabs = _Dbcontext.Slabs
                    .Select(s => new
                    {
                        s.StaycationId,
                        s.FromDate
                    }).ToList();

                var slabData = slabs.GroupBy(s => s.StaycationId)
                    .Select(g => new
                    {
                        StaycationId = g.Key,
                        //MaxFromDate = g.Select(x => DateTime.ParseExact(x.FromDate, "dd-MMM-yyyy", CultureInfo.InvariantCulture)).Max()
                        MaxFromDate = g.Select(x =>DateTime.ParseExact(x.FromDate.Trim(),"dd-MMM-yyyy",CultureInfo.InvariantCulture)).Max()
                    }).ToList();

                var expiredStaycationIds = slabData.Where(s => s.MaxFromDate < today).Select(s => s.StaycationId).ToList();

                if (expiredStaycationIds.Any())
                {
                    var staycationsToInactivate = _Dbcontext.Staycations
                        .Where(s => expiredStaycationIds.Contains(s.StaycationId) && s.Status == true).ToList();

                    if (staycationsToInactivate.Any())
                    {
                        foreach (var staycation in staycationsToInactivate)
                        {
                            staycation.Status = false;
                        }

                        await _Dbcontext.SaveChangesAsync();

                        var inactivatedIds = string.Join(",", staycationsToInactivate.Select(s => s.StaycationId));

                        responseModel.Status = StatusEnums.success.ToString();
                        responseModel.Data = inactivatedIds;
                        responseModel.Message = $"Inactivated {staycationsToInactivate.Count} expired staycations successfully. StaycationIds: {inactivatedIds}";
                    }
                    else
                    {
                        responseModel.Status = StatusEnums.success.ToString();
                        responseModel.Data = "";
                        responseModel.Message = "No active staycations found to inactivate, even though slabs are expired.";
                    }
                }
                else
                {
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Data = "";
                    responseModel.Message = "No expired staycations found to inactivate.";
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

        public ResponseModel StaycationList(SStaycationList sStaycationList)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                // Prepare SQL parameters for the stored procedure
                SqlParameter[] para = new SqlParameter[]
                {
                    new SqlParameter("@PageSize", sStaycationList.PageSize),
                    new SqlParameter("@PageId", sStaycationList.PageId),
                    new SqlParameter("@SearchText", sStaycationList.SearchText ?? ""),
                    new SqlParameter("@CountryId", sStaycationList.CountryId),
                    new SqlParameter("@StateId", sStaycationList.StateId),
                    new SqlParameter("@CityId", sStaycationList.CityId),
                    new SqlParameter("@StaycationType", sStaycationList.StaycationType),
                    new SqlParameter("@StaycationStatus", sStaycationList.StaycationStatus),
                };

                // Create database connection
                DbConnection db = new DbConnection();
                string connectionString = _configuration.GetConnectionString("StaycationConnection");

                var response = new StaycationListResponse();
                var dataset = db.GetDataSet("SPB_StaycationList", para, connectionString);

                if (dataset != null && dataset.Tables.Count > 0)
                {
                    response.TotalStaycations = dataset.Tables[2].Rows[0].Field<int>("TotalStaycations");

                    // Map dataset rows to StaycationListModel
                    var staycations = dataset.Tables[0].AsEnumerable().Select(row => new StaycationListModel
                    {
                        StaycationId = row.Field<int>("StaycationId"),
                        StaycationName = row.Field<string>("StaycationName"),
                        CountryName = row.Field<string>("CountryName"),
                        CityName = row.Field<string>("CityName"),
                        StaycationTypeName = row.Field<string>("StaycationTypeName"),
                        Status = row.Field<string>("Status"),
                        Slug = row.Field<string>("Slug"),
                        IsExpire = row.Field<int>("IsExpire")
                    });

                    // 🛠️ Fixed: Removed duplicate code block. Common mapping handled above once.

                    if (sStaycationList.PageSize > 0)
                    {
                        // Pagination logic
                        response.Staycations = staycations
                        .OrderByDescending(p => p.StaycationId)
                        .ToList();

                        // ✅ Fix: Check if dataset has at least 2 tables before accessing dataset.Tables[1]
                        if (dataset.Tables.Count > 1 && dataset.Tables[1].Rows.Count > 0)
                        {
                            response.TotalPage = dataset.Tables[1].Rows[0].Field<int>("TotalPage");
                        }
                    }
                    else
                    {
                        response.Staycations = staycations
                            .OrderByDescending(p => p.StaycationId)
                            .ToList();
                    }

                    responseModel.Data = response;
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Staycations fetched successfully.";
                }
                else
                {
                    // 🛠️ Added: Handle empty dataset fallback
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "No data found.";
                }
            }
            catch (SqlException ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Database error: " + ex.Message;
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Unexpected error: " + ex.Message;
            }

            return responseModel;
        }


        public ResponseModel UpdateStaycationStatus(int StaycationId, bool NewStatus)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var staycation = _Dbcontext.Staycations.Find(StaycationId);
                if (staycation == null)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Staycation not found.";
                    return responseModel;
                }

                staycation.Status = NewStatus;
                staycation.UpdatedBy = GetCurrentUser();
                staycation.UpdatedOn = DateTime.Now;

                try
                {
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Staycation status changed successfully.";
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
        #endregion Staycation List
        public ResponseModel AddOrUpdateStaycationType(Staycation_TypeEnt staycationType)
        {
            var response = new ResponseModel();
            string UpdatedFileName = "";
            try
            {
                // Check if PackageTypeName or Slug already exists
                bool isDuplicate = _Dbcontext.StaycationTypes
                    .Any(p => (p.StaycationTypeName == staycationType.StaycationTypeName && p.StaycationTypeId != staycationType.StaycationTypeId));

                if (isDuplicate)
                {
                    response.Status = StatusEnums.error.ToString();
                    response.Message = "Staycation Type Name already exists.";
                    return response;
                }
                staycationType.StaycationTypeName = staycationType.StaycationTypeName?.Trim();

                // ✅ Check if the name is empty after trimming
                if (string.IsNullOrWhiteSpace(staycationType.StaycationTypeName))
                {
                    response.Status = "Error";
                    response.Message = "Staycation type name cannot be empty or just spaces.";
                    return response;
                }

                // Check if the entity already exists based on its ID
                if (staycationType.StaycationTypeId == 0)
                {
                    var newstaycationType = new Staycation_TypeEnt
                    {
                        StaycationTypeName = staycationType.StaycationTypeName,
                        Status = true,
                        Icon = "",
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now,
                    };

                    _Dbcontext.StaycationTypes.Add(newstaycationType);
                    _Dbcontext.SaveChanges();
                    newstaycationType.Icon = staycationType.Icon.Replace("@ID", newstaycationType.StaycationTypeId.ToString());
                    _Dbcontext.SaveChanges();
                    UpdatedFileName = newstaycationType.Icon;

                    // If the ID is 0, consider this a new entity and add it.
                    //_Dbcontext.StaycationTypes.Add(staycationType);
                    response.Message = "Staycation type added successfully.";
                }
                else
                {
                    // Otherwise, try to find the existing record.
                    var existingType = _Dbcontext.StaycationTypes.FirstOrDefault(st => st.StaycationTypeId == staycationType.StaycationTypeId);
                    if (existingType == null)
                    {
                        // If not found, treat it as a new entity.
                        _Dbcontext.StaycationTypes.Add(staycationType);
                        response.Message = "Staycation type added successfully.";
                    }
                    else
                    {
                        // Update properties on the existing entity.
                        existingType.StaycationTypeName = staycationType.StaycationTypeName;
                        existingType.UpdatedOn = DateTime.Now;
                        existingType.UpdatedBy = GetCurrentUser();
                        if (staycationType.Icon != "")
                        {
                            existingType.Icon = staycationType.Icon;
                        }
                        // If there are additional properties to update, do so here.
                        response.Message = "Staycation type updated successfully.";
                    }
                    UpdatedFileName = staycationType.Icon;
                }
                // Persist changes in the database.
                _Dbcontext.SaveChanges();

                response.Status = "Success";
                response.Data = UpdatedFileName;
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while adding/updating the staycation type: " + ex.Message;
            }

            return response;
        }


        public ResponseModel GetStaycationTypes()
        {
            var response = new ResponseModel();
            try
            {
                // Retrieve all staycation types from the StaycationDBContext
                var staycationTypes = _Dbcontext.StaycationTypes.Select(st => new Staycation_TypeList
                {
                    StaycationTypeId = st.StaycationTypeId,  // Include other necessary columns
                    StaycationTypCode = st.StaycationTypCode,
                    StaycationTypeName = st.StaycationTypeName,
                    Icon = st.Icon,
                    Status = st.Status ? "Active" : "In-Active"
                }).ToList();

                response.Status = "success";
                response.Data = staycationTypes;
                response.Message = "Staycation types retrieved successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "error";
                response.Data = null;
                response.Message = "An error occurred while retrieving the staycation types: " + ex.Message;
            }

            return response;
        }

        public ResponseModel DeleteStaycationType(int id)
        {
            var response = new ResponseModel();
            try
            {
                // Find the staycation type by its ID
                var staycationType = _Dbcontext.StaycationTypes.FirstOrDefault(st => st.StaycationTypeId == id);
                if (staycationType == null)
                {
                    response.Status = "Error";
                    response.Data = null;
                    response.Message = "Staycation type not found.";
                    return response;
                }

                // Remove the entity from the DbSet and save changes
                _Dbcontext.StaycationTypes.Remove(staycationType);
                _Dbcontext.SaveChanges();

                response.Status = "Success";
                response.Data = staycationType;
                response.Message = "Staycation type deleted successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while deleting the staycation type: " + ex.Message;
            }

            return response;
        }

        public Staycation_TypeEnt GetStaycationbyId(int id)
        {
            var staycationType = _Dbcontext.StaycationTypes
              .Where(p => p.StaycationTypeId == id)
              .Select(c => new Staycation_TypeEnt
              {
                  StaycationTypeId = c.StaycationTypeId,
                  StaycationTypeName = c.StaycationTypeName
              })
              .FirstOrDefault();
            return staycationType;
        }
        public ResponseModel UpdateStaycationTypeStatus(int Id, bool NewStatus)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var staycationtype = _Dbcontext.StaycationTypes.Find(Id);
                if (staycationtype == null)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Staycation not found.";
                    return responseModel;
                }

                staycationtype.Status = NewStatus;
                staycationtype.UpdatedBy = GetCurrentUser();
                staycationtype.UpdatedOn = DateTime.Now;
                try
                {
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Staycation status changed successfully.";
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

        #region Staycation Facilities
        public ResponseModel AddOrUpdateStaycationFacilities(StaycationFacility staycationFacilities)
        {
            var response = new ResponseModel();
            string UpdatedFileName = "";
            try
            {
                // Check if PackageTypeName or Slug already exists
                bool isDuplicate = _Dbcontext.StaycationFacilities
                    .Any(p => (p.FacilityName == staycationFacilities.FacilityName && p.FacilityId != staycationFacilities.FacilityId));

                if (isDuplicate)
                {
                    response.Status = StatusEnums.error.ToString();
                    response.Message = "Facility Name already exists.";
                    return response;
                }
                staycationFacilities.FacilityName = staycationFacilities.FacilityName?.Trim();
                // Check if the entity already exists based on its ID
                if (staycationFacilities.FacilityId == 0)
                {
                    var newstaycationFacilities = new StaycationFacility
                    {
                        FacilityName = staycationFacilities.FacilityName,
                        FacilityDesc = staycationFacilities.FacilityDesc,
                        Status = true,
                        Icon = "",
                        CreatedOn = DateTime.Now,
                        CreatedBy = GetCurrentUser(),
                    };

                    _Dbcontext.StaycationFacilities.Add(newstaycationFacilities);
                    _Dbcontext.SaveChanges();
                    newstaycationFacilities.Icon = staycationFacilities.Icon.Replace("@ID", newstaycationFacilities.FacilityId.ToString());
                    _Dbcontext.SaveChanges();
                    UpdatedFileName = newstaycationFacilities.Icon;
                    // If the ID is 0, consider this a new entity and add it.
                    //_Dbcontext.StaycationFacilities.Add(staycationFacilities);
                    response.Message = "Staycation Facilities added successfully.";
                }
                else
                {
                    // Otherwise, try to find the existing record.
                    var existingType = _Dbcontext.StaycationFacilities.FirstOrDefault(st => st.FacilityId == staycationFacilities.FacilityId);
                    if (existingType == null)
                    {
                        // If not found, treat it as a new entity.
                        _Dbcontext.StaycationFacilities.Add(staycationFacilities);
                        response.Message = "Staycation Facilities added successfully.";
                    }
                    else
                    {
                        // Update properties on the existing entity.
                        existingType.FacilityCode = staycationFacilities.FacilityCode;
                        existingType.FacilityName = staycationFacilities.FacilityName;
                        existingType.FacilityDesc = staycationFacilities.FacilityDesc;
                        existingType.UpdatedBy = GetCurrentUser();
                        existingType.UpdatedOn = DateTime.Now;

                        //existingType.Icon = staycationFacilities.Icon;
                        //existingType.Status = staycationFacilities.Status;
                        if (staycationFacilities.Icon != "")
                        {
                            existingType.Icon = staycationFacilities.Icon;
                        }
                        // If there are additional properties to update, do so here.
                        response.Message = "Staycation Facilities updated successfully.";
                    }
                    UpdatedFileName = staycationFacilities.Icon;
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
                response.Message = "An error occurred while adding/updating the staycation Facilities: " + ex.Message;
            }

            return response;
        }


        public ResponseModel GetStaycationFacilities()
        {
            var response = new ResponseModel();
            try
            {
                // Retrieve all staycation types from the StaycationDBContext
                var staycationFacilities = _Dbcontext.StaycationFacilities.Select(st => new StaycationFacilityList
                {
                    FacilityId = st.FacilityId,  // Include other necessary columns
                    FacilityCode = st.FacilityCode,
                    FacilityName = st.FacilityName,
                    Icon = st.Icon,
                    FacilityDesc = st.FacilityDesc,
                    Status = st.Status ? "Active" : "In-Active"
                }).ToList();

                response.Status = "Success";
                response.Data = staycationFacilities;
                response.Message = "Staycation Facilities retrieved successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while retrieving the staycation facilities: " + ex.Message;
            }

            return response;
        }

        public ResponseModel DeleteStaycationFacilities(int id)
        {
            var response = new ResponseModel();
            try
            {
                // Find the staycation type by its ID
                var staycationFacilities = _Dbcontext.StaycationFacilities.FirstOrDefault(st => st.FacilityId == id);
                if (staycationFacilities == null)
                {
                    response.Status = "Error";
                    response.Data = null;
                    response.Message = "Staycation Facility not found.";
                    return response;
                }

                // Remove the entity from the DbSet and save changes
                _Dbcontext.StaycationFacilities.Remove(staycationFacilities);
                _Dbcontext.SaveChanges();

                response.Status = "Success";
                response.Data = staycationFacilities;
                response.Message = "Staycation Facility deleted successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while deleting the staycation facility: " + ex.Message;
            }

            return response;
        }
        public StaycationFacility GetStaycationFacilitiesbyId(int id)
        {
            var staycationFacility = _Dbcontext.StaycationFacilities
              .Where(p => p.FacilityId == id)
              .Select(c => new StaycationFacility
              {
                  FacilityId = c.FacilityId,
                  FacilityName = c.FacilityName,
                  FacilityDesc = c.FacilityDesc,
                  Icon = c.Icon,
                  Status = c.Status
              })
              .FirstOrDefault();
            return staycationFacility;
        }
        public ResponseModel UpdateStaycationFacilityStatus(int Id, bool NewStatus)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var staycationtype = _Dbcontext.StaycationFacilities.Find(Id);
                if (staycationtype == null)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Facility not found.";
                    return responseModel;
                }

                staycationtype.Status = NewStatus;
                staycationtype.UpdatedOn = DateTime.Now;
                staycationtype.UpdatedBy = GetCurrentUser();

                try
                {
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Facility status changed successfully.";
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

        #endregion Staycation Facilities
        #region Staycation Feature
        public ResponseModel AddOrUpdateStaycationFeature(StaycationFeature staycationFeature)
        {
            var response = new ResponseModel();
            string UpdatedFileName = "";
            try
            {
                // Check if PackageTypeName or Slug already exists
                bool isDuplicate = _Dbcontext.StaycationFeature
                    .Any(p => (p.FeatureName == staycationFeature.FeatureName && p.FeatureId != staycationFeature.FeatureId));

                if (isDuplicate)
                {
                    response.Status = StatusEnums.error.ToString();
                    response.Message = "Feature Name already exists.";
                    return response;
                }
                staycationFeature.FeatureName = staycationFeature.FeatureName?.Trim();
                // Check if the entity already exists based on its ID
                if (staycationFeature.FeatureId == 0)
                {
                    var newstaycationFeature = new StaycationFeature
                    {
                        FeatureName = staycationFeature.FeatureName,
                        Status = true,
                        Icon = "",
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now,
                    };

                    _Dbcontext.StaycationFeature.Add(newstaycationFeature);
                    _Dbcontext.SaveChanges();
                    newstaycationFeature.Icon = staycationFeature.Icon.Replace("@ID", newstaycationFeature.FeatureId.ToString());
                    _Dbcontext.SaveChanges();
                    UpdatedFileName = newstaycationFeature.Icon;
                    // If the ID is 0, consider this a new entity and add it.
                    //_Dbcontext.StaycationFeature.Add(staycationFeature);
                    response.Message = "Staycation Feature added successfully.";
                }
                else
                {
                    // Otherwise, try to find the existing record.
                    var existingType = _Dbcontext.StaycationFeature.FirstOrDefault(st => st.FeatureId == staycationFeature.FeatureId);
                    if (existingType == null)
                    {
                        // If not found, treat it as a new entity.
                        _Dbcontext.StaycationFeature.Add(staycationFeature);
                        response.Message = "Staycation Feature added successfully.";
                    }
                    else
                    {
                        // Update properties on the existing entity.
                        existingType.FeatureName = staycationFeature.FeatureName;
                        existingType.UpdatedOn = DateTime.Now;
                        existingType.UpdatedBy = GetCurrentUser();
                        //existingType.Icon = staycationFeature.Icon;
                        //existingType.Status = staycationFeature.Status;
                        if (staycationFeature.Icon != "")
                        {
                            existingType.Icon = staycationFeature.Icon;
                        }
                        // If there are additional properties to update, do so here.
                        response.Message = "Staycation Feature updated successfully.";
                    }
                    UpdatedFileName = staycationFeature.Icon;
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
                response.Message = "An error occurred while adding/updating the staycation Feature: " + ex.Message;
            }

            return response;
        }


        public ResponseModel GetStaycationFeature()
        {
            var response = new ResponseModel();
            try
            {
                // Retrieve all staycation types from the StaycationDBContext
                var staycationFeature = _Dbcontext.StaycationFeature.Select(st => new StaycationFeatureList
                {
                    FeatureId = st.FeatureId,  // Include other necessary columns
                    FeatureName = st.FeatureName,
                    Icon = st.Icon,
                    Status = st.Status ? "Active" : "In-Active"
                }).ToList();

                response.Status = "Success";
                response.Data = staycationFeature;
                response.Message = "Staycation Feature retrieved successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while retrieving the staycation Feature: " + ex.Message;
            }

            return response;
        }

        public ResponseModel DeleteStaycationFeature(int id)
        {
            var response = new ResponseModel();
            try
            {
                // Find the staycation type by its ID
                var staycationFeature = _Dbcontext.StaycationFeature.FirstOrDefault(st => st.FeatureId == id);
                if (staycationFeature == null)
                {
                    response.Status = "Error";
                    response.Data = null;
                    response.Message = "Staycation Feature not found.";
                    return response;
                }

                // Remove the entity from the DbSet and save changes
                _Dbcontext.StaycationFeature.Remove(staycationFeature);
                _Dbcontext.SaveChanges();

                response.Status = "Success";
                response.Data = staycationFeature;
                response.Message = "Staycation Feature deleted successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while deleting the staycation Feature: " + ex.Message;
            }

            return response;
        }
        //public ResponseModel GetStaycationFeatureById(int id)
        //{
        //    var response = new ResponseModel();
        //    try
        //    {
        //        var facility = _Dbcontext.StaycationFeature.FirstOrDefault(f => f.FeatureId == id);
        //        if (facility == null)
        //        {
        //            response.Status = "Error";
        //            response.Data = null;
        //            response.Message = "Staycation Feature not found.";
        //        }
        //        else
        //        {
        //            response.Status = "Success";
        //            response.Data = facility;
        //            response.Message = "Staycation Feature retrieved successfully.";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        response.Status = "Error";
        //        response.Data = null;
        //        response.Message = "Error retrieving Feature: " + ex.Message;
        //    }
        //    return response;
        //}
        public ResponseModel UpdateStaycationFeatureStatus(int Id, bool NewStatus)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var staycationtype = _Dbcontext.StaycationFeature.Find(Id);
                if (staycationtype == null)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Feature not found.";
                    return responseModel;
                }

                staycationtype.Status = NewStatus;
                staycationtype.UpdatedBy = GetCurrentUser();
                staycationtype.UpdatedOn = DateTime.Now;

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
        public ResponseModel GetStaycationFeatureById(int id)
        {
            var response = new ResponseModel();
            try
            {
                var facility = _Dbcontext.StaycationFeature.FirstOrDefault(f => f.FeatureId == id);
                if (facility == null)
                {
                    response.Status = "Error";
                    response.Data = null;
                    response.Message = "Staycation Feature not found.";
                }
                else
                {
                    response.Status = "Success";
                    response.Data = facility;
                    response.Message = "Staycation Feature retrieved successfully.";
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

        #endregion Staycation Feature
        #region Room Facilities
        public ResponseModel AddOrUpdateRoomFacilities(RoomFacility roomFacilities)
        {
            var response = new ResponseModel();
            string UpdatedFileName = "";
            try
            {
                // Check if PackageTypeName or Slug already exists
                bool isDuplicate = _Dbcontext.RoomFacilities
                    .Any(p => (p.FacilityName == roomFacilities.FacilityName && p.FacilityId != roomFacilities.FacilityId));

                if (isDuplicate)
                {
                    response.Status = StatusEnums.error.ToString();
                    response.Message = "Facility Name already exists.";
                    return response;
                }
                roomFacilities.FacilityName = roomFacilities.FacilityName?.Trim();
                // Check if the entity already exists based on its ID
                if (roomFacilities.FacilityId == 0)
                {
                    var newroomFacilities = new RoomFacility
                    {
                        FacilityName = roomFacilities.FacilityName,
                        FacilityDesc = roomFacilities.FacilityDesc,
                        Status = true,
                        Icon = "",
                        IsExtraGuestPolicy = roomFacilities.IsExtraGuestPolicy,
                        CreatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now,
                    };

                    _Dbcontext.RoomFacilities.Add(newroomFacilities);
                    _Dbcontext.SaveChanges();
                    newroomFacilities.Icon = roomFacilities.Icon.Replace("@ID", newroomFacilities.FacilityId.ToString());
                    _Dbcontext.SaveChanges();
                    UpdatedFileName = newroomFacilities.Icon;
                    // If the ID is 0, consider this a new entity and add it.
                    //_Dbcontext.StaycationFacilities.Add(staycationFacilities);
                    response.Message = "Room Facilities added successfully.";
                }
                else
                {
                    // Otherwise, try to find the existing record.
                    var existingType = _Dbcontext.RoomFacilities.FirstOrDefault(st => st.FacilityId == roomFacilities.FacilityId);
                    if (existingType == null)
                    {
                        // If not found, treat it as a new entity.
                        _Dbcontext.RoomFacilities.Add(roomFacilities);
                        response.Message = "Room Facilities added successfully.";
                    }
                    else
                    {
                        // Update properties on the existing entity.
                        existingType.FacilityCode = roomFacilities.FacilityCode;
                        existingType.FacilityName = roomFacilities.FacilityName;
                        existingType.FacilityDesc = roomFacilities.FacilityDesc;
                        existingType.IsExtraGuestPolicy = roomFacilities.IsExtraGuestPolicy;
                        existingType.UpdatedOn = DateTime.Now;
                        existingType.UpdatedBy = GetCurrentUser();
                        if (roomFacilities.Icon != "")
                        {
                            existingType.Icon = roomFacilities.Icon;
                        }
                        //existingType.Status = roomFacilities.Status;
                        // If there are additional properties to update, do so here.
                        response.Message = "Room Facilities updated successfully.";
                    }
                    UpdatedFileName = roomFacilities.Icon;
                    _Dbcontext.SaveChanges();
                }
                // Persist changes in the database.


                response.Status = "Success";
                response.Data = UpdatedFileName;
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while adding/updating the Room Facilities: " + ex.Message;
            }

            return response;
        }


        public ResponseModel GetRoomFacilities()
        {
            var response = new ResponseModel();
            try
            {
                // Retrieve all Room Facilities from the StaycationDBContext
                var roomFacilities = _Dbcontext.RoomFacilities.Select(st => new RoomFacilityList
                {
                    FacilityId = st.FacilityId,  // Include other necessary columns
                    FacilityCode = st.FacilityCode,
                    FacilityName = st.FacilityName,
                    Icon = st.Icon,
                    FacilityDesc = st.FacilityDesc,
                    Status = st.Status ? "Active" : "In-Active",
                    IsExtraGuestPolicy = st.IsExtraGuestPolicy ? "Yes" : "No",
                }).ToList();

                response.Status = "Success";
                response.Data = roomFacilities;
                response.Message = "Room Facilities retrieved successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while retrieving the Room facilities: " + ex.Message;
            }

            return response;
        }

        public ResponseModel DeleteRoomFacilities(int id)
        {
            var response = new ResponseModel();
            try
            {
                // Find the staycation type by its ID
                var roomFacilities = _Dbcontext.RoomFacilities.FirstOrDefault(st => st.FacilityId == id);
                if (roomFacilities == null)
                {
                    response.Status = "Error";
                    response.Data = null;
                    response.Message = "Room Facility not found.";
                    return response;
                }

                // Remove the entity from the DbSet and save changes
                _Dbcontext.RoomFacilities.Remove(roomFacilities);
                _Dbcontext.SaveChanges();

                response.Status = "Success";
                response.Data = roomFacilities;
                response.Message = "Room Facility deleted successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while deleting the Room facility: " + ex.Message;
            }

            return response;
        }

        public RoomFacility GetRoomFacilitiesbyId(int id)
        {
            var roomFacility = _Dbcontext.RoomFacilities
              .Where(p => p.FacilityId == id)
              .Select(c => new RoomFacility
              {
                  FacilityId = c.FacilityId,
                  FacilityName = c.FacilityName,
                  FacilityDesc = c.FacilityDesc,
                  Icon = c.Icon,
                  IsExtraGuestPolicy = c.IsExtraGuestPolicy,
                  Status = c.Status
              })
              .FirstOrDefault();
            return roomFacility;
        }
        public ResponseModel UpdateRoomFacilityStatus(int Id, bool NewStatus)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var staycationtype = _Dbcontext.RoomFacilities.Find(Id);
                if (staycationtype == null)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Facility not found.";
                    return responseModel;
                }

                staycationtype.Status = NewStatus;
                staycationtype.UpdatedBy = GetCurrentUser();
                staycationtype.UpdatedOn = DateTime.Now;

                try
                {
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Facility status changed successfully.";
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

        #endregion Room Facilities
        #region Room Master
        public ResponseModel AddOrUpdateRoom(RoomMaster Room)
        {
            var response = new ResponseModel();
            try
            {
                // Check if PackageTypeName or Slug already exists
                bool isDuplicate = _Dbcontext.SRoomMaster
                    .Any(p => (p.RoomName == Room.RoomName && p.RoomId != Room.RoomId));

                if (isDuplicate)
                {
                    response.Status = StatusEnums.error.ToString();
                    response.Message = "Room Name already exists.";
                    return response;
                }
                Room.RoomName = Room.RoomName?.Trim();

                // Check if the entity already exists based on its ID
                if (Room.RoomId == 0)
                {
                    // If the ID is 0, consider this a new entity and add it.
                    Room.CreatedOn = DateTime.Now;
                    Room.CreatedBy = GetCurrentUser();
                    _Dbcontext.SRoomMaster.Add(Room);
                    response.Message = "Room added successfully.";
                }
                else
                {
                    // Otherwise, try to find the existing record.
                    var existingType = _Dbcontext.SRoomMaster.FirstOrDefault(st => st.RoomId == Room.RoomId);
                    if (existingType == null)
                    {
                        // If not found, treat it as a new entity.
                        _Dbcontext.SRoomMaster.Add(Room);
                        response.Message = "Room added successfully.";
                    }
                    else
                    {
                        // Update properties on the existing entity.
                        existingType.RoomName = Room.RoomName;
                        existingType.UpdatedOn = DateTime.Now;
                        existingType.UpdatedBy = GetCurrentUser();
                        // If there are additional properties to update, do so here.
                        response.Message = "Room updated successfully.";
                    }
                }
                // Persist changes in the database.
                _Dbcontext.SaveChanges();

                response.Status = "Success";
                response.Data = Room;
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while adding/updating the Room: " + ex.Message;
            }

            return response;
        }


        public ResponseModel GetRooms()
        {
            var response = new ResponseModel();
            try
            {
                // Retrieve all Rooms from the StaycationDBContext
                var Rooms = _Dbcontext.SRoomMaster.Select(st => new RoomMasterList
                {
                    RoomId = st.RoomId,  // Include other necessary columns
                    RoomCode = st.RoomCode,
                    RoomName = st.RoomName,
                    Status = st.Status ? "Active" : "In-Active"
                }).ToList();

                response.Status = "Success";
                response.Data = Rooms;
                response.Message = "Rooms retrieved successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while retrieving the Rooms: " + ex.Message;
            }

            return response;
        }
        public ResponseModel GetRoomsTrue()
        {
            var response = new ResponseModel();
            try
            {
                // Retrieve all Rooms from the StaycationDBContext
                var Rooms = _Dbcontext.SRoomMaster.Where(r => r.Status == true).ToList();

                response.Status = "success";
                response.Data = Rooms;
                response.Message = "Rooms retrieved successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "error";
                response.Data = null;
                response.Message = "An error occurred while retrieving the Rooms: " + ex.Message;
            }

            return response;
        }

        public ResponseModel DeleteRoom(int id)
        {
            var response = new ResponseModel();
            try
            {
                // Find the Room by its ID
                var Room = _Dbcontext.SRoomMaster.FirstOrDefault(st => st.RoomId == id);
                if (Room == null)
                {
                    response.Status = "Error";
                    response.Data = null;
                    response.Message = "Room not found.";
                    return response;
                }

                // Remove the entity from the DbSet and save changes
                _Dbcontext.SRoomMaster.Remove(Room);
                _Dbcontext.SaveChanges();

                response.Status = "Success";
                response.Data = Room;
                response.Message = "Room deleted successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while deleting the Room: " + ex.Message;
            }

            return response;
        }

        public RoomMaster GetRoombyId(int id)
        {
            var Room = _Dbcontext.SRoomMaster
              .Where(p => p.RoomId == id)
              .Select(c => new RoomMaster
              {
                  RoomId = c.RoomId,
                  RoomName = c.RoomName
              })
              .FirstOrDefault();
            return Room;
        }
        public ResponseModel UpdateRoomMasterStatus(int Id, bool NewStatus)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var staycationtype = _Dbcontext.SRoomMaster.Find(Id);
                if (staycationtype == null)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Room not found.";
                    return responseModel;
                }

                staycationtype.Status = NewStatus;
                staycationtype.UpdatedBy = GetCurrentUser();
                staycationtype.UpdatedOn = DateTime.Now;

                try
                {
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "Room status changed successfully.";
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

        #endregion Room Master
        #region Staycation
        public ResponseModel AddStaycation(Staycations_Ent staycation)
        {
            var response = new ResponseModel();
            try
            {
                staycation.CreatedBy = GetCurrentUser();
                staycation.CreatedOn = DateTime.Now;
                _Dbcontext.Staycations.Add(staycation);
                _Dbcontext.SaveChanges();
                response.Status = "Success";
                response.Message = "Staycation added successfully.";
                response.Data = staycation;
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = $"Error adding staycation: {ex.Message}";
                response.Data = null;
            }
            return response;
        }
        public ResponseModel GetAllStaycations()
        {
            var response = new ResponseModel();
            try
            {
                var staycations = _Dbcontext.Staycations.ToList();
                response.Status = "Success";
                response.Message = "Staycations retrieved successfully.";
                response.Data = staycations;
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = "Error retrieving staycations: {ex.Message}";
                response.Data = null;
            }
            return response;
        }
        public Staycations_Ent GetStaycationById(int id)
        {
            var response = new Staycations_Ent();
            try
            {
                response = _Dbcontext.Staycations.Find(id);
            }
            catch (Exception ex)
            {
                
            }
            return response;
        }
        public ResponseModel UpdateStaycation(Staycations_Ent staycation)
        {
            var response = new ResponseModel();
            try
            {
                var existingStaycation = _Dbcontext.Staycations
                    .FirstOrDefault(s => s.StaycationId == staycation.StaycationId);

                if (existingStaycation == null)
                {
                    response.Status = "Error";
                    response.Message = "Staycation not found.";
                    response.Data = null;
                    return response;
                }

                // Update all properties
                existingStaycation.StaycationName = staycation.StaycationName;
                existingStaycation.CountryId = staycation.CountryId;
                existingStaycation.CityId = staycation.CityId;
                existingStaycation.Location = staycation.Location;
                existingStaycation.MidTagline = staycation.MidTagline;
                existingStaycation.StaycationTypeId = staycation.StaycationTypeId;
                existingStaycation.TermsNConditions = staycation.TermsNConditions;
                existingStaycation.ShortDescription = staycation.ShortDescription;
                existingStaycation.IsRecommended = staycation.IsRecommended;
                existingStaycation.Duration = staycation.Duration;
                existingStaycation.CancellationPolicyId = staycation.CancellationPolicyId;
                existingStaycation.Slug = staycation.Slug;
                existingStaycation.IsBestSeller = staycation.IsBestSeller;
                existingStaycation.TagOnPrice = staycation.TagOnPrice;
                existingStaycation.IsFamilySpecial = staycation.IsFamilySpecial;
                existingStaycation.IsBestPricingGuranteed = staycation.IsBestPricingGuranteed;
                existingStaycation.PropertyType = staycation.PropertyType;
                existingStaycation.Status = staycation.Status;
                existingStaycation.WhatsNearBy = staycation.WhatsNearBy;
                existingStaycation.TopAttractions = staycation.TopAttractions;
                existingStaycation.PublicTransport = staycation.PublicTransport;
                existingStaycation.RestaurantsAndCafes = staycation.RestaurantsAndCafes;
                existingStaycation.ClosestAirports = staycation.ClosestAirports;
                existingStaycation.BeachesNearby = staycation.BeachesNearby;
                existingStaycation.HotelCategory = staycation.HotelCategory;
                existingStaycation.IsFeatured = staycation.IsFeatured;
                existingStaycation.IsGuestLove = staycation.IsGuestLove;
                existingStaycation.Rating = staycation.Rating;
                existingStaycation.NoOfReviews = staycation.NoOfReviews;
                existingStaycation.ReviewRemark = staycation.ReviewRemark;
                existingStaycation.Locality = staycation.Locality;
                existingStaycation.UpdatedOn = DateTime.Now;
                existingStaycation.UpdatedBy = GetCurrentUser();

                _Dbcontext.SaveChanges();

                response.Status = "Success";
                response.Message = "Staycation updated successfully.";
                response.Data = existingStaycation;
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = $"Error updating staycation: {ex.Message}";
                response.Data = null;
            }
            return response;
        }
        public ResponseModel AddOrUpdateStaycation(Staycations_Ent staycation)
        {
            var response = new ResponseModel();
            try
            {
                if (string.IsNullOrEmpty(staycation.Slug))
                {
                    staycation.Slug = GenerateSlug(staycation.StaycationName).ToLower().Trim();
                }
                // Check if name or Slug already exists
                bool isDuplicate = _Dbcontext.Staycations
                    .Any(p => (p.StaycationName == staycation.StaycationName || p.Slug == staycation.Slug) && p.StaycationId != staycation.StaycationId);

                if (isDuplicate)
                {
                    response.Status = StatusEnums.error.ToString();
                    response.Message = "Activities State Name or Slug already exists.";
                    return response;
                }
                if (staycation.StaycationId == 0)
                {
                    // If the ID is 0, consider this a new entity and add it.
                    staycation.CreatedOn = DateTime.Now;
                    staycation.CreatedBy = GetCurrentUser();
                    _Dbcontext.Staycations.Add(staycation);
                    response.Message = "Staycation added successfully.";
                }
                else
                {
                    // Otherwise, try to find the existing record.
                    var existingStaycation = _Dbcontext.Staycations.FirstOrDefault(st => st.StaycationId == staycation.StaycationId);
                    if (existingStaycation == null)
                    {
                        // If not found, treat it as a new entity.
                        _Dbcontext.Staycations.Add(staycation);
                        response.Message = "Staycation added successfully.";
                    }
                    else
                    {
                        // Update properties on the existing entity.
                        existingStaycation.StaycationName = staycation.StaycationName;
                        existingStaycation.CountryId = staycation.CountryId;
                        existingStaycation.StateId = staycation.StateId;
                        existingStaycation.CityId = staycation.CityId;
                        existingStaycation.Location = staycation.Location;
                        existingStaycation.StaycationAddress = staycation.StaycationAddress;
                        existingStaycation.StaycationTypeId = staycation.StaycationTypeId;
                        existingStaycation.TermsNConditions = staycation.TermsNConditions;
                        existingStaycation.ShortDescription = staycation.ShortDescription;
                        existingStaycation.IsRecommended = staycation.IsRecommended;
                        existingStaycation.Duration = staycation.Duration;
                        existingStaycation.CancellationPolicyId = staycation.CancellationPolicyId;
                        existingStaycation.Slug = staycation.Slug;
                        existingStaycation.MidTagline = staycation.MidTagline;
                        existingStaycation.TagOnPrice = staycation.TagOnPrice;
                        existingStaycation.IsFamilySpecial = staycation.IsFamilySpecial;
                        existingStaycation.IsBestPricingGuranteed = staycation.IsBestPricingGuranteed;
                        existingStaycation.PropertyType = staycation.PropertyType;
                        existingStaycation.Status = staycation.Status;
                        existingStaycation.WhatsNearBy = staycation.WhatsNearBy;
                        existingStaycation.TopAttractions = staycation.TopAttractions;
                        existingStaycation.PublicTransport = staycation.PublicTransport;
                        existingStaycation.RestaurantsAndCafes = staycation.RestaurantsAndCafes;
                        existingStaycation.ClosestAirports = staycation.ClosestAirports;
                        existingStaycation.BeachesNearby = staycation.BeachesNearby;
                        existingStaycation.HotelCategory = staycation.HotelCategory;
                        existingStaycation.IsFeatured = staycation.IsFeatured;
                        existingStaycation.IsGuestLove = staycation.IsGuestLove;
                        existingStaycation.Rating = staycation.Rating;
                        existingStaycation.NoOfReviews = staycation.NoOfReviews;
                        existingStaycation.ReviewRemark = staycation.ReviewRemark;
                        existingStaycation.Locality = staycation.Locality;
                        existingStaycation.CutPrice = staycation.CutPrice;
                        existingStaycation.FeatureIds = staycation.FeatureIds;
                        existingStaycation.CheckIn = staycation.CheckIn;
                        existingStaycation.CheckOut = staycation.CheckOut;
                        existingStaycation.UpdatedBy = GetCurrentUser();
                        existingStaycation.UpdatedOn = DateTime.Now;
                        existingStaycation.IsCountdownShow = staycation.IsCountdownShow;
                        existingStaycation.CountdownDate = staycation.CountdownDate;
                        existingStaycation.GrandTotalTag = staycation.GrandTotalTag;
                        existingStaycation.DiscountTag = staycation.DiscountTag;
                        existingStaycation.CouponTag = staycation.CouponTag;
                        existingStaycation.SeatsLeftTag = staycation.SeatsLeftTag;
                        existingStaycation.SmartExperience = staycation.SmartExperience;
                        existingStaycation.CountdownTag = staycation.CountdownTag;
                        existingStaycation.SmarPrefferedHotel = staycation.SmarPrefferedHotel;
                        existingStaycation.SmartGroup = staycation.SmartGroup;
                        existingStaycation.SmartInclusion = staycation.SmartInclusion;
                        // If there are additional properties to update, do so here.
                        response.Message = "Staycation updated successfully.";
                    }
                }
                // Persist changes in the database.
                _Dbcontext.SaveChanges();
                response.Status = "Success";
                response.Data = staycation;
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while adding/updating the staycation : " + ex.Message;
            }

            return response;
        }
        #endregion Staycation
        #region Staycation Description
        // staycation description
        /// <summary>
        /// Add or Update a Staycation Description
        /// </summary>
        /// <param name="descriptionEnt">The Staycation_DescriptionEnt object to add or update</param>
        /// <returns>ResponseModel with status, data, and message</returns>
        public ResponseModel AddOrUpdateStaycationDescription(StaycationDescriptionEnt descriptionEnt)
        {
            var response = new ResponseModel();
            try
            {
                var staycationId = descriptionEnt.data.First().StaycationId;

                var existingDescriptions = _Dbcontext.StaycationDescriptions
                   .Where(d => d.StaycationId == staycationId && d.Status == true)
                   .ToList();

                foreach (var desc in existingDescriptions)
                {
                    if (!descriptionEnt.data.Any(d => d.DescriptionId == desc.DescriptionId))
                    {
                        desc.Status = false;
                    }
                }

                // Step 2: Merge (Insert/Update) descriptions
                foreach (var newDesc in descriptionEnt.data)
                {
                    var existingDesc = existingDescriptions.FirstOrDefault(d => d.DescriptionId == newDesc.DescriptionId);
                    if (existingDesc != null)
                    {
                        // Update existing record
                        existingDesc.Description = newDesc.Description;
                        existingDesc.DescriptionName = newDesc.DescriptionName;
                        existingDesc.Status = true; // Ensure it's active
                        existingDesc.UpdatedOn = DateTime.Now;
                        existingDesc.UpdatedBy = GetCurrentUser();

                        _Dbcontext.StaycationDescriptions.Update(existingDesc);
                        _Dbcontext.SaveChanges();
                        //response.Status = StatusEnums.success.ToString();
                        //response.Message = "Description Updated successfully...";
                    }
                    else
                    {
                        // Insert new record
                        Staycation_DescriptionEnt ent = new Staycation_DescriptionEnt();
                        ent.StaycationId = staycationId;
                        ent.Description = newDesc.Description;
                        ent.DescriptionName = newDesc.DescriptionName;
                        ent.Status = true;
                        ent.CreatedBy = GetCurrentUser();
                        ent.CreatedOn = DateTime.Now;
                        _Dbcontext.Add(ent);
                        _Dbcontext.SaveChanges();
                        //response.Status = StatusEnums.success.ToString();
                        //response.Message = "Description added successfully...";
                        //response.Data = ent.DescriptionId;
                    }
                }
                _Dbcontext.SaveChanges();
                response.Status = "success";
                response.Data = descriptionEnt;
                response.Message = "Staycation Description added successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while adding/updating staycation description: " + ex.Message;

            }

            return response;
        }

        /// <summary>
        /// Get all Staycation Descriptions
        /// </summary>
        /// <returns>ResponseModel with a list of Staycation_DescriptionEnt</returns>
        public ResponseModel GetAllStaycationDescriptions()
        {
            var response = new ResponseModel();
            try
            {
                var descriptions = _Dbcontext.StaycationDescriptions.ToList();
                response.Status = "Success";
                response.Data = descriptions;
                response.Message = "Staycation descriptions retrieved successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while retrieving staycation descriptions: " + ex.Message;
            }

            return response;
        }

        /// <summary>
        /// Get a single Staycation Description by its DescriptionId
        /// </summary>
        /// <param name="descriptionId">The primary key of the Staycation_DescriptionEnt</param>
        /// <returns>ResponseModel with the requested Staycation_DescriptionEnt or error message</returns>
        public ResponseModel GetStaycationDescriptionById(int staycationId)
        {
            var response = new ResponseModel();
            try
            {
                var description = _Dbcontext.StaycationDescriptions
                    .Where(d => d.StaycationId == staycationId && d.Status == true)
                    .ToList();

                if (description == null)
                {
                    response.Status = "Error";
                    response.Data = null;
                    response.Message = $"No staycation description found with StaycationId = {staycationId}.";
                }
                else
                {
                    response.Status = "Success";
                    response.Data = description;
                    response.Message = "Staycation description retrieved successfully.";
                }
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while retrieving the staycation description: " + ex.Message;
            }

            return response;
        }

        /// <summary>
        /// Delete a Staycation Description by its DescriptionId
        /// </summary>
        /// <param name="descriptionId">The primary key of the Staycation_DescriptionEnt</param>
        /// <returns>ResponseModel indicating success or failure</returns>
        public ResponseModel DeleteStaycationDescription(int descriptionId)
        {
            var response = new ResponseModel();
            try
            {
                var description = _Dbcontext.StaycationDescriptions
                    .FirstOrDefault(d => d.DescriptionId == descriptionId);

                if (description == null)
                {
                    response.Status = "Error";
                    response.Data = null;
                    response.Message = $"No staycation description found with DescriptionId = {descriptionId}.";
                    return response;
                }

                _Dbcontext.StaycationDescriptions.Remove(description);
                _Dbcontext.SaveChanges();

                response.Status = "Success";
                response.Data = description;
                response.Message = "Staycation description deleted successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while deleting the staycation description: " + ex.Message;
            }

            return response;
        }
        #endregion Staycation DEscription
        #region Staycation Room Option
        //RoomOption

        /// <summary>
        /// Add or Update a RoomOption
        /// </summary>
        /// <param name="roomOption">The RoomOption object to add or update</param>
        /// <returns>ResponseModel with status, data, and message</returns>
        public ResponseModel AddOrUpdateRoomOption(SaveRoomOptionRequest request)
        {
            var response = new ResponseModel();
            try
            {
                var roomoptions = request.RoomOptions ?? new List<RoomOption>();
                var staycationId = request.RoomOptions.First().StaycationId;

                var existingRooms = _Dbcontext.RoomOptions
                   .Where(d => d.StaycationId == staycationId && d.Status == true)
                   .ToList();

                foreach (var room in existingRooms)
                {
                    if (!request.RoomOptions.Any(d => d.RoomOptionId == room.RoomOptionId))
                    {
                        room.Status = false;
                    }
                }
                foreach (var roomOption in roomoptions)
                {
                    if (roomOption.RoomOptionId == 0)
                    {
                        // If the primary key is zero, treat this as a new entity
                        roomOption.CreatedOn = DateTime.Now;
                        roomOption.CreatedBy = GetCurrentUser();

                        _Dbcontext.RoomOptions.Add(roomOption);
                        response.Message = "Room option added successfully.";
                    }
                    else
                    {
                        // Otherwise, look for an existing record
                        var existingOption = _Dbcontext.RoomOptions
                            .FirstOrDefault(ro => ro.RoomOptionId == roomOption.RoomOptionId);

                        if (existingOption == null)
                        {
                            // If no existing record, add it as new
                            _Dbcontext.RoomOptions.Add(roomOption);
                            response.Message = "Room option added successfully (no existing record found).";
                        }
                        else
                        {
                            // Update properties
                            existingOption.RoomId = roomOption.RoomId;
                            existingOption.StaycationId = roomOption.StaycationId;
                            existingOption.Description = roomOption.Description;
                            existingOption.MinAdult = roomOption.MinAdult;
                            existingOption.MaxAdult = roomOption.MaxAdult;
                            existingOption.MinChild = roomOption.MinChild;
                            existingOption.MaxChild = roomOption.MaxChild;
                            existingOption.Status = roomOption.Status;
                            existingOption.UpdatedOn = DateTime.Now;
                            existingOption.UpdatedBy = GetCurrentUser();
                            response.Message = "Room option updated successfully.";
                        }
                    }
                }
                _Dbcontext.SaveChanges();
                response.Status = "success";
                response.Data = request;
            }
            catch (Exception ex)
            {
                response.Status = "error";
                response.Data = null;
                response.Message = "An error occurred while adding/updating the room option: " + ex.Message;
            }

            return response;
        }

        /// <summary>
        /// Get all RoomOptions
        /// </summary>
        /// <returns>ResponseModel with a list of RoomOptions</returns>
        public ResponseModel GetAllRoomOptions()
        {
            var response = new ResponseModel();
            try
            {
                var roomOptions = _Dbcontext.RoomOptions.ToList();
                response.Status = "Success";
                response.Data = roomOptions;
                response.Message = "Room options retrieved successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while retrieving room options: " + ex.Message;
            }

            return response;
        }

        /// <summary>
        /// Get a single RoomOption by its RoomOptionId
        /// </summary>
        /// <param name="id">The primary key of the RoomOption</param>
        /// <returns>ResponseModel with the requested RoomOption or error message</returns>
        public ResponseModel GetRoomOptionById(int StaycationId)
        {
            var response = new ResponseModel();
            try
            {
                var roomOption = _Dbcontext.RoomOptions
                    .Where(ro => ro.StaycationId == StaycationId && ro.Status == true).ToList();

                if (roomOption == null)
                {
                    response.Status = "Error";
                    response.Data = null;
                    response.Message = $"No room option found with StaycationId = {StaycationId}.";
                }
                else
                {
                    response.Status = "Success";
                    response.Data = roomOption;
                    response.Message = "Room option retrieved successfully.";
                }
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while retrieving the room option: " + ex.Message;
            }

            return response;
        }

        /// <summary>
        /// Delete a RoomOption by its RoomOptionId
        /// </summary>
        /// <param name="id">The primary key of the RoomOption</param>
        /// <returns>ResponseModel indicating success or failure</returns>
        public ResponseModel DeleteRoomOption(int id)
        {
            var response = new ResponseModel();
            try
            {
                var roomOption = _Dbcontext.RoomOptions
                    .FirstOrDefault(ro => ro.RoomOptionId == id);

                if (roomOption == null)
                {
                    response.Status = "Error";
                    response.Data = null;
                    response.Message = $"No room option found with RoomOptionId = {id}.";
                    return response;
                }

                _Dbcontext.RoomOptions.Remove(roomOption);
                _Dbcontext.SaveChanges();

                response.Status = "Success";
                response.Data = roomOption;
                response.Message = "Room option deleted successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while deleting the room option: " + ex.Message;
            }

            return response;
        }
        #endregion Staycation Room Options
        #region Staycation MEals
        // meals



        /// <summary>
        /// Add or update a Meal record.
        /// If MealId == 0, a new Meal is added; otherwise, the existing record is updated.
        /// </summary>
        public ResponseModel AddOrUpdateMeal(Meal meal)
        {
            var response = new ResponseModel();
            try
            {
                if (meal.MealId == 0)
                {
                    _Dbcontext.Meals.Add(meal);
                    response.Message = "Meal added successfully.";
                }
                else
                {
                    var existingMeal = _Dbcontext.Meals.FirstOrDefault(m => m.MealId == meal.MealId);
                    if (existingMeal == null)
                    {
                        // If not found, add it as new.
                        meal.CreatedBy = GetCurrentUser();
                        meal.CreatedOn = DateTime.Now;
                        _Dbcontext.Meals.Add(meal);
                        response.Message = "Meal added successfully (no existing record found).";
                    }
                    else
                    {
                        // Update the existing record.
                        existingMeal.MealName = meal.MealName;
                        existingMeal.Status = meal.Status;
                        existingMeal.UpdatedOn = DateTime.Now;
                        existingMeal.UpdatedBy = GetCurrentUser();
                        response.Message = "Meal updated successfully.";
                    }
                }
                _Dbcontext.SaveChanges();
                response.Status = "Success";
                response.Data = meal;
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while adding/updating the meal: " + ex.Message;
            }
            return response;
        }

        /// <summary>
        /// Retrieves all Meal records.
        /// </summary>
        public ResponseModel GetAllMeals()
        {
            var response = new ResponseModel();
            try
            {
                var meals = _Dbcontext.Meals.ToList();
                response.Status = "Success";
                response.Data = meals;
                response.Message = "Meals retrieved successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while retrieving meals: " + ex.Message;
            }
            return response;
        }

        /// <summary>
        /// Retrieves a Meal record by its MealId.
        /// </summary>
        public ResponseModel GetMealById(int id)
        {
            var response = new ResponseModel();
            try
            {
                var meal = _Dbcontext.Meals.FirstOrDefault(m => m.MealId == id);
                if (meal == null)
                {
                    response.Status = "Error";
                    response.Data = null;
                    response.Message = $"No meal found with MealId = {id}.";
                }
                else
                {
                    response.Status = "Success";
                    response.Data = meal;
                    response.Message = "Meal retrieved successfully.";
                }
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while retrieving the meal: " + ex.Message;
            }
            return response;
        }

        /// <summary>
        /// Deletes a Meal record by its MealId.
        /// </summary>
        public ResponseModel DeleteMeal(int id)
        {
            var response = new ResponseModel();
            try
            {
                var meal = _Dbcontext.Meals.FirstOrDefault(m => m.MealId == id);
                if (meal == null)
                {
                    response.Status = "Error";
                    response.Data = null;
                    response.Message = $"No meal found with MealId = {id}.";
                    return response;
                }
                _Dbcontext.Meals.Remove(meal);
                _Dbcontext.SaveChanges();
                response.Status = "Success";
                response.Data = meal;
                response.Message = "Meal deleted successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while deleting the meal: " + ex.Message;
            }
            return response;
        }
        #endregion Staycation Meals
        #region Staycation Meal Map
        /// <summary>
        /// Add or update a MealMap record.
        /// If MapId == 0, a new MealMap is added; otherwise, the existing record is updated.
        /// </summary>
        public ResponseModel AddOrUpdateMealMap(SaveMealMapRequest request)
        {
            var response = new ResponseModel();
            try
            {
                var mapmeal = request.MealMap ?? new List<MealMap>();
                foreach (var meal in mapmeal)
                {
                    if (meal.MapId == 0)
                    {
                        var existingMap = _Dbcontext.MealsMap.FirstOrDefault(mm => mm.MealId == meal.MealId && mm.StaycationId == meal.StaycationId);
                        if (existingMap == null)
                        {
                            _Dbcontext.MealsMap.Add(meal);
                            response.Message = "Meal map added successfully.";
                        }
                        else
                        {
                            existingMap.Status = meal.Status;
                            response.Message = "Meal map updated successfully.";
                        }

                    }
                    else
                    {
                        var existingMap = _Dbcontext.MealsMap.FirstOrDefault(mm => mm.MapId == meal.MapId);
                        if (existingMap == null)
                        {
                            _Dbcontext.MealsMap.Add(meal);
                            response.Message = "Meal map added successfully (no existing record found).";
                        }
                        else
                        {
                            existingMap.MealId = meal.MealId;
                            existingMap.StaycationId = meal.StaycationId;
                            existingMap.Status = meal.Status;
                            response.Message = "Meal map updated successfully.";
                        }
                    }
                }
                _Dbcontext.SaveChanges();
                response.Status = "Success";
                response.Data = mapmeal;
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while adding/updating the meal map: " + ex.Message;
            }
            return response;
        }

        /// <summary>
        /// Retrieves all MealMap records.
        /// </summary>
        public ResponseModel GetAllMealMaps()
        {
            var response = new ResponseModel();
            try
            {
                var mealMaps = _Dbcontext.MealsMap.ToList();
                response.Status = "Success";
                response.Data = mealMaps;
                response.Message = "Meal maps retrieved successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while retrieving meal maps: " + ex.Message;
            }
            return response;
        }

        /// <summary>
        /// Retrieves a MealMap record by its MapId.
        /// </summary>
        public ResponseModel GetMealMapById(int id)
        {
            var response = new ResponseModel();
            try
            {
                var mealMap = _Dbcontext.MealsMap.FirstOrDefault(mm => mm.MapId == id);
                if (mealMap == null)
                {
                    response.Status = "Error";
                    response.Data = null;
                    response.Message = $"No meal map found with MapId = {id}.";
                }
                else
                {
                    response.Status = "Success";
                    response.Data = mealMap;
                    response.Message = "Meal map retrieved successfully.";
                }
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while retrieving the meal map: " + ex.Message;
            }
            return response;
        }

        /// <summary>
        /// Deletes a MealMap record by its MapId.
        /// </summary>
        public ResponseModel DeleteMealMap(int id)
        {
            var response = new ResponseModel();
            try
            {
                var mealMap = _Dbcontext.MealsMap.FirstOrDefault(mm => mm.MapId == id);
                if (mealMap == null)
                {
                    response.Status = "Error";
                    response.Data = null;
                    response.Message = $"No meal map found with MapId = {id}.";
                    return response;
                }
                _Dbcontext.MealsMap.Remove(mealMap);
                _Dbcontext.SaveChanges();
                response.Status = "Success";
                response.Data = mealMap;
                response.Message = "Meal map deleted successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while deleting the meal map: " + ex.Message;
            }
            return response;
        }

        public ResponseModel GetMeals(int? mapId = null, int? staycationId = null, int? mealId = null)
        {
            var response = new ResponseModel();
            try
            {
                // Start with all meal mappings
                IQueryable<MealMap> query = _Dbcontext.MealsMap.AsQueryable();

                // Apply filters if provided
                if (mapId.HasValue)
                {
                    query = query.Where(mm => mm.MapId == mapId.Value);
                }
                if (staycationId.HasValue)
                {
                    query = query.Where(mm => mm.StaycationId == staycationId.Value);
                }
                if (mealId.HasValue)
                {
                    query = query.Where(mm => mm.MealId == mealId.Value);
                }

                // Get the distinct MealIds from the filtered mappings
                var filteredMealIds = query.Select(mm => mm.MealId).Distinct().ToList();

                // Retrieve the corresponding Meal records from the Meals table
                var meals = _Dbcontext.Meals.Where(m => filteredMealIds.Contains(m.MealId)).ToList();

                response.Status = "Success";
                response.Data = meals;
                response.Message = "Meals retrieved successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while retrieving meals: " + ex.Message;
            }
            return response;
        }
        #endregion Staycation Meal Map
        #region Staycation Image
        public List<StaycationImageEnt> GetStaycationImages(int staycationId)
        {
            try
            {
                return _Dbcontext.Staycation_Image
                    .Where(img => img.StatusFlag && img.StaycationId == staycationId)
                    .Select(img => new StaycationImageEnt
                    {
                        ImageId = img.StaycationImageId,
                        StaycationId = img.StaycationId,
                        Path = img.ImagePath,
                        StatusFlag = img.StatusFlag,
                        IsFrontImage = img.IsFrontImage,
                        AlternateText = img.AlternateText,
                        IsLandingPageImage=img.IsLandingPageImage
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                return new List<StaycationImageEnt>(); // Return an empty list in case of an error
            }
        }

        public ResponseModel SaveStaycationImage(StaycationImageEnt model)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                // Check if there are any active images for the package
                bool hasExistingImages = _Dbcontext.Staycation_Image
                    .Any(img => img.StaycationId == model.StaycationId && img.StatusFlag);

                // Create a new package image entity
                Staycation_Image newImage = new Staycation_Image
                {
                    StaycationId = model.StaycationId,
                    ImagePath = model.Path,
                    StatusFlag = true,
                    IsFrontImage = hasExistingImages ? 0 : 1,
                    AlternateText = model.AlternateText,
                    CreatedOn = DateTime.Now,
                    CreatedBy = GetCurrentUser(),
                };

                _Dbcontext.Staycation_Image.Add(newImage);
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

        public ResponseModel UpdateAlternateText(StaycationImageEnt model)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var existingImage = _Dbcontext.Staycation_Image
                    .FirstOrDefault(i => i.StaycationId == model.StaycationId && i.StatusFlag && i.StaycationImageId == model.ImageId);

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

        public ResponseModel ImageAction(int ImageId, string ImageAction, int StaycationId)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var image = _Dbcontext.Staycation_Image
                    .FirstOrDefault(i => i.StaycationImageId == ImageId && i.StaycationId == StaycationId && i.StatusFlag);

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
                            image.UpdatedOn = DateTime.Now;
                            image.UpdatedBy = GetCurrentUser();
                            _Dbcontext.SaveChanges();

                            if (isFrontImage == 1)
                            {
                                var newFrontImage = _Dbcontext.Staycation_Image
                                    .Where(i => i.StaycationId == StaycationId && i.StatusFlag && i.IsFrontImage == 0)
                                    .OrderBy(i => i.StaycationImageId)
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
                            var currentFrontImage = _Dbcontext.Staycation_Image
                                .FirstOrDefault(i => i.StaycationId == StaycationId && i.IsFrontImage == 1 && i.StatusFlag);

                            if (currentFrontImage != null)
                            {
                                currentFrontImage.UpdatedBy = GetCurrentUser();
                                currentFrontImage.UpdatedOn = DateTime.Now;
                                currentFrontImage.IsFrontImage = 0;
                                _Dbcontext.SaveChanges();
                            }
                            image.UpdatedBy = GetCurrentUser();
                            image.UpdatedOn = DateTime.Now;
                            image.IsFrontImage = 1;
                            _Dbcontext.SaveChanges();

                            responseModel.Status = StatusEnums.success.ToString();
                            responseModel.Message = "Image set as Thumbnail image successfully!";
                        }
                        else if (action == "BANNERIMAGE")
                        {
                            // Check if the image being set as banner was previously the front image
                            bool wasFrontImage = (image.IsFrontImage == 1);

                            // Reset the current banner image
                            var currentBannerImage = _Dbcontext.Staycation_Image
                                .FirstOrDefault(i => i.StaycationId == StaycationId && i.IsFrontImage == 2 && i.StatusFlag);

                            if (currentBannerImage != null)
                            {
                                currentBannerImage.IsFrontImage = 0;
                            }

                            // If the image was previously a front image, assign a new front image first
                            if (wasFrontImage)
                            {
                                var newFrontImage = _Dbcontext.Staycation_Image
                                    .Where(i => i.StaycationId == StaycationId && i.StatusFlag && i.IsFrontImage == 0)
                                    .OrderBy(i => i.StaycationImageId)
                                    .FirstOrDefault();

                                if (newFrontImage != null)
                                {
                                    newFrontImage.UpdatedBy = GetCurrentUser();
                                    newFrontImage.UpdatedOn = DateTime.Now;
                                    newFrontImage.IsFrontImage = 1;
                                    _Dbcontext.SaveChanges();
                                }
                            }

                            // Finally, set the selected image as the banner image
                            image.UpdatedBy = GetCurrentUser();
                            image.UpdatedOn = DateTime.Now;
                            image.IsFrontImage = 2;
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


        public ResponseModel ImageAction2(int ImageId, string ImageAction, int StaycationId)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var image = _Dbcontext.Staycation_Image
                    .FirstOrDefault(i => i.StaycationImageId== ImageId && i.StaycationId == StaycationId && i.StatusFlag);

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
                            var currentBannerImage = _Dbcontext.Staycation_Image.FirstOrDefault(i => i.StaycationId == StaycationId && i.IsLandingPageImage && i.StatusFlag);

                            if (currentBannerImage != null)
                            {
                                currentBannerImage.IsLandingPageImage = false;
                                currentBannerImage.UpdatedBy = GetCurrentUser();
                                currentBannerImage.UpdatedOn = DateTime.Now;
                                _Dbcontext.SaveChanges();
                            }


                            image.IsLandingPageImage = true;
                            image.UpdatedBy = GetCurrentUser();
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


        #endregion Staycation Image
        #region Staycation PropertyImage
        public List<StaycationPropertyImageEnt> GetStaycationPropertyImages(int staycationId)
        {
            try
            {
                return _Dbcontext.Staycation_PropertyImage
                    .Where(img => img.StatusFlag && img.StaycationId == staycationId)
                    .Select(img => new StaycationPropertyImageEnt
                    {
                        PropertyImageId = img.StaycationPropertyImageId,
                        StaycationId = img.StaycationId,
                        Path = img.ImagePath,
                        StatusFlag = img.StatusFlag,
                        IsFrontImage = img.IsFrontImage,
                        AlternateText = img.AlternateText
                    })
                    .ToList();
            }
            catch (Exception ex)
            {
                return new List<StaycationPropertyImageEnt>(); // Return an empty list in case of an error
            }
        }

        public ResponseModel SaveStaycationPropertyImage(StaycationPropertyImageEnt model)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                // Check if there are any active PropertyImages for the package
                bool hasExistingPropertyImages = _Dbcontext.Staycation_PropertyImage
                    .Any(img => img.StaycationId == model.StaycationId && img.StatusFlag);

                // Create a new package PropertyImage entity
                Staycation_PropertyImage newPropertyImage = new Staycation_PropertyImage
                {
                    StaycationId = model.StaycationId,
                    ImagePath = model.Path,
                    StatusFlag = true,
                    IsFrontImage = hasExistingPropertyImages ? 0 : 1,
                    AlternateText = model.AlternateText,
                    CreatedBy = GetCurrentUser(),
                    CreatedOn = DateTime.Now,
                };

                _Dbcontext.Staycation_PropertyImage.Add(newPropertyImage);
                _Dbcontext.SaveChanges();

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "PropertyImage saved successfully!";
            }
            catch (Exception ex)
            {

                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "Failed to save PropertyImage. " + ex;
            }

            return responseModel;
        }

        public ResponseModel UpdatePropertyAlternateText(StaycationPropertyImageEnt model)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var existingPropertyImage = _Dbcontext.Staycation_PropertyImage
                    .FirstOrDefault(i => i.StaycationId == model.StaycationId && i.StatusFlag && i.StaycationPropertyImageId == model.PropertyImageId);

                if (existingPropertyImage != null)
                {
                    existingPropertyImage.AlternateText = model.AlternateText;
                    existingPropertyImage.UpdatedOn = DateTime.Now;
                    existingPropertyImage.UpdatedBy = GetCurrentUser();
                    _Dbcontext.SaveChanges(); // Save changes only if an PropertyImage is found

                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = "PropertyImage Alternate Text saved successfully!";
                }
                else
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "PropertyImage not found!";
                }
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = "Failed to save PropertyImage Alternate Text. Error: " + ex.Message;
            }
            return responseModel;
        }

        public ResponseModel PropertyImageAction(int PropertyImageId, string PropertyImageAction, int StaycationId)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var PropertyImage = _Dbcontext.Staycation_PropertyImage
                    .FirstOrDefault(i => i.StaycationPropertyImageId == PropertyImageId && i.StaycationId == StaycationId && i.StatusFlag);

                if (PropertyImage == null)
                {
                    return new ResponseModel
                    {
                        Status = StatusEnums.error.ToString(),
                        Message = "PropertyImage not found!"
                    };
                }

                string action = PropertyImageAction.ToUpperInvariant();
                int isFrontPropertyImage = PropertyImage.IsFrontImage;

                using (var transaction = _Dbcontext.Database.BeginTransaction())
                {
                    try
                    {
                        if (action == "DELETE")
                        {
                            PropertyImage.StatusFlag = false;
                            PropertyImage.UpdatedOn = DateTime.Now;
                            PropertyImage.UpdatedBy = GetCurrentUser();
                            _Dbcontext.SaveChanges();

                            if (isFrontPropertyImage == 1)
                            {
                                var newFrontPropertyImage = _Dbcontext.Staycation_PropertyImage
                                    .Where(i => i.StaycationId == StaycationId && i.StatusFlag && i.IsFrontImage == 0)
                                    .OrderBy(i => i.StaycationPropertyImageId)
                                    .FirstOrDefault();

                                if (newFrontPropertyImage != null)
                                {
                                    newFrontPropertyImage.UpdatedOn = DateTime.Now;
                                    newFrontPropertyImage.UpdatedBy = GetCurrentUser();
                                    newFrontPropertyImage.IsFrontImage = 1;
                                    _Dbcontext.SaveChanges();
                                }
                            }

                            responseModel.Status = StatusEnums.success.ToString();
                            responseModel.Message = "PropertyImage deleted successfully!";
                        }
                        else if (action == "FRONTPropertyImage")
                        {
                            var currentFrontPropertyImage = _Dbcontext.Staycation_PropertyImage
                                .FirstOrDefault(i => i.StaycationId == StaycationId && i.IsFrontImage == 1 && i.StatusFlag);

                            if (currentFrontPropertyImage != null)
                            {
                                currentFrontPropertyImage.UpdatedOn = DateTime.Now;
                                currentFrontPropertyImage.UpdatedBy = GetCurrentUser();
                                currentFrontPropertyImage.IsFrontImage = 0;
                                _Dbcontext.SaveChanges();
                            }
                            PropertyImage.UpdatedOn = DateTime.Now;
                            PropertyImage.UpdatedBy = GetCurrentUser();
                            PropertyImage.IsFrontImage = 1;
                            _Dbcontext.SaveChanges();

                            responseModel.Status = StatusEnums.success.ToString();
                            responseModel.Message = "PropertyImage set as Thumbnail PropertyImage successfully!";
                        }
                        else if (action == "BANNERPropertyImage")
                        {
                            // Check if the PropertyImage being set as banner was previously the front PropertyImage
                            bool wasFrontPropertyImage = (PropertyImage.IsFrontImage == 1);

                            // Reset the current banner PropertyImage
                            var currentBannerPropertyImage = _Dbcontext.Staycation_PropertyImage
                                .FirstOrDefault(i => i.StaycationId == StaycationId && i.IsFrontImage == 2 && i.StatusFlag);

                            if (currentBannerPropertyImage != null)
                            {
                                currentBannerPropertyImage.IsFrontImage = 0;
                            }

                            // If the PropertyImage was previously a front PropertyImage, assign a new front PropertyImage first
                            if (wasFrontPropertyImage)
                            {
                                var newFrontPropertyImage = _Dbcontext.Staycation_PropertyImage
                                    .Where(i => i.StaycationId == StaycationId && i.StatusFlag && i.IsFrontImage == 0)
                                    .OrderBy(i => i.StaycationPropertyImageId)
                                    .FirstOrDefault();

                                if (newFrontPropertyImage != null)
                                {
                                    newFrontPropertyImage.UpdatedOn = DateTime.Now;
                                    newFrontPropertyImage.UpdatedBy = GetCurrentUser();
                                    newFrontPropertyImage.IsFrontImage = 1;
                                    _Dbcontext.SaveChanges();
                                }
                            }
                            PropertyImage.UpdatedOn = DateTime.Now;
                            PropertyImage.UpdatedBy = GetCurrentUser();
                            // Finally, set the selected PropertyImage as the banner PropertyImage
                            PropertyImage.IsFrontImage = 2;
                            _Dbcontext.SaveChanges();

                            responseModel.Status = StatusEnums.success.ToString();
                            responseModel.Message = "PropertyImage set as banner PropertyImage successfully!";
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
                responseModel.Message = $"Failed to perform {PropertyImageAction}. Error: {ex.Message}";
            }

            return responseModel;
        }
        #endregion Staycation PropertyImage
        #region HouseRule
        // Add/Update HouseRule in a single method
        public ResponseModel AddOrUpdateHouseRule(HouseRule rule)
        {
            var response = new ResponseModel();
            try
            {
                if (rule.HouseRuleId == 0)
                {
                    // New HouseRule – add it
                    _Dbcontext.HouseRule.Add(rule);
                    response.Message = "House rule added successfully.";
                }
                else
                {
                    // Existing HouseRule – update it
                    var existingRule = _Dbcontext.HouseRule.FirstOrDefault(r => r.HouseRuleId == rule.HouseRuleId);
                    if (existingRule == null)
                    {
                        // If no matching record is found, treat as new
                        rule.CreatedOn = DateTime.Now;
                        rule.CreatedBy = GetCurrentUser();
                        _Dbcontext.HouseRule.Add(rule);
                        response.Message = "House rule added successfully (no existing record found).";
                    }
                    else
                    {
                        // Update fields
                        existingRule.StaycationId = rule.StaycationId;
                        existingRule.CheckIn = rule.CheckIn;
                        existingRule.CheckOut = rule.CheckOut;
                        existingRule.CancellationPolicy = rule.CancellationPolicy;
                        existingRule.RefundableDeposit = rule.RefundableDeposit;
                        existingRule.ChildrenBeds = rule.ChildrenBeds;
                        existingRule.AgeRestriction = rule.AgeRestriction;
                        existingRule.PetsAllowed = rule.PetsAllowed;
                        existingRule.Status = rule.Status;
                        existingRule.UpdatedOn = DateTime.Now;
                        existingRule.UpdatedBy = GetCurrentUser();
                        response.Message = "House rule updated successfully.";
                    }
                }

                _Dbcontext.SaveChanges();
                response.Status = "Success";
                response.Data = rule;
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while saving the house rule: " + ex.Message;
            }
            return response;
        }

        // Retrieve all HouseRules
        public ResponseModel GetAllHouseRules()
        {
            var response = new ResponseModel();
            try
            {
                var rules = _Dbcontext.HouseRule.ToList();
                response.Status = "Success";
                response.Data = rules;
                response.Message = "House rules retrieved successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while retrieving house rules: " + ex.Message;
            }
            return response;
        }

        // Retrieve a single HouseRule by ID
        public HouseRule GetHouseRuleById(int id)
        {
            var response = new HouseRule();
            try
            {
                response = _Dbcontext.HouseRule.FirstOrDefault(r => r.HouseRuleId == id);
                //if (rule == null)
                //{
                //    response.Status = "Error";
                //    response.Data = null;
                //    response.Message = $"No house rule found with HouseRuleId = {id}.";
                //}
                //else
                //{
                //    response.Status = "Success";
                //    response.Data = rule;
                //    response.Message = "House rule retrieved successfully.";
                //}
            }
            catch (Exception ex)
            {
                //response.Status = "Error";
                //response.Data = null;
                //response.Message = "An error occurred while retrieving the house rule: " + ex.Message;
            }
            return response;
        }

        // Delete a HouseRule by ID
        public ResponseModel DeleteHouseRule(int id)
        {
            var response = new ResponseModel();
            try
            {
                var rule = _Dbcontext.HouseRule.FirstOrDefault(r => r.HouseRuleId == id);
                if (rule == null)
                {
                    response.Status = "Error";
                    response.Data = null;
                    response.Message = $"No house rule found with HouseRuleId = {id}.";
                    return response;
                }

                _Dbcontext.HouseRule.Remove(rule);
                _Dbcontext.SaveChanges();
                response.Status = "Success";
                response.Data = rule;
                response.Message = "House rule deleted successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "An error occurred while deleting the house rule: " + ex.Message;
            }
            return response;
        }
        #endregion HouseRule

        #region StaycationFacility Methods

        public ResponseModel AddOrUpdateStaycationFacility(StaycationFacility facility)
        {
            var response = new ResponseModel();
            try
            {
                if (facility.FacilityId == 0)
                {
                    _Dbcontext.StaycationFacilities.Add(facility);
                    response.Message = "Staycation facility added successfully.";
                }
                else
                {
                    var existing = _Dbcontext.StaycationFacilities.FirstOrDefault(f => f.FacilityId == facility.FacilityId);
                    if (existing == null)
                    {
                        facility.CreatedOn = DateTime.Now;
                        facility.CreatedBy = GetCurrentUser();
                        _Dbcontext.StaycationFacilities.Add(facility);
                        response.Message = "Staycation facility added successfully (no existing record found).";
                    }
                    else
                    {
                        existing.FacilityCode = facility.FacilityCode;
                        existing.FacilityName = facility.FacilityName;
                        existing.FacilityDesc = facility.FacilityDesc;
                        existing.Icon = facility.Icon;
                        existing.Status = facility.Status;
                        existing.UpdatedOn = DateTime.Now;
                        existing.UpdatedBy = GetCurrentUser();
                        response.Message = "Staycation facility updated successfully.";
                    }
                }
                _Dbcontext.SaveChanges();
                response.Status = "Success";
                response.Data = facility;
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "Error saving staycation facility: " + ex.Message;
            }
            return response;
        }

        public ResponseModel GetAllStaycationFacilities()
        {
            var response = new ResponseModel();
            try
            {
                var list = _Dbcontext.StaycationFacilities.ToList();
                response.Status = "Success";
                response.Data = list;
                response.Message = "Staycation facilities retrieved successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "Error retrieving staycation facilities: " + ex.Message;
            }
            return response;
        }

        public ResponseModel GetStaycationFacilityById(int id)
        {
            var response = new ResponseModel();
            try
            {
                var facility = _Dbcontext.StaycationFacilities.FirstOrDefault(f => f.FacilityId == id);
                if (facility == null)
                {
                    response.Status = "Error";
                    response.Data = null;
                    response.Message = "Staycation facility not found.";
                }
                else
                {
                    response.Status = "Success";
                    response.Data = facility;
                    response.Message = "Staycation facility retrieved successfully.";
                }
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "Error retrieving facility: " + ex.Message;
            }
            return response;
        }

        public ResponseModel DeleteStaycationFacility(int id)
        {
            var response = new ResponseModel();
            try
            {
                var facility = _Dbcontext.StaycationFacilities.FirstOrDefault(f => f.FacilityId == id);
                if (facility == null)
                {
                    response.Status = "Error";
                    response.Data = null;
                    response.Message = "Staycation facility not found.";
                    return response;
                }
                _Dbcontext.StaycationFacilities.Remove(facility);
                _Dbcontext.SaveChanges();
                response.Status = "Success";
                response.Data = facility;
                response.Message = "Staycation facility deleted successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "Error deleting facility: " + ex.Message;
            }
            return response;
        }
        // Retrieves all StaycationFacilities for a given StaycationId
        public ResponseModel GetStaycationFacilitiesByStaycationId(int staycationId)
        {
            var response = new ResponseModel();
            try
            {
                // Join FacilityMap and StaycationFacilities to get the facilities associated with the provided staycationId
                var facilities = (from fm in _Dbcontext.FacilityMaps
                                  join sf in _Dbcontext.StaycationFacilities on fm.FacilityId equals sf.FacilityId
                                  where fm.StaycationId == staycationId
                                  select sf).ToList();

                response.Status = "Success";
                response.Data = facilities;
                response.Message = $"Staycation facilities retrieved successfully for StaycationId = {staycationId}.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "Error retrieving staycation facilities: " + ex.Message;
            }
            return response;
        }

        #endregion

        #region Staycation FacilityMap Methods

        public ResponseModel AddOrUpdateFacilityMap(SaveFacilityMapRequest request)
        {
            var response = new ResponseModel();
            try
            {
                var mapfacility = request.FacilityMap ?? new List<FacilityMap>();
                foreach (var facility in mapfacility)
                {
                    if (facility.MapId == 0)
                    {
                        _Dbcontext.FacilityMaps.Add(facility);
                        response.Message = "Facility Mapping added successfully.";
                    }
                    else
                    {
                        var existing = _Dbcontext.FacilityMaps.FirstOrDefault(m => m.MapId == facility.MapId);
                        if (existing == null)
                        {
                            facility.CreatedOn = DateTime.Now;
                            facility.CreatedBy = GetCurrentUser();
                            _Dbcontext.FacilityMaps.Add(facility);
                            response.Message = "Facility mapping added successfully (no existing record found).";
                        }
                        else
                        {
                            existing.FacilityId = facility.FacilityId;
                            existing.StaycationId = facility.StaycationId;
                            existing.Status = facility.Status;
                            existing.ShowOnStaycationListing = facility.ShowOnStaycationListing;
                            existing.UpdatedOn = DateTime.Now;
                            existing.UpdatedBy = GetCurrentUser();
                            response.Message = "Facility Mapping updated successfully.";
                        }
                    }
                }
                _Dbcontext.SaveChanges();
                response.Status = "success";
                response.Data = mapfacility;
            }
            catch (Exception ex)
            {
                response.Status = "error";
                response.Data = null;
                response.Message = "Error saving facility map: " + ex.Message;
            }
            return response;
        }

        public ResponseModel GetAllFacilityMaps()
        {
            var response = new ResponseModel();
            try
            {
                var list = _Dbcontext.FacilityMaps.ToList();
                response.Status = "Success";
                response.Data = list;
                response.Message = "Facility maps retrieved successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "Error retrieving facility maps: " + ex.Message;
            }
            return response;
        }

        public ResponseModel GetFacilityMapById(int id)
        {
            var response = new ResponseModel();
            try
            {
                var map = _Dbcontext.FacilityMaps.FirstOrDefault(m => m.MapId == id);
                if (map == null)
                {
                    response.Status = "Error";
                    response.Data = null;
                    response.Message = "Facility map not found.";
                }
                else
                {
                    response.Status = "Success";
                    response.Data = map;
                    response.Message = "Facility map retrieved successfully.";
                }
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "Error retrieving facility map: " + ex.Message;
            }
            return response;
        }

        public ResponseModel DeleteFacilityMap(int id)
        {
            var response = new ResponseModel();
            try
            {
                var map = _Dbcontext.FacilityMaps.FirstOrDefault(m => m.MapId == id);
                if (map == null)
                {
                    response.Status = "Error";
                    response.Data = null;
                    response.Message = "Facility map not found.";
                    return response;
                }
                _Dbcontext.FacilityMaps.Remove(map);
                _Dbcontext.SaveChanges();
                response.Status = "Success";
                response.Data = map;
                response.Message = "Facility map deleted successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "Error deleting facility map: " + ex.Message;
            }
            return response;
        }

        #endregion Staycation FacilityMap Methods

        #region RoomFacility Methods

        public ResponseModel AddOrUpdateRoomFacility(RoomFacility facility)
        {
            var response = new ResponseModel();
            try
            {
                if (facility.FacilityId == 0)
                {
                    _Dbcontext.RoomFacilities.Add(facility);
                    response.Message = "Room facility added successfully.";
                }
                else
                {
                    var existing = _Dbcontext.RoomFacilities.FirstOrDefault(f => f.FacilityId == facility.FacilityId);
                    if (existing == null)
                    {
                        facility.CreatedBy = GetCurrentUser();
                        facility.CreatedOn = DateTime.Now;
                        _Dbcontext.RoomFacilities.Add(facility);
                        response.Message = "Room facility added successfully (no existing record found).";
                    }
                    else
                    {
                        existing.FacilityCode = facility.FacilityCode;
                        existing.FacilityName = facility.FacilityName;
                        existing.FacilityDesc = facility.FacilityDesc;
                        existing.Icon = facility.Icon;
                        existing.IsExtraGuestPolicy = facility.IsExtraGuestPolicy;
                        existing.Status = facility.Status;
                        existing.UpdatedBy = GetCurrentUser();
                        existing.UpdatedOn = DateTime.Now;
                        response.Message = "Room facility updated successfully.";
                    }
                }
                _Dbcontext.SaveChanges();
                response.Status = "Success";
                response.Data = facility;
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "Error saving room facility: " + ex.Message;
            }
            return response;
        }

        public ResponseModel GetAllRoomFacilities()
        {
            var response = new ResponseModel();
            try
            {
                var list = _Dbcontext.RoomFacilities.ToList();
                response.Status = "Success";
                response.Data = list;
                response.Message = "Room facilities retrieved successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "Error retrieving room facilities: " + ex.Message;
            }
            return response;
        }

        public ResponseModel GetRoomFacilityById(int id)
        {
            var response = new ResponseModel();
            try
            {
                var facility = _Dbcontext.RoomFacilities.FirstOrDefault(f => f.FacilityId == id);
                if (facility == null)
                {
                    response.Status = "Error";
                    response.Data = null;
                    response.Message = "Room facility not found.";
                }
                else
                {
                    response.Status = "Success";
                    response.Data = facility;
                    response.Message = "Room facility retrieved successfully.";
                }
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "Error retrieving room facility: " + ex.Message;
            }
            return response;
        }

        public ResponseModel DeleteRoomFacility(int id)
        {
            var response = new ResponseModel();
            try
            {
                var facility = _Dbcontext.RoomFacilities.FirstOrDefault(f => f.FacilityId == id);
                if (facility == null)
                {
                    response.Status = "Error";
                    response.Data = null;
                    response.Message = "Room facility not found.";
                    return response;
                }
                _Dbcontext.RoomFacilities.Remove(facility);
                _Dbcontext.SaveChanges();
                response.Status = "Success";
                response.Data = facility;
                response.Message = "Room facility deleted successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "Error deleting room facility: " + ex.Message;
            }
            return response;
        }

        #endregion

        #region FacilityMapRoom Methods

        public ResponseModel AddOrUpdateFacilityMapRoom(SaveRoomFacilityMapRequest request)
        {
            var response = new ResponseModel();
            try
            {
                var mapfacility = request.FacilityMap ?? new List<FacilityMapRoom>();
                foreach (var facility in mapfacility)
                {
                    if (facility.MapId == 0)
                    {
                        _Dbcontext.FacilityMapRooms.Add(facility);
                        response.Message = "Room facility mapping added successfully.";
                    }
                    else
                    {
                        var existing = _Dbcontext.FacilityMapRooms.FirstOrDefault(m => m.MapId == facility.MapId);
                        if (existing == null)
                        {
                            facility.CreatedBy = GetCurrentUser();
                            facility.CreatedOn = DateTime.Now;
                            _Dbcontext.FacilityMapRooms.Add(facility);
                            response.Message = "Room facility mapping added successfully (no existing record found).";
                        }
                        else
                        {
                            existing.RoomId = facility.RoomId;
                            existing.FacilityId = facility.FacilityId;
                            existing.StaycationId = facility.StaycationId;
                            existing.Status = facility.Status;
                            existing.UpdatedOn = DateTime.Now;
                            existing.UpdatedBy = GetCurrentUser();
                            response.Message = "Room facility mapping updated successfully.";
                        }
                    }
                }
                _Dbcontext.SaveChanges();
                response.Status = "success";
                response.Data = mapfacility;
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "Error saving room facility map: " + ex.Message;
            }
            return response;
        }

        public ResponseModel GetAllFacilityMapRooms()
        {
            var response = new ResponseModel();
            try
            {
                var list = _Dbcontext.FacilityMapRooms.ToList();
                response.Status = "Success";
                response.Data = list;
                response.Message = "Room facility maps retrieved successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "Error retrieving room facility maps: " + ex.Message;
            }
            return response;
        }

        public ResponseModel GetFacilityMapRoomById(int id)
        {
            var response = new ResponseModel();
            try
            {
                var map = _Dbcontext.FacilityMapRooms.FirstOrDefault(m => m.MapId == id);
                if (map == null)
                {
                    response.Status = "Error";
                    response.Data = null;
                    response.Message = "Room facility map not found.";
                }
                else
                {
                    response.Status = "Success";
                    response.Data = map;
                    response.Message = "Room facility map retrieved successfully.";
                }
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "Error retrieving room facility map: " + ex.Message;
            }
            return response;
        }

        public ResponseModel DeleteFacilityMapRoom(int id)
        {
            var response = new ResponseModel();
            try
            {
                var map = _Dbcontext.FacilityMapRooms.FirstOrDefault(m => m.MapId == id);
                if (map == null)
                {
                    response.Status = "Error";
                    response.Data = null;
                    response.Message = "Room facility map not found.";
                    return response;
                }
                _Dbcontext.FacilityMapRooms.Remove(map);
                _Dbcontext.SaveChanges();
                response.Status = "Success";
                response.Data = map;
                response.Message = "Room facility map deleted successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "Error deleting room facility map: " + ex.Message;
            }
            return response;
        }
        // Retrieves all RoomFacilities for a given RoomId
        public ResponseModel GetRoomFacilitiesByRoomId(int roomId)
        {
            var response = new ResponseModel();
            try
            {
                // Join FacilityMapRoom and RoomFacilities to get the facilities associated with the provided roomId
                var facilities = (from fm in _Dbcontext.FacilityMapRooms
                                  join rf in _Dbcontext.RoomFacilities on fm.FacilityId equals rf.FacilityId
                                  where fm.RoomId == roomId
                                  select rf).ToList();

                response.Status = "Success";
                response.Data = facilities;
                response.Message = $"Room facilities retrieved successfully for RoomId = {roomId}.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Data = null;
                response.Message = "Error retrieving room facilities: " + ex.Message;
            }
            return response;
        }

        #endregion
        #region Buying Price Methods

        // Adds or updates a single StaycationsBuyingPrice record.
        public ResponseModel AddOrUpdateStaycationsBuyingPrice(SaveBuyingPriceRequest buyingPrice)
        {
            var response = new ResponseModel();
            try
            {
                var Prices = buyingPrice.BuyingPrice ?? new List<StaycationsBuyingPrice>();
                foreach (var price in Prices)
                {
                    if (price.BuyingId == 0)
                    {
                        _Dbcontext.Set<StaycationsBuyingPrice>().Add(price);
                        response.Message = "Buying price added successfully.";
                    }
                    else
                    {
                        var existing = _Dbcontext.Set<StaycationsBuyingPrice>()
                            .FirstOrDefault(bp => bp.BuyingId == price.BuyingId);
                        if (existing == null)
                        {
                            price.CreatedOn = DateTime.Now;
                            price.CreatedBy = GetCurrentUser();
                            _Dbcontext.Set<StaycationsBuyingPrice>().Add(price);
                            response.Message = "Buying price added successfully (no existing record found).";
                        }
                        else
                        {
                            // Update the properties manually.
                            existing.StaycationId = price.StaycationId;
                            existing.SlabId = price.SlabId;
                            existing.Type = price.Type;
                            existing.OptionId = price.OptionId;
                            existing.MealId = price.MealId;
                            existing.AdultPrice = price.AdultPrice;
                            existing.ChildPrice = price.ChildPrice;
                            existing.FromPax = price.FromPax;
                            existing.ToPax = price.ToPax;
                            existing.MealName = price.MealName;
                            existing.OptionName = price.OptionName;
                            existing.Status = price.Status;
                            existing.UpdatedBy = GetCurrentUser();
                            existing.UpdatedOn = DateTime.Now;
                            response.Message = "Buying price updated successfully.";
                        }
                    }
                }
                _Dbcontext.SaveChanges();
                response.Status = "Success";
                response.Data = buyingPrice;
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = "Error saving buying price: " + ex.Message;
                response.Data = null;
            }
            return response;
        }

        public ResponseModel CopyStaycationSlab(int StaycationId,int fromSlabId, int toSlabId)
        {
            var response = new ResponseModel();
            try
            {
                var toSlabRecords = _Dbcontext.StaycationBuyingPrices
                    .Where(p => p.SlabId == toSlabId && p.Status == true && p.StaycationId== StaycationId).ToList();

                foreach (var item in toSlabRecords)
                {
                    item.Status = false;
                    item.UpdatedOn = DateTime.Now;
                    item.UpdatedBy = GetCurrentUser();
                }

                var fromSlabRecords = _Dbcontext.StaycationBuyingPrices.Where(p => p.SlabId == fromSlabId && p.Status == true).ToList();

                foreach (var source in fromSlabRecords)
                {
                    var copy = new StaycationsBuyingPrice
                    {
                        StaycationId = source.StaycationId,
                        SlabId = toSlabId,
                        Type = source.Type,
                        OptionId = source.OptionId,
                        MealId = source.MealId,
                        AdultPrice = source.AdultPrice,
                        ChildPrice = source.ChildPrice,
                        FromPax = source.FromPax,
                        ToPax = source.ToPax,
                        MealName = source.MealName,
                        OptionName = source.OptionName,
                        RoomOptionId = source.RoomOptionId,
                        Description = source.Description,
                        Status = true, // Setting active
                        CreatedBy = GetCurrentUser(),
                        UpdatedBy = GetCurrentUser(),
                        CreatedOn = DateTime.Now,
                        UpdatedOn = DateTime.Now
                    };


                    _Dbcontext.StaycationBuyingPrices.Add(copy);
                }

                _Dbcontext.SaveChanges();

                response.Status = "Success";
                response.Message = "Slab copied successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = "Failed to copy slab: " + ex.Message;
            }

            return response;
        }


        // Retrieves grouped buying prices for a given staycation and slab.
        // In this example we assume that all StaycationsBuyingPrice records are available (even though they don’t store staycation or slab IDs directly)
        // and we “simulate” the grouping based on the Type property.
        public ResponseModel GetStaycationsBuyingPricesByStaycationAndSlab(int StaycationId, int SlabId)
        {
            var response = new ResponseModel();
            try
            {
                var meals = (from m1 in _Dbcontext.Meals
                             join m2 in _Dbcontext.MealsMap on m1.MealId equals m2.MealId
                             where m1.Status == true && m2.Status == true && m2.StaycationId == StaycationId
                             join sbp in _Dbcontext.StaycationBuyingPrices.Where(x => x.Status == true)
                             on new { m1.MealId, StaycationId = m2.StaycationId, SlabId }
                             equals new { sbp.MealId, sbp.StaycationId, sbp.SlabId } into sbpGroup
                             from sbp in sbpGroup.DefaultIfEmpty() // Left Outer Join
                             select new StaycationsBuyingPrice
                             {
                                 Type = "Meal",
                                 OptionId = sbp != null ? sbp.OptionId : 0,
                                 MealId = m1.MealId,
                                 AdultPrice = sbp != null ? sbp.AdultPrice : 0,
                                 ChildPrice = sbp != null ? sbp.ChildPrice : 0,
                                 FromPax = sbp != null ? sbp.FromPax : 0,
                                 ToPax = sbp != null ? sbp.ToPax : 0,
                                 MealName = m1.MealName,
                                 OptionName = "",
                                 BuyingId = sbp != null ? sbp.BuyingId : 0
                             }).ToList();

                var rooms = (from r1 in _Dbcontext.SRoomMaster
                             join r2 in _Dbcontext.RoomOptions on r1.RoomId equals r2.RoomId
                             where r1.Status == true && r2.StaycationId == StaycationId
                             join sbp in _Dbcontext.StaycationBuyingPrices.Where(x => x.Status == true)
                                 on new { r2.RoomOptionId, StaycationId = r2.StaycationId, SlabId }
                                 equals new { sbp.RoomOptionId, sbp.StaycationId, sbp.SlabId }
                                 into sbpGroup
                             from sbp in sbpGroup.DefaultIfEmpty() // Left Outer Join
                             select new StaycationsBuyingPrice
                             {
                                 Type = "Option",
                                 OptionId = r1.RoomId,
                                 MealId = sbp != null ? sbp.MealId : 0,
                                 AdultPrice = sbp != null ? sbp.AdultPrice : 0,
                                 ChildPrice = sbp != null ? sbp.ChildPrice : 0,
                                 FromPax = sbp != null ? sbp.FromPax : 0,
                                 ToPax = sbp != null ? sbp.ToPax : 0,
                                 MealName = "",
                                 OptionName = r1.RoomName,
                                 RoomOptionId = r2.RoomOptionId,
                                 Description = r2.Description,
                                 BuyingId = sbp != null ? sbp.BuyingId : 0
                             }).ToList();

                var allBuyingPrices = _Dbcontext.Set<StaycationsBuyingPrice>().ToList();
                // In a real scenario, you would filter based on related fields.
                var container = new SStaycationsBuyingPrice
                {
                    StaycationId = StaycationId,
                    SlabId = SlabId,
                    //Meals = allBuyingPrices.Where(bp => bp.Type.Equals("Meal", StringComparison.OrdinalIgnoreCase)).ToList(),
                    //Options = allBuyingPrices.Where(bp => bp.Type.Equals("Option", StringComparison.OrdinalIgnoreCase)).ToList()
                    Meals = meals,
                    Options = rooms
                };
                response.Status = "Success";
                response.Data = container;
                response.Message = "Buying prices retrieved successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = "Error retrieving buying prices: " + ex.Message;
                response.Data = null;
            }
            return response;
        }
        #endregion

        #region Selling Price Methods

        // Adds or updates a single StaycationsSellingPrice record.
        public ResponseModel AddOrUpdateStaycationsSellingPrice(SaveSellingPriceRequest sellingPrice)
        {
            var response = new ResponseModel();
            try
            {
                var Prices = sellingPrice.SellingPrice ?? new List<StaycationsSellingPrice>();
                foreach (var price in Prices)
                {
                    if (price.SellingId == 0)
                    {
                        _Dbcontext.Set<StaycationsSellingPrice>().Add(price);
                        response.Message = "Selling price added successfully.";
                    }
                    else
                    {
                        var existing = _Dbcontext.Set<StaycationsSellingPrice>()
                            .FirstOrDefault(sp => sp.SellingId == price.SellingId);
                        if (existing == null)
                        {
                            price.CreatedOn = DateTime.Now;
                            price.CreatedBy = GetCurrentUser();
                            _Dbcontext.Set<StaycationsSellingPrice>().Add(price);
                            response.Message = "Selling price added successfully (no existing record found).";
                        }
                        else
                        {
                            existing.StaycationId = price.StaycationId;
                            existing.SlabId = price.SlabId;
                            existing.Type = price.Type;
                            existing.OptionId = price.OptionId;
                            existing.RoomOptionId = price.RoomOptionId;
                            existing.Description = price.Description;
                            existing.MealId = price.MealId;
                            existing.AdultPrice = price.AdultPrice;
                            existing.ChildPrice = price.ChildPrice;
                            existing.FromPax = price.FromPax;
                            existing.ToPax = price.ToPax;
                            existing.MealName = price.MealName;
                            existing.OptionName = price.OptionName;
                            existing.BuyingId = price.BuyingId;
                            existing.AdultMarkup = price.AdultMarkup;
                            existing.ChildMarkup = price.ChildMarkup;
                            existing.MarkupType = price.MarkupType;
                            existing.Status = price.Status;
                            existing.UpdatedBy = GetCurrentUser();
                            existing.UpdatedOn = DateTime.Now;
                            response.Message = "Selling price updated successfully.";
                        }
                    }
                }
                _Dbcontext.SaveChanges();
                response.Status = "Success";
                response.Data = sellingPrice;
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = "Error saving selling price: " + ex.Message;
                response.Data = null;
            }
            return response;
        }

        // Retrieves grouped selling prices for a given staycation and slab.
        public ResponseModel GetStaycationsSellingPricesByStaycationAndSlab(int staycationId, int slabId)
        {
            var response = new ResponseModel();
            try
            {
                //var allSellingPrices = _Dbcontext.Set<StaycationsSellingPrice>().ToList();
                var meals = (from bp in _Dbcontext.StaycationBuyingPrices
                             join sp in _Dbcontext.StaycationSellingPrices
                                 on new { bp.StaycationId, bp.SlabId, bp.MealId, bp.RoomOptionId, bp.Type }
                                 equals new { sp.StaycationId, sp.SlabId, sp.MealId, sp.RoomOptionId, sp.Type }
                                 into spJoin
                             from sp in spJoin.DefaultIfEmpty() // LEFT JOIN
                             where bp.Type == "Meal"
                                   && bp.StaycationId == staycationId
                                   && bp.SlabId == slabId
                                   && bp.Status == true
                             select new StaycationsSellingPrice
                             {
                                 SellingId = sp != null ? sp.SellingId : 0,
                                 Type = bp.Type,
                                 OptionId = bp.OptionId,
                                 MealId = bp.MealId,
                                 AdultPrice = bp.AdultPrice,
                                 ChildPrice = bp.ChildPrice,
                                 FromPax = bp.FromPax,
                                 ToPax = bp.ToPax,
                                 MealName = bp.MealName,
                                 OptionName = bp.OptionName,
                                 MarkupType = sp != null ? sp.MarkupType : "Amount",
                                 AdultMarkup = sp != null ? sp.AdultMarkup : 0,
                                 ChildMarkup = sp != null ? sp.ChildMarkup : 0
                             }).ToList();
                var options = (from bp in _Dbcontext.StaycationBuyingPrices
                               join sp in _Dbcontext.StaycationSellingPrices
                                   on new { bp.StaycationId, bp.SlabId, bp.MealId, bp.RoomOptionId, bp.Type }
                                   equals new { sp.StaycationId, sp.SlabId, sp.MealId, sp.RoomOptionId, sp.Type }
                                   into spJoin
                               from sp in spJoin.DefaultIfEmpty() // LEFT JOIN
                               where bp.Type == "Option"
                                     && bp.StaycationId == staycationId
                                     && bp.SlabId == slabId
                                     && bp.Status == true
                               select new StaycationsSellingPrice
                               {
                                   SellingId = sp != null ? sp.SellingId : 0,
                                   Type = bp.Type,
                                   OptionId = bp.OptionId,
                                   RoomOptionId = bp.RoomOptionId,
                                   Description = bp.Description,
                                   MealId = bp.MealId,
                                   AdultPrice = bp.AdultPrice,
                                   ChildPrice = bp.ChildPrice,
                                   FromPax = bp.FromPax,
                                   ToPax = bp.ToPax,
                                   MealName = bp.MealName,
                                   OptionName = bp.OptionName,
                                   MarkupType = sp != null ? sp.MarkupType : "Amount",
                                   AdultMarkup = sp != null ? sp.AdultMarkup : 0,
                                   ChildMarkup = sp != null ? sp.ChildMarkup : 0,
                               }).ToList();
                var container = new SStaycationsSellingPrice
                {
                    StaycationId = staycationId,
                    SlabId = slabId,
                    //Meals = allSellingPrices.Where(sp => sp.Type.Equals("Meal", StringComparison.OrdinalIgnoreCase)).ToList(),
                    //Options = allSellingPrices.Where(sp => sp.Type.Equals("Option", StringComparison.OrdinalIgnoreCase)).ToList()
                    Meals = meals,
                    Options = options
                };
                response.Status = "Success";
                response.Data = container;
                response.Message = "Selling prices retrieved successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = "Error retrieving selling prices: " + ex.Message;
                response.Data = null;
            }
            return response;
        }
        #endregion
        #region Slab Methods

        // Adds or updates a slab (SSlab record).
        public ResponseModel AddOrUpdateSlab(Slab slab)
        {
            var response = new ResponseModel();
            try
            {
                if (slab.SlabId == 0)
                {
                    _Dbcontext.Set<Slab>().Add(slab);
                    response.Message = "Slab added successfully.";
                }
                else
                {
                    var existing = _Dbcontext.Set<Slab>().FirstOrDefault(s => s.SlabId == slab.SlabId);
                    if (existing == null)
                    {
                        slab.CreatedBy = GetCurrentUser();
                        slab.CreatedOn = DateTime.Now;
                        _Dbcontext.Set<Slab>().Add(slab);
                        response.Message = "Slab added successfully (no existing record found).";
                    }
                    else
                    {
                        existing.FromDate = slab.FromDate;
                        existing.ToDate = slab.ToDate;
                        existing.SlabName = slab.SlabName;
                        existing.StaycationId = slab.StaycationId;
                        existing.UpdatedOn = DateTime.Now;
                        existing.UpdatedBy = GetCurrentUser();
                        response.Message = "Slab updated successfully.";
                    }
                }
                _Dbcontext.SaveChanges();
                response.Status = "Success";
                response.Data = slab;
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = "Error saving slab: " + ex.Message;
                response.Data = null;
            }
            return response;
        }

        // Retrieves all slabs for a given staycation.
        public ResponseModel GetSlabsByStaycationId(int staycationId)
        {
            var response = new ResponseModel();
            try
            {
                var slabs = _Dbcontext.Set<Slab>().Where(s => s.StaycationId == staycationId).ToList();
                response.Status = "Success";
                response.Data = slabs;
                response.Message = "Slabs retrieved successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = "Error retrieving slabs: " + ex.Message;
                response.Data = null;
            }
            return response;
        }

        // Deletes a slab by its ID.
        public ResponseModel DeleteSlab(int slabId)
        {
            var response = new ResponseModel();
            try
            {
                var slab = _Dbcontext.Set<Slab>().FirstOrDefault(s => s.SlabId == slabId);
                if (slab == null)
                {
                    response.Status = "Error";
                    response.Message = "Slab not found.";
                    response.Data = null;
                    return response;
                }
                _Dbcontext.Set<Slab>().Remove(slab);
                _Dbcontext.SaveChanges();
                response.Status = "Success";
                response.Data = slab;
                response.Message = "Slab deleted successfully.";
            }
            catch (Exception ex)
            {
                response.Status = "Error";
                response.Message = "Error deleting slab: " + ex.Message;
                response.Data = null;
            }
            return response;
        }
        #endregion
        #region City Master
        //public ResponseModel GetStaycationStates()
        //{
        //    ResponseModel responseModel = new ResponseModel();
        //    try
        //    {
        //        var stateMaster = _Dbcontext.Staycation_States
        //        .Select(c => new StaycationStatesEnt
        //        {
        //            Id = c.Id,
        //            Name = c.Name,
        //            Slug = c.Slug,
        //            Type = c.Type,
        //            CountryId = c.CountryId,
        //            StatusFlag = c.StatusFlag
        //        })
        //        .ToList();
        //        responseModel.Status = StatusEnums.success.ToString();
        //        responseModel.Data = stateMaster;
        //    }
        //    catch (Exception ex)
        //    {
        //        responseModel.Status = StatusEnums.error.ToString();
        //        responseModel.Message = ex.Message;
        //    }

        //    return responseModel;

        //}

        //public ResponseModel SaveStaycationState(StaycationStatesEnt model)
        //{
        //    ResponseModel responseModel = new ResponseModel();
        //    try
        //    {
        //        model.Slug = GenerateSlug(model.Name);

        //        // Check if StaycationStateName or Slug already exists
        //        bool isDuplicate = _Dbcontext.Staycation_States
        //            .Any(p => (p.Name == model.Name || p.Slug == model.Slug) && p.Id != model.Id);

        //        if (isDuplicate)
        //        {
        //            responseModel.Status = StatusEnums.error.ToString();
        //            responseModel.Message = "Staycation State Name or Slug already exists.";
        //            return responseModel;
        //        }

        //        if (model.Id == 0) // Add Mode
        //        {
        //            var newStaycationState = new Package_States
        //            {
        //                Name = model.Name,
        //                Slug = model.Slug,
        //                Type = model.Type,
        //                CountryId = model.CountryId,
        //                StatusFlag = true
        //            };
        //            _Dbcontext.Package_States.Add(newStaycationState);
        //            _Dbcontext.SaveChanges();
        //            responseModel.Status = StatusEnums.success.ToString();
        //            responseModel.Message = "Staycation State Added successfully";
        //        }
        //        else // Edit Mode
        //        {
        //            var existingStaycationState = _Dbcontext.Staycation_States.FirstOrDefault(p => p.Id == model.Id && p.CountryId == model.CountryId);
        //            if (existingStaycationState == null)
        //            {
        //                responseModel.Status = StatusEnums.error.ToString();
        //                responseModel.Message = "Staycation State not found";
        //                return responseModel;
        //            }

        //            existingStaycationState.Name = model.Name;
        //            existingStaycationState.Slug = model.Slug;
        //            existingStaycationState.Type = model.Type;
        //            existingStaycationState.CountryId = model.CountryId;

        //            _Dbcontext.SaveChanges();
        //            responseModel.Status = StatusEnums.success.ToString();
        //            responseModel.Message = "Staycation State Updated successfully";
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        responseModel.Status = StatusEnums.error.ToString();
        //        responseModel.Message = ex.Message;
        //    }
        //    return responseModel;
        //}

        //public async Task<StaycationStatesEnt?> GetStaycationStateByIdAsync(int Id)
        //{
        //    return await _Dbcontext.Staycation_States
        //        .Where(d => d.Id == Id)
        //        .Select(p => new StaycationStatesEnt
        //        {
        //            Id = p.Id,
        //            Name = p.Name,
        //            Slug = p.Slug,
        //            Type = p.Type,
        //            CountryId = p.CountryId,
        //            StatusFlag = p.StatusFlag,
        //        })
        //        .FirstOrDefaultAsync();
        //}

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

        public ResponseModel SaveStaycationCityMaster(StaycationCityMasterEnt model)
        {
            ResponseModel responseModel = new ResponseModel();
            string UpdatedFileName = "";
            try
            {
                model.CityName = model.CityName?.Trim();
                model.SlugStaycation = model.SlugStaycation;
                model.ImageURL = model.ImageURL;
                model.Slug = GenerateSlug(model.CityName).ToLower().Trim();
                model.Type = ToTitleCase(model.Type);

                // Check if StaycationCityName or Slug already exists (Case-insensitive check)
                bool isDuplicate = _Dbcontext.Staycation_CityMaster
                    .AsNoTracking()
                    .Any(p => (p.CityName.ToLower() == model.CityName.ToLower() || p.Slug.ToLower() == model.Slug)
                        && p.CityId != model.CityId
                        && p.CountryId == model.CountryId);

                if (isDuplicate)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Staycation City Name or Slug already exists.";
                    return responseModel;
                }

                if (model.CityId == 0) // Add Mode
                {
                    var newStaycationCity = new Staycation_CityMaster
                    {
                        CityName = model.CityName,
                        Slug = model.Slug,
                        Type = model.Type,
                        CountryId = model.CountryId,
                        StateId = model.StateId,
                        SlugStaycation = model.SlugStaycation,
                        ImageURL = "",
                        StatusFlag = true,
                        CreatedOn = DateTime.Now,
                        CreatedBy = GetCurrentUser(),
                    };

                    _Dbcontext.Staycation_CityMaster.Add(newStaycationCity);
                    _Dbcontext.SaveChanges();
                    newStaycationCity.ImageURL = model.ImageURL.Replace("@ID", newStaycationCity.CityId.ToString());
                    _Dbcontext.SaveChanges();
                    UpdatedFileName = newStaycationCity.ImageURL;
                }
                else // Edit Mode
                {
                    var existingStaycationCity = _Dbcontext.Staycation_CityMaster
                        .FirstOrDefault(p => p.CityId == model.CityId && p.CountryId == model.CountryId);

                    if (existingStaycationCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Staycation City not found";
                        return responseModel;
                    }

                    existingStaycationCity.CityName = model.CityName;
                    existingStaycationCity.Slug = model.Slug;
                    existingStaycationCity.SlugStaycation = model.SlugStaycation;
                    if (model.ImageURL != "")
                    {
                        existingStaycationCity.ImageURL = model.ImageURL;
                    }
                    existingStaycationCity.Type = model.Type;
                    existingStaycationCity.CountryId = model.CountryId;
                    existingStaycationCity.StateId = model.StateId;
                    existingStaycationCity.UpdatedBy = GetCurrentUser();
                    existingStaycationCity.UpdatedOn = DateTime.Now;
                    UpdatedFileName = existingStaycationCity.ImageURL;
                }

                try
                {
                    _Dbcontext.SaveChanges();
                    responseModel.Status = StatusEnums.success.ToString();
                    responseModel.Message = model.CityId == 0 ? "Staycation City Added successfully" : "Staycation City Updated successfully";
                    responseModel.Data = UpdatedFileName;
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

        //public List<StaycationCityMapEnt> GetStaycationCityMap(int StaycationId)
        //{
        //    try
        //    {
        //        var StaycationCityMaps = _Dbcontext.Staycation_CityMap
        //            .Where(pcm => pcm.StaycationId == StaycationId && pcm.StatusFlag == true)
        //            .ToList();

        //        if (!StaycationCityMaps.Any())
        //        {
        //            return new List<StaycationCityMapEnt>(); // Return empty list if no records found
        //        }

        //        var cityMasters = _Dbcontext.Staycation_CityMaster
        //            .Where(cm => StaycationCityMaps.Select(p => p.CityId).Contains(cm.CityId))
        //            .ToList();

        //        // Join data in-memory
        //        var result= new List<StaycationCityMapEnt>();
        //        //var result = (from pcm in StaycationCityMaps
        //        //              join cm in cityMasters on pcm.CityId equals cm.CityId
        //        //              select new StaycationCityMapEnt
        //        //              {
        //        //                  CityName = cm.CityName,
        //        //                  Nights = pcm.Nights,
        //        //                  CityId = pcm.CityId,
        //        //                  CityMapId = pcm.CityMapId,
        //        //                  StaycationId = pcm.StaycationId
        //        //              }).ToList();

        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        // Log the exception (if logging is set up)
        //        //Console.WriteLine($"Error in GetStaycationCityMap: {ex.Message}");

        //        // Return empty list in case of an error
        //        return new List<StaycationCityMapEnt>();
        //    }
        //}
        public List<object> GetCitiesByCountryAndState(int countryId, int stateId = 0)
        {
            return _Dbcontext.Staycation_CityMaster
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
                    SlugStaycation = c.SlugStaycation,
                    ImageURL = c.ImageURL
                })
                .ToList<object>();
        }

        public ResponseModel DeleteCityMaster(int CityId)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var cityMap = _Dbcontext.Staycations
                                .Where(cm => cm.CityId == CityId && cm.Status == true).ToList();
                if (cityMap != null && cityMap.Count > 0)
                {
                    var StaycationIds = "";
                    foreach (var c in cityMap)
                    {
                        if (!StaycationIds.Contains(c.StaycationId.ToString()))
                        {
                            StaycationIds += c.StaycationId + ",";
                        }
                    }
                    return new ResponseModel
                    {
                        Status = StatusEnums.error.ToString(),
                        Message = "City cannot be deleted as it is Mapped in Staycations for Staycation ID(" + StaycationIds.Trim(',') + "). To delete it first remove it from there!"
                    };
                }

                var city = _Dbcontext.Staycation_CityMaster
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

        #endregion City Master
        #region Room Images
        public ResponseModel SaveStaycationRoomImage(StaycationRoomImageEnt model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                // Create a new package image entity
                Staycation_Room_Image newImage = new Staycation_Room_Image
                {
                    RoomId = model.RoomId,
                    StaycationId = model.StaycationId,
                    ImagePath = model.ImagePath,
                    Status = true,
                    AlternateText = model.AlternateText,
                    Description = model.Description.Trim(),
                    CreatedBy = GetCurrentUser(),
                    CreatedOn = DateTime.Now,
                };
                _Dbcontext.Staycation_Room_Image.Add(newImage);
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

        public List<StaycationRoomImageEnt> GetStaycationRoomImages(int staycationId, int roomId, string Description)
        {
            try
            {
                // Query the database for matching images
                var images = _Dbcontext.Staycation_Room_Image
                                       .Where(p => p.StaycationId == staycationId && p.RoomId == roomId && p.Status && p.Description == Description.Trim())
                                       .Select(p => new StaycationRoomImageEnt
                                       {
                                           StaycationRoomImageId = p.StaycationRoomImageId,
                                           StaycationId = p.StaycationId,
                                           RoomId = p.RoomId,
                                           ImagePath = p.ImagePath,
                                           AlternateText = p.AlternateText,
                                           Status = p.Status,
                                           Description = p.Description
                                       })
                                       .ToList();

                return images;
            }
            catch (Exception ex)
            {
                // Log the exception (optional)
                // Optionally, you can handle it more gracefully, e.g., return an empty list or a custom error response
                return new List<StaycationRoomImageEnt>();
            }
        }

        public ResponseModel UpdateRoomImagesAlternateText(StaycationRoomImageEnt model)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var existingImage = _Dbcontext.Staycation_Room_Image
                    .FirstOrDefault(i => i.StaycationId == model.StaycationId && i.Status && i.StaycationRoomImageId == model.StaycationRoomImageId && i.RoomId == model.RoomId);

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

        public ResponseModel RoomImagesDelete(int StaycationRoomImageId, int RoomId, int StaycationId)
        {
            ResponseModel responseModel = new ResponseModel();

            try
            {
                var image = _Dbcontext.Staycation_Room_Image
                    .FirstOrDefault(i => i.StaycationRoomImageId == StaycationRoomImageId && i.StaycationId == StaycationId && i.Status && i.RoomId == RoomId);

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
                    image.Status = false;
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
        #endregion Room Images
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

        #region Country/City wise Pages
        public ResponseModel SavePage(StaycationCountryCityDynamicPage model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                model.Name = model.Name?.Trim();
                model.Slug = GenerateSlug(model.Slug).ToLower().Trim();

                // Check if CountryCityDynamicPage or Slug already exists
                bool isDuplicate = _Dbcontext.StaycationCountryCityDynamicPage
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
                    var newPage = new StaycationCountryCityDynamicPage
                    {
                        Name = model.Name,
                        Slug = model.Slug,
                        StatusFlag = true,
                        CreatedOn = DateTime.Now,
                        CreatedBy = GetCurrentUser()
                    };

                    _Dbcontext.StaycationCountryCityDynamicPage.Add(newPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _Dbcontext.StaycationCountryCityDynamicPage
                        .FirstOrDefault(p => p.Id == model.Id);

                    if (existingPackageCity == null)
                    {
                        responseModel.Status = StatusEnums.error.ToString();
                        responseModel.Message = "Page not found";
                        return responseModel;
                    }

                    existingPackageCity.Name = model.Name;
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
        public ResponseModel CountryCityDynamicPageBannerImages(StaycationCountryCityDynamicPageBannerImages model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.Id == 0) // Add Mode
                {
                    var newbannerPage = new StaycationCountryCityDynamicPageBannerImages
                    {
                        PageId = model.PageId,
                        Title = model.Title,
                        imageURL = model.imageURL,
                        imageAlt = model.imageAlt,
                        ButtonURL = model.ButtonURL,
                        ButtonTitle = model.ButtonTitle,
                        statusflag = true,
                        CreatedOn = DateTime.Now,
                        CreatedBy = GetCurrentUser()
                    };

                    _Dbcontext.StaycationCountryCityDynamicPageBannerImages.Add(newbannerPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _Dbcontext.StaycationCountryCityDynamicPageBannerImages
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
        public ResponseModel CountryCityDynamicPageRaating(StaycationCountryCityDynamicPageRaating model)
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
                    var newRatingPage = new StaycationCountryCityDynamicPageRaating
                    {
                        PageId = model.PageId,
                        ReviewsRating = model.ReviewsRating,
                        TrustpilotRating = model.TrustpilotRating,
                        TripAdvisorRating = model.TripAdvisorRating,
                        GoogleRating = model.GoogleRating,
                        statusflag = true,
                        CreatedOn = DateTime.Now,
                        CreatedBy = GetCurrentUser()
                    };

                    _Dbcontext.StaycationCountryCityDynamicPageRaating.Add(newRatingPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _Dbcontext.StaycationCountryCityDynamicPageRaating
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
        public ResponseModel CountryCityDynamicPageHeading(StaycationCountryCityDynamicPageHeading model)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                if (model.Id == 0) // Add Mode
                {
                    var newHeadingPage = new StaycationCountryCityDynamicPageHeading
                    {
                        PageId = model.PageId,
                        Title = model.Title,
                        Description = model.Description,
                        statusflag = true,
                        CreatedOn = DateTime.Now,
                        CreatedBy = GetCurrentUser()
                    };

                    _Dbcontext.StaycationCountryCityDynamicPageHeading.Add(newHeadingPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _Dbcontext.StaycationCountryCityDynamicPageHeading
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
        public ResponseModel CountryCityDynamicPagePackage(StaycationCountryCityDynamicPagePackage model)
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
                    var newHeadingPage = new StaycationCountryCityDynamicPagePackage
                    {
                        PageId = model.PageId,
                        Title = model.Title,
                        Data = model.Data,
                        statusflag = true,
                        CreatedOn = DateTime.Now,
                        CreatedBy = GetCurrentUser()
                    };

                    _Dbcontext.StaycationCountryCityDynamicPagePackage.Add(newHeadingPage);
                }
                else // Edit Mode
                {
                    var existingPackageCity = _Dbcontext.StaycationCountryCityDynamicPagePackage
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
        public List<StaycationCountryCityDynamicPageFAQ> GetPageFAQs(int pageId)
        {
            List<StaycationCountryCityDynamicPageFAQ> fAQs = new List<StaycationCountryCityDynamicPageFAQ>();
            fAQs = _Dbcontext.StaycationCountryCityDynamicPageFAQ.Where(f => f.PageId == pageId && f.StatusFlag == true).ToList();

            return fAQs;
        }
        public ResponseModel SaveFAQs(List<StaycationCountryCityDynamicPageFAQ> faqs)
        {
            var response = new ResponseModel();
            try
            {
                var PageId = faqs.First().PageId;

                var existingfaq = _Dbcontext.StaycationCountryCityDynamicPageFAQ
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
                        _Dbcontext.StaycationCountryCityDynamicPageFAQ.Update(existingDesc);
                        _Dbcontext.SaveChanges();
                    }
                    else
                    {
                        // Insert new record
                        StaycationCountryCityDynamicPageFAQ ent = new StaycationCountryCityDynamicPageFAQ();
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
    }

}
