using Microsoft.AspNetCore.Mvc;
using WebVanPhongPham.Models;
using WebVanPhongPham.Repository;
namespace WebVanPhongPham.ViewComponents
{
    public class DanhMucSpViewComponent : ViewComponent
    {
        private readonly ILoaiSpRepository _loaiSp;
        public DanhMucSpViewComponent(ILoaiSpRepository loaiSpRepository)
        {
            _loaiSp = loaiSpRepository;
        }
        public IViewComponentResult Invoke()
        {
            var loaisp = _loaiSp.GetAllLoaiSp().OrderBy(x => x.CategoryName);
            return View(loaisp);
        }
    }
    
}
