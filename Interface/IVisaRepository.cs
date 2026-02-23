using System.Collections.Generic;
using System.Drawing;
using NHBackendMigration.Models;
using NHBackendMigration.ViewModel;
using static NHBackendMigration.Models.VisaService;

namespace NHBackendMigration.Repositories
{
    public interface IVisaRepository
    {
        List<Listofvisa> GetVisaDetails();
        List<Listofvisa> ExportVisaDetails(string SearchText, int CountryId);
        List<CotinentDto> GetContinentMasters();
        List<CountryDto> GetCountryMasters(int? continentId);
        CotinentDto GetContinentByCountryId(int countryId);
        CountryResponseDto GetNationalitiesAndResidencies();
        VisaDetailsEnt CreateVisaList(VisaDetailsEnt visaDetails);
        VisaSaveResult SaveVisaDetails(SVisaDetailsEnt model);
        VisaSaveResult EditVisaDetails(SVisaDetailsEnt model);
        VisaViewModel EditVisa(string visaid);
        string SaveVisaDescription(Descriptiomodel model);
        List<FAQ> GetVisaFAQs(int visaId);
        VisaDescriptionResult GetVisaDescriptionAsync(int visaId);
        IEnumerable<VisaOption> GetVisaOptions(int visaId);
        IEnumerable<Visaimage> GetimageOptions(int visaId);
        Task<string> UploadFilesAsync(IFormCollection form);  //n
        (bool Success, string Message) PerformImageAction(int imageId, string action, int visaId);
        (bool Success, string Message) SaveVisaOptions(int visaId, List<VisaOptionEnt> visaOptions);
        IEnumerable<VisaBuyingEnt> GetVisaBuying(int visaId);
        (bool Success, string Message) SaveVisaBuying(int visaId, List<VisaBuyingEnt> data);
        (bool Success, string Message) SaveFAQs(List<FAQ> faqs);
        (bool Success, string Message) DeleteVisaOption(int visaOptionId);
        (bool Success, string Message) UpdateFAQ(FAQ updatedFaq);
        (bool Success, string Message) DeleteFAQ(int id);
        (bool Success, string Message) UpdateAlternateText(UpdateAlternateTextModel model);
        (bool Success, string Message) DeleteDescription(int id);
        #region Visa Facility
        ResponseModel AddOrUpdateVisaFacilities(VisaFacility mode);
        ResponseModel GetVisaFacilities();
        ResponseModel DeleteVisaFacilities(int id);
        ResponseModel GetVisaFacilityById(int id);
        ResponseModel UpdateVisaFacilityStatus(int Id, bool NewStatus);
        #endregion Visa Facility
        #region FacilityMap Methods
        ResponseModel AddOrUpdateFacilityMap(SaveVisaFacilityMapRequest map);
        ResponseModel GetAllFacilityMaps();
        ResponseModel GetFacilityMapById(int id);
        ResponseModel DeleteFacilityMap(int id);
        #endregion
        ResponseModel GetVisaBannres();
        ResponseModel AddOrUpdateVisaBanners(VisaBanner VisaBanner);
        ResponseModel UpdateVisaBannerStatus(int Id, bool NewStatus);
        ResponseModel GetVisaBannerById(int id);
    }
}
