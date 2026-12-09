using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using NhaTrangTravel.Data;
using NhaTrangTravel.Models;
using NhaTrangTravel.Security;

namespace NhaTrangTravel.Controllers
{
    /// <summary>
    /// Controller quản trị Danh mục địa điểm (yêu cầu quyền Admin).
    /// </summary>
    [AdminAuthorize]
    public class AdminCategoriesController : Controller
    {
        private readonly NhaTrangTravelDbContext _db = new NhaTrangTravelDbContext();

        // GET: /Admin/Categories
        public ActionResult Index()
        {
            List<Category> categories = _db.Categories
                .Include(c => c.Places)
                .OrderBy(c => c.CategoryName)
                .ToList();

            return View(categories);
        }

        // GET: /Admin/Categories/Create
        public ActionResult Create()
        {
            return View(new Category());
        }

        // POST: /Admin/Categories/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "CategoryName,Description")] Category model)
        {
            string normalizedName = model.CategoryName == null ? string.Empty : model.CategoryName.Trim();

            // Bảo vệ ràng buộc duy nhất UQ_Categories_Name
            if (!string.IsNullOrEmpty(normalizedName) &&
                _db.Categories.Any(c => c.CategoryName == normalizedName))
            {
                ModelState.AddModelError("CategoryName", "Tên danh mục này đã tồn tại.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var newCategory = new Category
            {
                CategoryName = normalizedName,
                Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim()
            };

            using (var tx = _db.Database.BeginTransaction())
            {
                _db.Categories.Add(newCategory);
                _db.SaveChanges();
                tx.Commit();
            }

            TempData["SuccessMessage"] = $"Đã thêm danh mục \"{newCategory.CategoryName}\" thành công.";
            return RedirectToAction("Index");
        }

        // GET: /Admin/Categories/Edit/5
        public ActionResult Edit(int? id)
        {
            if (!id.HasValue || id.Value <= 0)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Category category = _db.Categories.Find(id.Value);
            if (category == null)
            {
                return HttpNotFound();
            }

            return View(category);
        }

        // POST: /Admin/Categories/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, [Bind(Include = "CategoryName,Description")] Category model)
        {
            Category existing = _db.Categories.Find(id);
            if (existing == null)
            {
                return HttpNotFound();
            }

            string normalizedName = model.CategoryName == null ? string.Empty : model.CategoryName.Trim();

            // Bảo vệ ràng buộc duy nhất UQ_Categories_Name khi cập nhật
            if (!string.IsNullOrEmpty(normalizedName) &&
                _db.Categories.Any(c => c.CategoryName == normalizedName && c.CategoryId != id))
            {
                ModelState.AddModelError("CategoryName", "Tên danh mục này đã tồn tại.");
            }

            if (!ModelState.IsValid)
            {
                model.CategoryId = existing.CategoryId;
                return View(model);
            }

            using (var tx = _db.Database.BeginTransaction())
            {
                existing.CategoryName = normalizedName;
                existing.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
                _db.SaveChanges();
                tx.Commit();
            }

            TempData["SuccessMessage"] = $"Đã cập nhật danh mục \"{existing.CategoryName}\" thành công.";
            return RedirectToAction("Index");
        }

        // GET: /Admin/Categories/Delete/5
        public ActionResult Delete(int? id)
        {
            if (!id.HasValue || id.Value <= 0)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Category category = _db.Categories
                .Include(c => c.Places)
                .FirstOrDefault(c => c.CategoryId == id.Value);

            if (category == null)
            {
                return HttpNotFound();
            }

            return View(category);
        }

        // POST: /Admin/Categories/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Category existing = _db.Categories.Find(id);
            if (existing == null)
            {
                return HttpNotFound();
            }

            // Bảo vệ khóa ngoại FK_Places_Categories (ON DELETE NO_ACTION)
            int linkedPlacesCount = _db.Places.Count(p => p.CategoryId == id);
            if (linkedPlacesCount > 0)
            {
                TempData["ErrorMessage"] = $"Không thể xóa danh mục \"{existing.CategoryName}\" vì đang có {linkedPlacesCount} địa điểm thuộc danh mục này.";
                return RedirectToAction("Index");
            }

            string deletedName = existing.CategoryName;
            using (var tx = _db.Database.BeginTransaction())
            {
                _db.Categories.Remove(existing);
                _db.SaveChanges();
                tx.Commit();
            }

            TempData["SuccessMessage"] = $"Đã xóa danh mục \"{deletedName}\" thành công.";
            return RedirectToAction("Index");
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
