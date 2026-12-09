using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using NhaTrangTravel.Algorithms;
using NhaTrangTravel.Data;
using NhaTrangTravel.Models;

namespace NhaTrangTravel.Controllers
{
    public class HomeController : Controller
    {
        private readonly NhaTrangTravelDbContext _db = new NhaTrangTravelDbContext();

        public ActionResult Index()
        {
            List<Category> categories = _db.Categories
                .OrderBy(c => c.CategoryName)
                .ToList();

            List<Place> places = _db.Places
                .Include(p => p.Category)
                .ToList();

            // Sắp xếp danh sách địa điểm theo ngày tạo mới nhất bằng MergeSort tự cài đặt
            List<Place> sortedPlaces = PlaceAlgorithms.MergeSort(
                places,
                (a, b) => b.CreatedAt.CompareTo(a.CreatedAt));

            ViewBag.Categories = categories;
            return View(sortedPlaces);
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
