using QuanLyCuaHangTapHoa.Data;
using QuanLyCuaHangTapHoa.Reports;
using System;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyCuaHangTapHoa.Forms
{
    public partial class frmMain : Form
    {
        QLTHDbContext db = new QLTHDbContext();

        // Form con
        frmSanPham sanPham = null;
        frmKhachHang khachHang = null;
        frmNhanVien nhanVien = null;
        frmHoaDon hoaDon = null;
        frmPhieuNhap phieuNhap = null;
        frmThongKeSanPham thongKeSanPham = null;

        frmDangNhap dangNhap = null;

        string hoVaTenNhanVien = "";

        public frmMain()
        {
            InitializeComponent();
        }
        // ================= LOAD =================
        private void frmMain_Load(object sender, EventArgs e)
        {
            ChuaDangNhap();
            DangNhap();
        }
        // ================= MỞ FORM =================
        void MoSanPham()
        {
            if (sanPham == null || sanPham.IsDisposed)
            {
                sanPham = new frmSanPham();
                sanPham.MdiParent = this;
                sanPham.Show();
            }
            else sanPham.Activate();
        }

        void MoKhachHang()
        {
            if (khachHang == null || khachHang.IsDisposed)
            {
                khachHang = new frmKhachHang();
                khachHang.MdiParent = this;
                khachHang.Show();
            }
            else khachHang.Activate();
        }

        void MoNhanVien()
        {
            if (nhanVien == null || nhanVien.IsDisposed)
            {
                nhanVien = new frmNhanVien();
                nhanVien.MdiParent = this;
                nhanVien.Show();
            }
            else nhanVien.Activate();
        }

        void MoHoaDon()
        {
            if (hoaDon == null || hoaDon.IsDisposed)
            {
                hoaDon = new frmHoaDon();
                hoaDon.MdiParent = this;
                hoaDon.Show();
            }
            else hoaDon.Activate();
        }
        void MoThongKeSanPham()
        {
            if (thongKeSanPham == null || thongKeSanPham.IsDisposed)
            {
                thongKeSanPham = new frmThongKeSanPham();
                thongKeSanPham.MdiParent = this;
                thongKeSanPham.Show();
            }
            else thongKeSanPham.Activate();
        }
        void MoPhieuNhap()
        {
            if (phieuNhap == null || phieuNhap.IsDisposed)
            {
                phieuNhap = new frmPhieuNhap();
                phieuNhap.MdiParent = this;
                phieuNhap.Show();
            }
            else phieuNhap.Activate();
        }

        private void mnuSanPham_Click(object sender, EventArgs e) =>
            MoSanPham();

        private void mnuKhachHang_Click(object sender, EventArgs e)
        => MoKhachHang();

        private void mnuNhanVien_Click(object sender, EventArgs e)
        => MoNhanVien();

        private void mnuHoaDon_Click(object sender, EventArgs e)
        => MoHoaDon();

        private void mnuNhapHang_Click(object sender, EventArgs e)
        => MoPhieuNhap();

        // ================= ĐĂNG NHẬP =================
        private void DangNhap()
        {
        LamLai:
            if (dangNhap == null || dangNhap.IsDisposed)
                dangNhap = new frmDangNhap();

            if (dangNhap.ShowDialog() == DialogResult.OK)
            {
                string user = dangNhap.txtTenDangNhap.Text.Trim();
                string pass = dangNhap.txtMatKhau.Text.Trim();

                if (user == "")
                {
                    MessageBox.Show("Vui lòng nhập tài khoản!");
                    goto LamLai;
                }

                if (pass == "")
                {
                    MessageBox.Show("Vui lòng nhập mật khẩu!");
                    goto LamLai;
                }

                var nv = db.NhanVien.FirstOrDefault(x => x.TenDangNhap == user);

                if (nv == null)
                {
                    MessageBox.Show("Sai tài khoản!");
                    goto LamLai;
                }

                if (nv.MatKhau != pass)
                {
                    MessageBox.Show("Sai mật khẩu!");
                    goto LamLai;
                }

                hoVaTenNhanVien = nv.HoVaTen;

                if (nv.QuyenHan)
                    QuyenQuanLy();
                else
                    QuyenNhanVien();
            }
        }

        // ================= PHÂN QUYỀN =================
        void ChuaDangNhap()
        {
            mnuDangNhap.Enabled = true;
            mnuDangXuat.Enabled = false;

            mnuSanPham.Enabled = false;
            mnuKhachHang.Enabled = false;
            mnuNhanVien.Enabled = false;
            mnuHoaDon.Enabled = false;
            mnuPhieuNhap.Enabled = false;

            lblTrangThai.Text = "Chưa đăng nhập";
        }

        void QuyenQuanLy()
        {
            mnuDangNhap.Enabled = false;
            mnuDangXuat.Enabled = true;

            mnuSanPham.Enabled = true;
            mnuKhachHang.Enabled = true;
            mnuNhanVien.Enabled = true;
            mnuHoaDon.Enabled = true;
            mnuPhieuNhap.Enabled = true;

            lblTrangThai.Text = "Quản lý: " + hoVaTenNhanVien;
        }

        void QuyenNhanVien()
        {
            mnuDangNhap.Enabled = false;
            mnuDangXuat.Enabled = true;

            mnuSanPham.Enabled = false;
            mnuNhanVien.Enabled = false;

            mnuKhachHang.Enabled = true;
            mnuHoaDon.Enabled = true;
            mnuPhieuNhap.Enabled = true;

            lblTrangThai.Text = "Nhân viên: " + hoVaTenNhanVien;
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            foreach (Form f in this.MdiChildren)
                f.Close();

            ChuaDangNhap();
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lblLienKet_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://fit.agu.edu.vn",
                UseShellExecute = true
            });
        }

        private void mnuThongKeSanPham_Click(object sender, EventArgs e)
        {
            MoThongKeSanPham();
        }
    }

}
