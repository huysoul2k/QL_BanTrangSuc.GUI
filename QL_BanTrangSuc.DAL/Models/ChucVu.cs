namespace QL_BanTrangSuc.DAL.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("ChucVu")]
    public partial class ChucVu
    {
        public ChucVu()
        {
            NhanVien = new HashSet<NhanVien>();
        }

        [Key]
        [StringLength(10)]
        public string MaCV { get; set; }

        [Required]
        [StringLength(50)]
        public string TenCV { get; set; }

        public virtual ICollection<NhanVien> NhanVien { get; set; }
    }
}
