using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using NHBackendMigration.Models;
using NHBackendMigration.ViewModel;

namespace NHBackendMigration.Interface
{
    public interface ICouponRepository
    {
        #region Coupon
        bool IsCouponAvalable(int couponId);
        Task<List<SelectListItem>> GetHolidayListAsync(int CountryEnum = 1);
        Task<List<SelectListItem>> GetActivityListAsync();
        Task<List<SelectListItem>> GetStaycationListAsync();
        Task<List<SelectListItem>> GetVisaListAsync();
        CouponEnt GetCouponById(int couponId);
        CouponImgEnt GetCouponImageById(int couponId);
        Task<List<SelectListItem>> GetUserListAsync();
        ResponseModel CreateOrUpdateCoupon(CouponEnt ent);
        int GetCurrentUser();
        List<CategoryEnt> GetCategoryById(int CategoryId = 0);
        (List<CouponListItem> CouponList, int TotalPage, int TotalCoupon) GetCouponList(SCouponList data);
        ResponseModel UpdateCouponStatus(int couponId, int newStatus);
        ResponseModel SaveCategory(CategoryEnt categoryEnt);
        List<CouponDetailEnt> GetCouponDescriptionByCouponId(int couponId);
        ResponseModel SaveCouponDescription(CouponDescriptionSaveModel model);
        StatementDetailDTO GetStatementDetail();
        ResponseModel SaveCouponStatement(StatementDetailDTO ent);

        #endregion
    }
}
