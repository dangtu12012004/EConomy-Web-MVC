using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HacomShop.Web.Models
{
    public class ChiTietSuaChuaDichVu
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string MaPhieuSuaChua { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên hạng mục sửa chữa")]
        [StringLength(255)]
        public string TenHangMuc { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập số lượng")]
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
        public int SoLuong { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập đơn giá")]
        [Range(0, double.MaxValue, ErrorMessage = "Đơn giá không được là số âm")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal DonGia { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal ThanhTien { get; set; }

        [ForeignKey("MaPhieuSuaChua")]
        public virtual PhieuSuaChuaDichVu PhieuSuaChuaDichVu { get; set; }
    }
}