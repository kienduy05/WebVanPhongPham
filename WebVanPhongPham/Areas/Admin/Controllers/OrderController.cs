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
    public class OrderController : Controller
    {
        private readonly BtlwebContext _context;

        public OrderController(BtlwebContext context)
        {
            _context = context;
        }

        // GET: Admin/Order
        public async Task<IActionResult> Index(int? page)
        {
            int pageSize = 8;
            int pageNumber = page == null || page < 0 ? 1 : page.Value;
            var btlwebContext = _context.Orders.Include(o => o.Customer);
            var pageList = new PagedList<Order>(btlwebContext, pageNumber, pageSize);
            return View(pageList);
        }

        [HttpGet]
        public IActionResult Filter(DateTime? fromDate, DateTime? toDate, int page = 1)
        {
            int pageSize = 8;

            IQueryable<Order> orders = _context.Orders
                .Include(o => o.Customer)
                .AsNoTracking();

            if (!fromDate.HasValue && !toDate.HasValue)
            {
                var allOrders = orders.OrderByDescending(o => o.OrderCreatedDate);
                ViewBag.FromDate = null;
                ViewBag.ToDate = null;
                return PartialView("_OrderTablePartial", allOrders.ToPagedList(page, pageSize));
            }

            if (fromDate.HasValue && !toDate.HasValue)
            {
                DateTime start = fromDate.Value.Date;
                orders = orders.Where(o => o.OrderCreatedDate >= start);
            }
            if (!fromDate.HasValue && toDate.HasValue)
            {
                DateTime end = toDate.Value.Date.AddDays(1);
                orders = orders.Where(o => o.OrderCreatedDate < end);
            }
            if (fromDate.HasValue && toDate.HasValue)
            {
                DateTime start = fromDate.Value.Date;
                DateTime end = toDate.Value.Date.AddDays(1);
                orders = orders.Where(o => o.OrderCreatedDate >= start && o.OrderCreatedDate < end);
            }

            var filteredOrders = orders.OrderByDescending(o => o.OrderCreatedDate);
            ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");

            return PartialView("_OrderTablePartial", filteredOrders.ToPagedList(page, pageSize));
        }


        public IActionResult ChiTiet(int id, int customerId)
        {
            var order = _context.Orders
               .Include(o => o.Customer)
               .Include(o => o.OrdersDetails).ThenInclude(od => od.Product)
               .FirstOrDefault(o => o.OrderId == id && o.CustomerId == customerId);

            if (order == null)
                return NotFound();

            return View(order);
        }

        // GET: Admin/Order/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.Customer)
                .FirstOrDefaultAsync(m => m.OrderId == id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // GET: Admin/Order/Create
        public IActionResult Create()
        {
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId");
            return View();
        }

        // POST: Admin/Order/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("OrderId,CustomerId,OrderTotalPrice,OrderCreatedDate")] Order order)
        {
            if (ModelState.IsValid)
            {
                _context.Add(order);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId", order.CustomerId);
            return View(order);
        }
        





        // GET: Admin/Order/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders.FindAsync(id);
            if (order == null)
            {
                return NotFound();
            }
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId", order.CustomerId);
            return View(order);
        }

        // POST: Admin/Order/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("OrderId,CustomerId,OrderTotalPrice,OrderCreatedDate")] Order order)
        {
            if (id != order.OrderId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(order);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!OrderExists(order.OrderId))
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
            ViewData["CustomerId"] = new SelectList(_context.Customers, "CustomerId", "CustomerId", order.CustomerId);
            return View(order);
        }

        // GET: Admin/Order/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var order = await _context.Orders
                .Include(o => o.Customer)
                .FirstOrDefaultAsync(m => m.OrderId == id);
            if (order == null)
            {
                return NotFound();
            }

            return View(order);
        }

        // POST: Admin/Order/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var order = await _context.Orders.FindAsync(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool OrderExists(int id)
        {
            return _context.Orders.Any(e => e.OrderId == id);
        }
    }
}
