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
    public class ProductController : Controller
    {
        private readonly BtlwebContext _context;

        public ProductController(BtlwebContext context)
        {
            _context = context;
        }

        // GET: Admin/Product
        public async Task<IActionResult> Index(int? page, int? categoryId)
        {
            int pageSize = 6;
            int pageNumber = page == null || page < 0 ? 1 : page.Value;

            IQueryable<Product> products = _context.Products
                .Include(p => p.Category)
                .AsNoTracking();

            if (categoryId != null && categoryId > 0)
                products = products.Where(p => p.CategoryId == categoryId);

            var list = new PagedList<Product>(products.OrderBy(p => p.ProductName), pageNumber, pageSize);
            ViewBag.Categories = _context.Categories.ToList();
            ViewBag.SelectedCategoryId = categoryId;

            return View(list);
        }

        [HttpGet]
        public IActionResult Filter(int? categoryId, int page = 1)
        {
            IQueryable<Product> products = _context.Products
                .Include(p => p.Category)
                .AsNoTracking();

            if (categoryId != null && categoryId > 0)
                products = products.Where(p => p.CategoryId == categoryId);

            var list = products.OrderBy(p => p.ProductName);
            ViewBag.SelectedCategoryId = categoryId;

            return PartialView("_ProductTablePartial", list.ToPagedList(page, 6));
        }



        // GET: Admin/Product/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.ProductId == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // GET: Admin/Product/Create
        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryName");
            return View();
        }

        // POST: Admin/Product/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProductName,ProductImage,ProductPrice,ProductQuantity,ProductDescription,ProductInformation,ProductCreatedDate,ProductIsActive,ProductBrand,CategoryId")] Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryName", product.CategoryId);
            TempData["Success"] = "Thêm sản phẩm thành công";
            return View(product);
        }

        // GET: Admin/Product/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryName", product.CategoryId);
            return View(product);
        }

        // POST: Admin/Product/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ProductId,ProductName,ProductImage,ProductPrice,ProductQuantity,ProductDescription,ProductInformation,ProductCreatedDate,ProductIsActive,ProductBrand,CategoryId")] Product product)
        {
            if (id != product.ProductId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(product);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductExists(product.ProductId))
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
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "CategoryId", product.CategoryId);
            TempData["Success"] = "Cập nhật sản phẩm thành công";
            return View(product);
        }

        // GET: Admin/Product/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(m => m.ProductId == id);
            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }

        // POST: Admin/Product/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            // Tìm sản phẩm
            var product = await _context.Products
                .Include(p => p.ProductSales)
                .Include(p => p.OrdersDetails)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
            {
                TempData["Error"] = "❌ Không tìm thấy sản phẩm để xóa.";
                return RedirectToAction(nameof(Index));
            }

            // 🔹 Kiểm tra sản phẩm có trong chương trình khuyến mãi không
            bool isInSale = await _context.ProductSales.AnyAsync(ps => ps.ProductId == id);

            // 🔹 Kiểm tra sản phẩm đã nằm trong chi tiết đơn hàng chưa
            bool isInOrder = await _context.OrdersDetails.AnyAsync(od => od.ProductId == id);

            if (isInSale)
            {
                TempData["Error"] = "❌ Không thể xóa sản phẩm vì đang nằm trong chương trình khuyến mãi.";
                return RedirectToAction(nameof(Index));
            }

            if (isInOrder)
            {
                TempData["Error"] = "❌ Không thể xóa sản phẩm vì đã có trong đơn hàng.";
                return RedirectToAction(nameof(Index));
            }

            // 🔹 Nếu qua được hết các kiểm tra -> cho phép xóa
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            TempData["Success"] = "✅ Xóa sản phẩm thành công!";
            return RedirectToAction(nameof(Index));
        }


        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.ProductId == id);
        }
    }
}
