using QL_BanTrangSuc.DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace QL_BanTrangSuc.BLL
{
    public class HoaDonBLL
    {
        TrangSucConnect db = new TrangSucConnect();

        public List<HoaDon> GetAll()
        {
            return db.HoaDon.ToList();
        }

        public void Them(HoaDon hd)
        {
            db.HoaDon.Add(hd);
            db.SaveChanges();
        }

        public void Sua(HoaDon hd)
        {
            var old = db.HoaDon.Find(hd.MaHD);
            if (old != null)
            {
                db.Entry(old).CurrentValues.SetValues(hd);
                db.SaveChanges();
            }
        }

        public void Xoa(string maHD)
        {
            var hd = db.HoaDon.Find(maHD);
            if (hd != null)
            {
                db.HoaDon.Remove(hd);
                db.SaveChanges();
            }
        }

        public decimal TinhTongTien(string maHD)
        {
            var cthd = db.ChiTietHoaDon.Where(c => c.MaHD == maHD);
            if (!cthd.Any()) return 0;
            return cthd.Sum(c => c.SoLuong * c.DonGiaBan);
        }
    }
}
