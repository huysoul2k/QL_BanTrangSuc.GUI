using QL_BanTrangSuc.DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace QL_BanTrangSuc.BLL
{
    public class SanPhamBLL
    {
        TrangSucConnect db = new TrangSucConnect();

        // ✅ Chỉ lấy cột cần thiết để tránh lỗi DataGridView
        public List<object> GetAll()
        {
            var list = db.SanPham
                .Select(sp => new
                {
                    sp.MaSP,
                    sp.TenSP,
                    sp.MaLoai,
                    sp.ChatLieu,
                    sp.TrongLuong,
                    sp.GiaBan,
                    sp.SoLuongTon
                })
                .ToList<object>();
            return list;
        }

        public SanPham GetById(string maSP)
        {
            return db.SanPham.FirstOrDefault(x => x.MaSP == maSP);
        }

        public void Add(SanPham sp)
        {
            db.SanPham.Add(sp);
            db.SaveChanges();
        }

        public void Update(SanPham sp)
        {
            var old = db.SanPham.Find(sp.MaSP);
            if (old != null)
            {
                db.Entry(old).CurrentValues.SetValues(sp);
                db.SaveChanges();
            }
        }

        public void Delete(string maSP)
        {
            var sp = db.SanPham.Find(maSP);
            if (sp != null)
            {
                db.SanPham.Remove(sp);
                db.SaveChanges();
            }
        }

        public List<object> Search(string keyword)
        {
            var list = db.SanPham
                .Where(sp => sp.TenSP.Contains(keyword))
                .Select(sp => new
                {
                    sp.MaSP,
                    sp.TenSP,
                    sp.MaLoai,
                    sp.ChatLieu,
                    sp.TrongLuong,
                    sp.GiaBan,
                    sp.SoLuongTon
                })
                .ToList<object>();
            return list;
        }

        public void Them(SanPham sp) => Add(sp);
        public void Sua(SanPham sp) => Update(sp);
        public void Xoa(string maSP) => Delete(maSP);
        public List<object> TimKiem(string keyword) => Search(keyword);
    }
}
