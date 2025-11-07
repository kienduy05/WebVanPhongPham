using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; // neu can Include
using WebVanPhongPham.Data;
using WebVanPhongPham.Models;
using WebVanPhongPham.Models.ViewModels;

namespace WebVanPhongPham.Controllers
{
    public class AccessController : Controller
    {
        BtlwebContext db = new BtlwebContext();

        [HttpGet]
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("Username") == null)
                return View();

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public IActionResult Login(Account acc)
        {
            if (HttpContext.Session.GetString("Username") != null)
                return RedirectToAction("Index", "Home");
            // Tim tai khoan
            var user = db.Accounts
                           // de lay ten khach
                         .SingleOrDefault(a => a.Username == acc.Username
                                            && a.Password == acc.Password);

            if (user == null)
            {
                TempData["Error"] = "Sai tài khoản hoặc mật khẩu";
                return View();
            }

            // Set session
            HttpContext.Session.SetString("Username", user.Username);
            HttpContext.Session.SetString("IsAdmin", user.IsAdmin ? "1" : "0");
            if (user.CustomerId != null)
                HttpContext.Session.SetInt32("CustomerID", user.CustomerId.Value);

            // Phan nhanh
            if (user.IsAdmin)
                return RedirectToAction("Index", "HomeAdmin", new { area = "Admin" });

            return RedirectToAction("Index", "Home");
        }

        // (Khuyen nghi) Logout
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }



        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]    
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // 1️⃣ Kiểm tra trùng Username
            var existingUser = await db.Accounts.FirstOrDefaultAsync(a => a.Username == model.Username);
            if (existingUser != null)
            {
                TempData["Error"] = "Tên tài khoản đã tồn tại!";
                return View(model);
            }

            // 2️⃣ Kiểm tra trùng số điện thoại
            var existingPhone = await db.Customers.FirstOrDefaultAsync(c => c.CustomerPhone == model.CustomerPhone);
            if (existingPhone != null)
            {
                TempData["Error"] = "Số điện thoại này đã được sử dụng!";
                return View(model);
            }
            var existingEmail = await db.Customers.FirstOrDefaultAsync(c => c.CustomerEmail == model.CustomerEmail);
            if (existingEmail != null)
            {
                TempData["Error"] = "Email này đã được sử dụng!";
                return View(model);
            }

            // 3️⃣ Tạo Customer
            var customer = new Customer
            {
                CustomerName = model.CustomerName,
                CustomerPhone = model.CustomerPhone,
                CustomerAddress = model.CustomerAddress,
                CustomerEmail = model.CustomerEmail
            };
            db.Customers.Add(customer);
            await db.SaveChangesAsync();

            // 4️⃣ Tạo Account
            var account = new Account
            {
                Username = model.Username,
                Password = model.Password,
                CustomerId = customer.CustomerId,
                IsAdmin = false
            };
            db.Accounts.Add(account);
            await db.SaveChangesAsync();

            // 5️⃣ Gán session
            HttpContext.Session.SetString("Username", account.Username);
            HttpContext.Session.SetString("IsAdmin", "0");
            HttpContext.Session.SetInt32("CustomerID", customer.CustomerId);

            TempData["Success"] = "Đăng ký thành công!";
            return RedirectToAction("Index", "Home");
        }


    }
}
