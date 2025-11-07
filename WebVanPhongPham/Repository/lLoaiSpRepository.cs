using WebVanPhongPham.Models;
namespace WebVanPhongPham.Repository
{
    public interface ILoaiSpRepository
    {
        Category Add(Category loaiSp);
        Category Update(Category loaiSp);
        Category Delete(String maloaiSp);
        Category GetLoaiSp(String maloaiSp);
        IEnumerable<Category> GetAllLoaiSp();
    }
}
