using QL_BanTrangSuc.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace QL_BanTrangSuc.BLL
{
    public class NhanVienBLL
    {
        TrangSucConnect db = new TrangSucConnect();

        public bool DangNhap(string user, string pass)
        {
            return db.NhanVien.Any(nv => nv.TaiKhoan == user && nv.MatKhau == pass);
        }

        public static string GetTenTheoTaiKhoan(string user)
        {
            using (var db = new TrangSucConnect())
            {
                var nv = db.NhanVien.FirstOrDefault(x => x.TaiKhoan == user);
                return nv != null ? nv.HoTen : "";
            }
        }

        public List<NhanVien> GetAll()
        {
            return db.NhanVien.ToList();
        }

        public void Them(NhanVien nv)
        {
            db.NhanVien.Add(nv);
            db.SaveChanges();
        }

        public void Sua(NhanVien nv)
        {
            var old = db.NhanVien.Find(nv.MaNV);
            if (old != null)
            {
                db.Entry(old).CurrentValues.SetValues(nv);
                db.SaveChanges();
            }
        }

        public void Xoa(string maNV)
        {
            var nv = db.NhanVien.Find(maNV);
            if (nv != null)
            {
                db.NhanVien.Remove(nv);
                db.SaveChanges();
            }
        }

        public List<NhanVien> TimKiem(string keyword)
        {
            return db.NhanVien
                     .Where(nv => nv.HoTen.Contains(keyword) || nv.MaNV.Contains(keyword))
                     .ToList();
        }
    }
}
