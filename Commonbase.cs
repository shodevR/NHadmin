using Microsoft.EntityFrameworkCore;
using NHBackendMigration.Models;

namespace NHBackendMigration
{
    public class Commonbase
    {
        public static string GetConnectionString()
        {
            var config = new ConfigurationBuilder()
                            .AddJsonFile("appsettings.json")
                            .Build();

            string connectionStr = config.GetConnectionString("TravelCommonConnection");
            return connectionStr;
        }
        public static List<TP_CountryMaster> GetCountry()
        {
            var optionsBuilder = new DbContextOptionsBuilder<CommonDbContext>();
            optionsBuilder.UseSqlServer(GetConnectionString());

            using (var context = new CommonDbContext(optionsBuilder.Options))
            {
                var employees = context.TP_CountryMaster.OrderBy(x => x.Name).ToList();
                return employees;
            }
        }

        public static List<TP_CityMaster> GetCity(int CountryId)
        {

            var optionsBuilder = new DbContextOptionsBuilder<CommonDbContext>();
            optionsBuilder.UseSqlServer(GetConnectionString());

            using (var context = new CommonDbContext(optionsBuilder.Options))
            {
                var employees = context.TP_CityMaster.Where(x => x.CountryID == CountryId).OrderBy(x => x.Name).ToList();
                return employees;
            }
        }
    }
}
