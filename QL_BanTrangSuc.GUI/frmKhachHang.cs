using QL_BanTrangSuc.BLL;
using QL_BanTrangSuc.DAL.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QL_BanTrangSuc.GUI
{
    public partial class frmKhachHang : Form
    {
        KhachHangBLL khBLL = new KhachHangBLL();
        bool themMoi = false;

        public frmKhachHang()
        {
            InitializeComponent();
            HienThiKhachHang();
        }

        void HienThiKhachHang()
        {
            var data = khBLL.GetAll()
                            .Select(kh => new
                            {
                                kh.MaKH,
                                kh.HoTen,
                                kh.SDT,
                                kh.DiaChi
                            })
                            .ToList();

            dgvKhachHang.DataSource = data;
            dgvKhachHang.Columns["MaKH"].HeaderText = "Mã KH";
            dgvKhachHang.Columns["HoTen"].HeaderText = "Họ Tên";
            dgvKhachHang.Columns["SDT"].HeaderText = "Số Điện Thoại";
            dgvKhachHang.Columns["DiaChi"].HeaderText = "Địa Chỉ";

            dgvKhachHang.Columns["MaKH"].Width = 120;
            dgvKhachHang.Columns["HoTen"].Width = 180;
            dgvKhachHang.Columns["SDT"].Width = 150;
            dgvKhachHang.Columns["DiaChi"].Width = 200;
        }

        void ClearForm()
        {
            txtMaKH.Text = "";
            txtHoTen.Text = "";
            txtSDT.Text = "";
            txtDiaChi.Text = "";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            themMoi = true;
            ClearForm();
            txtMaKH.Enabled = true;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvKhachHang.CurrentRow != null)
            {
                txtMaKH.Text = dgvKhachHang.CurrentRow.Cells["MaKH"].Value.ToString();
                txtHoTen.Text = dgvKhachHang.CurrentRow.Cells["HoTen"].Value.ToString();
                txtSDT.Text = dgvKhachHang.CurrentRow.Cells["SDT"].Value.ToString();
                txtDiaChi.Text = dgvKhachHang.CurrentRow.Cells["DiaChi"].Value.ToString();
                txtMaKH.Enabled = false;
                themMoi = false;
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            KhachHang kh = new KhachHang
            {
                MaKH = txtMaKH.Text.Trim(),
                HoTen = txtHoTen.Text.Trim(),
                SDT = txtSDT.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim()
            };

            if (themMoi) khBLL.Them(kh);
            else khBLL.Sua(kh);

            HienThiKhachHang();
            ClearForm();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvKhachHang.CurrentRow != null)
            {
                string maKH = dgvKhachHang.CurrentRow.Cells["MaKH"].Value.ToString();
                if (MessageBox.Show("Xóa khách hàng này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    khBLL.Xoa(maKH);
                    HienThiKhachHang();
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMaKH.Text = dgvKhachHang.Rows[e.RowIndex].Cells["MaKH"].Value.ToString();
                txtHoTen.Text = dgvKhachHang.Rows[e.RowIndex].Cells["HoTen"].Value.ToString();
                txtSDT.Text = dgvKhachHang.Rows[e.RowIndex].Cells["SDT"].Value.ToString();
                txtDiaChi.Text = dgvKhachHang.Rows[e.RowIndex].Cells["DiaChi"].Value.ToString();
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtHoTen.Text.Trim();
            var data = khBLL.TimKiem(keyword)
                            .Select(kh => new
                            {
                                kh.MaKH,
                                kh.HoTen,
                                kh.SDT,
                                kh.DiaChi
                            })
                            .ToList();

            dgvKhachHang.DataSource = data;
        }
    }
}
