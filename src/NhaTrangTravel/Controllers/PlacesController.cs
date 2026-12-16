using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using NhaTrangTravel.Algorithms;
using NhaTrangTravel.Data;
using NhaTrangTravel.Models;

namespace NhaTrangTravel.Controllers
{
    /// <summary>
    /// Controller cho Du khách: xem danh sách, lọc theo danh mục, tìm kiếm từ khóa và xem chi tiết địa điểm.
    /// </summary>
    public class PlacesController : Controller
    {
        private const int DefaultPageSize = 6;
        private readonly NhaTrangTravelDbContext _db = new NhaTrangTravelDbContext();

        // GET: /Places
        public ActionResult Index(string keyword, int? categoryId, string sortBy = "newest", int page = 1)
        {
            List<Category> categories = _db.Categories
                .OrderBy(c => c.CategoryName)
                .ToList();

            IQueryable<Place> query = _db.Places.Include(p => p.Category);

            // Lọc theo danh mục tại SQL Server (tận dụng Non-Clustered Index IX_Places_CategoryId)
            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            List<Place> places = query.ToList();

            // 1. Tìm kiếm tuyến tính theo từ khóa bằng thuật toán tự cài (O(n))
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                places = PlaceAlgorithms.LinearSearchByKeyword(places, keyword);
            }

            // 2. Sắp xếp danh sách bằng thuật toán MergeSort tự cài (O(n log n))
            string normalizedSort = string.IsNullOrWhiteSpace(sortBy) ? "newest" : sortBy.Trim().ToLowerInvariant();
            Comparison<Place> comparison;
            switch (normalizedSort)
            {
                case "name_asc":
                    comparison = (a, b) => string.Compare(a.PlaceName, b.PlaceName, StringComparison.CurrentCultureIgnoreCase);
                    break;
                case "name_desc":
                    comparison = (a, b) => string.Compare(b.PlaceName, a.PlaceName, StringComparison.CurrentCultureIgnoreCase);
                    break;
                default:
                    normalizedSort = "newest";
                    comparison = (a, b) => b.CreatedAt.CompareTo(a.CreatedAt);
                    break;
            }

            List<Place> sortedPlaces = PlaceAlgorithms.MergeSort(places, comparison);

            // 3. Phân trang sạch sẽ trên kết quả đã sắp xếp
            int totalCount = sortedPlaces.Count;
            int totalPages = totalCount == 0 ? 1 : (int)Math.Ceiling((double)totalCount / DefaultPageSize);
            int currentPage = page < 1 ? 1 : (page > totalPages ? totalPages : page);

            List<Place> pagedPlaces = sortedPlaces
                .Skip((currentPage - 1) * DefaultPageSize)
                .Take(DefaultPageSize)
                .ToList();

            var viewModel = new PlaceListViewModel
            {
                Places = pagedPlaces,
                Categories = categories,
                SelectedCategoryId = categoryId,
                Keyword = keyword,
                SortBy = normalizedSort,
                TotalCount = totalCount,
                CurrentPage = currentPage,
                TotalPages = totalPages,
                PageSize = DefaultPageSize
            };

            return View(viewModel);
        }

        // GET: /Places/Details/5
        public ActionResult Details(int? id)
        {
            if (!id.HasValue || id.Value <= 0)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            // Lấy danh sách đã sắp xếp tăng dần theo PlaceId để tra cứu bằng BinarySearch (O(log n))
            List<Place> sortedPlaces = _db.Places
                .Include(p => p.Category)
                .OrderBy(p => p.PlaceId)
                .ToList();

            Place place = PlaceAlgorithms.BinarySearchById(sortedPlaces, id.Value);
            if (place == null)
            {
                return HttpNotFound();
            }

            List<Place> relatedPlaces = _db.Places
                .Include(p => p.Category)
                .Where(p => p.CategoryId == place.CategoryId && p.PlaceId != place.PlaceId)
                .OrderByDescending(p => p.CreatedAt)
                .Take(3)
                .ToList();

            string appRootPath = Server != null ? Server.MapPath("~") : AppDomain.CurrentDomain.BaseDirectory;
            PlaceDetailViewModel viewModel = PlaceDetailViewModel.Build(place, relatedPlaces, appRootPath);
            return View(viewModel);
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
