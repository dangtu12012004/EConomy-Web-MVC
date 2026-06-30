    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    namespace HacomShop.Web.Models
    {
        public class PhieuXuatTraBaoHanh
        {
            [Key]
            [StringLength(50)]
            public string MaPhieuXuatTra { get; set; }

            [Required]
            [StringLength(50)]
            public string MaPhieuTiepNhan { get; set; }

            public DateTime NgayXuatTra { get; set; } = DateTime.Now;

            [Required]
            public string MaNhanVien { get; set; }

            [Required(ErrorMessage = "Vui lòng nhập tên người nhận")]
            [StringLength(100, ErrorMessage = "Tên người nhận quá dài")]
            public string NguoiNhan { get; set; }

            [Required(ErrorMessage = "Vui lòng nhập số điện thoại")]
            [StringLength(20)]
            [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Số điện thoại phải bao gồm đúng 10 chữ số")]
            public string SoDienThoaiNhan { get; set; }

            public string? DienGiai { get; set; }

            [ForeignKey("MaPhieuTiepNhan")]
            public virtual PhieuTiepNhan PhieuTiepNhan { get; set; }

            [ForeignKey("MaNhanVien")]
            public virtual NhanVien NhanVien { get; set; }

            public virtual ICollection<ChiTietPhieuXuatTra> ChiTietPhieuXuatTras { get; set; } = new List<ChiTietPhieuXuatTra>();
        }
    }