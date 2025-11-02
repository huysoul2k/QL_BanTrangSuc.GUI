using QL_BanTrangSuc.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QL_BanTrangSuc.BLL
{
    internal class BaoCaoThongKeBLL
    {
        TrangSucConnect db = new TrangSucConnect();

        public decimal TinhTongDoanhThu(DateTime tuNgay, DateTime denNgay)
        {
            return db.HoaDon
                     .Where(h => h.NgayLap >= tuNgay && h.NgayLap <= denNgay)
                     .Sum(h => (decimal?)h.TongTien) ?? 0;
        }

        public List<SanPham> SanPhamBanChay(int top = 5)
        {
            var query = db.ChiTietHoaDon
                          .GroupBy(ct => ct.MaSP)
                          .Select(g => new
                          {
                              MaSP = g.Key,
                              TongSL = g.Sum(x => x.SoLuong)
                          })
                          .OrderByDescending(g => g.TongSL)
                          .Take(top)
                          .ToList();

            return query.Select(q => db.SanPham.Find(q.MaSP)).ToList();
        }
    }
}
