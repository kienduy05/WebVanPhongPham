using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebVanPhongPham.Models
{
    public partial class ProductSale
    {
        public int ProductSaleId { get; set; }

        [Required(ErrorMessage = "Sản phẩm không được để trống.")]
        [Display(Name = "Sản phẩm")]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Phần trăm giảm giá là bắt buộc.")]
        [Range(0, 100, ErrorMessage = "Phần trăm giảm giá phải nằm trong khoảng 0 - 100%.")]
        [Display(Name = "Giảm giá (%)")]
        public decimal? DiscountPercent { get; set; }
    
        public decimal? SalePrice { get; set; }

        [Required(ErrorMessage = "Giới hạn số lượng là bắt buộc.")]
        [Range(1, int.MaxValue, ErrorMessage = "Giới hạn số lượng phải lớn hơn 0.")]
        [Display(Name = "Giới hạn số lượng khuyến mãi")]
        public int? SaleQtyLimit { get; set; }

        
        public int? SaleQtySold { get; set; }

        [Required(ErrorMessage = "Trạng thái khuyến mãi là bắt buộc.")]
        [Display(Name = "Đang khuyến mãi")]
        public bool? IsSaled { get; set; }

        [StringLength(200, ErrorMessage = "Ghi chú không được vượt quá 200 ký tự.")]
        [Display(Name = "Ghi chú")]
        public string? Note { get; set; }

        // Liên kết khóa ngoại
        [Display(Name = "Sản phẩm")]
        public virtual Product? Product { get; set; }
    }
}
