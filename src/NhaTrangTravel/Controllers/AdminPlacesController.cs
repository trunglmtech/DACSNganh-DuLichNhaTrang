using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using NhaTrangTravel.Algorithms;
using NhaTrangTravel.Data;
using NhaTrangTravel.Models;
using NhaTrangTravel.Security;

namespace NhaTrangTravel.Controllers
{
    /// <summary>
    /// Controller quản trị Địa điểm du lịch (yêu cầu quyền Admin).
    /// </summary>
    [AdminAuthorize]
    public class AdminPlacesController : Controller
    {
        private readonly NhaTrangTravelDbContext _db = new NhaTrangTravelDbContext();

        // GET: /Admin/Places
        public ActionResult Index()
        {
            List<Place> places = _db.Places
                .Include(p => p.Category)
                .ToList();

            List<Place> sortedPlaces = PlaceAlgorithms.MergeSort(
                places,
                (a, b) => b.CreatedAt.CompareTo(a.CreatedAt));

            return View(sortedPlaces);
        }

        // GET: /Admin/Places/Create
        public ActionResult Create()
        {
            PopulateCategoriesDropDown();
            return View(new Place());
        }

        // POST: /Admin/Places/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "CategoryId,PlaceName,Address,Description,ImageUrl")] Place model)
        {
            ValidatePlaceInput(model);

            if (!ModelState.IsValid)
            {
                PopulateCategoriesDropDown(model.CategoryId);
                return View(model);
            }

            var newPlace = new Place
            {
                CategoryId = model.CategoryId,
                PlaceName = model.PlaceName.Trim(),
                Address = model.Address.Trim(),
                Description = model.Description.Trim(),
                ImageUrl = string.IsNullOrWhiteSpace(model.ImageUrl) ? null : model.ImageUrl.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            using (var tx = _db.Database.BeginTransaction())
            {
                _db.Places.Add(newPlace);
                _db.SaveChanges();
                tx.Commit();
            }

            TempData["SuccessMessage"] = $"Đã thêm địa điểm \"{newPlace.PlaceName}\" thành công.";
            return RedirectToAction("Index");
        }

        // GET: /Admin/Places/Edit/5
        public ActionResult Edit(int? id)
        {
            if (!id.HasValue || id.Value <= 0)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Place place = _db.Places.Find(id.Value);
            if (place == null)
            {
                return HttpNotFound();
            }

            PopulateCategoriesDropDown(place.CategoryId);
            return View(place);
        }

        // POST: /Admin/Places/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, [Bind(Include = "CategoryId,PlaceName,Address,Description,ImageUrl")] Place model)
        {
            Place existing = _db.Places.Find(id);
            if (existing == null)
            {
                return HttpNotFound();
            }

            ValidatePlaceInput(model);

            if (!ModelState.IsValid)
            {
                model.PlaceId = existing.PlaceId;
                model.CreatedAt = existing.CreatedAt;
                PopulateCategoriesDropDown(model.CategoryId);
                return View(model);
            }

            using (var tx = _db.Database.BeginTransaction())
            {
                existing.CategoryId = model.CategoryId;
                existing.PlaceName = model.PlaceName.Trim();
                existing.Address = model.Address.Trim();
                existing.Description = model.Description.Trim();
                existing.ImageUrl = string.IsNullOrWhiteSpace(model.ImageUrl) ? null : model.ImageUrl.Trim();

                _db.SaveChanges();
                tx.Commit();
            }

            TempData["SuccessMessage"] = $"Đã cập nhật địa điểm \"{existing.PlaceName}\" thành công.";
            return RedirectToAction("Index");
        }

        // GET: /Admin/Places/Delete/5
        public ActionResult Delete(int? id)
        {
            if (!id.HasValue || id.Value <= 0)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Place place = _db.Places
                .Include(p => p.Category)
                .FirstOrDefault(p => p.PlaceId == id.Value);

            if (place == null)
            {
                return HttpNotFound();
            }

            return View(place);
        }

        // POST: /Admin/Places/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Place existing = _db.Places.Find(id);
            if (existing == null)
            {
                return HttpNotFound();
            }

            string deletedName = existing.PlaceName;
            using (var tx = _db.Database.BeginTransaction())
            {
                _db.Places.Remove(existing);
                _db.SaveChanges();
                tx.Commit();
            }

            TempData["SuccessMessage"] = $"Đã xóa địa điểm \"{deletedName}\" thành công.";
            return RedirectToAction("Index");
        }

        private void PopulateCategoriesDropDown(int? selectedId = null)
        {
            List<Category> categories = _db.Categories
                .OrderBy(c => c.CategoryName)
                .ToList();

            ViewBag.CategoryId = new SelectList(categories, "CategoryId", "CategoryName", selectedId);
        }

        private void ValidatePlaceInput(Place model)
        {
            if (model == null)
            {
                ModelState.AddModelError(string.Empty, "Dữ liệu địa điểm không hợp lệ.");
                return;
            }

            // Bảo vệ ràng buộc khóa ngoại FK_Places_Categories
            if (!_db.Categories.Any(c => c.CategoryId == model.CategoryId))
            {
                ModelState.AddModelError("CategoryId", "Danh mục được chọn không tồn tại.");
            }

            // Kiểm tra URL ảnh an toàn (chống javascript: XSS)
            if (!IsSafeImageUrl(model.ImageUrl))
            {
                ModelState.AddModelError("ImageUrl", "Đường dẫn hình ảnh phải bắt đầu bằng http://, https:// hoặc /.");
            }
        }

        private static bool IsSafeImageUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                return true;
            }

            string trimmed = url.Trim();
            if (trimmed.StartsWith("/", StringComparison.Ordinal) && !trimmed.StartsWith("//", StringComparison.Ordinal))
            {
                return true;
            }

            Uri uri;
            if (Uri.TryCreate(trimmed, UriKind.Absolute, out uri))
            {
                return uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps;
            }

            return false;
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
