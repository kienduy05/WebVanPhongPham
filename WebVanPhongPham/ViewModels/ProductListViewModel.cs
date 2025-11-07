using WebVanPhongPham.Models;
using X.PagedList;

namespace WebVanPhongPham.ViewModels
{
    public class ProductListViewModel
    {
        public List<Product> sales = new List<Product>();

        public PagedList<Product> products = new PagedList<Product>(new List<Product>(), 1, 1);
        public IPagedList<Product>? PagedProducts { get; set; } 

    }
}
