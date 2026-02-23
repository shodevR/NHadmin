using Microsoft.EntityFrameworkCore;
using NHBackendMigration.Interface;
using NHBackendMigration.Models;
using System.Diagnostics.Metrics;

namespace NHBackendMigration.Repository
{
    public class HotelRepository : IHotelRepository
    {
        private readonly HotelDbContext _Dbcontext;
        private readonly CommonDbContext _context;
        public readonly IConfiguration _configuration;
        public readonly IHttpContextAccessor _contextAccessor;
        public HotelRepository(HotelDbContext context, CommonDbContext commonDb, IConfiguration configuration, IHttpContextAccessor contextAccessor)
        {
            _Dbcontext = context;
            _context = commonDb;
            _configuration = configuration;
            _contextAccessor = contextAccessor;
        }
        public async Task<(List<DbHotels> Hotels, int TotalCount)> GetHotelsPagedAsync(
     int pageNumber, int pageSize, string searchTerm)
        {
            var query = _Dbcontext.Hotels.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(h => h.Name.Contains(searchTerm));
            }

            int totalCount = await query.CountAsync();

            var hotels = await query
                .OrderBy(h => h.Hid)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (hotels, totalCount);
        }
        public async Task updateIndiaRecommend(int hotelId, bool isRecommend)
        {
            var hotel = await _Dbcontext.Hotels.Where(x => x.Hid == hotelId).FirstAsync();
            if (hotel != null)
            {
                hotel.isIndiaRecommend = isRecommend;
                await _Dbcontext.SaveChangesAsync();
            }
        }
        public async Task updateUAERecommend(int hotelId, bool isRecommend)
        {
            var hotel = await _Dbcontext.Hotels.Where(x => x.Hid == hotelId).FirstAsync();
            if (hotel != null)
            {
                hotel.isUAERecommend = isRecommend;
                await _Dbcontext.SaveChangesAsync();
            }
        }
        public async Task updateDeals(int hotelId, bool isDeals)
        {
            var hotel = await _Dbcontext.Hotels.Where(x => x.Hid == hotelId).FirstAsync();
            if (hotel != null)
            {
                hotel.isDeals = isDeals;
                await _Dbcontext.SaveChangesAsync();
            }
        }
        public async Task UpdateIndiaExclusivePropertyAsync(int hotelId, bool isExclusive)
        {
            var hotel = await _Dbcontext.Hotels.Where(x => x.Hid == hotelId).FirstAsync();
            if (hotel != null)
            {
                hotel.isIndiaExclusive = isExclusive;
                await _Dbcontext.SaveChangesAsync();
            }
        }
        public async Task UpdateUAEExclusivePropertyAsync(int hotelId, bool isExclusive)
        {
            var hotel = await _Dbcontext.Hotels.Where(x => x.Hid == hotelId).FirstAsync();
            if (hotel != null)
            {
                hotel.isUAEExclusive = isExclusive;
                await _Dbcontext.SaveChangesAsync();
            }
        }
        public async Task<(IEnumerable<DiscoveredCountry> Countries, int TotalCount)> GetPagedAsync(int page, int pageSize, string searchTerm)
        {
            var query = _Dbcontext.DiscoveredCountry.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                query = query.Where(c => c.Name.Contains(searchTerm));
            }

            var totalCount = await query.CountAsync();

            var countries = await query
                .OrderBy(c => c.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (countries, totalCount);
        }

        public async Task<DiscoveredCountry> GetByIdAsync(int id)
        {
            return await _Dbcontext.DiscoveredCountry.FindAsync(id);
        }

        public async Task AddAsync(DiscoveredCountry country)
        {
            _Dbcontext.DiscoveredCountry.Add(country);
            await _Dbcontext.SaveChangesAsync();
        }

        public async Task UpdateAsync(DiscoveredCountry country)
        {
            _Dbcontext.DiscoveredCountry.Update(country);
            await _Dbcontext.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _Dbcontext.DiscoveredCountry.FindAsync(id);
            if (entity != null)
            {
                _Dbcontext.DiscoveredCountry.Remove(entity);
                await _Dbcontext.SaveChangesAsync();
            }
        }
        public IEnumerable<HotelReview> GetAllHotelReviews()
        {
            return _Dbcontext.HotelReviews
                .Include(r => r.Hid)
                .OrderByDescending(r => r.ReviewId)
                .ToList();
        }

        public HotelReview GetHotelReviewById(int id)
        {
            return _Dbcontext.HotelReviews
        .FirstOrDefault(r => r.ReviewId == id);
        }

        public void AddHotelReview(HotelReview review)
        {
            _Dbcontext.HotelReviews.Add(review);
            _Dbcontext.SaveChanges();
        }

        public void UpdateHotelReview(HotelReview review)
        {
            _Dbcontext.HotelReviews.Update(review);
            _Dbcontext.SaveChanges();
        }

        public void DeleteHotelReview(int id)
        {
            var review = _Dbcontext.HotelReviews.Find(id);
            if (review != null)
            {
                _Dbcontext.HotelReviews.Remove(review);
                _Dbcontext.SaveChanges();
            }
        }
        public async Task<PagedResult<HotelReviewListItem>> GetHotelReviewsAsync(int pageIndex, int pageSize)
        {
            var query = from review in _Dbcontext.HotelReviews
                        join hotel in _Dbcontext.Hotels on review.Hid equals hotel.Hid
                        orderby review.VisitedDate descending
                        select new HotelReviewListItem
                        {
                            ReviewId = review.ReviewId,
                            UserImageUrl = review.UserImageUrl,
                            Rating = review.Rating,
                            ReviewText = review.ReviewText,
                            VisitedDate = review.VisitedDate,
                            Hid = review.Hid,
                            HotelName = hotel.Name,
                            UserName =review.UserName
                        };

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<HotelReviewListItem>
            {
                Items = items,
                TotalCount = totalCount,
                PageIndex = pageIndex,
                PageSize = pageSize
            };
        }
        public async Task<List<TP_CountryMaster>> GetAllCountriesAsync()
        {
            var hotelCountryCodes = _Dbcontext.Hotels
               .Select(h => h.CountryCode)
               .Distinct()
               .ToList();

            var countries = _context.TP_CountryMaster
                .Where(c => hotelCountryCodes.Contains(c.CountryCode))
                .OrderBy(c => c.Name)
                .Select(c => new { c.CountryCode, c.Name })
                .ToList();

            return countries.Select(c => new TP_CountryMaster
            {
                CountryCode = c.CountryCode,
                Name = c.Name
            }).ToList();
        }
        public async Task<List<string>> GetTypesByCountryAsync(string countryCode)
        {
            return await _Dbcontext.Hotels
                .Where(h => h.CountryCode == countryCode)
                .Select(h => h.Kind)
                .Distinct()
                .ToListAsync();
        }

        public async Task SaveHotelDataAsync(CityDataFromCountryAndType dto)
        {
            var newHotel = new CityDataFromCountryAndType
            {
                CountryCode = dto.CountryCode,
                Kind = dto.Kind,
                CityName = dto.CityName,
                CityImage = dto.CityImage,
                AvgPrice = dto.AvgPrice,
                StatusFlag=dto.StatusFlag
            };

            _Dbcontext.CityDataFromCountryAndTypes.Add(newHotel);
            await _Dbcontext.SaveChangesAsync();
        }
    }
}
