using QL_BanTrangSuc.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QL_BanTrangSuc.DAL
{
    public class TrangSucDAL
    {
        private TrangSucConnect db = new TrangSucConnect();

        // === SAN PHAM ===
        public List<SanPham> GetSanPhams()
        {
            return db.SanPham.ToList();
        }

        public void AddSanPham(SanPham sp)
        {
            db.SanPham.Add(sp);
            db.SaveChanges();
        }

        public void UpdateSanPham(SanPham sp)
        {
            var old = db.SanPham.Find(sp.MaSP);
            if (old != null)
            {
                old.TenSP = sp.TenSP;
                old.MaLoai = sp.MaLoai;
                old.GiaBan = sp.GiaBan;
                old.SoLuongTon = sp.SoLuongTon;
                db.SaveChanges();
            }
        }

        public void DeleteSanPham(string maSP)
        {
            var sp = db.SanPham.Find(maSP);
            if (sp != null)
            {
                db.SanPham.Remove(sp);
                db.SaveChanges();
            }
        }
    }
}
