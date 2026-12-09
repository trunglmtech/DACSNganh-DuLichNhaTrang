using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace NhaTrangTravel.Models
{
    /// <summary>
    /// Thực thể địa điểm du lịch Nha Trang (bảng Places).
    /// </summary>
    [Table("Places")]
    public class Place
    {
        [Key]
        public int PlaceId { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn danh mục.")]
        [Display(Name = "Danh mục")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên địa điểm.")]
        [StringLength(150, ErrorMessage = "Tên địa điểm tối đa 150 ký tự.")]
        [Display(Name = "Tên địa điểm")]
        public string PlaceName { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập địa chỉ.")]
        [StringLength(250, ErrorMessage = "Địa chỉ tối đa 250 ký tự.")]
        [Display(Name = "Địa chỉ")]
        public string Address { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mô tả địa điểm.")]
        [Display(Name = "Mô tả chi tiết")]
        public string Description { get; set; }

        [StringLength(500, ErrorMessage = "Đường dẫn ảnh tối đa 500 ký tự.")]
        [Display(Name = "Hình ảnh")]
        public string ImageUrl { get; set; }

        [Display(Name = "Ngày tạo")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey(nameof(CategoryId))]
        public virtual Category Category { get; set; }
    }
}
