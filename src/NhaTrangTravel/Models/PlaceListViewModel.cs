using System.Collections.Generic;

namespace NhaTrangTravel.Models
{
    /// <summary>
    /// ViewModel phục vụ trang danh sách, lọc theo danh mục, tìm kiếm và phân trang địa điểm.
    /// </summary>
    public class PlaceListViewModel
    {
        public IList<Place> Places { get; set; } = new List<Place>();
        public IList<Category> Categories { get; set; } = new List<Category>();
        public int? SelectedCategoryId { get; set; }
        public string Keyword { get; set; }
        public string SortBy { get; set; } = "newest";
        public int TotalCount { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int TotalPages { get; set; } = 1;
        public int PageSize { get; set; } = 6;
    }
}
