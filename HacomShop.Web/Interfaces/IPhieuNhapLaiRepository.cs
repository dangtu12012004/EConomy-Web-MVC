using HacomShop.Web.Common;
using HacomShop.Web.Models;

public interface IPhieuNhapLaiRepository
{
    PageResult<PhieuNhapLai> GetPaging(string search, int page, int size);
    PhieuNhapLai GetById(string id);
    bool Create(PhieuNhapLai model);
    object TraCuuThongTinHoanTra(string loaiTraCuu, string tuKhoa);
}