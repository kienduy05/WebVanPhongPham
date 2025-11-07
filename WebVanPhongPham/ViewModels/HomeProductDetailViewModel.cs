using System.Drawing;
using WebVanPhongPham.Models;

namespace WebVanPhongPham.ViewModels
{
    public class HomeProductDetailViewModel
    {
        public Product danhMucSp { get; set; }
        public List<Product> anhSps { get; set; }

        public ProductSale? ActiveSale { get; set; }

    }
}
