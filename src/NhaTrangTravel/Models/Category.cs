using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NhaTrangTravel.Models
{
    /// <summary>
    /// Thực thể danh mục địa điểm du lịch (bảng Categories).
    /// </summary>
    [Table("Categories")]
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên danh mục.")]
        [StringLength(100, ErrorMessage = "Tên danh mục tối đa 100 ký tự.")]
        [Display(Name = "Tên danh mục")]
        public string CategoryName { get; set; }

        [StringLength(500, ErrorMessage = "Mô tả danh mục tối đa 500 ký tự.")]
        [Display(Name = "Mô tả")]
        public string Description { get; set; }

        public virtual ICollection<Place> Places { get; set; } = new List<Place>();
    }
}
