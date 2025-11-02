using QL_BanTrangSuc.DAL.Models;
using System;
using System.Windows.Forms;
using QL_BanTrangSuc.BLL;

namespace QL_BanTrangSuc.GUI
{
    public partial class frmQuanLyLoaiTrangSuc : Form
    {
        LoaiTrangSucBLL loaiBLL = new LoaiTrangSucBLL();
        bool themMoi = false;

        public frmQuanLyLoaiTrangSuc()
        {
            InitializeComponent();
            HienThiLoai();
        }

        void HienThiLoai()
        {
            dgvQuanLyLoaiTrangSuc.AutoGenerateColumns = false;
            dgvQuanLyLoaiTrangSuc.DataSource = loaiBLL.GetAll();
            dgvQuanLyLoaiTrangSuc.Columns.Clear();

            DataGridViewTextBoxColumn colMaLoai = new DataGridViewTextBoxColumn();
            colMaLoai.HeaderText = "Mã Loại";
            colMaLoai.DataPropertyName = "MaLoai";
            colMaLoai.Name = "MaLoai";
            colMaLoai.Width = 120;
            colMaLoai.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvQuanLyLoaiTrangSuc.Columns.Add(colMaLoai);

            DataGridViewTextBoxColumn colTenLoai = new DataGridViewTextBoxColumn();
            colTenLoai.HeaderText = "Tên Loại Trang Sức";
            colTenLoai.DataPropertyName = "TenLoai";
            colTenLoai.Name = "TenLoai";
            colTenLoai.Width = 250;
            colTenLoai.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvQuanLyLoaiTrangSuc.Columns.Add(colTenLoai);

            dgvQuanLyLoaiTrangSuc.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dgvQuanLyLoaiTrangSuc.RowTemplate.Height = 28;
            dgvQuanLyLoaiTrangSuc.AutoResizeColumns();
        }

        void ClearForm()
        {
            txtMaLoai.Text = "";
            txtTenLoai.Text = "";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            themMoi = true;
            ClearForm();
            txtMaLoai.Enabled = true;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvQuanLyLoaiTrangSuc.CurrentRow != null)
            {
                txtMaLoai.Text = dgvQuanLyLoaiTrangSuc.CurrentRow.Cells["MaLoai"].Value.ToString();
                txtTenLoai.Text = dgvQuanLyLoaiTrangSuc.CurrentRow.Cells["TenLoai"].Value.ToString();
                txtMaLoai.Enabled = false;
                themMoi = false;
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            LoaiTrangSuc loai = new LoaiTrangSuc
            {
                MaLoai = txtMaLoai.Text.Trim(),
                TenLoai = txtTenLoai.Text.Trim()
            };

            if (themMoi) loaiBLL.Them(loai);
            else loaiBLL.Sua(loai);

            HienThiLoai();
            ClearForm();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvQuanLyLoaiTrangSuc.CurrentRow != null)
            {
                string maLoai = dgvQuanLyLoaiTrangSuc.CurrentRow.Cells["MaLoai"].Value.ToString();
                if (MessageBox.Show("Bạn có chắc muốn xóa loại này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    loaiBLL.Xoa(maLoai);
                    HienThiLoai();
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvQuanLyLoaiTrangSuc_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMaLoai.Text = dgvQuanLyLoaiTrangSuc.Rows[e.RowIndex].Cells["MaLoai"].Value.ToString();
                txtTenLoai.Text = dgvQuanLyLoaiTrangSuc.Rows[e.RowIndex].Cells["TenLoai"].Value.ToString();
            }
        }
    }
}
