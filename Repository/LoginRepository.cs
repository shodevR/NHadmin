using DocumentFormat.OpenXml.InkML;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using NHBackendMigration.Constant;
using NHBackendMigration.Interface;
using NHBackendMigration.Models;
using NHBackendMigration.ViewModel;

namespace NHBackendMigration.Repository
{
    public class LoginRepository : ILoginRepository
    {
        private readonly CommonDbContext _CommonDbcontext;
        public readonly IConfiguration _configuration;
        public readonly IHttpContextAccessor _contextAccessor;
        public LoginRepository(CommonDbContext context, IConfiguration configuration, IHttpContextAccessor contextAccessor)
        {
            _CommonDbcontext = context;
            _configuration = configuration;
            _contextAccessor = contextAccessor;
        }

        public async Task<ResponseModel> Login(string UserName, string Password)
        {
            ResponseModel responseModel = new ResponseModel();
            try
            {
                string loginType;
                if (UserName.Contains("STF-"))
                    loginType = "Code";
                else if (UserName.Contains("@"))
                    loginType = "Email";
                else
                    loginType = "Username";
                var employee = await _CommonDbcontext.Employees
          .Where(e => EF.Functions.Like(UserName, loginType == "Code" ? e.EmployeeCode :
                                                 loginType == "Email" ? e.EmailId :
                                                 e.UserName))
          .FirstOrDefaultAsync();
                if (employee == null)
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "User Not Found";
                    return responseModel;
                    //return (0, "User Not Found", null);
                }
                if (!string.Equals(employee.Password, Password, StringComparison.Ordinal))
                {
                    responseModel.Status = StatusEnums.error.ToString();
                    responseModel.Message = "Wrong Password";
                    return responseModel;
                }
                employee.LastLoggedIn = DateTime.Now;
                _CommonDbcontext.SaveChanges();

                var roleAccessList = (from am in _CommonDbcontext.AccessMaster
                                      join arm in _CommonDbcontext.AccessRoleMapping
                                      on am.Id equals arm.AccessId
                                      where arm.RoleId == employee.AccessId
                                      select am).ToList();
                if (roleAccessList.Count > 0)
                {
                    var selected = roleAccessList.Where(x => x.IsMainMenu).Select(y => new AccessMenuVM
                    {
                        Id = y.Id,
                        AccessName = y.AccessName,
                        MenuLink = y.MenuLink,
                        MenuIconClass = y.MenuIconClass,
                        Children = roleAccessList.Where(z => z.ParenttId == y.Id).Select(y => new AccessMenuVM
                        {
                            Id = y.Id,
                            AccessName = y.AccessName,
                            MenuLink = y.MenuLink,
                            MenuIconClass = y.MenuIconClass
                        }).ToList()
                    }).ToList();

                    _contextAccessor.HttpContext.Session.SetString("AccessMenu", JsonConvert.SerializeObject(selected));
                }


                _contextAccessor.HttpContext.Session.SetString("IsLoggedIn", "1");
                _contextAccessor.HttpContext.Session.SetString("EmpCode", employee.EmployeeCode);
                _contextAccessor.HttpContext.Session.SetString("EmployeeId", employee.EmployeeId.ToString());
                _contextAccessor.HttpContext.Session.SetString("EmpUserName", employee.UserName);
                _contextAccessor.HttpContext.Session.SetString("AccessName", employee.AccessName);
                responseModel.Status = StatusEnums.success.ToString();
                responseModel.Message = "Login Successfully";
            }
            catch (Exception ex)
            {
                responseModel.Status = StatusEnums.error.ToString();
                responseModel.Message = ex.Message;
            }
            return responseModel;

        }
    }
}
