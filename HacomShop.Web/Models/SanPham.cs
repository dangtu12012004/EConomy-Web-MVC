using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;

namespace HacomShop.Web.Models
{
    public class SanPham
    {
        [Key]
        [Required(ErrorMessage = "Mã sản phẩm không được để trống")]
        public string MaSanPham { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
        [StringLength(255, ErrorMessage = "Tên sản phẩm không được vượt quá 255 ký tự")]
        public string TenSanPham { get; set; }

        [Display(Name = "Mô tả sản phẩm")]
        public string? MoTaSanPham { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn Hãng sản xuất")]
        [StringLength(100, ErrorMessage = "Mã hãng không hợp lệ")]
        public string MaHang { get; set; }

        [ForeignKey("MaHang")]
        public HangSanXuat? HangSanXuat { get; set; }

        [StringLength(500)]
        public string? DuongDanAnh { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Số lượng không được là số âm")]
        public int SoLuong { get; set; }

        [Required(ErrorMessage = "Giá niêm yết không được để trống")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá niêm yết phải lớn hơn hoặc bằng 0")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal GiaNiemYet { get; set; }

        // --- CÁC TRƯỜNG KHUYẾN MÃI MỚI THÊM ---

        [Range(0, double.MaxValue, ErrorMessage = "Giá sau giảm phải lớn hơn hoặc bằng 0")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Giá sau giảm")]
        public decimal? GiaSauGiam { get; set; } // Admin nhập trực tiếp giá muốn bán

        [Display(Name = "Ngày bắt đầu KM")]
        public DateTime? NgayBatDauKM { get; set; }

        [Display(Name = "Ngày kết thúc KM")]
        public DateTime? NgayKetThucKM { get; set; }

        // Property bổ trợ để lấy giá thực tế đang bán (Tự động quay về giá niêm yết nếu hết hạn)
        [NotMapped]
        public decimal GiaHienTai
        {
            get
            {
                var now = DateTime.Now;
                if (GiaSauGiam.HasValue && NgayBatDauKM <= now && NgayKetThucKM >= now)
                {
                    return GiaSauGiam.Value;
                }
                return GiaNiemYet;
            }
        }

        // ------------------------------------

        [Required(ErrorMessage = "Thời gian bảo hành không được để trống")]
        [Range(0, 120, ErrorMessage = "Thời gian bảo hành (tháng) không hợp lệ (0-120)")]
        public int ThoiGianBaoHanh { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn Đơn vị tính")]
        public int MaDonViTinh { get; set; }
        [ForeignKey("MaDonViTinh")]
        public DonViTinh? DonViTinh { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn Loại sản phẩm")]
        public int MaLoaiSanPham { get; set; }
        [ForeignKey("MaLoaiSanPham")]
        public LoaiSanPham? LoaiSanPham { get; set; }

        [NotMapped]
        public IFormFile? ImageUpload { get; set; }
        public virtual ICollection<AnhSanPham> AnhSanPhams { get; set; } = new List<AnhSanPham>();
        public virtual ICollection<ThongSoKyThuat> ThongSoKyThuats { get; set; } = new List<ThongSoKyThuat>();
        public virtual ICollection<DanhGiaSanPham> DanhGias { get; set; } = new List<DanhGiaSanPham>();
        public virtual ICollection<SerialSanPham> SerialSanPhams { get; set; } = new List<SerialSanPham>();
    }
}