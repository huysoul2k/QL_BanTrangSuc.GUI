using QL_BanTrangSuc.DAL.Models;
using System;
using System.Linq;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace QL_BanTrangSuc.GUI
{
    public partial class frmBaoCao : Form
    {
        TrangSucConnect db = new TrangSucConnect();

        public frmBaoCao()
        {
            InitializeComponent();
        }

        private void frmBaoCao_Load(object sender, EventArgs e)
        {
            cboKH.DataSource = db.KhachHang.Select(kh => new { kh.MaKH, kh.HoTen }).ToList();
            cboKH.DisplayMember = "HoTen";
            cboKH.ValueMember = "MaKH";
            cboKH.SelectedIndex = -1;

            cboNV.DataSource = db.NhanVien.Select(nv => new { nv.MaNV, nv.HoTen }).ToList();
            cboNV.DisplayMember = "HoTen";
            cboNV.ValueMember = "MaNV";
            cboNV.SelectedIndex = -1;

            LoadData();
        }

        private void LoadData()
        {
            var ds = db.HoaDon
                .Select(hd => new
                {
                    hd.MaHD,
                    KhachHang = hd.KhachHang.HoTen,
                    NhanVien = hd.NhanVien.HoTen,
                    hd.NgayLap,
                    hd.TongTien
                })
                .ToList();

            dgvBaoCao.DataSource = ds;
            txtTongTienBaoCao.Text = ds.Sum(hd => (decimal?)hd.TongTien ?? 0).ToString("N0");
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            string maKH = cboKH.SelectedIndex != -1 ? cboKH.SelectedValue.ToString() : null;
            string maNV = cboNV.SelectedIndex != -1 ? cboNV.SelectedValue.ToString() : null;
            string maHD = txtMaHD.Text.Trim();
            DateTime ngayLap = dtpNgayLap.Value.Date;

            var ds = db.HoaDon
                .AsEnumerable()
                .Where(hd =>
                    (string.IsNullOrEmpty(maHD) || hd.MaHD.Contains(maHD)) &&
                    (maKH == null || hd.MaKH == maKH) &&
                    (maNV == null || hd.MaNV == maNV) &&
                    (hd.NgayLap.HasValue && hd.NgayLap.Value.Date == ngayLap)
                )
                .Select(hd => new
                {
                    hd.MaHD,
                    KhachHang = hd.KhachHang?.HoTen,
                    NhanVien = hd.NhanVien?.HoTen,
                    hd.NgayLap,
                    hd.TongTien
                })
                .ToList();

            dgvBaoCao.DataSource = ds;
            txtTongTienBaoCao.Text = ds.Sum(hd => (decimal?)hd.TongTien ?? 0).ToString("N0");
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtMaHD.Clear();
            cboKH.SelectedIndex = -1;
            cboNV.SelectedIndex = -1;
            dtpNgayLap.Value = DateTime.Today;
            LoadData();
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (dgvBaoCao.Rows.Count == 0) return;

            var app = new Excel.Application();
            var wb = app.Workbooks.Add();
            var ws = (Excel.Worksheet)wb.ActiveSheet;

            for (int i = 0; i < dgvBaoCao.Columns.Count; i++)
                ws.Cells[1, i + 1] = dgvBaoCao.Columns[i].HeaderText;

            for (int i = 0; i < dgvBaoCao.Rows.Count; i++)
                for (int j = 0; j < dgvBaoCao.Columns.Count; j++)
                    ws.Cells[i + 2, j + 1] = dgvBaoCao.Rows[i].Cells[j].Value?.ToString();

            app.Visible = true;
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Tính năng In sẽ được cập nhật sau!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
