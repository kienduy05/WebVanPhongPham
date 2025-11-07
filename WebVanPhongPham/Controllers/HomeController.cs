using Azure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using WebVanPhongPham.Data;
using WebVanPhongPham.Models;
using WebVanPhongPham.Models.Authentication;
using WebVanPhongPham.ViewModels;
using X.PagedList;
using X.PagedList.Extensions;

namespace WebVanPhongPham.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private BtlwebContext db = new BtlwebContext();
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index(int? page)
        {
            int pageSize = 8;
            int pageNumber = page == null || page < 0 ? 1 : page.Value;

            var isAdmin = HttpContext.Session.GetString("IsAdmin");
            if (isAdmin == "1")
            {
                // Nếu là admin mà truy cập vào trang khách -> xóa session luôn
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Access");
            }

            ProductListViewModel listProduct = new ProductListViewModel();
            var listProductActive = db.Products
                .Include(x => x.ProductSales)
                .Where(x => x.ProductIsActive == true &&
                            (x.ProductSales.All(ps => ps.IsSaled == false) || !x.ProductSales.Any()))
                .ToList();
            listProduct.products = new PagedList<Product>(listProductActive, pageNumber, pageSize);


            var listProductSale = db.Products
                .Include(x => x.ProductSales)
                .Where(x => x.ProductIsActive == true &&
                            x.ProductSales.Any(ps => ps.IsSaled == true))
                .ToList();
            listProduct.sales = listProductSale;

            return View(listProduct);
        }

        [HttpGet]
        public IActionResult FilterByCategory(int? categoryId, int? page)
        {
            int pageSize = 8;
            int pageNumber = page == null || page < 0 ? 1 : page.Value;

            var query = db.Products
                .Include(p => p.ProductSales)
                .Where(p => p.ProductIsActive == true &&
                           (p.ProductSales.All(ps => ps.IsSaled == false) || !p.ProductSales.Any()));

            if (categoryId != null && categoryId > 0)
            {
                query = query.Where(p => p.CategoryId == categoryId);
            }

            var list = query.ToPagedList(pageNumber, pageSize);

            return PartialView("PartialProductActive", list);
        }

        public IActionResult ProductDetail(int maSp)
        {
            // Lấy product kèm ProductSales để biết có chương trình sale nào đang active
            var sanPham = db.Products
                .Include(p => p.ProductSales)
                .SingleOrDefault(p => p.ProductId == maSp);

            if (sanPham == null)
            {
                return NotFound();
            }

            // Lấy list ảnh (hiện đang dùng chính bảng Products như trước)
            var anhSanPham = db.Products.Where(p => p.ProductId == maSp).ToList();

            // Tìm chương trình sale active (nếu có)
            var activeSale = sanPham.ProductSales?.FirstOrDefault(ps => ps.IsSaled == true);

            var homeProductDetailViewModel = new HomeProductDetailViewModel
            {
                danhMucSp = sanPham,
                anhSps = anhSanPham,
                ActiveSale = activeSale
            };
            return View(homeProductDetailViewModel);
        }

        public IActionResult Info()
        {
            return View();
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
        public IActionResult Contact()
        {
            var phone = db.Contacts.Where(c => c.ContactTitle == "Phone").FirstOrDefault();
            ViewBag.Phone = phone.ContactContent;
            var address = db.Contacts.Where(c => c.ContactTitle == "Address").FirstOrDefault();
            ViewBag.Address = address.ContactContent;
            var openTime = db.Contacts.Where(c => c.ContactTitle == "OpenTime").FirstOrDefault();
            ViewBag.OpenTime = openTime.ContactContent;
            var email = db.Contacts.Where(c => c.ContactTitle == "Email").FirstOrDefault();
            ViewBag.Email = email.ContactContent;
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ContactAjax([FromForm] string? LeaveMessageYourMessage)
        {
            var customerId = HttpContext.Session.GetInt32("CustomerID");
            if (customerId is null)
            {
                return Unauthorized(new
                {
                    message = "Bạn cần đăng nhập để gửi lời nhắn.",
                    loginUrl = Url.Action("Login", "Access", new { returnUrl = Url.Action(nameof(Contact), "Home") })
                });
            }

            if (string.IsNullOrWhiteSpace(LeaveMessageYourMessage))
            {
                return BadRequest(new { message = "Vui lòng nhập nội dung lời nhắn." });
            }

            db.LeaveMessages.Add(new LeaveMessage
            {
                CustomerId = customerId.Value,
                LeaveMessageYourMessage = LeaveMessageYourMessage.Trim()
            });
            await db.SaveChangesAsync();

            var customerName = await db.Customers
                .Where(c => c.CustomerId == customerId.Value)
                .Select(c => c.CustomerName)
                .FirstOrDefaultAsync();

            return Ok(new
            {
                success = true,
                message = "Đã gửi lời nhắn. Cảm ơn bạn!",
                customerName
            });
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult Shop(int mid = 0, int? page = 1)
        {
            int pageSize = 6;
            int pageNumber = (page ?? 1) < 1 ? 1 : page.Value;

            var isAdmin = HttpContext.Session.GetString("IsAdmin");
            if (isAdmin == "1")
            {
                HttpContext.Session.Clear();
                return RedirectToAction("Login", "Access");
            }

            ViewBag.Mid = mid;

            ProductListViewModel listProduct = new ProductListViewModel();

            // 🔹 Base query cho sản phẩm chưa giảm giá (active)
            var baseProductsQuery = db.Products.AsNoTracking()
                .Include(p => p.ProductSales)
                .Where(p => p.ProductIsActive == true &&
                            (p.ProductSales.All(ps => ps.IsSaled == false) || !p.ProductSales.Any()));

            if (mid != 0)
            {
                baseProductsQuery = baseProductsQuery.Where(p => p.CategoryId == mid);
            }

            // 🔹 Phân trang trực tiếp từ query (không cần ToList)
            listProduct.PagedProducts = baseProductsQuery
                .OrderBy(p => p.ProductName)
                .ToPagedList(pageNumber, pageSize);

            // 🔹 Danh sách sản phẩm khuyến mãi
            listProduct.sales = db.Products.AsNoTracking()
                .Include(p => p.ProductSales)
                .Where(p => p.ProductIsActive == true &&
                            p.ProductSales.Any(ps => ps.IsSaled == true))
                .OrderBy(p => p.ProductName)
                .ToList();

            // 🔹 Base URL cho phân trang (giữ mid)
            ViewData["PaginationBaseUrl"] = Url.Action("Shop", new { mid });

            // Nếu là AJAX request thì chỉ trả về partial
            var requestedWith = Request.Headers["X-Requested-With"].ToString();
            if (string.Equals(requestedWith, "XMLHttpRequest", StringComparison.OrdinalIgnoreCase))
            {
                return PartialView("_PartialProducts", listProduct);
            }

            return View(listProduct);
        }

        public IActionResult ProductByCategoryID(int mid = 0, int? page = 1)
        {
            int pageSize = 6;
            int pageNumber = page ?? 1;

            ProductListViewModel listProduct = new ProductListViewModel();

            // 🔹 Query sản phẩm còn hoạt động, không sale
            var baseQuery = db.Products
                .Include(p => p.Category)
                .Include(p => p.ProductSales)
                .Where(p => p.ProductIsActive == true &&
                            (p.ProductSales.All(ps => ps.IsSaled == false) || !p.ProductSales.Any()));

            if (mid != 0)
                baseQuery = baseQuery.Where(p => p.CategoryId == mid);

            listProduct.PagedProducts = baseQuery
                .OrderBy(p => p.ProductName)
                .ToPagedList(pageNumber, pageSize);

            // 🔹 Danh sách sản phẩm đang khuyến mãi (chung cho tất cả)
            listProduct.sales = db.Products
                .Include(p => p.ProductSales)
                .Where(p => p.ProductSales.Any(ps => ps.IsSaled == true))
                .ToList();

            // ✅ Truyền base URL để phân trang đúng
            ViewData["PaginationBaseUrl"] = Url.Action("ProductByCategoryID", "Home", new { mid });

            // ✅ Trả về partial view
            return PartialView("_PartialProducts", listProduct);
        }

        #region ShopCart

        // Đếm số lượng sản phẩm trong giỏ hàng
        private const string CART_COUNT_SESSION = "CART_COUNT";
        public IActionResult ShoppingCart()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Cart_Count()
        {
            var count = HttpContext.Session.GetInt32(CART_COUNT_SESSION) ?? 0;
            return Json(new { count });
        }

        [HttpPost]
        public IActionResult Cart_Add(int productId, int quantity = 1)
        {
            // Bắt buộc đăng nhập
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
                return Unauthorized(new { message = "Bạn cần đăng nhập để thêm sản phẩm vào giỏ hàng!" });

            if (quantity <= 0) quantity = 1;

            var current = HttpContext.Session.GetInt32(CART_COUNT_SESSION) ?? 0;
            current += quantity;

            HttpContext.Session.SetInt32(CART_COUNT_SESSION, current);
            return Json(new { success = true, count = current });
        }

        // CART ITEMS by IDs in Session
        private const string CART_MAP_SESSION = "CART_MAP";

        // Đọc map {productId -> qty} từ Session
        private Dictionary<int, int> GetCartMap()
        {
            var json = HttpContext.Session.GetString(CART_MAP_SESSION);
            if (string.IsNullOrEmpty(json)) return new Dictionary<int, int>();
            try
            {
                return System.Text.Json.JsonSerializer.Deserialize<Dictionary<int, int>>(json)
                       ?? new Dictionary<int, int>();
            }
            catch { return new Dictionary<int, int>(); }
        }

        // Ghi map vào Session và đồng bộ badge tổng số lượng
        private void SaveCartMap(Dictionary<int, int> map)
        {
            var json = System.Text.Json.JsonSerializer.Serialize(map);
            HttpContext.Session.SetString(CART_MAP_SESSION, json);

            var total = map.Values.Sum();
            HttpContext.Session.SetInt32(CART_COUNT_SESSION, total);
        }

        // POST: thêm vào giỏ (AJAX), chỉ lưu id+qty vào Session
        [HttpPost]
        public IActionResult Cart_AddId(int productId, int quantity = 1)
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
                return Unauthorized(new { message = "Bạn cần đăng nhập để thêm sản phẩm vào giỏ hàng!" });

            if (quantity <= 0) quantity = 1;

            var product = db.Products
                .Include(p => p.ProductSales)
                .FirstOrDefault(p => p.ProductId == productId && p.ProductIsActive == true);

            if (product == null)
                return NotFound(new { message = "Sản phẩm không tồn tại hoặc ngừng kinh doanh!" });

            var map = GetCartMap();
            var currentQty = map.TryGetValue(productId, out var existingQty) ? existingQty : 0;
            var newQty = currentQty + quantity;

            // 🔸 Nếu sản phẩm đang sale
            var activeSale = product.ProductSales?.FirstOrDefault(s => s.IsSaled == true);
            if (activeSale != null)
            {
                var limit = activeSale.SaleQtyLimit ?? int.MaxValue;
                var sold = activeSale.SaleQtySold ?? 0;
                var remaining = limit - sold;

                if (remaining <= 0)
                    return BadRequest(new { message = "Chương trình khuyến mãi đã hết hàng!" });

                if (newQty > remaining)
                    return BadRequest(new { message = $"Chỉ còn {remaining} sản phẩm khuyến mãi!" });
            }
            else
            {
                // 🔹 Sản phẩm thường
                if (newQty > product.ProductQuantity)
                    return BadRequest(new { message = $"Chỉ còn {product.ProductQuantity} sản phẩm trong kho!" });
            }

            // ✅ Hợp lệ thì lưu lại
            map[productId] = newQty;
            SaveCartMap(map);

            return Json(new { success = true, count = map.Values.Sum(), message = "Đã thêm sản phẩm vào giỏ hàng!" });
        }


        // GET: trả danh sách item từ DB theo IDs trong Session (để ShoppingCart hiển thị)
        [HttpGet]
        public IActionResult Cart_GetItems()
        {
            var map = GetCartMap();
            if (map.Count == 0)
                return Json(new { items = Array.Empty<object>(), totalQty = 0, totalAmount = 0m });

            var ids = map.Keys.ToList();

            var products = db.Products
                .Include(p => p.ProductSales)
                .Where(p => ids.Contains(p.ProductId))
                .Select(p => new
                {
                    p.ProductId,
                    p.ProductName,
                    p.ProductImage,
                    p.ProductPrice,
                    p.ProductQuantity,
                    ProductSales = p.ProductSales
                })
                .ToList();

            // 🔹 Ghép dữ liệu hiển thị
            var items = products.Select(p =>
            {
                var qty = map.TryGetValue(p.ProductId, out var q) ? q : 0;

                // 🔸 Lấy giá đang sale (nếu có)
                var activeSale = p.ProductSales.FirstOrDefault(s => s.IsSaled == true);
                decimal unitPrice = activeSale != null ? (activeSale.SalePrice ?? p.ProductPrice) : p.ProductPrice;

                // 🔸 Tính tổng từng dòng
                var lineTotal = unitPrice * qty;

                // 🔸 Tính số lượng còn lại có thể mua
                int remaining = p.ProductQuantity;
                if (activeSale != null)
                {
                    var limit = activeSale.SaleQtyLimit ?? int.MaxValue;
                    var sold = activeSale.SaleQtySold ?? 0;
                    remaining = Math.Max(0, limit - sold);
                }

                return new
                {
                    p.ProductId,
                    p.ProductName,
                    p.ProductImage,
                    UnitPrice = unitPrice,
                    Quantity = qty,
                    lineTotal,
                    Remaining = remaining // 👈 Gửi ra client để JS kiểm tra khi nhấn "+"
                };
            }).ToList();

            // 🔹 Tính tổng
            var totalQty = items.Sum(x => x.Quantity);
            var totalAmount = items.Sum(x => x.lineTotal);

            return Json(new
            {
                items,
                totalQty,
                totalAmount
            });
        }


        // CART: cập nhật số lượng, xóa sản phẩm, thanh toán
        [HttpPost]
        public IActionResult Cart_UpdateQty(int productId, int quantity = 1)
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
                return Unauthorized(new { message = "Bạn cần đăng nhập để cập nhật số lượng!" });

            if (quantity < 1) quantity = 1;

            var map = GetCartMap();
            if (!map.ContainsKey(productId))
                return NotFound(new { message = "Sản phẩm không có trong giỏ hàng!" });

            // Kiểm tra tồn kho
            var product = db.Products
                .Include(p => p.ProductSales)
                .FirstOrDefault(p => p.ProductId == productId && p.ProductIsActive == true);

            if (product == null)
                return NotFound(new { message = "Sản phẩm không tồn tại!" });

            //if (product.ProductQuantity < quantity)
            //    return BadRequest(new { message = $"Chỉ còn {product.ProductQuantity} sản phẩm trong kho!" });

            // 🔸 Kiểm tra giới hạn sale (nếu đang sale)
            var activeSale = product.ProductSales?.FirstOrDefault(s => s.IsSaled == true);
            if (activeSale != null)
            {
                var limit = activeSale.SaleQtyLimit ?? int.MaxValue;
                var sold = activeSale.SaleQtySold ?? 0;
                var remaining = limit - sold;

                if (remaining <= 0)
                    return BadRequest(new { message = "Chương trình khuyến mãi đã hết hàng!" });

                if (quantity > remaining)
                    return BadRequest(new { message = $"Chỉ còn {remaining} sản phẩm khuyến mãi có thể mua!" });
            }
            else
            {
                // 🔹 Sản phẩm thường: kiểm tra tồn kho
                if (quantity > product.ProductQuantity)
                    return BadRequest(new { message = $"Chỉ còn {product.ProductQuantity} sản phẩm trong kho!" });
            }

            // Cập nhật số lượng
            map[productId] = quantity;
            SaveCartMap(map);

            // Tính lại lineTotal và tổng
            var unitPrice = (decimal?)(product.ProductSales
                    .Where(s => s.IsSaled == true)
                    .Select(s => (decimal?)s.SalePrice)
                    .FirstOrDefault()) ?? product.ProductPrice;

            var lineTotal = unitPrice * quantity;

            // Tính tổng tiền giỏ
            var ids = map.Keys.ToList();
            var products = db.Products
                .Include(p => p.ProductSales)
                .Where(p => ids.Contains(p.ProductId))
                .Select(p => new
                {
                    p.ProductId,
                    UnitPrice = (decimal?)(p.ProductSales.Where(s => s.IsSaled == true)
                              .Select(s => (decimal?)s.SalePrice).FirstOrDefault()) ?? p.ProductPrice
                })
                .ToList();

            var totalAmount = products.Sum(p =>
            {
                var qty = map.TryGetValue(p.ProductId, out var q) ? q : 0;
                return p.UnitPrice * qty;
            });

            var cartCount = map.Values.Sum();

            return Json(new
            {
                success = true,
                cartCount,
                lineTotal,
                totalAmount
            });
        }

        [HttpPost]
        public IActionResult Cart_Remove(int productId)
        {
            var username = HttpContext.Session.GetString("Username");
            if (string.IsNullOrEmpty(username))
                return Unauthorized(new { message = "Bạn cần đăng nhập để xóa sản phẩm!" });

            var map = GetCartMap();
            if (map.Remove(productId))
                SaveCartMap(map);

            // Tính lại tổng
            if (map.Count == 0)
            {
                return Json(new { success = true, cartCount = 0, totalAmount = 0m, empty = true });
            }

            var ids = map.Keys.ToList();
            var products = db.Products
                .Include(p => p.ProductSales)
                .Where(p => ids.Contains(p.ProductId))
                .Select(p => new
                {
                    p.ProductId,
                    UnitPrice = (decimal?)(p.ProductSales.Where(s => s.IsSaled == true)
                              .Select(s => (decimal?)s.SalePrice).FirstOrDefault()) ?? p.ProductPrice
                })
                .ToList();

            var totalAmount = products.Sum(p =>
            {
                var qty = map.TryGetValue(p.ProductId, out var q) ? q : 0;
                return p.UnitPrice * qty;
            });

            var cartCount = map.Values.Sum();

            return Json(new { success = true, cartCount, totalAmount });
        }

        [HttpPost]
        public IActionResult Cart_Checkout()
        {
            var username = HttpContext.Session.GetString("Username");
            var customerId = HttpContext.Session.GetInt32("CustomerID");
            if (string.IsNullOrEmpty(username) || customerId == null)
                return Unauthorized(new { message = "Bạn cần đăng nhập để thanh toán!" });

            var map = GetCartMap();
            if (map.Count == 0)
                return BadRequest(new { message = "Giỏ hàng rỗng!" });

            var ids = map.Keys.ToList();

            // Load sản phẩm có tracking để trừ kho
            var products = db.Products
                .Include(p => p.ProductSales)
                .Where(p => ids.Contains(p.ProductId))
                .ToList();

            // Kiểm tra tồn kho
            foreach (var p in products)
            {
                var qty = map[p.ProductId];
                if (p.ProductQuantity < qty)
                    return BadRequest(new { message = $"Sản phẩm '{p.ProductName}' chỉ còn {p.ProductQuantity} trong kho!" });
            }

            // Tính tổng và giá từng item
            var orderLines = products.Select(p =>
            {
                var qty = map[p.ProductId];
                var unitPrice = (decimal?)(p.ProductSales.Where(s => s.IsSaled == true)
                              .Select(s => (decimal?)s.SalePrice).FirstOrDefault()) ?? p.ProductPrice;
                return new
                {
                    Product = p,
                    Qty = qty,
                    UnitPrice = unitPrice,
                    LineTotal = unitPrice * qty
                };
            }).ToList();

            var totalAmount = orderLines.Sum(l => l.LineTotal);

            using var tx = db.Database.BeginTransaction();
            try
            {
                var order = new Order
                {
                    CustomerId = customerId.Value,
                    OrderTotalPrice = totalAmount,
                    OrderCreatedDate = DateTime.Now
                };
                db.Orders.Add(order);
                db.SaveChanges();

                foreach (var l in orderLines)
                {
                    // Lưu chi tiết đơn hàng
                    db.OrdersDetails.Add(new OrdersDetail
                    {
                        OrderId = order.OrderId,
                        ProductId = l.Product.ProductId,
                        Quantity = l.Qty,
                        Price = l.UnitPrice
                    });

                    // Trừ kho
                    l.Product.ProductQuantity -= l.Qty;

                    // nếu tồn kho <= 0 thì set về 0 và tắt hoạt động
                    if (l.Product.ProductQuantity <= 0)
                    {
                        l.Product.ProductQuantity = 0;
                        l.Product.ProductIsActive = false; // bool? -> false
                    }

                    db.Products.Update(l.Product);

                    // Cập nhật số lượng đã bán của chương trình khuyến mãi (nếu đang bật)
                    var activeSale = l.Product.ProductSales?.FirstOrDefault(ps => ps.IsSaled == true);
                    if (activeSale != null)
                    {
                        activeSale.SaleQtySold = (activeSale.SaleQtySold ?? 0) + l.Qty;

                        var limit = activeSale.SaleQtyLimit ?? int.MaxValue;
                        if (activeSale.SaleQtySold >= limit)
                        {
                            activeSale.IsSaled = false;
                        }
                        // db.ProductSales.Update(activeSale);
                    }
                }

                db.SaveChanges();
                tx.Commit();

                // Xóa giỏ
                HttpContext.Session.Remove(CART_MAP_SESSION);
                HttpContext.Session.SetInt32(CART_COUNT_SESSION, 0);

                return Json(new { success = true, orderId = order.OrderId, message = "Thanh toán thành công!" });
            }
            catch (Exception ex)
            {
                tx.Rollback();
                return StatusCode(500, new { message = "Lỗi khi tạo đơn hàng. Vui lòng thử lại!", detail = ex.Message });
            }
        }



        #endregion


    }
}
