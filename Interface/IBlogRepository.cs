using Microsoft.EntityFrameworkCore;
using NHBackendMigration.Constant;
using NHBackendMigration.Models;
using NHBackendMigration.ViewModel;

namespace NHBackendMigration.Interface
{
    public interface IBlogRepository
    {

        #region Category

        public ResponseModel SaveCategory(BlogCategoryMasterDTO categoryMaster);
        public ResponseModel GetMasterCategory();
        public ResponseModel GetMasterCategoryDropdown();
        BlogCategoryMasterDTO GetCategoryById(int id);
        ResponseModel UpdateCategoryMasterStatus(int CategoryId, bool NewStatus);

        #endregion

        #region Region
        public ResponseModel GetRegion();

        public ResponseModel SaveRegion(BlogRegionMasterDTO model);

        BlogRegionMasterDTO GetRegionById(int id);
        ResponseModel GetRegionDropdown();
        BlogDetailDTO GetBlogDetailByIdAsync(int blogId);
        ResponseModel UpdateRegionStatus(int RegionId, bool NewStatus);
        #endregion

        #region Blog Comments
        ResponseModel GetBlogComments();
        ResponseModel UpdateBlogCommentStatus(int CommentId, bool NewStatus);

        #endregion

        #region Blog
        ResponseModel GetBlogList(int CategoryId, int Region, int IsPublish, string SearchText, int CountryOrigin);
        //ResponseModel SaveBlog(BlogDetailDTO model);
        ResponseModel UpdateBlogStatus(int BlogId, bool NewStatus);
        bool GetBlogAvalableOrnot(int BlogId);
        public ResponseModel CreateUpdatBlog(BlogDetailDTO model);


        #endregion

        #region Faq
        List<BlogFaqDTO> GetBlogFaq(int blogId);
        ResponseModel RemoveAllBlogFaq(int blogId);
        ResponseModel AddFaq(List<BlogFaqDTO> sData);
        #endregion
        #region TravelGuide
        ResponseModel SaveTravelGuide(TravelGuideDTO model);
        ResponseModel GetTravelGuideList(int countryId, int stateId, int cityId, int isPublish, string searchText, int countryOrigin);
        ResponseModel UpdateTravelGuideStatus(int TravelGuideId, bool NewStatus);
        TravelGuideDTO GetTravelGuideDetailById(int TravelGuideId);
        List<TravelGuideDescriptionDTO> GetTravelGuideDescription(int TravelGuideId);
        bool GetTravelGuideAvailableOrNot(int TravelGuideId);
        ResponseModel AddTravelGuideDescription(List<TravelGuideDescriptionDTO> TravelGuideDescriptionDTO);

        List<TravelGuideDescListDTO> GetTravelGuideDescList(int DescriptionId);
        bool GetTGDescAvailableOrNot(int DescriptionId);
        ResponseModel AddTravelGuideDescList(List<TravelGuideDescListDTO> TravelGuideDescListDTO, int mainDescriptionId);


        #endregion
        ResponseModel GetTagsByCatID(int CatId);
        ResponseModel GetTagsByCatIDs(string CatIds);
        Task<ResponseModel> SaveAuthorAsync(AuthorProfile model);
        public List<AuthorProfileDTO> GetAuthorList();
        ResponseModel GetAuthorProfile();
        AuthorProfile GetAuthorById(int id);
        ResponseModel UpdateAuthorStatus(int Id, bool NewStatus);
        public ResponseModel SaveBlogImg(BlogImgDTO model);
    }
}
