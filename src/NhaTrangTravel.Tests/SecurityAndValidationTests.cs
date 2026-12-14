using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Security.Principal;
using System.Web;
using System.Web.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NhaTrangTravel.Controllers;
using NhaTrangTravel.Models;
using NhaTrangTravel.Security;

namespace NhaTrangTravel.Tests
{
    [TestClass]
    public class SecurityAndValidationTests
    {
        private class TestableAdminAuthorizeAttribute : AdminAuthorizeAttribute
        {
            public bool CheckAuthorize(HttpContextBase httpContext)
            {
                return AuthorizeCore(httpContext);
            }
        }

        private class FakeHttpSessionState : HttpSessionStateBase
        {
            private readonly Dictionary<string, object> _store = new Dictionary<string, object>();

            public override object this[string name]
            {
                get => _store.TryGetValue(name, out object value) ? value : null;
                set => _store[name] = value;
            }
        }

        private class FakeHttpContext : HttpContextBase
        {
            private readonly IPrincipal _user;
            private readonly HttpSessionStateBase _session;

            public FakeHttpContext(IPrincipal user, HttpSessionStateBase session)
            {
                _user = user;
                _session = session;
            }

            public override IPrincipal User
            {
                get => _user;
                set => throw new NotSupportedException();
            }

            public override HttpSessionStateBase Session => _session;
        }

        private static IList<ValidationResult> ValidateModel(object model)
        {
            var results = new List<ValidationResult>();
            var context = new ValidationContext(model, null, null);
            Validator.TryValidateObject(model, context, results, validateAllProperties: true);
            return results;
        }

        [TestMethod]
        public void AdminAuthorize_BlocksAnonymousAndUnauthorizedUsers_AllowsValidAdmin()
        {
            var attribute = new TestableAdminAuthorizeAttribute();

            // 1. Chưa đăng nhập -> bị chặn
            var anonymousIdentity = new GenericIdentity(string.Empty);
            var anonymousPrincipal = new GenericPrincipal(anonymousIdentity, Array.Empty<string>());
            var anonymousContext = new FakeHttpContext(anonymousPrincipal, new FakeHttpSessionState());
            Assert.IsFalse(attribute.CheckAuthorize(anonymousContext));

            // 2. Đã xác thực nhưng tên rỗng và Session không có quyền Admin -> bị chặn
            var emptyNameIdentity = new GenericIdentity(string.Empty, "Forms");
            // Lưu ý: GenericIdentity(string.Empty) có IsAuthenticated == false; test trường hợp Session không có quyền
            var fakeSessionNoRole = new FakeHttpSessionState();
            fakeSessionNoRole["AdminRole"] = "Guest";
            var noRoleContext = new FakeHttpContext(new GenericPrincipal(emptyNameIdentity, Array.Empty<string>()), fakeSessionNoRole);
            Assert.IsFalse(attribute.CheckAuthorize(noRoleContext));

            // 3. Đã đăng nhập và Session có AdminRole == "Admin" -> cho phép
            var adminIdentity = new GenericIdentity("admin", "Forms");
            var adminPrincipal = new GenericPrincipal(adminIdentity, new[] { "Admin" });
            var adminSession = new FakeHttpSessionState();
            adminSession["AdminRole"] = "Admin";
            var adminContext = new FakeHttpContext(adminPrincipal, adminSession);
            Assert.IsTrue(attribute.CheckAuthorize(adminContext));
        }

        [TestMethod]
        public void AdminControllers_RequireAdminAuthorizeAttribute()
        {
            Assert.IsTrue(
                typeof(AdminPlacesController).IsDefined(typeof(AdminAuthorizeAttribute), inherit: true),
                "AdminPlacesController bắt buộc phải gắn [AdminAuthorize].");

            Assert.IsTrue(
                typeof(AdminCategoriesController).IsDefined(typeof(AdminAuthorizeAttribute), inherit: true),
                "AdminCategoriesController bắt buộc phải gắn [AdminAuthorize].");
        }

        [TestMethod]
        public void SensitivePostActions_RequireValidateAntiForgeryToken()
        {
            var postActions = new (Type ControllerType, string MethodName)[]
            {
                (typeof(AccountController), nameof(AccountController.Login)),
                (typeof(AccountController), nameof(AccountController.Logout)),
                (typeof(AdminPlacesController), nameof(AdminPlacesController.Create)),
                (typeof(AdminPlacesController), nameof(AdminPlacesController.Edit)),
                (typeof(AdminPlacesController), nameof(AdminPlacesController.DeleteConfirmed)),
                (typeof(AdminCategoriesController), nameof(AdminCategoriesController.Create)),
                (typeof(AdminCategoriesController), nameof(AdminCategoriesController.Edit)),
                (typeof(AdminCategoriesController), nameof(AdminCategoriesController.DeleteConfirmed))
            };

            foreach (var item in postActions)
            {
                MethodInfo postMethod = item.ControllerType
                    .GetMethods(BindingFlags.Instance | BindingFlags.Public)
                    .FirstOrDefault(m => m.Name == item.MethodName && m.IsDefined(typeof(HttpPostAttribute), inherit: true));

                Assert.IsNotNull(postMethod, $"Không tìm thấy action [HttpPost] {item.ControllerType.Name}.{item.MethodName}.");
                Assert.IsTrue(
                    postMethod.IsDefined(typeof(ValidateAntiForgeryTokenAttribute), inherit: true),
                    $"Action [HttpPost] {item.ControllerType.Name}.{item.MethodName} thiếu [ValidateAntiForgeryToken].");
            }
        }

        [TestMethod]
        public void ModelsValidation_RejectsInvalidInputAndAcceptsValidInput()
        {
            // 1. Place hợp lệ
            var validPlace = new Place
            {
                CategoryId = 1,
                PlaceName = "Tháp Bà Ponagar",
                Address = "Đường 2 Tháng 4, Nha Trang",
                Description = "Di tích lịch sử văn hóa Chăm Pa.",
                ImageUrl = "https://example.com/ponagar.jpg"
            };
            Assert.AreEqual(0, ValidateModel(validPlace).Count);

            // 2. Place thiếu tên, địa chỉ, mô tả và vượt độ dài
            var invalidPlace = new Place
            {
                CategoryId = 1,
                PlaceName = string.Empty,
                Address = null,
                Description = string.Empty,
                ImageUrl = new string('a', 501)
            };
            IList<ValidationResult> placeErrors = ValidateModel(invalidPlace);
            Assert.IsTrue(placeErrors.Count >= 4);

            // 3. Category hợp lệ và không hợp lệ
            Assert.AreEqual(0, ValidateModel(new Category { CategoryName = "Biển & Đảo", Description = "Mô tả" }).Count);
            Assert.IsTrue(ValidateModel(new Category { CategoryName = string.Empty }).Count > 0);
            Assert.IsTrue(ValidateModel(new Category { CategoryName = new string('x', 101) }).Count > 0);

            // 4. LoginViewModel hợp lệ và không hợp lệ
            Assert.AreEqual(0, ValidateModel(new LoginViewModel { Username = "admin", Password = "Admin@123" }).Count);
            Assert.IsTrue(ValidateModel(new LoginViewModel { Username = string.Empty, Password = string.Empty }).Count >= 2);
        }
    }
}
