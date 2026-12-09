using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using NhaTrangTravel.Data;
using NhaTrangTravel.Models;

namespace NhaTrangTravel.Security
{
    /// <summary>
    /// Bộ lọc phân quyền chặt chẽ: chỉ cho phép tài khoản đã đăng nhập có vai trò Admin.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = true)]
    public class AdminAuthorizeAttribute : AuthorizeAttribute
    {
        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            if (httpContext == null || httpContext.User == null || httpContext.User.Identity == null)
            {
                return false;
            }

            if (!httpContext.User.Identity.IsAuthenticated)
            {
                return false;
            }

            string sessionRole = httpContext.Session != null
                ? httpContext.Session["AdminRole"] as string
                : null;

            if (string.Equals(sessionRole, "Admin", StringComparison.Ordinal))
            {
                return true;
            }

            // Nếu Session hết hạn hoặc trống trong khi cookie xác thực còn hiệu lực, kiểm tra lại từ CSDL.
            string username = httpContext.User.Identity.Name;
            if (string.IsNullOrWhiteSpace(username))
            {
                return false;
            }

            using (var db = new NhaTrangTravelDbContext())
            {
                User admin = db.Users.FirstOrDefault(u => u.Username == username && u.Role == "Admin");
                if (admin == null)
                {
                    return false;
                }

                if (httpContext.Session != null)
                {
                    httpContext.Session["AdminUserId"] = admin.UserId;
                    httpContext.Session["AdminFullName"] = admin.FullName;
                    httpContext.Session["AdminRole"] = admin.Role;
                }

                return true;
            }
        }
    }
}
