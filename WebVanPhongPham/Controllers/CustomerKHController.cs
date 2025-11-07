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
    public class CustomerKHController : Controller
    {
        private readonly BtlwebContext _context;

        public CustomerKHController(BtlwebContext context)
        {
            _context = context;
        }

        // GET: CustomerKH
        public async Task<IActionResult> Index()
        {
            return View(await _context.Customers.ToListAsync());
        }

        // GET: CustomerKH/Details/5
        [Authentication]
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

            var customer = await _context.Customers
                .FirstOrDefaultAsync(m => m.CustomerId == id);
            if (customer == null)
            {
                return NotFound();
            }

            // 🧮 Tính tổng chi tiêu từ bảng Orders
            var totalSpent = await _context.Orders
                .Where(o => o.CustomerId == id)
                .SumAsync(o => o.OrderTotalPrice ?? 0);

            ViewBag.TotalSpent = totalSpent;

            return View(customer);
        }


        // GET: CustomerKH/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CustomerKH/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("CustomerId,CustomerName,CustomerPhone,CustomerAddress,CustomerEmail")] Customer customer)
        {
            if (ModelState.IsValid)
            {
                _context.Add(customer);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(customer);
        }

        // GET: CustomerKH/Edit/5
        [Authentication]
        public async Task<IActionResult> Edit(int? id)
        {
            var sessionId = HttpContext.Session.GetInt32("CustomerID");
            if (sessionId == null)
            {
                // Nếu chưa đăng nhập thì chuyển về trang đăng nhập
                return RedirectToAction("Login", "Access");
            }

            if (id == null)
            {
                return NotFound();
            }

            // ❗ Nếu ID trong URL khác ID đăng nhập => chặn truy cập
            if (id != sessionId)
            {
                return RedirectToAction("AccessDenied", "Home");
            }

            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound();
            }           
            return View(customer);
        }


        // POST: CustomerKH/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authentication]
        public async Task<IActionResult> Edit(int id, [Bind("CustomerId,CustomerName,CustomerPhone,CustomerAddress,CustomerEmail")] Customer customer)
        {
            var sessionId = HttpContext.Session.GetInt32("CustomerID");
            if (sessionId == null)
            {
                // Nếu chưa đăng nhập
                return RedirectToAction("Login", "Access");
            }

            // Nếu cố ý sửa ID người khác
            if (id != sessionId)
            {
                return RedirectToAction("AccessDenied", "Home");
            }

            // Nếu form gửi sai ID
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
                    if (!_context.Customers.Any(e => e.CustomerId == id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }

                // Sau khi chỉnh xong, quay lại trang xem chi tiết của chính họ
                return RedirectToAction(nameof(Details), new { id });
            }

            return View(customer);
        }

        // GET: CustomerKH/Delete/5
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

        // POST: CustomerKH/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer != null)
            {
                _context.Customers.Remove(customer);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CustomerExists(int id)
        {
            return _context.Customers.Any(e => e.CustomerId == id);
        }
    }
}
