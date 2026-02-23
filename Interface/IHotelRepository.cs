using Microsoft.AspNetCore.Mvc.Rendering;
using NHBackendMigration.Models;
using NHBackendMigration.ViewModel;
using System.Diagnostics.Metrics;

namespace NHBackendMigration.Interface
{
    public interface IHotelRepository
    {
        Task<(List<DbHotels> Hotels, int TotalCount)> GetHotelsPagedAsync(int pageNumber, int pageSize, string searchTerm);
        Task UpdateUAEExclusivePropertyAsync(int hotelId, bool isExclusive);
        Task UpdateIndiaExclusivePropertyAsync(int hotelId, bool isExclusive);
        Task<(IEnumerable<DiscoveredCountry> Countries, int TotalCount)> GetPagedAsync(int page, int pageSize, string searchTerm);
        Task<DiscoveredCountry> GetByIdAsync(int id);
        Task AddAsync(DiscoveredCountry country);
        Task UpdateAsync(DiscoveredCountry country);
        Task DeleteAsync(int id);
        IEnumerable<HotelReview> GetAllHotelReviews();
        HotelReview GetHotelReviewById(int id);
        void AddHotelReview(HotelReview review);
        void UpdateHotelReview(HotelReview review);
        void DeleteHotelReview(int id);
        Task updateIndiaRecommend(int hotelId, bool isRecommend);
        Task updateUAERecommend(int hotelId, bool isRecommend);
        Task<PagedResult<HotelReviewListItem>> GetHotelReviewsAsync(int pageIndex, int pageSize);
        Task updateDeals(int hotelId, bool isDeals);
        Task<List<TP_CountryMaster>> GetAllCountriesAsync();
        Task<List<string>> GetTypesByCountryAsync(string countryCode);
        Task SaveHotelDataAsync(CityDataFromCountryAndType dto);
    }
}
