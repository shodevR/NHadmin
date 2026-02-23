using NHBackendMigration.Models;
using NHBackendMigration.ViewModel;

namespace NHBackendMigration.Interface
{
    public interface IStaycationRepository
    {
        #region Staycation Type
        ResponseModel AddOrUpdateStaycationType(Staycation_TypeEnt mode);
        ResponseModel GetStaycationTypes();
        ResponseModel DeleteStaycationType(int id);
        Staycation_TypeEnt GetStaycationbyId(int id);
        ResponseModel UpdateStaycationTypeStatus(int Id, bool NewStatus);
        #endregion Staycation Type
        #region Staycation Facility
        ResponseModel AddOrUpdateStaycationFacilities(StaycationFacility mode);
        ResponseModel GetStaycationFacilities();
        ResponseModel DeleteStaycationFacilities(int id);
        StaycationFacility GetStaycationFacilitiesbyId(int id);
        ResponseModel UpdateStaycationFacilityStatus(int Id, bool NewStatus);
        #endregion Staycation Facility
        #region Staycation Feature
        ResponseModel AddOrUpdateStaycationFeature(StaycationFeature mode);
        ResponseModel GetStaycationFeature();
        ResponseModel DeleteStaycationFeature(int id);
        ResponseModel GetStaycationFeatureById(int id);
        ResponseModel UpdateStaycationFeatureStatus(int Id, bool NewStatus);
        #endregion Staycation Feature
        #region Room  Facility
        ResponseModel AddOrUpdateRoomFacilities(RoomFacility mode);
        ResponseModel GetRoomFacilities();
        ResponseModel DeleteRoomFacilities(int id);
        RoomFacility GetRoomFacilitiesbyId(int id);
        ResponseModel UpdateRoomFacilityStatus(int Id, bool NewStatus);
        #endregion Room Facility
        #region Room Master
        ResponseModel AddOrUpdateRoom(RoomMaster mode);
        ResponseModel GetRooms();
        ResponseModel DeleteRoom(int id);
        RoomMaster GetRoombyId(int id);
        ResponseModel UpdateRoomMasterStatus(int Id, bool NewStatus);
        #endregion Room Master

        #region Staycation
        ResponseModel AddStaycation(Staycations_Ent staycation);

        ResponseModel GetAllStaycations();
        Staycations_Ent GetStaycationById(int id);
        ResponseModel UpdateStaycation(Staycations_Ent staycation);
        ResponseModel AddOrUpdateStaycation(Staycations_Ent mode);
        #endregion Staycation
        #region Staycation List
        ResponseModel StaycationList(SStaycationList sStaycationList);
        Task<ResponseModel> InActiveExpStaycation();
        ResponseModel UpdateStaycationStatus(int StaycationId, bool NewStatus);
        #endregion Staycation List

        ResponseModel AddOrUpdateStaycationDescription(StaycationDescriptionEnt descriptionEnt);
        ResponseModel GetAllStaycationDescriptions();
        ResponseModel GetStaycationDescriptionById(int descriptionId);
        ResponseModel DeleteStaycationDescription(int descriptionId);
        ResponseModel AddOrUpdateRoomOption(SaveRoomOptionRequest roomOption);
        ResponseModel GetAllRoomOptions();
        ResponseModel GetRoomOptionById(int id);
        ResponseModel DeleteRoomOption(int id);
        ResponseModel AddOrUpdateMeal(Meal meal);
        ResponseModel GetRoomsTrue();
        ResponseModel GetAllMeals();
        ResponseModel GetMealById(int id);
        ResponseModel DeleteMeal(int id);
        ResponseModel AddOrUpdateMealMap(SaveMealMapRequest mealMap);
        ResponseModel GetAllMealMaps();
        ResponseModel GetMealMapById(int id);
        ResponseModel DeleteMealMap(int id);
        ResponseModel GetMeals(int? mapId = null, int? staycationId = null, int? mealId = null);
        #region Staycation Image
        List<StaycationImageEnt> GetStaycationImages(int staycationId);
        ResponseModel SaveStaycationImage(StaycationImageEnt model);
        ResponseModel UpdateAlternateText(StaycationImageEnt model);
        ResponseModel ImageAction(int ImageId, string ImageAction, int StaycationId);
        ResponseModel ImageAction2(int ImageId, string ImageAction, int StaycationId);

        #endregion Staycation Image
        #region Staycation PropertyImage
        List<StaycationPropertyImageEnt> GetStaycationPropertyImages(int staycationId);
        ResponseModel SaveStaycationPropertyImage(StaycationPropertyImageEnt model);
        ResponseModel UpdatePropertyAlternateText(StaycationPropertyImageEnt model);
        ResponseModel PropertyImageAction(int ImageId, string ImageAction, int StaycationId);

        #endregion Staycation PropertyImage

        #region Houserule
        ResponseModel AddOrUpdateHouseRule(HouseRule rule);
        ResponseModel GetAllHouseRules();
        HouseRule GetHouseRuleById(int id);
        ResponseModel DeleteHouseRule(int id);
        #endregion Houserule

        #region StaycationFacility Methods
        public ResponseModel AddOrUpdateStaycationFacility(StaycationFacility facility);
        ResponseModel GetAllStaycationFacilities();
        ResponseModel GetStaycationFacilityById(int id);
        ResponseModel DeleteStaycationFacility(int id);
        #endregion

        #region FacilityMap Methods
        ResponseModel AddOrUpdateFacilityMap(SaveFacilityMapRequest map);
        ResponseModel GetAllFacilityMaps();
        ResponseModel GetFacilityMapById(int id);
        ResponseModel DeleteFacilityMap(int id);


        #endregion

        #region RoomFacility Methods
        ResponseModel AddOrUpdateRoomFacility(RoomFacility facility);
        ResponseModel GetAllRoomFacilities();
        ResponseModel GetRoomFacilityById(int id);
        ResponseModel DeleteRoomFacility(int id);
        ResponseModel GetStaycationFacilitiesByStaycationId(int staycationId);
        #endregion

        #region FacilityMapRoom Methods

        ResponseModel AddOrUpdateFacilityMapRoom(SaveRoomFacilityMapRequest map);
        ResponseModel GetAllFacilityMapRooms();
        ResponseModel GetFacilityMapRoomById(int id);
        ResponseModel DeleteFacilityMapRoom(int id);
        ResponseModel GetRoomFacilitiesByRoomId(int roomId);

        #endregion
        #region Buying Price Methods
        ResponseModel AddOrUpdateStaycationsBuyingPrice(SaveBuyingPriceRequest buyingPrice);
        ResponseModel GetStaycationsBuyingPricesByStaycationAndSlab(int staycationId, int slabId);
        #endregion

        #region Selling Price Methods
        ResponseModel AddOrUpdateStaycationsSellingPrice(SaveSellingPriceRequest sellingPrice);
        ResponseModel GetStaycationsSellingPricesByStaycationAndSlab(int staycationId, int slabId);
        #endregion
        #region Slab Methods
        ResponseModel AddOrUpdateSlab(Slab slab);
        ResponseModel GetSlabsByStaycationId(int staycationId);
        ResponseModel CopyStaycationSlab(int StaycationId, int fromSlabId, int toSlabId);
        ResponseModel DeleteSlab(int slabId);
        #endregion
        #region City Master
        //ResponseModel GetStaycationStates();
        //ResponseModel SaveStaycationState(StaycationStatesEnt model);

        //Task<StaycationStatesEnt?> GetStaycationStateByIdAsync(int Id);

        ResponseModel SaveStaycationCityMaster(StaycationCityMasterEnt model);
        //List<StaycationCityMapEnt> GetStaycationCityMap(int staycationId);
        List<object> GetCitiesByCountryAndState(int countryId, int stateId = 0);
        ResponseModel DeleteCityMaster(int CityId);
        //List<CityCountryPrefixEnt> GetCityCountryStatePrefix(string Prefix);
        //ResponseModel SaveUpdateStaycationCityMap(StaycationCityMapEnt cityMapEnt);
        //ResponseModel RemoveCityMap(StaycationCityMapEnt cityMapEnt);
        #endregion City Master
        #region Room Images
        ResponseModel SaveStaycationRoomImage(StaycationRoomImageEnt model);
        List<StaycationRoomImageEnt> GetStaycationRoomImages(int StaycationId, int RoomId, string Description);
        ResponseModel UpdateRoomImagesAlternateText(StaycationRoomImageEnt model);

        ResponseModel RoomImagesDelete(int staycationRoomImageId, int RoomId, int StaycationId);
        #endregion Room Images
        ResponseModel SavePage(StaycationCountryCityDynamicPage model);
        ResponseModel CountryCityDynamicPageBannerImages(StaycationCountryCityDynamicPageBannerImages model);
        ResponseModel CountryCityDynamicPageRaating(StaycationCountryCityDynamicPageRaating model);
        ResponseModel CountryCityDynamicPageHeading(StaycationCountryCityDynamicPageHeading model);
        ResponseModel CountryCityDynamicPagePackage(StaycationCountryCityDynamicPagePackage model);
        List<StaycationCountryCityDynamicPageFAQ> GetPageFAQs(int pageId);
        ResponseModel SaveFAQs(List<StaycationCountryCityDynamicPageFAQ> faqs);
    }
}
