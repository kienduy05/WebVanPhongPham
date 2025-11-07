using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebVanPhongPham.Models
{
    public partial class Account
    {
        [Key]
        [Required(ErrorMessage = "Không được để trống tên đăng nhập")]
        [StringLength(50, MinimumLength = 4, ErrorMessage = "Tên đăng nhập phải từ 4 đến 50 ký tự")]
        [Display(Name = "Tên đăng nhập")]
        public string Username { get; set; } = null!;

        [Required(ErrorMessage = "Không được để trống mật khẩu")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Mật khẩu phải từ 6 đến 100 ký tự")]
        [DataType(DataType.Password)]
        [Display(Name = "Mật khẩu")]
        public string Password { get; set; } = null!;

        [Display(Name = "Khách hàng")]
        public int? CustomerId { get; set; }

        [Display(Name = "Là quản trị viên")]
        public bool IsAdmin { get; set; }

        public virtual Customer? Customer { get; set; }
    }
}
