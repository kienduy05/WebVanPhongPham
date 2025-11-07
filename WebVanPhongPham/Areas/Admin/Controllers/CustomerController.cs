using Azure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebVanPhongPham.Data;
using WebVanPhongPham.Models;
using WebVanPhongPham.Models.Authentication;
using X.PagedList;
using X.PagedList.Extensions;

namespace WebVanPhongPham.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authentication]
    public class CustomerController : Controller
    {
        private readonly BtlwebContext _context;

        public CustomerController(BtlwebContext context)
        {
            _context = context;
        }

        // GET: Admin/Customer
        
        public async Task<IActionResult> Index(int? page)
        {
            int pageSize = 14;
            int pageNumber = page == null || page < 0 ? 1 : page.Value;
            var lstcus = _context.Customers.AsNoTracking().OrderBy(x => x.CustomerName);
            PagedList<Customer> lst = new PagedList<Customer>(lstcus, pageNumber, pageSize);
            return View(lst);
        }

        [HttpGet]
        public IActionResult Search(string keyword, string filterType, int? page)
        {
            int pageSize = 14;
            int pageNumber = page == null || page < 1 ? 1 : page.Value;

            IQueryable<Customer> query = _context.Customers.AsNoTracking();

            if (!string.IsNullOrEmpty(keyword))
            {
                keyword = keyword.ToLower();

                if (filterType == "name")
                {
                    query = query.Where(c => c.CustomerName.ToLower().Contains(keyword));
                }
                else if (filterType == "email")
                {
                    query = query.Where(c => c.CustomerEmail.ToLower().Contains(keyword));
                }
                else if (filterType == "phone")
                {
                    query = query.Where(c => c.CustomerPhone.ToLower().Contains(keyword));
                }
            }

            var result = query.OrderBy(c => c.CustomerName).ToPagedList(pageNumber, pageSize);
            return PartialView("_CustomerTablePartial", result);
        }


        // GET: Admin/Customer/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _context.Customers
                .FirstOrDefaultAsync(m => m.CustomerId == id);
            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }
        // GET: Admin/Customer/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Admin/Customer/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CustomerId,CustomerName,CustomerPhone,CustomerAddress,CustomerEmail")] Customer customer)
        {
            if (!ModelState.IsValid)
            {
                return View(customer);
            }

            // ✅ Kiểm tra trùng Email
            var existingEmail = await _context.Customers
                .FirstOrDefaultAsync(c => c.CustomerEmail == customer.CustomerEmail);

            if (existingEmail != null)
            {
                TempData["Error"] = "❌ Email này đã được sử dụng bởi khách hàng khác!";
                return View(customer);
            }

            // ✅ Kiểm tra trùng SĐT
            var existingPhone = await _context.Customers
                .FirstOrDefaultAsync(c => c.CustomerPhone == customer.CustomerPhone);

            if (existingPhone != null)
            {
                TempData["Error"] = "❌ Số điện thoại này đã tồn tại trong hệ thống!";
                return View(customer);
            }

            // ✅ Nếu không trùng thì thêm mới
            _context.Add(customer);
            await _context.SaveChangesAsync();

            TempData["Success"] = "✅ Thêm khách hàng mới thành công!";
            return RedirectToAction(nameof(Index));
        }


        // GET: Admin/Customer/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound();
            }
            return View(customer);
        }

        // POST: Admin/Customer/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("CustomerId,CustomerName,CustomerPhone,CustomerAddress,CustomerEmail")] Customer customer)
        {
            if (id != customer.CustomerId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(customer);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CustomerExists(customer.CustomerId))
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
            return View(customer);
        }

        // GET: Admin/Customer/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customer = await _context.Customers
                .FirstOrDefaultAsync(m => m.CustomerId == id);
            if (customer == null)
            {
                return NotFound();
            }

            return View(customer);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var customer = await _context.Customers
                .Include(c => c.Accounts)     // ✅ Nếu có quan hệ với bảng Account
                .Include(c => c.Orders)       // ✅ Nếu có quan hệ với bảng Orders
                .FirstOrDefaultAsync(c => c.CustomerId == id);

            if (customer == null)
            {
                TempData["Error"] = "Khách hàng không tồn tại.";
                return RedirectToAction(nameof(Index));
            }

            // ❗ Kiểm tra nếu có tài khoản hoặc đơn hàng
            bool hasAccount = customer.Accounts != null && customer.Accounts.Any();
            bool hasOrder = customer.Orders != null && customer.Orders.Any();

            if (hasAccount || hasOrder)
            {
                TempData["Error"] = "❌ Không thể xóa khách hàng này vì họ đang có tài khoản hoặc đơn hàng liên quan.";
                return RedirectToAction(nameof(Delete));
            }

            // ✅ Nếu không có ràng buộc, cho phép xóa
            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();

            TempData["Success"] = "✅ Xóa khách hàng thành công!";
            return RedirectToAction(nameof(Index));
        }
            
        private bool CustomerExists(int id)
        {
            return _context.Customers.Any(e => e.CustomerId == id);
        }
    }
}
