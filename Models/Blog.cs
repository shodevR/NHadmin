using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace NHBackendMigration.Models
{
    public class Blog
    {
    }
    public class BlogCategoryMaster
    {
        [Key]
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string CategoryImage { get; set; }
        public bool StatusFlag { get; set; } = true;
        public string Slug { get; set; }
        public string Tags { get; set; }
        public string BannerImagePath { get; set; }
        public string BannerAlt { get; set; }
    }
    public class BlogRegionMaster
    {
        [Key]
        public int RegionId { get; set; }

        public string RegionName { get; set; }

        public bool StatusFlag { get; set; } = true;

        public string Slug { get; set; }
    }
    public class BlogDetail
    {
        [Key]
        public int BlogId { get; set; } // The primary key for the blog
        public string Title { get; set; } // Title of the blog
        public string ShortDescription { get; set; } // Short description for preview
        public string Description { get; set; } // Full description of the blog
        public string BannerImage { get; set; } // URL or path to the banner image
        public string Thumbnail { get; set; } // URL or path to the thumbnail image
        public string BannerAltText { get; set; } //  banner image alt
        public string ThumbnailAltText { get; set; } //  thumbnail image alt
        public string Slug { get; set; } // URL-friendly version of the title
        public bool IsPublished { get; set; } // 1 if published, 0 if not
        public bool StatusFlag { get; set; } = true; // 1 if active, 0 if not 
        public int? Views { get; set; } // Number of views the blog has
        public DateTime LastPublishedDate { get; set; }  // Published Date
        public int? TimeToRead { get; set; } // Time to read
        public string BlogModuleIds { get; set; } // Time to read
        public string MonthIds { get; set; }
        public string CityIds { get; set; }
        public int CountryId { get; set; }
        public string Tags { get; set; }
        public string Author { get; set; }
        public int AuthorId { get; set; }
        public string? BlogCategoryTags { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public int CountryEnum { get; set; }
    }

    public class BlogComment
    {
        [Key]
        public int CommentId { get; set; }
        public int BlogId { get; set; }
        public string UserName { get; set; }
        public string EmailId { get; set; }
        public string Comment { get; set; }
        public string? PageUrl { get; set; }
        public bool IsPublished { get; set; } = false; // 1 if published, 0 if not
        public DateTime CreateDate { get; set; } = DateTime.Now.Date; // Published Date
        public bool StatusFlag { get; set; } = true;
    }
    public class BlogCategoryMap
    {
        [Key]
        public int MapId { get; set; }

        public int? BlogId { get; set; }

        public int? BlogCategoryId { get; set; }

        public bool StatusFlag { get; set; }
    }
    public class BlogRegionMap
    {
        [Key]
        public int MapId { get; set; }

        public int? BlogId { get; set; }

        public int? BlogRegionId { get; set; }

        public bool StatusFlag { get; set; }
    }
    public class BlogSubscriber
    {
        [Key]
        public int BlogSubscriberId { get; set; }
        public string EmailId { get; set; }
        public bool StatusFlag { get; set; }
        public int CountryEnum { get; set; }
        public string? CurrentPageUrl { get; set; }
        public DateTime CreateDate { get; set; } = DateTime.Now; // Published Date

    }
    public class BlogFaq
    {
        [Key]
        public int FaqId { get; set; }
        public int BlogId { get; set; }
        public string Question { get; set; }
        public string Answer { get; set; }
        public bool StatusFlag { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }

    }
    public class TravelGuide
    {
        [Key]
        public int TravelGuideId { get; set; }
        public string Title { get; set; }
        public string ShortDescription { get; set; }
        public string BannerImage { get; set; }
        public string BannerAltText { get; set; }
        public string ThumbnailImage { get; set; }
        public string ThumbnailAltText { get; set; }
        public string Slug { get; set; }
        public bool IsPublished { get; set; }
        public DateTime LastPublishedDate { get; set; }
        public int? TimeToRead { get; set; }
        public int? CityId { get; set; }
        public int? StateId { get; set; }
        public int? CountryId { get; set; }
        public bool StatusFlag { get; set; } = true;
        public string Tags { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
        public int CountryEnum { get; set; }

    }

    public class TravelGuideDescription
    {
        [Key]
        public int DescriptionId { get; set; }
        public int TravelGuideId { get; set; }
        public string DescriptionTitle { get; set; }
        public string DescriptionDetail { get; set; }
        public string Slug { get; set; }
        public bool StatusFlag { get; set; } = true;
        public string ButtonText { get; set; }
        public string ButtonLink { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class TravelGuideDescList
    {
        [Key]
        public int ListId { get; set; }
        public int DescriptionId { get; set; }
        public string ImagePath { get; set; }
        public string ImageAltText { get; set; }
        public string ListDetail { get; set; }
        public string Slug { get; set; }
        public bool StatusFlag { get; set; } = true;
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class EnquiryBlog
    {
        [Key]
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string? InterestedIn { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Nationality { get; set; }
        public string? Description { get; set; }
        public int? NoOfTravellers { get; set; }
        public DateTime? TravelDate { get; set; }
        public DateTime? CreatedDate { get; set; } = DateTime.Now;
        public bool? Status { get; set; } = true;
        public bool? IsMailSent { get; set; } = false;
        public string? CurrentPageUrl { get; set; }
        public string? CountryCode { get; set; }
        public int CountryEnum { get; set; }
    }
    public class EnquiryBlogDTO
    {
        public string? FullName { get; set; }
        public string? InterestedIn { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Nationality { get; set; }
    }
    public class BlogListItem
    {
        public int BlogId { get; set; }
        public string Title { get; set; }
        public string Categories { get; set; }
        public string Slug { get; set; }
        public string Thumbnail { get; set; }
        public string IsPublished { get; set; }
        public bool StatusFlag { get; set; }
        public string BlogModuleIds { get; set; }
        public string Regions { get; set; }
        public string CountryOrigin { get; set; }
    }

    public class TravelGuideViewModel
    {
        public int TravelGuideId { get; set; }
        public string Title { get; set; }
        public string Slug { get; set; }
        public string ThumbnailImage { get; set; }
        public string IsPublished { get; set; }
        public bool StatusFlag { get; set; }
        public string Country { get; set; }
        public string City { get; set; }
        public string CountryOrigin { get; set; }
    }
    public class AuthorProfile
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Slug { get; set; }
        public string Email { get; set; }
        public string Description { get; set; }
        public string ProfileImage { get; set; }
        public string Alt { get; set; }
        public bool StatusFlag { get; set; } = true;
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime UpdatedOn { get; set; }
    }
    public class BlogEnq
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string CountryCode { get; set; }
        public string Phonenumber { get; set; }
        public DateTime CreatedDate { get; set; }
        public bool StatusFlag { get; set; }


    }
}
