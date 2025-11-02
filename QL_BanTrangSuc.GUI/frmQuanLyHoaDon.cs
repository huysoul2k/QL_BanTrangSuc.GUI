using System;
using System.Linq;
using System.Windows.Forms;
using QL_BanTrangSuc.DAL.Models;
using QL_BanTrangSuc.BLL;

namespace QL_BanTrangSuc.GUI
{
    public partial class frmQuanLyHoaDon : Form
    {
        HoaDonBLL hoaDonBLL = new HoaDonBLL();
        bool themMoi = false;

        public frmQuanLyHoaDon()
        {
            InitializeComponent();
            HienThiHoaDon();
        }

        void HienThiHoaDon()
        {
            dgvHoaDon.AutoGenerateColumns = false;
            dgvHoaDon.DataSource = hoaDonBLL.GetAll();
            dgvHoaDon.Columns.Clear();

            DataGridViewTextBoxColumn colMaHD = new DataGridViewTextBoxColumn();
            colMaHD.HeaderText = "Mã HĐ";
            colMaHD.DataPropertyName = "MaHD";
            colMaHD.Width = 80;
            dgvHoaDon.Columns.Add(colMaHD);

            DataGridViewTextBoxColumn colNgayLap = new DataGridViewTextBoxColumn();
            colNgayLap.HeaderText = "Ngày Lập";
            colNgayLap.DataPropertyName = "NgayLap";
            colNgayLap.Width = 120;
            dgvHoaDon.Columns.Add(colNgayLap);

            DataGridViewTextBoxColumn colMaKH = new DataGridViewTextBoxColumn();
            colMaKH.HeaderText = "Mã KH";
            colMaKH.DataPropertyName = "MaKH";
            colMaKH.Width = 80;
            dgvHoaDon.Columns.Add(colMaKH);

            DataGridViewTextBoxColumn colMaNV = new DataGridViewTextBoxColumn();
            colMaNV.HeaderText = "Mã NV";
            colMaNV.DataPropertyName = "MaNV";
            colMaNV.Width = 80;
            dgvHoaDon.Columns.Add(colMaNV);

            DataGridViewTextBoxColumn colTongTien = new DataGridViewTextBoxColumn();
            colTongTien.HeaderText = "Tổng Tiền";
            colTongTien.DataPropertyName = "TongTien";
            colTongTien.Width = 120;
            dgvHoaDon.Columns.Add(colTongTien);

            dgvHoaDon.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            dgvHoaDon.RowTemplate.Height = 28;
        }

        void ClearForm()
        {
            txtMaHD.Text = "";
            txtMaKH.Text = "";
            txtMaNV.Text = "";
            txtTongTien.Text = "";
            dtpNgayLap.Value = DateTime.Now;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            themMoi = true;
            ClearForm();
            txtMaHD.Enabled = true;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.CurrentRow != null)
            {
                txtMaHD.Text = dgvHoaDon.CurrentRow.Cells["MaHD"].Value.ToString();
                dtpNgayLap.Value = Convert.ToDateTime(dgvHoaDon.CurrentRow.Cells["NgayLap"].Value);
                txtMaKH.Text = dgvHoaDon.CurrentRow.Cells["MaKH"].Value.ToString();
                txtMaNV.Text = dgvHoaDon.CurrentRow.Cells["MaNV"].Value.ToString();
                txtTongTien.Text = dgvHoaDon.CurrentRow.Cells["TongTien"].Value.ToString();
                txtMaHD.Enabled = false;
                themMoi = false;
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            HoaDon hd = new HoaDon
            {
                MaHD = txtMaHD.Text.Trim(),
                NgayLap = dtpNgayLap.Value,
                MaKH = txtMaKH.Text.Trim(),
                MaNV = txtMaNV.Text.Trim(),
                TongTien = hoaDonBLL.TinhTongTien(txtMaHD.Text.Trim())
            };

            if (themMoi) hoaDonBLL.Them(hd);
            else hoaDonBLL.Sua(hd);

            HienThiHoaDon();
            ClearForm();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvHoaDon.CurrentRow != null)
            {
                string maHD = dgvHoaDon.CurrentRow.Cells["MaHD"].Value.ToString();
                if (MessageBox.Show("Xóa hóa đơn này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    hoaDonBLL.Xoa(maHD);
                    HienThiHoaDon();
                }
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMaHD.Text = dgvHoaDon.Rows[e.RowIndex].Cells["MaHD"].Value.ToString();
                dtpNgayLap.Value = Convert.ToDateTime(dgvHoaDon.Rows[e.RowIndex].Cells["NgayLap"].Value);
                txtMaKH.Text = dgvHoaDon.Rows[e.RowIndex].Cells["MaKH"].Value.ToString();
                txtMaNV.Text = dgvHoaDon.Rows[e.RowIndex].Cells["MaNV"].Value.ToString();
                txtTongTien.Text = dgvHoaDon.Rows[e.RowIndex].Cells["TongTien"].Value.ToString();
            }
        }
    }
}
