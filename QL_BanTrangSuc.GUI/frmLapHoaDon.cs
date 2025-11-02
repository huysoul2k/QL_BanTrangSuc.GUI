using QL_BanTrangSuc.BLL;
using QL_BanTrangSuc.DAL.Models;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace QL_BanTrangSuc.GUI
{
    public partial class frmLapHoaDon : Form
    {
        // BLL
        KhachHangBLL khBLL = new KhachHangBLL();
        NhanVienBLL nvBLL = new NhanVienBLL();
        SanPhamBLL spBLL = new SanPhamBLL();
        HoaDonBLL hdBLL = new HoaDonBLL();
        ChiTietHoaDonBLL cthdBLL = new ChiTietHoaDonBLL();

        DataTable dtCTHD = new DataTable();

        public frmLapHoaDon()
        {
            InitializeComponent();
            LoadComboBox();
            KhoiTaoBangCTHD();
        }

        void LoadComboBox()
        {
            try
            {
                // === Khách hàng ===
                var dsKH = khBLL.GetAll();
                cboKH.DataSource = dsKH;
                cboKH.DisplayMember = "HoTen";
                cboKH.ValueMember = "MaKH";
                cboKH.SelectedIndex = dsKH.Any() ? 0 : -1;

                // === Nhân viên ===
                var dsNV = nvBLL.GetAll();
                cboNV.DataSource = dsNV;
                cboNV.DisplayMember = "HoTen";
                cboNV.ValueMember = "MaNV";
                cboNV.SelectedIndex = dsNV.Any() ? 0 : -1;

                // === Sản phẩm ===
                var dsSP = spBLL.GetAll();
                cboSanPham.DataSource = dsSP;
                cboSanPham.DisplayMember = "TenSP";
                cboSanPham.ValueMember = "MaSP";
                cboSanPham.SelectedIndex = dsSP.Any() ? 0 : -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi load dữ liệu: " + ex.Message);
            }
        }

        void KhoiTaoBangCTHD()
        {
            dtCTHD.Columns.Add("MaSP");
            dtCTHD.Columns.Add("TenSP");
            dtCTHD.Columns.Add("SoLuong", typeof(int));
            dtCTHD.Columns.Add("DonGiaBan", typeof(decimal));

            dgvChiTietHoaDon.DataSource = dtCTHD;
            dgvChiTietHoaDon.AutoGenerateColumns = true;
            dgvChiTietHoaDon.AllowUserToAddRows = false;
            dgvChiTietHoaDon.EditMode = DataGridViewEditMode.EditOnEnter;
        }

        private void btnThemCT_Click(object sender, EventArgs e)
        {
            if (cboSanPham.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm!");
                return;
            }

            if (!int.TryParse(txtSoLuong.Text, out int soLuong) || soLuong <= 0)
            {
                MessageBox.Show("Số lượng không hợp lệ!");
                return;
            }

            if (!decimal.TryParse(txtDonGiaBan.Text, out decimal donGia) || donGia <= 0)
            {
                MessageBox.Show("Đơn giá không hợp lệ!");
                return;
            }

            string maSP = cboSanPham.SelectedValue.ToString();
            string tenSP = cboSanPham.Text;

            // Kiểm tra trùng sản phẩm
            var existing = dtCTHD.Rows.Cast<DataRow>().FirstOrDefault(r => r["MaSP"].ToString() == maSP);
            if (existing != null)
            {
                existing["SoLuong"] = (int)existing["SoLuong"] + soLuong;
            }
            else
            {
                dtCTHD.Rows.Add(maSP, tenSP, soLuong, donGia);
            }

            TinhTongTien();
            txtSoLuong.Clear();
            txtDonGiaBan.Clear();
        }

        private void btnXoaCT_Click(object sender, EventArgs e)
        {
            if (dgvChiTietHoaDon.CurrentRow != null)
            {
                dgvChiTietHoaDon.Rows.RemoveAt(dgvChiTietHoaDon.CurrentRow.Index);
                TinhTongTien();
            }
        }

        void TinhTongTien()
        {
            decimal tong = 0;
            foreach (DataRow row in dtCTHD.Rows)
            {
                tong += Convert.ToInt32(row["SoLuong"]) * Convert.ToDecimal(row["DonGiaBan"]);
            }
            txtTongTien.Text = tong.ToString("N0");
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtMaHD.Text))
                {
                    MessageBox.Show("Vui lòng nhập mã hóa đơn!");
                    return;
                }

                if (cboKH.SelectedValue == null || cboNV.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn khách hàng và nhân viên!");
                    return;
                }

                if (dtCTHD.Rows.Count == 0)
                {
                    MessageBox.Show("Chưa có sản phẩm nào trong hóa đơn!");
                    return;
                }

                decimal tongTien = dtCTHD.AsEnumerable().Sum(r => Convert.ToInt32(r["SoLuong"]) * Convert.ToDecimal(r["DonGiaBan"]));

                HoaDon hd = new HoaDon
                {
                    MaHD = txtMaHD.Text.Trim(),
                    MaKH = cboKH.SelectedValue.ToString(),
                    MaNV = cboNV.SelectedValue.ToString(),
                    NgayLap = dtpNgayLap.Value,
                    TongTien = tongTien
                };

                hdBLL.Them(hd);

                foreach (DataRow row in dtCTHD.Rows)
                {
                    ChiTietHoaDon ct = new ChiTietHoaDon
                    {
                        MaHD = hd.MaHD,
                        MaSP = row["MaSP"].ToString(),
                        SoLuongBan = Convert.ToInt32(row["SoLuong"]),
                        DonGiaBan = Convert.ToDecimal(row["DonGiaBan"])
                    };
                    cthdBLL.Them(ct);
                }

                MessageBox.Show("Lưu hóa đơn thành công!");
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu hóa đơn: " + ex.Message);
            }
        }

        void ClearForm()
        {
            txtMaHD.Clear();
            txtTongTien.Clear();
            dtCTHD.Rows.Clear();
            cboKH.SelectedIndex = 0;
            cboNV.SelectedIndex = 0;
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
