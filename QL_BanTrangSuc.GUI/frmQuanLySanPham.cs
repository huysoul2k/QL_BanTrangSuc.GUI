using QL_BanTrangSuc.BLL;
using QL_BanTrangSuc.DAL.Models;
using System;
using System.Windows.Forms;

namespace QL_BanTrangSuc.GUI
{
    public partial class frmQuanLySanPham : Form
    {
        SanPhamBLL spBLL = new SanPhamBLL();
        LoaiTrangSucBLL loaiBLL = new LoaiTrangSucBLL();
        bool themMoi = false;

        public frmQuanLySanPham()
        {
            InitializeComponent();
            LoadLoaiSP();
            HienThiSanPham();
        }

        void LoadLoaiSP()
        {
            cboMaLoai.DataSource = loaiBLL.GetAll();
            cboMaLoai.DisplayMember = "TenLoai";
            cboMaLoai.ValueMember = "MaLoai";
        }

        void HienThiSanPham()
        {
            dgvSanPham.DataSource = spBLL.GetAll();
        }

        void ClearForm()
        {
            txtMaSP.Text = "";
            txtTenSP.Text = "";
            cboMaLoai.SelectedIndex = -1;
            txtChatLieu.Text = "";
            txtTrongLuong.Text = "";
            txtGiaBan.Text = "";
            txtSoLuongTon.Text = "";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            themMoi = true;
            ClearForm();
            txtMaSP.Enabled = true;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvSanPham.CurrentRow != null)
            {
                txtMaSP.Text = dgvSanPham.CurrentRow.Cells["MaSP"].Value.ToString();
                txtTenSP.Text = dgvSanPham.CurrentRow.Cells["TenSP"].Value.ToString();
                cboMaLoai.SelectedValue = dgvSanPham.CurrentRow.Cells["MaLoai"].Value.ToString();
                txtChatLieu.Text = dgvSanPham.CurrentRow.Cells["ChatLieu"].Value.ToString();
                txtTrongLuong.Text = dgvSanPham.CurrentRow.Cells["TrongLuong"].Value.ToString();
                txtGiaBan.Text = dgvSanPham.CurrentRow.Cells["GiaBan"].Value.ToString();
                txtSoLuongTon.Text = dgvSanPham.CurrentRow.Cells["SoLuongTon"].Value.ToString();
                txtMaSP.Enabled = false;
                themMoi = false;
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            SanPham sp = new SanPham
            {
                MaSP = txtMaSP.Text.Trim(),
                TenSP = txtTenSP.Text.Trim(),
                MaLoai = cboMaLoai.SelectedValue.ToString(),
                ChatLieu = txtChatLieu.Text.Trim(),
                TrongLuong = decimal.Parse(txtTrongLuong.Text.Trim()),
                GiaBan = decimal.Parse(txtGiaBan.Text.Trim()),
                SoLuongTon = int.Parse(txtSoLuongTon.Text.Trim())
            };

            if (themMoi) spBLL.Them(sp);
            else spBLL.Sua(sp);

            HienThiSanPham();
            ClearForm();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSanPham.CurrentRow != null)
            {
                string maSP = dgvSanPham.CurrentRow.Cells["MaSP"].Value.ToString();
                if (MessageBox.Show("Bạn có chắc muốn xóa sản phẩm này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    spBLL.Xoa(maSP);
                    HienThiSanPham();
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvSanPham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMaSP.Text = dgvSanPham.Rows[e.RowIndex].Cells["MaSP"].Value.ToString();
                txtTenSP.Text = dgvSanPham.Rows[e.RowIndex].Cells["TenSP"].Value.ToString();
                cboMaLoai.SelectedValue = dgvSanPham.Rows[e.RowIndex].Cells["MaLoai"].Value.ToString();
                txtChatLieu.Text = dgvSanPham.Rows[e.RowIndex].Cells["ChatLieu"].Value.ToString();
                txtTrongLuong.Text = dgvSanPham.Rows[e.RowIndex].Cells["TrongLuong"].Value.ToString();
                txtGiaBan.Text = dgvSanPham.Rows[e.RowIndex].Cells["GiaBan"].Value.ToString();
                txtSoLuongTon.Text = dgvSanPham.Rows[e.RowIndex].Cells["SoLuongTon"].Value.ToString();
            }
        }
        private void dgvSanPham_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.ThrowException = false;
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string keyword = txtTenSP.Text.Trim();
            dgvSanPham.DataSource = spBLL.TimKiem(keyword);
        }
    }
}
