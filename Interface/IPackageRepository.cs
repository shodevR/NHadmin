using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using NHBackendMigration.Models;
using NHBackendMigration.ViewModel;
using static NHBackendMigration.Models.VisaService;

namespace NHBackendMigration.Interface
{
    public interface IPackageRepository
    {

        List<PackageStatesEnt> GetAllStates(int CountryId);
        List<object> GetCitiesByCountryAndState(int countryId, int stateId = 0);
        List<CountryMasterEnt> GetCountry();
        ResponseModel GetPackageTypes();
        Task<ResponseModel> Savepackagetype(PackageTypeEnt model);
        Task<ResponseModel> InActiveExpPackage();
        Package_Type GetPackageTypeById(int id);
        ResponseModel GetCancellationPolicy();
        ResponseModel SaveCancellationPolicy(PackageCancellationEnt model);
        PackageCancellationEnt GetCancellationPolicyById(int id);
        ResponseModel CreateOrUpdatePackage(PackageDetailEnt package);
        Task<PackageDetailEnt?> GetPackageDetailByIdAsync(int packageId);

        ResponseModel AddDescription(PackageDescriptionEnt packageDescriptionEnt);
         bool DeleteDescriptionById(int id);
        PackageDescriptionEnt GetPackageDescription(int packageId);
        ResponseModel GetPackageStates(int CountryId);
        ResponseModel SavePackageState(PackageStatesEnt model);

        Task<PackageStatesEnt?> GetPackageStateByIdAsync(int Id);

        ResponseModel SavePackageCityMaster(PackageCityMasterEnt model);
        ResponseModel DeleteCityMaster(int CityId);
        List<PackageCityMapEnt> GetPackageCityMap(int packageId);

        List<CityCountryPrefixEnt> GetCityCountryStatePrefix(string Prefix);
        ResponseModel SaveUpdatePackageCityMap(PackageCityMapEnt cityMapEnt);
        ResponseModel RemoveCityMap(PackageCityMapEnt cityMapEnt);

        List<PackageItineraryEnt> GetPackageItinerary(int packageId);
        ResponseModel SavePackageItinerary(List<PackageItineraryEnt> itineraryData);

        ResponseModel SavePackageImage(PackageImageEnt model);

        List<PackageImageEnt> GetPackageImages(int packageId);
        ResponseModel SavePackageItineraryImage(PackageItineraryImageEnt model);
        ResponseModel SavePackageItineraryActivityImage(PackageItineraryActivityImageEnt model);
        List<PackageItineraryImageEnt> GetPackageItineraryImages(int PackageId, int ItineraryId);
        List<PackageItineraryActivityImageEnt> GetPackageItineraryActivityImages(int PackageId, int ItineraryId);
        ResponseModel UpdateItineraryImagesAlternateText(PackageItineraryImageEnt model);
        ResponseModel UpdateItineraryActivityImagesAlternateText(PackageItineraryActivityImageEnt model);

        ResponseModel ItineraryImagesDelete(int packageItineraryImageId, int ItineraryId, int PackageId);
        ResponseModel ItineraryActivityImagesDelete(int packageItineraryActivityImageId, int ItineraryId, int PackageId);

        ResponseModel UpdateAlternateText(PackageImageEnt model);
        ResponseModel ImageAction(int ImageId, string ImageAction, int PackageId);

        PackagePriceRootEnt GetPackagePrice(int PackageId, int SlabId = 0);
        ResponseModel SaveDynamicSlab(PackageDynamicSlabEnt data);

        List<PackageDynamicSlabEnt> GetPackageDynamicSlabs(int packageId);

        ResponseModel DeleteDynamicSlab(PackageDynamicSlabEnt data);

        bool GetPackageIsDynamicPackage(int packageId);

        bool GetPackageAvalableOrnot(int packageId);
        ResponseModel SavePackagePrice(PackagePriceRootEnt data);

        List<PackageDateEnt> GetPackageSlabs(int packageId);

        ResponseModel SavePackageSlabs(PackageDateEnt slab);

        ResponseModel DeleteSlab(int slabIdint, int PackageId);
        public (List<PackageListItem> PackageList, int TotalPage, int TotalPackages, int TotalCountries, int TotalCities) GetPackageList(SPackageList data);

        ResponseModel UpdatePackageStatus(int PackageId, bool NewStatus);

        ResponseModel packageCityDetailsList();
        ResponseModel packageCityDetailsCreate(PackageCityDetail model);
        ResponseModel GetCreatedPackagesCountry();
        ResponseModel GetCreatedPackagesCity(int CountryId);

        List<PackageTransfersMapEnt> GetPackageTransfersMap(int packageId);
        ResponseModel SavePackageTransfersMap(List<PackageTransfersMapEnt> transfersData);


        List<PackageSightseeingEnt> GetPackageSightseeing(int packageId);



        ResponseModel SavePackageSightseeing(List<PackageSightseeingEnt> sightseeingData);



        ResponseModel SavePackageSightseeingImage(PackageSightseeingImageEnt model);
        List<PackageSightseeingImageEnt> GetPackageSightseeingImages(int PackageId, int SightseeingId);
        ResponseModel UpdateSightseeingImagesAlternateText(PackageSightseeingImageEnt model);

        ResponseModel SightseeingImagesDelete(int PackageSightseeingImageId, int SightseeingId, int PackageId);









        ResponseModel GetAccommodationTypes();
        ResponseModel SaveAccommodationTypes(PackageAccommodationTypesEnt model);
        PackageAccommodationTypesEnt GetAccommodationTypesById(int id);

        ResponseModel GetMealsTypes();
        ResponseModel SaveMealsTypes(PackageMealsTypeEnt model);
        PackageMealsTypeEnt GetMealsTypesById(int id);



        ResponseModel GetTransferTypes();
        ResponseModel SaveTransferTypes(PackageTransferTypesEnt model);
        PackageTransferTypesEnt GetTransferTypesById(int id);
        ResponseModel SaveHotelsMap(PackageHotelsEnt model);
        ResponseModel RemoveHotelsMap(PackageHotelsEnt model);
        List<PackageHotelsEnt> GetHotelsMapList();

        List<PackageHotelsEnt2> GetHotelsMapListWithDetails(int PackageId);

        List<PackageHotelsImageEnt> GetPackageHotelMapImages(int PackageId, int HotelMapId);
        ResponseModel SavePackageHotelsImage(PackageHotelsImageEnt model);
        ResponseModel UpdateHotelImagesAlternateText(PackageHotelsImageEnt model);

        ResponseModel HotelImagesDelete(int HotelMapId, int PackageHotelsImageId, int PackageId);

        ResponseModel AddInclusionExclusion(PackageInclusionExclusionRequestEnt packageDescriptionEnt);
        PackageInclusionExclusionRequestEnt GetPackageInclusionExclusion(int packageId);

        Task<ResponseModel> GetAllDisc();
        Task<ResponseModel> GetDiscByIdAsync(int id);
        ResponseModel DiscAddAsync(DiscoverOpt discoverOpt);
        ResponseModel UpdateDiscAsync(DiscoverOpt discoverOpt);
        Task<ResponseModel> DeleteDiscAsync(int id);
        ResponseModel CreatePage(Package_DynamicPage dynamicPage);
        Task<ResponseModel> GetAllPage();

        ResponseModel SavePage(CountryCityDynamicPage model);
        ResponseModel CountryCityDynamicPageBannerImages(CountryCityDynamicPageBannerImages model);
        ResponseModel CountryCityDynamicPageRaating(CountryCityDynamicPageRaating model);
        ResponseModel CountryCityDynamicPageHeading(CountryCityDynamicPageHeading model);
        ResponseModel CountryCityDynamicPagePackage(CountryCityDynamicPagePackage model);
        List<CountryCityDynamicPageFAQ> GetPageFAQs(int pageId);
        ResponseModel SaveFAQs(List<CountryCityDynamicPageFAQ> faqs);
        Task<HolidayMaster?> GetHolidayMasterByIdAsync(int id);
        List<CountryMasterEnt> GetCountryByPackageOrigan(bool IsIndia, bool IsUAE);
        List<CountryMasterEnt> PackagecountrylistwithoutOrigin();
        ResponseModel SaveHolidayMasterData(HolidayMaster model);
        List<HolidayMaster> GetHolidayMasterList();
        #region Package Feature
        ResponseModel AddOrUpdatePackageFeature(PackageFeature mode);
        ResponseModel GetPackageFeature();
        ResponseModel DeletePackageFeature(int id);
        ResponseModel GetPackageFeatureById(int id);
        ResponseModel UpdatePackageFeatureStatus(int Id, bool NewStatus);
        ResponseModel UpdateHolidayMasterStatus(int Id, bool NewStatus);
        Package_BestTimeToVisitMst GetBestTimeToVisitMstById(int id);
        ResponseModel SaveBestTimeToVisit(Package_BestTimeToVisitMst model);
        ResponseModel GetBestTimeToVisitMst();
        #endregion Package Feature
    }
}
