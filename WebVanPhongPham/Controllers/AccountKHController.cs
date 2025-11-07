using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebVanPhongPham.Data;
using WebVanPhongPham.Models;
using WebVanPhongPham.Models.Authentication;

namespace WebVanPhongPham.Controllers
{
    public class AccountKHController : Controller
    {
        private readonly BtlwebContext _context;

        public AccountKHController(BtlwebContext context)
        {
            _context = context;
        }

        // GET: AccountKH
        public async Task<IActionResult> Index()
        {
            var btlwebContext = _context.Accounts.Include(a => a.Customer);
            return View(await btlwebContext.ToListAsync());
        }
        [Authentication]
        // GET: AccountKH/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            var sessionId = HttpContext.Session.GetInt32("CustomerID");
            if (sessionId == null)
            {
                return RedirectToAction("Login", "Access");
            }

            if (id == null)
            {
                return NotFound();
            }
            // ❗ Kiểm tra ID của Session và ID trong URL
            if (id != sessionId)
            {
                return RedirectToAction("AccessDenied", "Home");
            }

            var account = await _context.Accounts
                .Include(a => a.Customer)
                .FirstOrDefaultAsync(m => m.CustomerId == id);
            if (account == null)
            {
                return NotFound();
            }

            return View(account);
        }

        // GET: AccountKH/Create
        public IActionResult Create()
        {
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId");
            return View();
        }

        // POST: AccountKH/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Username,Password,CustomerId,IsAdmin")] Account account)
        {
            if (ModelState.IsValid)
            {
                _context.Add(account);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId", account.CustomerId);
            return View(account);
        }

        // GET: AccountKH/Edit/5
        [Authentication]
        public async Task<IActionResult> Edit(string id)
        {
            var sessionUsername = HttpContext.Session.GetString("Username");
            if (sessionUsername == null)
            {
                // Nếu chưa đăng nhập thì chuyển về trang đăng nhập
                return RedirectToAction("Login", "Access");
            }

            if (id == null)
            {
                return NotFound();
            }

            // ❗ Nếu ID trong URL khác ID đăng nhập => chặn truy cập
            if (id != sessionUsername)
            {
                return RedirectToAction("AccessDenied", "Home");
            }
            if (id == null)
            {
                return NotFound();
            }

            var account = await _context.Accounts.FindAsync(id);
            if (account == null)
            {
                return NotFound();
            }
            return View(account);
        }
        // POST: AccountKH/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authentication]
        public async Task<IActionResult> Edit(string id, string oldPassword, string newPassword, string confirmPassword)
        {
            var sessionUsername = HttpContext.Session.GetString("Username");
            if (sessionUsername == null)
            {
                return RedirectToAction("Login", "Access");
            }

            // Chặn sửa tài khoản khác
            if (id != sessionUsername)
            {
                return RedirectToAction("AccessDenied", "Home");
            }

            // Lấy account hiện tại từ DB
            var account = await _context.Accounts.FindAsync(id);
            if (account == null)
            {
                return NotFound();
            }

            // Kiểm tra mật khẩu cũ
            if (account.Password != oldPassword)
            {
                ViewBag.Error = "Mật khẩu cũ không đúng!";
                return View(account);
            }

            // Kiểm tra mật khẩu mới khớp xác nhận chưa
            if (newPassword != confirmPassword)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp!";
                return View(account);
            }

            // Cập nhật mật khẩu mới
            account.Password = newPassword;

            try
            {
                _context.Update(account);
                await _context.SaveChangesAsync();
                ViewBag.Success = "Đổi mật khẩu thành công!";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Accounts.Any(a => a.Username == id))
                    return NotFound();
                else throw;
            }

            return View(account);
        }


        // GET: AccountKH/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var account = await _context.Accounts
                .Include(a => a.Customer)
                .FirstOrDefaultAsync(m => m.Username == id);
            if (account == null)
            {
                return NotFound();
            }

            return View(account);
        }

        // POST: AccountKH/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var account = await _context.Accounts.FindAsync(id);
            if (account != null)
            {
                _context.Accounts.Remove(account);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AccountExists(string id)
        {
            return _context.Accounts.Any(e => e.Username == id);
        }
    }
}
