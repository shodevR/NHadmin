using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NHBackendMigration.Interface;
using NHBackendMigration.Models;
using NHBackendMigration.ViewModel;
using System.Data;

namespace NHBackendMigration.Controllers
{
    public class LoginController : Controller
    {
        // GET: Login
        private readonly ILoginRepository _repository;
        public readonly IHttpContextAccessor _contextAccessor;
        public LoginController(ILoginRepository repository, CommonDbContext _context, IHttpContextAccessor contextAccessor)
        {
            _repository = repository;
            _contextAccessor = contextAccessor;
        }
        public ActionResult Logins()
        {
            if (TempData["ErrorMessage"] != null)
            {
                ViewBag.ErrorMessage = TempData["ErrorMessage"];
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Logins(string UserName, string Password, bool RememberMe) {

            if (string.IsNullOrEmpty(UserName) || string.IsNullOrEmpty(Password))
            {
                TempData["ErrorMessage"] = "Username and Password are required!";
                return RedirectToAction("Logins");
            }
            else 
            {
                var data=await _repository.Login(UserName, Password);
                if (data.Status == "error")
                {
                    TempData["ErrorMessage"] = data.Message;
                    return RedirectToAction("Logins");
                }
                else {
                    TempData["SuccessMessage"] = data.Message;
                    return RedirectToAction("Index", "Home");
                }
            }
        }
        public IActionResult SignOut()
        {
            _contextAccessor.HttpContext.Session.Clear();
            _contextAccessor.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Logins", "Login");
        }

    }
}
