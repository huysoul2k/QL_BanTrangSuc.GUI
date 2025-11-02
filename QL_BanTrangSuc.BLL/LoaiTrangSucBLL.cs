using QL_BanTrangSuc.DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace QL_BanTrangSuc.BLL
{
    public class LoaiTrangSucBLL
    {
        TrangSucConnect db = new TrangSucConnect();

        public List<LoaiTrangSuc> GetAll()
        {
            return db.LoaiTrangSuc.ToList();
        }

        public void Them(LoaiTrangSuc loai)
        {
            db.LoaiTrangSuc.Add(loai);
            db.SaveChanges();
        }

        public void Sua(LoaiTrangSuc loai)
        {
            var old = db.LoaiTrangSuc.Find(loai.MaLoai);
            if (old != null)
            {
                db.Entry(old).CurrentValues.SetValues(loai);
                db.SaveChanges();
            }
        }

        public void Xoa(string maLoai)
        {
            var loai = db.LoaiTrangSuc.Find(maLoai);
            if (loai != null)
            {
                db.LoaiTrangSuc.Remove(loai);
                db.SaveChanges();
            }
        }
    }
}
