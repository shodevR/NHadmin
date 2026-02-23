using Microsoft.EntityFrameworkCore;
using static NHBackendMigration.Models.VisaService;

namespace NHBackendMigration.Models
{
    public class VisaDBContext : DbContext
    {
        public VisaDBContext(DbContextOptions<VisaDBContext> options)
                    : base(options)
        {
        }

        public DbSet<VisaDetailsEnt> VisaDetails { get; set; }

        public DbSet<ExtraDescriptionEnt> Visa_ExtraDescriptions { get; set; }
        public DbSet<VisaTempBookingDetail> VisaTempBookingDetail { get; set; }
        public DbSet<DescriptionEnt> Visa_Descriptions { get; set; }
        public DbSet<VisaOptionEnt> VisaOptions { get; set; }
        public DbSet<VisaBuyingEnt> VisaBuyings { get; set; }
        public DbSet<Nationality> Visa_Nationality { get; set; }
        public DbSet<Residency> Visa_Residency { get; set; }
        public DbSet<Visaimage> Visa_image { get; set; }
        public DbSet<FAQ> Visa_FAQ { get; set; }
        public DbSet<VisaCartDetail> VisaCartDetail { get; set; }
        public DbSet<VisaDeals> VisaDeals { get; set; }
        public DbSet<VisaFacility> VisaFacilities { get; set; }
        public DbSet<VisaService.FacilityMap> FacilityMaps { get; set; }
        public DbSet<VisaCountryImage> VisaCountryImage { get; set; }
        public DbSet<VisaBanner> VisaBanners { get; set; }

    }

}
