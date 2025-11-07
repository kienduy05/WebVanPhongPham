using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebVanPhongPham.Models
{
    public partial class Product
    {
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm là bắt buộc.")]
        [StringLength(100, ErrorMessage = "Tên sản phẩm không được vượt quá 100 ký tự.")]
        [Display(Name = "Tên sản phẩm")]
        public string ProductName { get; set; } = null!;

        [Display(Name = "Hình ảnh")]
        [StringLength(255, ErrorMessage = "Đường dẫn hình ảnh không được vượt quá 255 ký tự.")]
        public string? ProductImage { get; set; }

        [Required(ErrorMessage = "Giá sản phẩm là bắt buộc.")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá sản phẩm phải lớn hơn hoặc bằng 0.")]
        [Display(Name = "Giá sản phẩm")]
        [DataType(DataType.Currency)]
        public decimal ProductPrice { get; set; }

        [Required(ErrorMessage = "Số lượng là bắt buộc.")]
        [Range(0, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn hoặc bằng 0.")]
        [Display(Name = "Số lượng tồn kho")]
        public int ProductQuantity { get; set; }

        [Display(Name = "Mô tả ngắn")]
        [StringLength(500, ErrorMessage = "Mô tả không được vượt quá 500 ký tự.")]
        public string? ProductDescription { get; set; }

        [Display(Name = "Thông tin chi tiết")]
        [StringLength(2000, ErrorMessage = "Thông tin chi tiết không được vượt quá 2000 ký tự.")]
        public string? ProductInformation { get; set; }

        [Display(Name = "Ngày thêm sản phẩm")]
        [DataType(DataType.Date)]
        public DateTime? ProductCreatedDate { get; set; }

        [Display(Name = "Trạng thái")]
        public bool? ProductIsActive { get; set; }

        [Display(Name = "Thương hiệu")]
        [StringLength(100, ErrorMessage = "Tên thương hiệu không được vượt quá 100 ký tự.")]

        public string? ProductBrand { get; set; }

        [Required(ErrorMessage = "Danh mục sản phẩm là bắt buộc.")]
        [Display(Name = "Danh mục")]
        public int CategoryId { get; set; }

        // --- Quan hệ ---
        [Display(Name = "Danh mục sản phẩm")]
        public virtual Category? Category { get; set; }

        [Display(Name = "Chi tiết đơn hàng")]
        public virtual ICollection<OrdersDetail> OrdersDetails { get; set; } = new List<OrdersDetail>();

        [Display(Name = "Khuyến mãi")]
        public virtual ICollection<ProductSale> ProductSales { get; set; } = new List<ProductSale>();
    }
}
