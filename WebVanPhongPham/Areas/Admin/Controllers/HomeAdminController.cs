using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebVanPhongPham.Data;
using WebVanPhongPham.Models.Authentication;

namespace WebVanPhongPham.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authentication]
    public class HomeAdminController : Controller
    {
        private readonly BtlwebContext _context;

        public HomeAdminController(BtlwebContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // 🔹 Thống kê cơ bản
            var totalAccounts = _context.Accounts.Count();
            var totalCustomers = _context.Customers.Count();
            var totalProducts = _context.Products.Count();
            var totalCategories = _context.Categories.Count();
            var totalOrders = _context.Orders.Count();
            var totalSales = _context.ProductSales.Count(ps => ps.IsSaled == true);

            // 🔹 Tổng sản phẩm đã bán
            var totalSold = _context.OrdersDetails.Sum(od => (int?)od.Quantity) ?? 0;

            // 🔹 Tổng doanh thu
            var totalRevenue = _context.Orders.Sum(o => (decimal?)(o.OrderTotalPrice ?? 0)) ?? 0;

            // 🔹 Giá trị trung bình mỗi đơn hàng
            var avgOrderValue = totalOrders > 0 ? totalRevenue / totalOrders : 0;

            // 🔹 Khách hàng chi tiêu nhiều nhất
            var topCustomer = _context.Orders
                .Include(o => o.Customer)
                .Where(o => o.CustomerId != 0)
                .GroupBy(o => o.Customer)
                .Select(g => new
                {
                    CustomerName = g.Key.CustomerName,
                    TotalSpent = g.Sum(o => o.OrderTotalPrice ?? 0)
                })
                .OrderByDescending(x => x.TotalSpent)
                .FirstOrDefault();

            // 🔹 Sản phẩm bán chạy nhất
            var bestSellingProduct = _context.OrdersDetails
                .Include(od => od.Product)
                .GroupBy(od => od.Product.ProductName)
                .Select(g => new
                {
                    ProductName = g.Key,
                    TotalSold = g.Sum(od => od.Quantity)
                })
                .OrderByDescending(x => x.TotalSold)
                .FirstOrDefault();

            // 🔹 Sản phẩm mang doanh thu cao nhất
            var topRevenueProduct = _context.OrdersDetails
                .Include(od => od.Product)
                .GroupBy(od => od.Product.ProductName)
                .Select(g => new
                {
                    ProductName = g.Key,
                    Revenue = g.Sum(od => od.Quantity * od.Price)
                })
                .OrderByDescending(x => x.Revenue)
                .FirstOrDefault();

            // 🔹 Doanh thu theo tháng (cho biểu đồ cột)
            var revenueByMonth = _context.Orders
                .Where(o => o.OrderCreatedDate != null)
                .AsEnumerable()
                .GroupBy(o => new
                {
                    Year = o.OrderCreatedDate!.Value.Year,
                    Month = o.OrderCreatedDate!.Value.Month
                })
                .Select(g => new
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    Total = g.Sum(o => o.OrderTotalPrice ?? 0)
                })
                .OrderBy(g => g.Year)
                .ThenBy(g => g.Month)
                .ToList();

            // 🔹 Bổ sung các tháng còn thiếu trong năm hiện tại
            int currentYear = DateTime.Now.Year;
            for (int m = 1; m <= 11; m++)
            {
                if (!revenueByMonth.Any(x => x.Month == m && x.Year == currentYear))
                {
                    revenueByMonth.Add(new { Year = currentYear, Month = m, Total = 0m });
                }
            }
            revenueByMonth = revenueByMonth.OrderBy(x => x.Year).ThenBy(x => x.Month).ToList();

            // 🔹 Tỷ lệ sản phẩm theo danh mục (cho biểu đồ tròn)
            var categoryRatio = _context.Categories
                .Select(c => new
                {
                    c.CategoryName,
                    ProductCount = c.Products.Count()
                })
                .ToList();

            // 🔹 Top 5 sản phẩm bán chạy nhất (cho biểu đồ ngang)
            var topProducts = _context.OrdersDetails
                .Include(od => od.Product)
                .GroupBy(od => od.Product.ProductName)
                .Select(g => new
                {
                    ProductName = g.Key,
                    TotalSold = g.Sum(od => od.Quantity)
                })
                .OrderByDescending(x => x.TotalSold)
                .Take(5)
                .ToList();

            // 🔹 Khách hàng có nhiều đơn hàng nhất
            var topOrderCustomer = _context.Orders
                .Include(o => o.Customer)
                .GroupBy(o => o.Customer.CustomerName)
                .Select(g => new
                {
                    CustomerName = g.Key,
                    OrderCount = g.Count()
                })
                .OrderByDescending(x => x.OrderCount)
                .FirstOrDefault();

            // 🔹 Sản phẩm mới thêm gần đây
            var latestProduct = _context.Products
                .OrderByDescending(p => p.ProductId)
                .Take(1)
                .Select(p => p.ProductName)
                .FirstOrDefault();

            // 🔹 Đơn hàng gần nhất
            var latestOrder = _context.Orders
                .Include(o => o.Customer)
                .OrderByDescending(o => o.OrderCreatedDate)
                .Take(1)
                .Select(o => new
                {
                    o.OrderId,
                    o.OrderCreatedDate,
                    o.OrderTotalPrice,
                    o.Customer.CustomerName
                })
                .FirstOrDefault();

            // 🔹 Tỷ lệ doanh thu theo danh mục (cho biểu đồ donut)
            var revenueByCategory = _context.OrdersDetails
                .Include(od => od.Product)
                .ThenInclude(p => p.Category)
                .GroupBy(od => od.Product.Category.CategoryName)
                .Select(g => new
                {
                    CategoryName = g.Key,
                    Revenue = g.Sum(od => od.Price * od.Quantity)
                })
                .ToList();

            // 🔹 Gán dữ liệu ra ViewBag
            ViewBag.TotalAccounts = totalAccounts;
            ViewBag.TotalCustomers = totalCustomers;
            ViewBag.TotalProducts = totalProducts;
            ViewBag.TotalCategories = totalCategories;
            ViewBag.TotalOrders = totalOrders;
            ViewBag.TotalSales = totalSales;
            ViewBag.TotalSold = totalSold;
            ViewBag.TotalRevenue = totalRevenue;
            ViewBag.AvgOrderValue = avgOrderValue;

            ViewBag.TopCustomer = topCustomer;
            ViewBag.BestSellingProduct = bestSellingProduct;
            ViewBag.TopRevenueProduct = topRevenueProduct;
            ViewBag.TopOrderCustomer = topOrderCustomer;
            ViewBag.LatestProduct = latestProduct;
            ViewBag.LatestOrder = latestOrder;

            ViewBag.RevenueByMonth = revenueByMonth;
            ViewBag.CategoryRatio = categoryRatio;
            ViewBag.TopProducts = topProducts;
            ViewBag.RevenueByCategory = revenueByCategory;

            return View();
        }
    }
}
