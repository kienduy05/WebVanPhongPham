using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebVanPhongPham.Models
{
    public partial class Customer
    {
        public int CustomerId { get; set; }

        [Required(ErrorMessage = "Không được để trống họ và tên")]
        [StringLength(100, ErrorMessage = "Họ và tên không được vượt quá 100 ký tự")]
        [Display(Name = "Họ và tên")]
        public string CustomerName { get; set; } = null!;

        [Required(ErrorMessage = "Không được để trống số điện thoại")]
        [RegularExpression(@"^(0[0-9]{9})$", ErrorMessage = "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0")]
        [Display(Name = "Số điện thoại")]
        public string? CustomerPhone { get; set; }

        [Required(ErrorMessage = "Không được để trống địa chỉ")]
        [StringLength(200, ErrorMessage = "Địa chỉ không được vượt quá 200 ký tự")]
        [Display(Name = "Địa chỉ")]
        public string? CustomerAddress { get; set; }

        [Required(ErrorMessage = "Không được để trống email")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ (vd: ten@gmail.com)")]
        [StringLength(100, ErrorMessage = "Email không được vượt quá 100 ký tự")]
        [Display(Name = "Email")]
        public string? CustomerEmail { get; set; }

        public virtual ICollection<Account> Accounts { get; set; } = new List<Account>();
        public virtual ICollection<LeaveMessage> LeaveMessages { get; set; } = new List<LeaveMessage>();
        public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}
