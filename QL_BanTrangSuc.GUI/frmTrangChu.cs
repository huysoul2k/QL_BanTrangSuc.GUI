using System;
using System.Drawing;
using System.Windows.Forms;

namespace QL_BanTrangSuc.GUI
{
    public partial class frmTrangChu : Form
    {
        private string username;

        public frmTrangChu()
        {
            InitializeComponent();
        }

        public frmTrangChu(string tenNV)
        {
            InitializeComponent();
            username = tenNV;
            lblUser.Text = "Xin chào, " + tenNV + "!";
        }

        private void frmTrangChu_Load(object sender, EventArgs e)
        {
            this.IsMdiContainer = true;
            try { lblUser.Text = "Xin chào, " + username + "!"; } catch { }

            foreach (Control ctl in this.Controls)
            {
                if (ctl is MdiClient mdiClient)
                {
                    try
                    {
                        Image img = Image.FromFile(@"C:\Users\Admin\Pictures\TrangSuc.jpg");
                        Bitmap bmp = new Bitmap(img, new Size(this.Width, this.Height + 100)); // kéo cao thêm 100px
                        mdiClient.BackgroundImage = bmp;
                        mdiClient.BackgroundImageLayout = ImageLayout.Stretch;
                    }
                    catch { }
                    break;
                }
            }
        }

        private void OpenForm<T>() where T : Form, new()
        {
            foreach (Form f in this.MdiChildren)
            {
                if (f is T)
                {
                    f.Activate();
                    return;
                }
            }
            T frm = new T();
            frm.MdiParent = this;
            frm.Show();
        }

        private void mnuSanPham_Click(object sender, EventArgs e)
        {
            OpenForm<frmQuanLySanPham>();
        }

        private void mnuKhachHang_Click(object sender, EventArgs e)
        {
            frmKhachHang f = new frmKhachHang();
            f.MdiParent = this;
            f.Show();
        }

        private void mnuNhanVien_Click(object sender, EventArgs e)
        {
            frmQuanLyNhanVien f = new frmQuanLyNhanVien();
            f.MdiParent = this;
            f.Show();
        }

        private void mnuHoaDon_Click(object sender, EventArgs e)
        {
            frmLapHoaDon f = new frmLapHoaDon();
            f.MdiParent = this;
            f.Show();
        }

        private void mnuBaoCao_Click(object sender, EventArgs e)
        {
            frmBaoCao f = new frmBaoCao();
            f.MdiParent = this;
            f.Show();
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show("Bạn có chắc muốn đăng xuất không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.Yes)
            {
                this.Hide();
                frmDangNhap dn = new frmDangNhap();
                dn.FormClosed += (s, args) => this.Close();
                dn.Show();
            }
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void mnuTrangSuc_Click(object sender, EventArgs e)
        {
            foreach (Form f in this.MdiChildren)
            {
                if (f is frmQuanLyLoaiTrangSuc)
                {
                    f.Activate();
                    return;
                }
            }
            frmQuanLyLoaiTrangSuc frm = new frmQuanLyLoaiTrangSuc();
            frm.MdiParent = this;
            frm.Show();
        }

        private void mnuQLHD_Click(object sender, EventArgs e)
        {
            OpenForm<frmQuanLyHoaDon>();
        }
    }
}
