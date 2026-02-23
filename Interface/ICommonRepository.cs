using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NHBackendMigration.Constant;
using NHBackendMigration.Models;
using NHBackendMigration.Repository;
using NHBackendMigration.Services;
using NHBackendMigration.ViewModel;

namespace NHBackendMigration.Interface
{
    public interface ICommonRepository
    {
        Task<IEnumerable<BannerImage>> GetAllBannerImages();
        Task<BannerImage> GetBannerImagesById(int? id);
        //BannerImage GetBannerImagesById(int? id);
        Task<ResponseModel> AddOrUpdateBannerImage(BannerImage bannerImage, BlobStorageService blobStorageService, bool isNew);
        List<Countryviewmodel> CountryList(int ModuleId);

        Task<ResponseModel> StoreDailyTaskService(DailyTaskLogDTO data);
        Task<List<Review>> ReviewList();
        //Task DeleteReview(int reviewId);
        Task UpdateReviewStatus(int reviewId, int empId);
        Task<List<ServiceSlugDto>> GetServiceSlugsAsync(string search, int moduleType=0, int countryOrigin=0);
        Task<ReviewDTO> GETByIdReview(int id);
        Task<string> GetServiceSlugsAsyncById(int Id, int moduleType, int countryOrigin);
        Task<ServiceSlugDto> GetServiceSlugsIdAsync(string search, int moduleType, int countryOrigin);
        Task<ResponseModel> AddorEditReview(ReviewDTO model);
        Task<List<MissionStatement>> MissionstatementtList();
        Task<MissionStatement> GETByIdmissionstatement(int id);
        Task<ResponseModel> CreateOrEditMissionStatement(MissionStatement model);

        Task<List<AccountMaster>> UserList();
        ResponseModel UpdateUserStatus(int UserId, bool NewStatus);

        ResponseModel GetDealsData();
        ResponseModel SearchModuleData(string module);
        ResponseModel AddEditDeal(int Id, string PageName, string Type, string ExpirationDate, string PageSlug, int CountryEnum);
        ResponseModel AddEditDealDetails(string Type, bool StatusFlag, string SelectedIds, int MappingPageId, int Id);
        ResponseModel SaveDeal(Deals deal, string listFAQ = null);
        ResponseModel RemoveDeal(int id);
        ResponseModel GetSelectedIdFromModule(string Type, int id);
        ResponseModel SaveSeasonalDealPage(SeasonalDealPage model);
        ResponseModel SeasonalDealPageBannerImages(SeasonalDealPageBannerImage model);
        ResponseModel SeasonalDealPageFAQ(SeasonalDealPageFAQ model);
        ResponseModel SeasonalDealPageFAQlist(SeasonalDealPageFAQEnt list);
        ResponseModel SeasonalDealPageHeading(SeasonalDealPageHeading model);
        ResponseModel SearchModuleDataByModule(string module);
        ResponseModel SeasonalDealPagePackage(SeasonalDealPagePackage model);

        ResponseModel ThingsToDoPageImages(ThingsToDoPageImages model);
        ResponseModel ThingsToDoPageWhatToDo(ThingsToDoPageWhatToDo model);
        ResponseModel ThingsToDoPageActivity(ThingsToDoPageActivity model);
        ResponseModel ThingsToDoPageTrendingTourPackages(ThingsToDoPageTrendingTourPackages model);
        ResponseModel ThingsToDoPageFAQ(ThingsToDoPageFAQ model);
        ResponseModel ThingsToDoPageTopLandmarks(ThingsToDoPageTopLandmarks model);
        ResponseModel ThingsToDoPageTopLandmarkData(ThingsToDoPageTopLandmarkData model);
        ResponseModel ThingsToDoPageNearby(ThingsToDoPageNearby model);
        ResponseModel ThingsToDoPageExploreBeyond(ThingsToDoPageExploreBeyond model);
        ResponseModel ThingsToDoPageExploreBeyondData(ThingsToDoPageExploreBeyondData model);
        ResponseModel GetCitiesByCountryId(int countryId);
        Task<List<EnquiryLeadForm>> EnquiryList();
        List<CartReminderVM> BirthdayRemindersList();
        List<CartReminderVM> CartRemindersList();
        ResponseModel SaveThingsToDoPage(ThingsToDoPage model);
        ResponseModel GetThingsToDoPageActivityByPageId(int PageId);
        RoleMaster GetRoleMasterById(int id);
        List<RoleMaster> GetRoleMasterList();
        ResponseModel SaveRoleMasterData(RoleMaster model);
        ResponseModel UpdateRoleMasterStatus(int Id, bool NewStatus);
        Employees GetEmployeeMasterById(int id);
        List<Employees> GetEmployeeMasterList();
        ResponseModel SaveEmployeeMasterData(Employees model);
        ResponseModel UpdateEmployeeMasterStatus(int Id, bool NewStatus);
        ResponseModel SaveMappings(int roleId, List<int> accessIds);
        ResponseModel SaveFooterHeadings(FooterHeading model);
        ResponseModel SaveFooterHeadingLinks(FooterHeadingLinksVM list);

        ResponseModel CreateOrUpdateSeasonalDealPart2(SeasonalDealPagePart2DetailEnt model);
        Task<SeasonalDealPagePart2DetailEnt?> GetSeasonalDealPagePart2DetailByIdAsync(int pageid);
        Task<(List<SeasonalDealPart2ListItem> PageList, int TotalPage)> GetSeasonalDealPagePart2List(SSeasonalDealPart2List data);
        ResponseModel UpdateSeasonalDealPagePart2Status(int PageId, bool NewStatus);
        ResponseModel SaveSeasonalDealSubCategory(SeasonalDealPageSubCategory model);
        ResponseModel UpdateSeasonalDealPageSubCategoryStatus(int id, bool NewStatus);
        List<SeasonalDealPageSubCategory> SeasonalDealPageSubCategoryList();
        ResponseModel SeasonalDealSubCategoryFAQList(SeasonalDealSubCategoryFAQEnt list);
        Task<IEnumerable<BannerImageApp>> GetAllBannerImagesApp();
        Task<BannerImageApp> GetBannerImagesAppById(int? id);
        Task<ResponseModel> AddOrUpdateBannerImageApp(BannerImageApp bannerImage, BlobStorageService blobStorageService, bool isNew);
        ResponseModel GetCitiesByCountryIdAndModule(int countryId, int module);
        Task<List<ExitPageEnquiry>> ExitPageEnquiryList();
        
        ResponseModel CountryCityDynamicPageBannerImages(CommonCountryCityDynamicPageBannerImages model);
        ResponseModel CountryCityDynamicPageRaating(CommonCountryCityDynamicPageRaating model);
        ResponseModel CountryCityDynamicPageHeading(CommonCountryCityDynamicPageHeading model);
        ResponseModel CountryCityDynamicPagePackage(CommonCountryCityDynamicPagePackage model);
        List<CommonCountryCityDynamicPageFAQ> GetPageFAQs(int pageId);
        ResponseModel SaveFAQs(List<CommonCountryCityDynamicPageFAQ> faqs);

        #region Country/City wise Pages New
        ResponseModel GetCountryCityPagesList(int moduleId, int countryEnum);
        ResponseModel GetCountryCityPageByPageId(int id);
        ResponseModel SaveCountryCityPagePage(CommonCountryCityDynamicPageDTO model);
        List<CountryCityPageTopBannerDTO> GetTopBannerByPageId(int pageId);
        CountryCityPageTopBannerDTO GetTopBannerByBannerId(int Id);
        ResponseModel SaveTopBannerList(List<CountryCityPageTopBannerDTO> list);
        List<CountryCityPageMidBannerDTO> GetMidBannerByPageId(int pageId);
        CountryCityPageMidBannerDTO GetMidBannerByBannerId(int id);
        ResponseModel SaveMidBannerList(List<CountryCityPageMidBannerDTO> list);
        object GetServiceListByPageId(int pageId);
        ResponseModel SaveServiceList(List<CountryCityPageServiceDTO> list);
        CountryCityPageHeadingDTO GetCountryCityPageHeadingData(int pageId);
        ResponseModel CountryCityDynamicPageHeadingNew(CommonCountryCityDynamicPageHeading model);
        CountryCityPageRatingDTO GetCountryCityPageRatingNew(int pageId);
        ResponseModel CountryCityDynamicPageRatingNew(CommonCountryCityDynamicPageRaating model);
        ResponseModel SaveFAQsNew(List<CommonCountryCityDynamicPageFAQ> faqs);
        List<CommonCountryCityDynamicPageFAQ> GetPageFAQsNew(int pageId);

        List<CountryCityPagePopularDestinationsDTO> GetPopularDestinationList(int pageId);
        CountryCityPagePopularDestinationsDTO GetPopularDestinationById(int id);
        ResponseModel SavePopularDestination(CountryCityPagePopularDestinationsDTO dto);
        ResponseModel DeletePopularDestination(int id);
        #endregion
        Task<(VersionControlIOS?, VersionControlAndroid?, GoogleApiLiveStatus?)> GetVersionAndSettings();
        Task<ResponseModel> PublishNewVersionAsync(string version, string description, string deviceType, string secretKey);
        Task<ResponseModel> PublishNewGoogleAPILiveStatusAsync(bool liveStatus, string secretKey);
        #region referal
        Task<ResponseModel> GetAllAsync();
        Task<ResponseModel> GetByIdAsync(int id);
        Task<ResponseModel> SaveAsync(ReferalTopEarners model);
        Task<ResponseModel> DeleteAsync(int id);
        Task<ResponseModel> ToggleStatusAsync(int id);
        #endregion
        Task<ResponseModel> CaptureGetAllAsync();
        Task<ResponseModel> CaptureGetByIdAsync(int id);
        Task<ResponseModel> CaptureSaveAsync(CaptureMoments model);
        Task<ResponseModel> CaptureDeleteAsync(int id);
        Task<ResponseModel> CaptureToggleStatusAsync(int id);
        Task<ResponseModel> CaptureGetByModuleAsync(ProjectModule module);
        // Customer Experience
        Task<ResponseModel> GetAllExperiencesAsync();
        Task<ResponseModel> GetExperienceByIdAsync(int id);
        Task<ResponseModel> UpdateExperienceStatusAsync(int id, int status);

        // Experience Media
        Task<ResponseModel> GetExperienceMediaByIdAsync(int experienceId);
        Task<ResponseModel> SaveExperienceAsync(CustomerExperience model);
        Task<ResponseModel> SaveExperienceMediaAsync(List<ExperienceMedia> mediaList);
        Task<ResponseModel> DeleteExperienceMediaAsync(int id);
        Task<ResponseModel> EngageGetPagedAsync(string search, EngageModule? moduleType, int page, int pageSize);
        Task<ResponseModel> EngageGetByIdAsync(int id);
        Task<ResponseModel> EngageSaveAsync(EngagePopup model);
        Task<ResponseModel> EngageToggleStatusAsync(int id);
        Task<ResponseModel> EngageDeleteAsync(int id);


    }
}
