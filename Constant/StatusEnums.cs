using System.ComponentModel.DataAnnotations;

namespace NHBackendMigration.Constant
{
    public enum StatusEnums
    {
        success,
        warning,
        error
    }
    public enum BannerType
    {
        Homepage = 1,
        Holiday = 2,
        Activity = 3,
        Staycation = 4,
        Visa = 5,
        Hotel = 6,
        Cruise = 7,
        Flight = 8,
        AboutUs = 9,
        ContantUs = 10,
        Deals = 11,
        Blogs = 12,
        Coupan = 13,
        Default = 14,
        ReferAndEarn = 15,
        Testimonial = 16
    }
    public enum DiscoverSectionModule
    {
        Hotel = 1,
        Holiday = 2,
        Activity = 3,
        Staycation = 4
    }

    public enum ProjectModule
    {
        [Display(Name = "Holiday")]
        Holiday = 1,

        [Display(Name = "Activity")]
        Activity = 2,

        [Display(Name = "Staycation")]
        Staycation = 3,

        [Display(Name = "Visa")]
        Visa = 4,

        [Display(Name = "Hotel")]
        Hotel = 5
    }

    public enum CountryCityPageModule
    {
        Continents = 1,
        Country = 2,
        States = 3,
        City = 4,
        Other=5,
    }

    public enum ReviewSectionModule
    {
        Holiday = 1,
        Activity = 2,
        Staycation = 3,
        Visa = 4,
        Hotel = 5,
        CountryCityPage =6,
        SeasonalDealsPage = 7,
    }


    public enum DiscoverMore
    {
        Holiday = 1,
        Activity = 2,
        Staycation = 3,
        Visa = 4,
        Hotel = 5
    }


    public enum CouponsModuls
    {
        Holiday = 1,
        Activity = 2,
        Staycation = 3,
        Visa = 4,
        //Hotel = 5
    }

    public enum CountryOriginEnum
    {
        India = 1,
        UAE = 2
    }
    public enum BlogModuleEnum
    {
        Holiday = 1,
        Activity = 2,
        Staycation = 3,
        Visa = 4,
        Hotel = 5
    }

    public enum SEOModuleEnum
    {
        Holiday = 1,
        Activity = 2,
        Staycation = 3,
        Visa = 4,
        Blog=5,
        SeasonalDeals = 6,
        ThingsToDo=7,
        Coupon=8,
        CountryCityWisePages=9,
        Others = 10
    }

    public enum MonthEnum
    {
        January = 1,
        February = 2,
        March = 3,
        April = 4,
        May = 5,
        June = 6,
        July = 7,
        August = 8,
        September = 9,
        October = 10,
        November = 11,
        December = 12
    }
    public enum Visa
    {
        VisaFree = 1,
        VisaOnArrival = 2
    }

    public enum DestinationType
    {
        Domestic = 1,
        International = 2
    }
    public enum EngageModule
    {
        Holiday = 1,
        Activity = 2,
        Staycation = 3,
        Visa = 4,
        Hotel = 5,
        Blog = 6,
        Deals = 7,
        Static = 8,
        CountryCity = 9,
        Home = 10,
        Coupon = 11

    }
    public enum MediaTypeEnum
    {
        Image = 1,
        Video = 2
    }
}
