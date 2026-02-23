using Microsoft.EntityFrameworkCore;
using NHBackendMigration.ViewModel;
using static NHBackendMigration.Models.BookingDetail;

namespace NHBackendMigration.Models
{
    public class CommonDbContext : DbContext
    {
        public CommonDbContext(DbContextOptions<CommonDbContext> options): base(options)
        {
        }
        //public DbSet<SEO> SEO { get; set; }
        public DbSet<TP_ContinentMaster> TP_ContinentsMaster { get; set; }
        public DbSet<TP_CountryMaster> TP_CountryMaster { get; set; }
        public DbSet<TP_CityMaster> TP_CityMaster { get; set; }
        //public DbSet<Cancellation_Policy> Coupon { get; set; }
        //public DbSet<Currency> Currency { get; set; }
        //public DbSet<CurrencyRateOfExchange> CurrencyRateOfExchange { get; set; }
        public DbSet<Employees> Employees { get; set; }
        public DbSet<TempBooking> TempBooking { get; set; }
        public DbSet<BannerImage> BannerImage { get; set; }
        public DbSet<Review> Review { get; set; }
        public DbSet<DailyTaskLog> DailyTaskLogs { get; set; }
        public DbSet<MissionStatement> MissionStatement { get; set; }
        public DbSet<EnquiryLeadForm> EnquiryLeadForm { get; set; }
        public DbSet<AccountMaster> AccountMaster { get; set; }
        public DbSet<OtpModel> OtpModel { get; set; }
        public DbSet<Cart> Cart { get; set; }
        public DbSet<Deals> Deals { get; set; }
        public DbSet<DealsFAQ> DealsFAQ { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<PassengerDetail> PassengerDetails { get; set; }
        public DbSet<ContactDetail> ContactDetails { get; set; }
        public DbSet<BookingDetail> BookingDetails { get; set; }
        public DbSet<CartReminder> CartReminders { get; set; }
        public DbSet<BirthdayReminder> BirthdayReminders { get; set; }
        public DbSet<StatesMaster> StatesMaster { get; set; }
        public DbSet<ReviewEmailReminder> ReviewEmailReminders { get; set; }

        public DbSet<State> State { get; set; }

    
        public DbSet<HomePagePopupEnquiry> HomePagePopupEnquiries { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Cart>(entity =>
            {
                entity.ToTable("Cart");
                entity.Property(e => e.Id).HasColumnName("Id");
                entity.Property(e => e.UserId).HasColumnName("UserId");
                entity.Property(e => e.IsUser).HasColumnName("IsUser");
                entity.Property(e => e.Module).HasColumnName("Module");
                entity.Property(e => e.CreatedDate).HasColumnName("CreatedDate");
                entity.Property(e => e.IsRemoved).HasColumnName("IsRemoved");
                entity.Property(e => e.IsBooked).HasColumnName("IsBooked");
            });
            modelBuilder.Entity<TP_CountryMaster>(entity =>
            {
                entity.ToTable("TP_CountryMaster");

                entity.Property(e => e.ID).HasColumnName("ID");

                entity.Property(e => e.Name).HasColumnName("Name").HasMaxLength(50);

                entity.Property(e => e.CountryCode).HasColumnName("CountryCode").HasMaxLength(5);
                entity.Property(e => e.Nationality).HasColumnName("Nationality").HasMaxLength(20);
                entity.Property(e => e.MobileCode).HasColumnName("MobileCode");

                entity.Property(e => e.Slug).HasColumnName("Slug").HasMaxLength(20);
                entity.Property(e => e.IsIndia).HasColumnName("IsIndia");
                entity.Property(e => e.IsDubai).HasColumnName("IsDubai");
            });
            modelBuilder.Entity<TP_CityMaster>(entity =>
            {
                entity.ToTable("TP_CityMaster");

                entity.Property(e => e.Id).HasColumnName("Id");

                entity.Property(e => e.Name).HasColumnName("Name").HasMaxLength(50);

                entity.Property(e => e.CountryID).HasColumnName("CountryID");
                entity.Property(e => e.Slug).HasColumnName("Slug").HasMaxLength(20);
                entity.Property(e => e.Type).HasColumnName("Type").HasMaxLength(20);
            });
            modelBuilder.Entity<Review>()
           .Property(r => r.Rating)
           .HasPrecision(2, 1);

            modelBuilder.Entity<Review>()
                .Property(r => r.ReviewImages)
                .HasConversion(
                    v => string.Join(',', v),
                    v => v.Split(',', StringSplitOptions.RemoveEmptyEntries).ToList()
                );
        }

        public DbSet<SeasonalDealPage> SeasonalDealPage { get; set; }
        public DbSet<SeasonalDealPageBannerImage> SeasonalDealPageBannerImage { get; set; }
        public DbSet<SeasonalDealPagePackage> SeasonalDealPagePackage { get; set; }
        public DbSet<SeasonalDealPageHeading> SeasonalDealPageHeading { get; set; }
        public DbSet<SeasonalDealPageFAQ> SeasonalDealPageFAQ { get; set; }

        public DbSet<HomePageTopFeaturedDestinations> HomePageTopFeaturedDestinations { get; set; }
        public DbSet<HomePageStaycationsCityBreaks> HomePageStaycationsCityBreaks { get; set; }
        public DbSet<HomePageDiscoverPackages> HomePageDiscoverPackages { get; set; }
        public DbSet<HomePageBannerImage> HomePageBannerImage { get; set; }
        public DbSet<HomePageActivities> HomePageActivities { get; set; }
        public DbSet<HomePageHeding> HomePageHeding { get; set; }
        public DbSet<HomePageVisaAssistance> HomePageVisaAssistance { get; set; }
        public DbSet<ThingsToDoPageImages> ThingsToDoPageImages { get; set; }
        public DbSet<ThingsToDoPageWhatToDo> ThingsToDoPageWhatToDo { get; set; }
        public DbSet<ThingsToDoPageActivity> ThingsToDoPageActivity { get; set; }
        public DbSet<ThingsToDoPageTrendingTourPackages> ThingsToDoPageTrendingTourPackages { get; set; }
        public DbSet<ThingsToDoPageTopLandmarks> ThingsToDoPageTopLandmarks { get; set; }
        public DbSet<ThingsToDoPageTopLandmarkData> ThingsToDoPageTopLandmarkData { get; set; }
        public DbSet<ThingsToDoPageNearby> ThingsToDoPageNearby { get; set; }
        public DbSet<ThingsToDoPageExploreBeyond> ThingsToDoPageExploreBeyond { get; set; }
        public DbSet<ThingsToDoPageExploreBeyondData> ThingsToDoPageExploreBeyondData { get; set; }
        public DbSet<ThingsToDoPageTravelInsights> ThingsToDoPageTravelInsights { get; set; }
        public DbSet<ThingsToDoPageFAQ> ThingsToDoPageFAQ { get; set; }
        public DbSet<ContactUs>Contactus { get; set; }
        public DbSet<CommonImages> CommonImage { get; set; }
        public DbSet<ThingsToDoPage> ThingsToDoPage { get; set; }
        public DbSet<RoleMaster> RoleMaster { get; set; }
        public DbSet<AccessMaster> AccessMaster { get; set; }
        public DbSet<AccessRoleMapping> AccessRoleMapping { get; set; }
        public DbSet<SEOTitle> SEOTitles { get; set; }
        public DbSet<FooterHeading> FooterHeading { get; set; }
        public DbSet<FooterHeadingLinks> FooterHeadingLinks { get; set; }
        public DbSet<SeasonalDealPageCategory> SeasonalDealPageCategory { get; set; }
        public DbSet<SeasonalDealPageSubCategory> SeasonalDealPageSubCategory { get; set; }
        public DbSet<SeasonalDealPageSubCategoryFAQ> SeasonalDealPageSubCategoryFAQ { get; set; }
        public DbSet<ChatBotLeadForm> ChatBotLeadForm { get; set; }
        public DbSet<DeviceToken> DeviceTokens { get; set; }
        public DbSet<SpinAndWin> SpinAndWin { get; set; }
        public DbSet<BannerImageApp> BannerImageApp { get; set; }
        public DbSet<ExitPageEnquiry> ExitPageEnquiry { get; set; }
        #region Country/City wise Pages New
        public DbSet<CommonCountryCityDynamicPage> CommonCountryCityDynamicPage { get; set; } // will work on new
        public DbSet<CountryCityPageTopBanner> CountryCityPageTopBanner { get; set; }
        public DbSet<CountryCityPageMidBanner> CountryCityPageMidBanner { get; set; }
        public DbSet<CountryCityPageService> CountryCityPageService { get; set; }
        public DbSet<CountryCityPagePopularDestinations> CountryCityPagePopularDestinations { get; set; }
        public DbSet<CommonCountryCityDynamicPageRaating> CommonCountryCityDynamicPageRaating { get; set; }// will work on new
        public DbSet<CommonCountryCityDynamicPageHeading> CommonCountryCityDynamicPageHeading { get; set; }// will work on new
        public DbSet<CommonCountryCityDynamicPageFAQ> CommonCountryCityDynamicPageFAQ { get; set; }// will work on new


        //old
        public DbSet<CommonCountryCityDynamicPageBannerImages> CommonCountryCityDynamicPageBannerImages { get; set; }
        public DbSet<CommonCountryCityDynamicPagePackage> CommonCountryCityDynamicPagePackage { get; set; }

        #endregion

        public DbSet<UserPersionalDetails> UserPersionalDetails { get; set; }
        public DbSet<VersionControlIOS> VersionControlIOS { get; set; }
        public DbSet<VersionControlAndroid> VersionControlAndroid { get; set; }
        public DbSet<GoogleApiLiveStatus> GoogleApiLiveStatus { get; set; }
        public DbSet<ReferalTopEarners> ReferalTopEarners { get; set; }
        public DbSet<CaptureMoments> CaptureMoments { get; set; }
        public DbSet<CustomerExperience> CustomerExperiences { get; set; }
        public DbSet<ExperienceMedia> ExperienceMedias { get; set; }
        public DbSet<EngagePopup> EngagePopups { get; set; }
        public DbSet<SmartAIEnquiry> SmartAIEnquiry { get; set; }

        public DbSet<HomePageTopBanner> HomePageTopBanner { get; set; }
    }
}
