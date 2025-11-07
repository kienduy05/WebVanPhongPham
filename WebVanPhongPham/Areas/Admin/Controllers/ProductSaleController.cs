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
    [Area("admin")]
    [Route("admin")]
    [Route("admin/productsale")]
    [Authentication]
    public class ProductSaleController : Controller
    {
        private readonly BtlwebContext _context;

        public ProductSaleController(BtlwebContext context)
        {
            _context = context;
        }
        [Route("index")]
        [Route("")]
        // GET: Admin/ProductSale
        public async Task<IActionResult> Index(int? page)
        {
            int pageSize = 10;
            int pageNumber = page == null || page < 0 ? 1 : page.Value;
            var btlwebContext = _context.ProductSales.Include(p => p.Product).ThenInclude(p=>p.Category);
            PagedList<ProductSale> lst = new PagedList<ProductSale>(btlwebContext, pageNumber, pageSize);
            return View(lst);
        }

        [HttpGet]
        [Route("filter")]
        public IActionResult Filter(bool? isSaled, int page = 1)
        {
            IQueryable<ProductSale> sales = _context.ProductSales
                .Include(ps => ps.Product)
                .ThenInclude(p => p.Category)
                .AsNoTracking();

            if (isSaled.HasValue)
                sales = sales.Where(ps => ps.IsSaled == isSaled.Value);

            var list = sales.OrderByDescending(ps => ps.ProductSaleId);

            ViewBag.IsSaled = isSaled; // giữ trạng thái
            return PartialView("_SaleTablePartial", list.ToPagedList(page, 10));
        }




        [HttpGet]
        [Route("search-product")]
        public JsonResult SearchProduct(string term)
        {
            // Lấy danh sách ProductId đã có sale
            var productWithSaleIds = _context.ProductSales
                .Select(ps => ps.ProductId)
                .ToList();

            // Truy vấn sản phẩm chưa sale, có tên khớp với từ khóa (term)
            var products = _context.Products
                .Where(p => !productWithSaleIds.Contains(p.ProductId)
                            && p.ProductName.Contains(term))
                .Select(p => new
                {
                    id = p.ProductId,
                    text = p.ProductName
                })
                .Take(10)
                .ToList();

            return Json(products);
        }


        // GET: Admin/ProductSale/Details/5
        [Route("details")]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var productSale = await _context.ProductSales
                .Include(p => p.Product).ThenInclude(c=>c.Category)
                .FirstOrDefaultAsync(m => m.ProductSaleId == id);
            if (productSale == null)
            {
                return NotFound();
            }

            return View(productSale);
        }
        [Route("create")]
        public IActionResult Create()
        {           
            return View();
        }


        // POST: Admin/ProductSale/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [Route("create")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ProductId,DiscountPercent,SalePrice,SaleQtyLimit,SaleQtySold,IsSaled,Note")] ProductSale productSale)
        {

            var product = _context.Products.FirstOrDefault(p => p.ProductId == productSale.ProductId);   
            if(product == null)
            {
                TempData["Error"] = "Vui lòng chọn sản phẩm";
                return View(productSale);
            }
            var gioihanSale = product.ProductQuantity;
            if(productSale.SaleQtyLimit > gioihanSale)
            {
                TempData["Error"] = "Giới hạn số lượng khuyến mãi không được vượt quá số lượng tồn kho của sản phẩm!";
                return View(productSale);
            }
            if (ModelState.IsValid)
            {
                productSale.SaleQtySold = 0;
                productSale.SalePrice = product.ProductPrice - (product.ProductPrice * productSale.DiscountPercent) / 100;
                _context.Add(productSale);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Thêm mới chương trình khuyến mãi thành công!";
                return RedirectToAction(nameof(Index));
            }
            
            return View(productSale);
        }

        // GET: Admin/ProductSale/Edit/5
        [Route("edit/{id?}")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            var productSale = await _context.ProductSales
                    .Include(p => p.Product) // cần dòng này để Product không bị null
                    .FirstOrDefaultAsync(x => x.ProductSaleId == id); if (productSale == null)
            {
                return NotFound();
            }
            
            return View(productSale);
        }

        // POST: Admin/ProductSale/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Route("edit/{id?}")]
        public async Task<IActionResult> Edit(int id, [Bind("ProductSaleId,ProductId,DiscountPercent,SalePrice,SaleQtyLimit,SaleQtySold,IsSaled,Note")] ProductSale productSale)
        {
            if (id != productSale.ProductSaleId)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                try
                {
                    var product = _context.Products.FirstOrDefault(p => p.ProductId == productSale.ProductId);
                    productSale.SalePrice = product.ProductPrice - (product.ProductPrice * productSale.DiscountPercent) / 100;
                    _context.Update(productSale);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProductSaleExists(productSale.ProductSaleId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                TempData["Success"] = "Cập nhật chương trình khuyến mãi thành công!";
                return RedirectToAction(nameof(Index));
            }
            TempData["Error"] = "Cập nhật chương trình khuyến mãi thất bại!";
            return View(productSale);
        }

        // GET: Admin/ProductSale/Delete/5
        [Route("delete/{id?}")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var productSale = await _context.ProductSales
                .Include(p => p.Product).ThenInclude(c=>c.Category)
                .FirstOrDefaultAsync(m => m.ProductSaleId == id);
            if (productSale == null)
            {
                return NotFound();
            }

            return View(productSale);
        }
        [Route("delete/{id?}")]
        // POST: Admin/ProductSale/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var productSale = await _context.ProductSales.FindAsync(id);
            if (productSale != null)
            {
                _context.ProductSales.Remove(productSale);
            }

            await _context.SaveChangesAsync();
            TempData["Success"] = "Xóa chương trình khuyến mãi thành công!";
            return RedirectToAction(nameof(Index));
        }

        private bool ProductSaleExists(int id)
        {
            return _context.ProductSales.Any(e => e.ProductSaleId == id);
        }
    }
}
