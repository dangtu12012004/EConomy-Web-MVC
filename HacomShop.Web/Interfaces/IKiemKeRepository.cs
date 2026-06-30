using HacomShop.Web.Models;
using HacomShop.Web.Models.ViewModels;
using System.Collections.Generic;

namespace HacomShop.Web.Interfaces
{
    public interface IKiemKeRepository
    {
        // Hàm lấy danh sách số lượng tồn kho theo từng kho cụ thể
        List<TonKhoHeThongViewModel> LayTonKhoHeThong(string maKho);
        void LuuPhieuKiemKeNhaps(PhieuKiemKe model, string nguoiLapPhieu);
        void CanBangKhoVaChotPhieu(string maPhieuKiemKe);
    }
}