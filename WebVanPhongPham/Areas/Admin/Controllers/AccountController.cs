using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Linq;
using System.Threading.Tasks;
using WebVanPhongPham.Data;
using WebVanPhongPham.Models;
using WebVanPhongPham.Models.Authentication;
using X.PagedList;
using X.PagedList.Extensions;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace WebVanPhongPham.Areas.Admin.Controllers
{
    [Area("Admin")]
    
    [Authentication]
    public class AccountController : Controller
    {
        private readonly BtlwebContext _context;

        public AccountController(BtlwebContext context)
        {
            _context = context;
        }
       
        // GET: Admin/Account
        public async Task<IActionResult> Index(int? page)
        {
            int pageSize = 8;
            int pageNumber = page == null || page < 0 ? 1 : page.Value;
            var lstAccount = _context.Accounts
                .AsNoTracking()
                .Include(a => a.Customer)
                .OrderBy(x => x.Username);
            
            var pagedList = lstAccount.ToPagedList(pageNumber, pageSize);
            // ✅ Nếu là Ajax request, chỉ trả về phần bảng (Partial)
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("_AccountTablePartialFull", pagedList);
            }
            
            return View(pagedList);
        }

        [HttpGet]
        public async Task<IActionResult> Filter(int? mid, int? page)
        {
            int pageSize = 8;
            int pageNumber = page == null || page < 1 ? 1 : page.Value;
            IQueryable<Account> query = _context.Accounts
                .Include(a => a.Customer)
                .AsNoTracking();
            if (mid == 1)
                query = query.Where(x => x.IsAdmin == true);
            else if (mid == 0)
                query = query.Where(x => x.IsAdmin == false);

            var result = query.OrderBy(x => x.Username).ToPagedList(pageNumber, pageSize);
            // lưu filter hiện tại để pager dùng
            ViewBag.CurrentFilter = mid;

            return PartialView("_AccountTablePartialFull", result);
        }
       

        // GET: Admin/Account/Details/5
        public async Task<IActionResult> Details(string id)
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

        public async Task<IActionResult> ChiTiet(int id)
        {
            // Lấy tài khoản gắn với CustomerId
            var account = await _context.Accounts
                .Include(a => a.Customer)
                .FirstOrDefaultAsync(a => a.CustomerId == id);

            if (account == null)
            {
                ViewBag.Message = "❌ Khách hàng này chưa có tài khoản trong hệ thống.";
                return View("ChiTiet"); // vẫn trả về view rỗng, chỉ có thông báo
            }

            return View(account);
        }


        // GET: Admin/Account/Create
        public IActionResult Create()
        {
            // ✅ Lấy danh sách ID khách hàng đã có tài khoản
            var customerHasAccount = _context.Accounts
                .Where(a => a.CustomerId != null)
                .Select(a => a.CustomerId)
                .ToList();

            // ✅ Lấy danh sách khách hàng chưa có tài khoản
            var customersWithoutAccount = _context.Customers
                .Where(c => !customerHasAccount.Contains(c.CustomerId))
                .ToList();

            // ✅ Truyền danh sách này qua ViewData
            ViewData["CustomerId"] = new SelectList(customersWithoutAccount, "CustomerId", "CustomerName");

            return View();
        }

        // POST: Admin/Account/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Username,Password,CustomerId,IsAdmin")] Account account)
        {
            // ✅ Nếu là tài khoản admin thì không gắn với khách hàng
            if (account.IsAdmin)
            {
                account.CustomerId = null;
            }

            // ✅ Kiểm tra trùng Username
            var existingUser = await _context.Accounts
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Username == account.Username);

            if (existingUser != null)
            {
                TempData["Error"] = "❌ Tên tài khoản đã tồn tại! Vui lòng chọn tên khác.";
            }
            else if (ModelState.IsValid)
            {
                _context.Add(account);
                await _context.SaveChangesAsync();
                TempData["Success"] = "✅ Thêm tài khoản mới thành công!";
                return RedirectToAction(nameof(Index));
            }

            // ✅ Lấy danh sách ID khách hàng đã có tài khoản
            var customerHasAccount = _context.Accounts
                .Where(a => a.CustomerId != null)
                .Select(a => a.CustomerId)
                .ToList();

            // ✅ Lấy danh sách khách hàng chưa có tài khoản
            var customersWithoutAccount = _context.Customers
                .Where(c => !customerHasAccount.Contains(c.CustomerId))
                .ToList();

            // ✅ Truyền danh sách khách hàng hợp lệ qua ViewData
            ViewData["CustomerId"] = new SelectList(customersWithoutAccount, "CustomerId", "CustomerName");

            return View(account);
        }



        // GET: Admin/Account/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var account = await _context.Accounts.FindAsync(id);
            if (account == null)
            {
                return NotFound();
            }
            // ✅ Lấy danh sách ID khách hàng đã có tài khoản
            var customerHasAccount = _context.Accounts
                .Where(a => a.CustomerId != null)
                .Select(a => a.CustomerId)
                .ToList();

            // ✅ Lấy danh sách khách hàng chưa có tài khoản
            var customersWithoutAccount = _context.Customers
                .Where(c => !customerHasAccount.Contains(c.CustomerId))
                .ToList();

            // ✅ Truyền danh sách này qua ViewData
            ViewData["CustomerId"] = new SelectList(customersWithoutAccount, "CustomerId", "CustomerName"); return View(account);
        }

        // POST: Admin/Account/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("Username,Password,CustomerId,IsAdmin")] Account account)
        {
            if (id != account.Username)
            {
                return NotFound();
            }

            if (account.IsAdmin)
            {
                account.CustomerId = null;
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(account);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AccountExists(account.Username))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            // ✅ Lấy danh sách ID khách hàng đã có tài khoản
            var customerHasAccount = _context.Accounts
                .Where(a => a.CustomerId != null)
                .Select(a => a.CustomerId)
                .ToList();

            // ✅ Lấy danh sách khách hàng chưa có tài khoản
            var customersWithoutAccount = _context.Customers
                .Where(c => !customerHasAccount.Contains(c.CustomerId))
                .ToList();

            // ✅ Truyền danh sách này qua ViewData
            ViewData["CustomerId"] = new SelectList(customersWithoutAccount, "CustomerId", "CustomerName"); return View(account);
        }

        // GET: Admin/Account/Delete/5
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

        // POST: Admin/Account/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var account = await _context.Accounts.FindAsync(id);

            if (account == null)
            {
                TempData["Error"] = "❌ Không tìm thấy tài khoản cần xóa.";
                return RedirectToAction(nameof(Index));
            }

            // ✅ Nếu đây là admin cuối cùng → không cho xóa
            if (account.IsAdmin && _context.Accounts.Count(a => a.IsAdmin) == 1)
            {
                TempData["Error"] = "❌ Không thể xóa tài khoản này vì hệ thống cần ít nhất một quản trị viên.";
                return RedirectToAction(nameof(Index));
            }

            // ✅ Nếu hợp lệ thì cho phép xóa
            _context.Accounts.Remove(account);
            await _context.SaveChangesAsync();

            TempData["Success"] = "✅ Xóa tài khoản thành công!";
            return RedirectToAction(nameof(Index));
        }


        private bool AccountExists(string id)
        {
            return _context.Accounts.Any(e => e.Username == id);
        }

        public IActionResult Reset(string id)
        {
            var account = _context.Accounts.Find(id);

            if (account == null)
            {
                TempData["Error"] = "❌ Không tìm thấy tài khoản cần đặt lại mật khẩu.";
                return RedirectToAction(nameof(Index));
            }

            account.Password = "123456";
            _context.Update(account);
            _context.SaveChanges();

            TempData["Success"] = $"✅ Đã đặt lại mật khẩu cho tài khoản {account.Username} về '123456'.";
            return RedirectToAction(nameof(Index));
        }
    }
}

