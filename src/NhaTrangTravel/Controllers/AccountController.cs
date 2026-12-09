using System;
using System.Linq;
using System.Web.Mvc;
using System.Web.Security;
using NhaTrangTravel.Data;
using NhaTrangTravel.Models;
using NhaTrangTravel.Security;

namespace NhaTrangTravel.Controllers
{
    /// <summary>
    /// Controller xác thực tài khoản Quản trị viên (Đăng nhập / Đăng xuất).
    /// </summary>
    public class AccountController : Controller
    {
        private readonly NhaTrangTravelDbContext _db = new NhaTrangTravelDbContext();

        // GET: /Account/Login
        [HttpGet]
        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            if (User.Identity.IsAuthenticated &&
                Session != null &&
                string.Equals(Session["AdminRole"] as string, "Admin", StringComparison.Ordinal))
            {
                return RedirectToAction("Index", "AdminPlaces");
            }

            ViewBag.ReturnUrl = returnUrl;
            return View(new LoginViewModel());
        }

        // POST: /Account/Login
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model, string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string username = model.Username == null ? string.Empty : model.Username.Trim();
            User user = _db.Users.FirstOrDefault(u => u.Username == username);

            bool isValid = user != null &&
                           string.Equals(user.Role, "Admin", StringComparison.Ordinal) &&
                           PasswordHasher.Verify(model.Password, user.PasswordHash);

            if (!isValid)
            {
                ModelState.AddModelError(string.Empty, "Tên đăng nhập hoặc mật khẩu không đúng.");
                return View(model);
            }

            FormsAuthentication.SetAuthCookie(user.Username, false);
            if (Session != null)
            {
                Session["AdminUserId"] = user.UserId;
                Session["AdminFullName"] = user.FullName;
                Session["AdminRole"] = user.Role;
            }

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }

            return RedirectToAction("Index", "AdminPlaces");
        }

        // POST: /Account/Logout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            if (Session != null)
            {
                Session.Clear();
                Session.Abandon();
            }

            return RedirectToAction("Index", "Home");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
