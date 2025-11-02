using QL_BanTrangSuc.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QL_BanTrangSuc.BLL
{
    public class KhachHangBLL
    {
        TrangSucConnect db = new TrangSucConnect();

        public List<KhachHang> GetAll()
        {
            return db.KhachHang.ToList();
        }

        public void Them(KhachHang kh)
        {
            db.KhachHang.Add(kh);
            db.SaveChanges();
        }

        public void Sua(KhachHang kh)
        {
            var old = db.KhachHang.Find(kh.MaKH);
            if (old != null)
            {
                db.Entry(old).CurrentValues.SetValues(kh);
                db.SaveChanges();
            }
        }

        public void Xoa(string maKH)
        {
            var kh = db.KhachHang.Find(maKH);
            if (kh != null)
            {
                db.KhachHang.Remove(kh);
                db.SaveChanges();
            }
        }

        public List<KhachHang> TimKiem(string keyword)
        {
            return db.KhachHang
                .Where(k => k.HoTen.Contains(keyword) || k.SDT.Contains(keyword))
                .ToList();
        }
    }
}
