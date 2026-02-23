using Microsoft.AspNetCore.Mvc;
using NHBackendMigration.Models;
using NHBackendMigration.ViewModel;

namespace NHBackendMigration.Interface
{
    public interface IHomeRepository
    {
        List<HomePageTopBannerDTO> GetTopBannerByPageId(int CountryEnum);
        HomePageTopBannerDTO GetTopBannerByBannerId(int id);
        ResponseModel SaveTopBannerList(List<HomePageTopBannerDTO> list);
        ResponseModel HomePageHeading(HomePageHeding model);
        ResponseModel HomePageBannerImage(HomePageBannerImage model);
        ResponseModel HomePageDiscoverPackages(HomePageDiscoverPackages model);
        ResponseModel HomePageActivities(HomePageActivities model);
        ResponseModel HomePageVisaAssistance(HomePageVisaAssistance model);
        ResponseModel HomePageStaycationsCityBreaks(HomePageStaycationsCityBreaks model);
        ResponseModel HomePageTopFeaturedDestinations(HomePageTopFeaturedDestinations model);
        Task<List<BookingViewData>> GetBookings(int datetype, DateTime fromdate, DateTime todate, string refno, string serviceName, int pageSize, int page);
        ResponseModel ChangeBookingStatus(int bookingid, string status);
        public List<Countryviewmodel> CountryListNew(int destinationtype, int CountryEnum);
        public List<Countryviewmodel> GetHolidaysCountryData(string Prefix, int CountryEnum);
        #region SEO Title
        Task<ResponseModel> GenerateAutoSitemapXML();
        ResponseModel AddOrUpdateSEOTitles(SEOTitle mode);
        ResponseModel GetSEOTitles(int countryId = 0, int moduleType = 0, string title = "", string url = "");
        ResponseModel DeleteSEOTitles(int id);
        
        ResponseModel UpdateSEOTitleStatus(int Id, bool NewStatus);
        ResponseModel GetSEOTitleById(int id);
        #endregion SEO Title
    }
}
