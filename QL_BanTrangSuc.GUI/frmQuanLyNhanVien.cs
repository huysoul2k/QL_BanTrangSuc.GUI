using QL_BanTrangSuc.BLL;
using QL_BanTrangSuc.DAL.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QL_BanTrangSuc.GUI
{
    public partial class frmQuanLyNhanVien : Form
    {
        NhanVienBLL nvBLL = new NhanVienBLL();
        bool themMoi = false;

        public frmQuanLyNhanVien()
        {
            InitializeComponent();
            HienThiNhanVien();
        }

        void HienThiNhanVien()
        {
            var data = nvBLL.GetAll()
                            .Select(nv => new
                            {
                                nv.MaNV,
                                nv.HoTen,
                                nv.NgaySinh,
                                nv.GioiTinh,
                                nv.MaCV,
                                nv.Luong,
                                nv.TaiKhoan,
                                nv.MatKhau
                            })
                            .ToList();

            dgvNhanVien.DataSource = data;
            dgvNhanVien.Columns["MaNV"].HeaderText = "Mã NV";
            dgvNhanVien.Columns["HoTen"].HeaderText = "Họ Tên";
            dgvNhanVien.Columns["NgaySinh"].HeaderText = "Ngày Sinh";
            dgvNhanVien.Columns["GioiTinh"].HeaderText = "Giới Tính";
            dgvNhanVien.Columns["MaCV"].HeaderText = "Chức Vụ";
            dgvNhanVien.Columns["Luong"].HeaderText = "Lương";
            dgvNhanVien.Columns["TaiKhoan"].HeaderText = "Tài Khoản";
            dgvNhanVien.Columns["MatKhau"].HeaderText = "Mật Khẩu";

            dgvNhanVien.Columns["MaNV"].Width = 80;
            dgvNhanVien.Columns["HoTen"].Width = 150;
            dgvNhanVien.Columns["NgaySinh"].Width = 100;
            dgvNhanVien.Columns["GioiTinh"].Width = 80;
            dgvNhanVien.Columns["MaCV"].Width = 100;
            dgvNhanVien.Columns["Luong"].Width = 100;
            dgvNhanVien.Columns["TaiKhoan"].Width = 120;
            dgvNhanVien.Columns["MatKhau"].Width = 120;
        }

        void ClearForm()
        {
            txtMaNV.Text = "";
            txtHoTenNV.Text = "";
            txtNgaySinhNV.Text = "";
            txtGioiTinhNV.Text = "";
            txtChucVu.Text = "";
            txtLuongNV.Text = "";
            txtTaiKhoanNV.Text = "";
            txtMatKhauNV.Text = "";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            themMoi = true;
            ClearForm();
            txtMaNV.Enabled = true;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow != null)
            {
                txtMaNV.Text = dgvNhanVien.CurrentRow.Cells["MaNV"].Value.ToString();
                txtHoTenNV.Text = dgvNhanVien.CurrentRow.Cells["HoTen"].Value.ToString();
                txtNgaySinhNV.Text = dgvNhanVien.CurrentRow.Cells["NgaySinh"].Value.ToString();
                txtGioiTinhNV.Text = dgvNhanVien.CurrentRow.Cells["GioiTinh"].Value.ToString();
                txtChucVu.Text = dgvNhanVien.CurrentRow.Cells["MaCV"].Value.ToString();
                txtLuongNV.Text = dgvNhanVien.CurrentRow.Cells["Luong"].Value.ToString();
                txtTaiKhoanNV.Text = dgvNhanVien.CurrentRow.Cells["TaiKhoan"].Value.ToString();
                txtMatKhauNV.Text = dgvNhanVien.CurrentRow.Cells["MatKhau"].Value.ToString();
                txtMaNV.Enabled = false;
                themMoi = false;
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            NhanVien nv = new NhanVien
            {
                MaNV = txtMaNV.Text.Trim(),
                HoTen = txtHoTenNV.Text.Trim(),
                NgaySinh = DateTime.Parse(txtNgaySinhNV.Text.Trim()),
                GioiTinh = txtGioiTinhNV.Text.Trim(),
                MaCV = txtChucVu.Text.Trim(),
                Luong = decimal.Parse(txtLuongNV.Text.Trim()),
                TaiKhoan = txtTaiKhoanNV.Text.Trim(),
                MatKhau = txtMatKhauNV.Text.Trim()
            };

            if (themMoi) nvBLL.Them(nv);
            else nvBLL.Sua(nv);

            HienThiNhanVien();
            ClearForm();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow != null)
            {
                string maNV = dgvNhanVien.CurrentRow.Cells["MaNV"].Value.ToString();
                if (MessageBox.Show("Bạn có chắc muốn xóa nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    nvBLL.Xoa(maNV);
                    HienThiNhanVien();
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMaNV.Text = dgvNhanVien.Rows[e.RowIndex].Cells["MaNV"].Value.ToString();
                txtHoTenNV.Text = dgvNhanVien.Rows[e.RowIndex].Cells["HoTen"].Value.ToString();
                txtNgaySinhNV.Text = dgvNhanVien.Rows[e.RowIndex].Cells["NgaySinh"].Value.ToString();
                txtGioiTinhNV.Text = dgvNhanVien.Rows[e.RowIndex].Cells["GioiTinh"].Value.ToString();
                txtChucVu.Text = dgvNhanVien.Rows[e.RowIndex].Cells["MaCV"].Value.ToString();
                txtLuongNV.Text = dgvNhanVien.Rows[e.RowIndex].Cells["Luong"].Value.ToString();
                txtTaiKhoanNV.Text = dgvNhanVien.Rows[e.RowIndex].Cells["TaiKhoan"].Value.ToString();
                txtMatKhauNV.Text = dgvNhanVien.Rows[e.RowIndex].Cells["MatKhau"].Value.ToString();
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtHoTenNV.Text.Trim();
            var data = nvBLL.TimKiem(keyword)
                            .Select(nv => new
                            {
                                nv.MaNV,
                                nv.HoTen,
                                nv.NgaySinh,
                                nv.GioiTinh,
                                nv.MaCV,
                                nv.Luong,
                                nv.TaiKhoan,
                                nv.MatKhau
                            })
                            .ToList();

            dgvNhanVien.DataSource = data;
        }
    }
}
