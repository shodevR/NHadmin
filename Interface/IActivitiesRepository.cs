using Microsoft.AspNetCore.Mvc.Rendering;
using NHBackendMigration.Models;
using NHBackendMigration.ViewModel;

namespace NHBackendMigration.Interface
{
    public interface IActivitiesRepository
    {
        #region MasterActivityType
        public ResponseModel GetActivitiesType();
        public ResponseModel GetActivitiesTypeForDropDown();
        public ResponseModel SaveActivitiesType(ActivitiesTypeDTO model);

        #endregion

        #region MasterCancellationPolicy
        public ResponseModel GetCancellationPolicy();
        public ResponseModel SaveCancellationPolicy(ActivitiesCancellationPolicyDTO model);
        #endregion

        #region MasterIncludes
        public ResponseModel GetIncludesType();
        public ResponseModel ToggleIncludesStatus(int id, bool status);

        public ResponseModel SaveIncludesType(ActivitiesIncludesTypeDTO model);

        #endregion

        #region MasterTransfer
        public ResponseModel GetActivitiesTransfersMaster();

        public ResponseModel SaveActivitiesTransfersMaster(ActivitiesTransfersMasterDTO model);

        #endregion

        #region MasterState / MasterCity
        List<CountryMasterEnt> GetCountry();
        public ResponseModel GetActivitiesStates(int CountryId);
        public ResponseModel SaveActivitiesState(ActivitiesStatesDTO model);
        public List<ActivitiesCityDTO> getCityByStId(int countryId, int stateId);
        public ResponseModel SaveActivitiesCityMaster(ActivitiesCityDTO model);
        #endregion

        #region Activity:-Create / Update
        public List<SelectListItem> GetCountriesList();
        public List<SelectListItem> CancellationPolicies();
        public List<SelectListItem> ActivitiesType();
        public bool GetActivityAvalableOrnot(int activityId);
        public ActivitiesDetailDTO GetActivitiesById(int activityId);
        public ResponseModel CreateOrUpdateActivity(ActivitiesDetailDTO activitiesStates);

        #endregion

        #region Activity Description 

        public ActivitiesDescriptionsDTO GetActivitiesDescription(int activityId);

        public ResponseModel CreateOrUpdateDescription(ActivitiesDescriptionsDTO activitiesStates);

        #endregion

        #region ActivityIncludes

        public List<ActivitiesMapIncludedDTO> GetActivityIncludesMap(int ActivityId);
        public ResponseModel SaveActivityIncludesMap(List<ActivitiesMapIncludedDTO> activityMappIncludes);

        #endregion

        #region ActivityOptions
        public List<ActivitiesOptionsDTO> GetActivitiesOptionList(int ActivityId);
        public ResponseModel AddUpdateOptions(List<ActivitiesOptionsDTO> activitiesOptions);
        public List<ActivitiesOperatingHoursDTO> GetOptionOperatingHours(int ActivityId, int OptionId);
        public List<ActivitiesTimeslotDTO> GetOptionTimeSlots(int ActivityId, int OptionId);

        public ResponseModel SaveOptionOperatingHours(List<ActivitiesOperatingHoursDTO> activitiesOperatingHours);
        public ResponseModel SaveOptionTimeSlots(List<ActivitiesTimeslotDTO> timeslotData);

        #endregion

        #region ActivityTransfers
        public List<ActivitiesTransfersDTO> GetActivityTransfersMapList(int ActivityId);
        public ResponseModel SaveActivityTransfersMap(List<ActivitiesTransfersDTO> activitiesOptions);
        #endregion

        #region ActivityImages 
        List<ActivitiesImagesDTO> GetActivitiesImages(int ActivityId);
        public ResponseModel SaveActivityImages(ActivitiesImagesDTO activityImages);
        public ResponseModel ImageAction(int ImageId, string ImageAction, int PackageId);
        public ResponseModel ImageAction2(int ImageId, string ImageAction, int PackageId);
        public ResponseModel ImageAction3(int ImageId, string ImageAction, int PackageId);
        public ResponseModel UpdateAlternateText(ActivitiesImagesDTO model);

        #endregion

        #region Activity:- Inclusion / Exclusion
        public List<ActivitiesInclusionExclusionDTO> GetActivityInclusionExclusionList(int ActivityId);
        public ResponseModel SaveActivityInclusionExclusion(List<ActivitiesInclusionExclusionDTO> inclusions);

        #endregion

        #region Activity Buying Price / Slab

        public bool IsOptionOrTransferAdded(int ActivityId);
        public List<ActivitiesSlabDTO> GetActivitiesSlabList(int ActivityId);
        public List<ActivitiesBuyingPricesDTO> GetActivityBuyingPriceList(int ActivityId, int SlabId);
        ResponseModel SaveActivitySlab(ActivitiesSlabDTO data);
        ResponseModel DeleteActivitySlab(int SlabId);
        public ResponseModel SaveActivityBuyingPrice(List<ActivitiesBuyingPricesDTO> BuyingPrice);
        #endregion

        #region Activity Selling Price

        public bool IsBuyingPriceAdded(int ActivityId);
        public List<ActivitiesSellingPricesDTO> GetActivitySellingPriceList(int ActivityId, int SlabId);

        public ResponseModel SaveActivitySellingPrice(List<ActivitiesSellingPricesDTO> sellingActivities);

        #endregion

        //need to work
        #region Activity List
        public List<ActivitiesDetailsDTO> GetActivitiesList();
        public (List<ActivityListItemDTO> PackageList, int TotalPage) GetActivityList(SearchActivityListDTO data);
        public ResponseModel UpdateActivityStatus(int ActivityId, bool NewStatus);

        #endregion

        //need to work
        #region Country/City wise Pages
        ResponseModel SavePage(ActivitiesCountryCityDynamicPage model);
        ResponseModel CountryCityDynamicPageBannerImages(ActivitiesCountryCityDynamicPageBannerImages model);
        ResponseModel CountryCityDynamicPageRaating(ActivitiesCountryCityDynamicPageRaating model);
        ResponseModel CountryCityDynamicPageHeading(ActivitiesCountryCityDynamicPageHeading model);
        ResponseModel CountryCityDynamicPagePackage(ActivitiesCountryCityDynamicPagePackage model);
        List<ActivitiesCountryCityDynamicPageFAQ> GetPageFAQs(int pageId);
        ResponseModel SaveFAQs(List<ActivitiesCountryCityDynamicPageFAQ> faqs);
        #endregion

        ResponseModel GetFeaturedActivities();
        ResponseModel GetThingstodoActivity();
        ResponseModel SaveFeaturedActivities(FeaturedActivities model);
        ResponseModel SaveThingsToDoActivity(ThingsToDoActivityPage model);
        #region Smart Search
        Task<ResponseModel> GetAllTypesAsync();
        Task<ResponseModel> SaveTypeAsync(SmartActivityType model, IFormFile? webFile, IFormFile? mobileFile);
        Task<ResponseModel> ToggleTypeStatusAsync(int id);
        Task<ResponseModel> DeleteTypeAsync(int id);

        // GROUP CRUD
        Task<ResponseModel> GetAllGroupsAsync();
        Task<ResponseModel> SaveGroupAsync(SmartActivityGroup model, IFormFile? webFile, IFormFile? mobileFile);
        Task<ResponseModel> ToggleGroupStatusAsync(int id);
        Task<ResponseModel> DeleteGroupAsync(int id);

        // EXPERIENCE CRUD
        Task<ResponseModel> GetAllExperienceAsync();
        Task<ResponseModel> SaveExperienceAsync(SmartActivityExperience model);
        Task<ResponseModel> ToggleExperienceStatusAsync(int id);
        Task<ResponseModel> DeleteExperienceAsync(int id);

        // ADDON CRUD
        Task<ResponseModel> GetAllAddOnAsync();
        Task<ResponseModel> SaveAddOnAsync(SmartActivityAddOn model);
        Task<ResponseModel> ToggleAddOnStatusAsync(int id);
        Task<ResponseModel> DeleteAddOnAsync(int id);

        Task<ResponseModel> GetTypeByIdAsync(int id);
        Task<ResponseModel> GetGroupByIdAsync(int id);
        Task<ResponseModel> GetExperienceByIdAsync(int id);
        Task<ResponseModel> GetAddOnByIdAsync(int id);

        #endregion
        Task<List<SelectListItem>> GetSmartActivityTypeAsync();
        Task<List<SelectListItem>> GetSmartGroupAsync();
        Task<List<SelectListItem>> GetSmartExperienceAsync();
        Task<List<SelectListItem>> GetSmartAddOnsAsync();

    }
}
