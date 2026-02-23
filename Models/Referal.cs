using NHBackendMigration.Constant;
using System.ComponentModel.DataAnnotations;

namespace NHBackendMigration.Models
{
    public class Referal
    {
    }

    public class ReferalTopEarners
    {
        [Key]
        public int Id { get; set; }
        public CountryOriginEnum CountryEnum { get; set; }

        public string Name { get; set; }
        public Decimal Amount { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public bool StatusFlag { get; set; }



    }
    public class CaptureMoments
    {
        [Key]
        public int Id { get; set; }
        public string ImagePath { get; set; }
        public ProjectModule Module { get; set; } = 0;
        public CountryOriginEnum CountryEnum { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public bool StatusFlag { get; set; }

    }
    public class CustomerExperience
    {
        [Key]
        public int Id { get; set; }
        public string? Name { get; set; }
        public CountryOriginEnum CountryEnum { get; set; }

        public ProjectModule ModuleType { get; set; }
        public int Ratings { get; set; } = 5;
        public string? Description { get; set; }
        public bool Recommend { get; set; } = true;
        public int Status { get; set; } = 0; // 0 = Inactive/Pending,2 = published, 3 = Rejected
        public DateTime CreatedDate { get; set; } = DateTime.Now;

    }
    public class ExperienceMedia
    {
        [Key]
        public int Id { get; set; }
        public int ExperienceId { get; set; }
        public int Type { get; set; } = 0; //0 = image, 2 = Video
        public string FilePath { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        public bool StatusFlag { get; set; }
    }
    public class CustomerExperienceDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Module { get; set; }
        public CountryOriginEnum CountryEnum { get; set; }

        public int Ratings { get; set; }
        public string Description { get; set; }
        public List<string> Images { get; set; }
        public List<string> Videos { get; set; }
    }

}
