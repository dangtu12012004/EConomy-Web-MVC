using HacomShop.Web.Migrations;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HacomShop.Web.Models // QUAN TRỌNG: Phải có dòng này để các file khác tìm thấy
{
    public class PhieuGiaoHang
    {
        [Key]
        public string MaPhieuGiao { get; set; }

        public int MaDonHang { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập mã vận đơn")]
        public string MaVanDon { get; set; }

        // Khóa ngoại liên kết tới bảng DonViVanChuyen
        public int MaDVVC { get; set; }
        public int? LienHeId { get; set; }
        public DateTime NgayGiao { get; set; }

        public string? GhiChu { get; set; }

        [ForeignKey("MaDonHang")]
        public virtual DonHang? DonHang { get; set; }

        [ForeignKey("MaDVVC")]
        public virtual DonViVanChuyen? DonViVanChuyen { get; set; }
        [ForeignKey("LienHeId")]
        public virtual ContactSetting? LienHe { get; set; }
    }
}