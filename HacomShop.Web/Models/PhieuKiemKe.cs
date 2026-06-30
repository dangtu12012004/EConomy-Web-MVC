using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HacomShop.Web.Models
{
    public class PhieuKiemKe
    {
        [Key]
        [StringLength(20)]
        public string MaPhieuKiemKe { get; set; }

        public DateTime NgayKiemKe { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Vui lòng chọn kho cần kiểm kê.")]
        public string MaKho { get; set; }
        [ForeignKey("MaKho")]
        public virtual Kho Kho { get; set; }

        [Required(ErrorMessage = "Không xác định được nhân viên lập phiếu.")]
        public string MaNhanVien { get; set; }
        [ForeignKey("MaNhanVien")]
        public virtual NhanVien NhanVien { get; set; }

        [StringLength(500)]
        public string? GhiChu { get; set; }

        public int TrangThai { get; set; } = 1;

        public virtual ICollection<ChiTietKiemKe> ChiTietKiemKes { get; set; } = new List<ChiTietKiemKe>();
    }
}