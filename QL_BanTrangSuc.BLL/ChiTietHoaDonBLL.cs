using QL_BanTrangSuc.DAL.Models;
using System;
using System.Data;
using System.Linq;

namespace QL_BanTrangSuc.BLL
{
    public class ChiTietHoaDonBLL
    {
        TrangSucConnect db = new TrangSucConnect();

        public void Them(ChiTietHoaDon cthd)
        {
            db.ChiTietHoaDon.Add(cthd);
            db.SaveChanges();
        }

        public void Xoa(string maHD, string maSP)
        {
            var cthd = db.ChiTietHoaDon.FirstOrDefault(x => x.MaHD == maHD && x.MaSP == maSP);
            if (cthd != null)
            {
                db.ChiTietHoaDon.Remove(cthd);
                db.SaveChanges();
            }
        }

        public decimal TinhTongTien(string maHD)
        {
            return db.ChiTietHoaDon
                     .Where(ct => ct.MaHD == maHD)
                     .Sum(ct => ct.SoLuong * ct.DonGiaBan);
        }

        public DataTable GetAllChiTiet()
        {
            var query = from c in db.ChiTietHoaDon
                        join s in db.SanPham on c.MaSP equals s.MaSP into sp
                        from s in sp.DefaultIfEmpty()
                        join h in db.HoaDon on c.MaHD equals h.MaHD into hd
                        from h in hd.DefaultIfEmpty()
                        select new
                        {
                            MaHD = c.MaHD ?? "",
                            MaSP = c.MaSP ?? "",
                            TenSP = s != null ? s.TenSP : "",
                            SoLuong = c.SoLuongBan,
                            DonGiaBan = c.DonGiaBan,
                            MaKH = h != null ? h.MaKH : "",
                            MaNV = h != null ? h.MaNV : "",
                            NgayLap = h != null ? h.NgayLap : (DateTime?)DateTime.MinValue
                        };

            DataTable dt = new DataTable();
            dt.Columns.Add("MaHD", typeof(string));
            dt.Columns.Add("MaSP", typeof(string));
            dt.Columns.Add("TenSP", typeof(string));
            dt.Columns.Add("SoLuong", typeof(int));
            dt.Columns.Add("DonGiaBan", typeof(decimal));
            dt.Columns.Add("MaKH", typeof(string));
            dt.Columns.Add("MaNV", typeof(string));
            dt.Columns.Add("NgayLap", typeof(DateTime));

            foreach (var item in query.ToList())
            {
                dt.Rows.Add(item.MaHD, item.MaSP, item.TenSP, item.SoLuong, item.DonGiaBan, item.MaKH, item.MaNV, item.NgayLap);
            }

            return dt;
        }
    }
}
