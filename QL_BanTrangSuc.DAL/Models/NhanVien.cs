using QL_BanTrangSuc.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

[Table("NhanVien")]
public partial class NhanVien
{
    public NhanVien()
    {
        HoaDon = new HashSet<HoaDon>();
    }

    [Key]
    [StringLength(10)]
    public string MaNV { get; set; }

    [Required]
    [StringLength(100)]
    public string HoTen { get; set; }

    [Column(TypeName = "date")]
    public DateTime? NgaySinh { get; set; }

    [StringLength(10)]
    public string GioiTinh { get; set; }

    [Required]
    [StringLength(10)]
    public string MaCV { get; set; }

    public decimal? Luong { get; set; }

    [Required]
    [StringLength(50)]
    public string TaiKhoan { get; set; }

    [Required]
    [StringLength(100)]
    public string MatKhau { get; set; }

    public virtual ChucVu ChucVu { get; set; }

    public virtual ICollection<HoaDon> HoaDon { get; set; }
}
