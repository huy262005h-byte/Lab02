using System.Drawing;
using System.Windows.Forms;

namespace Lab02_04
{
    partial class frmTaiKhoan
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblSoTK;
        private Label lblTenKH;
        private Label lblDiaChi;
        private Label lblSoTien;
        private TextBox txtSoTK;
        private TextBox txtTenKH;
        private TextBox txtDiaChi;
        private TextBox txtSoTien;
        private Button btnThem;
        private Button btnXoa;
        private Button btnThoat;
        private ListView lvDanhSach;

        // Giao dịch
        private Label lblSoTienGD;
        private TextBox txtSoTienGD;
        private Button btnNap;
        private Button btnRut;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.lblSoTK = new Label();
            this.lblTenKH = new Label();
            this.lblDiaChi = new Label();
            this.lblSoTien = new Label();
            this.txtSoTK = new TextBox();
            this.txtTenKH = new TextBox();
            this.txtDiaChi = new TextBox();
            this.txtSoTien = new TextBox();
            this.btnThem = new Button();
            this.btnXoa = new Button();
            this.btnThoat = new Button();
            this.lvDanhSach = new ListView();

            this.lblSoTienGD = new Label();
            this.txtSoTienGD = new TextBox();
            this.btnNap = new Button();
            this.btnRut = new Button();

            this.SuspendLayout();

            // lblTitle
            this.lblTitle.Text = "QUẢN LÝ THÔNG TIN TÀI KHOẢN";
            this.lblTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            this.lblTitle.Location = new Point(150, 10);
            this.lblTitle.AutoSize = true;

            // lblSoTK
            this.lblSoTK.Text = "Số tài khoản:";
            this.lblSoTK.Location = new Point(30, 50);
            this.lblSoTK.AutoSize = true;

            // txtSoTK
            this.txtSoTK.Location = new Point(160, 47);
            this.txtSoTK.Size = new Size(250, 23);

            // lblTenKH
            this.lblTenKH.Text = "Tên khách hàng:";
            this.lblTenKH.Location = new Point(30, 80);
            this.lblTenKH.AutoSize = true;

            // txtTenKH
            this.txtTenKH.Location = new Point(160, 77);
            this.txtTenKH.Size = new Size(250, 23);

            // lblDiaChi
            this.lblDiaChi.Text = "Địa chỉ khách hàng:";
            this.lblDiaChi.Location = new Point(30, 110);
            this.lblDiaChi.AutoSize = true;

            // txtDiaChi
            this.txtDiaChi.Location = new Point(160, 107);
            this.txtDiaChi.Size = new Size(250, 23);

            // lblSoTien
            this.lblSoTien.Text = "Số tiền trong tài khoản:";
            this.lblSoTien.Location = new Point(30, 140);
            this.lblSoTien.AutoSize = true;

            // txtSoTien
            this.txtSoTien.Location = new Point(160, 137);
            this.txtSoTien.Size = new Size(250, 23);

            // btnThem
            this.btnThem.Text = "Thêm / Cập Nhật";
            this.btnThem.Location = new Point(30, 180);
            this.btnThem.Size = new Size(120, 30);
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);

            // btnXoa
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Location = new Point(170, 180);
            this.btnXoa.Size = new Size(80, 30);
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            // btnThoat
            this.btnThoat.Text = "Thoát";
            this.btnThoat.Location = new Point(260, 180);
            this.btnThoat.Size = new Size(80, 30);
            this.btnThoat.Click += new System.EventHandler(this.btnThoat_Click);

            // lvDanhSach
            this.lvDanhSach.Location = new Point(30, 230);
            this.lvDanhSach.Size = new Size(600, 230);
            this.lvDanhSach.View = View.Details;
            this.lvDanhSach.FullRowSelect = true;
            this.lvDanhSach.GridLines = true;
            this.lvDanhSach.Columns.Add("STT", 50);
            this.lvDanhSach.Columns.Add("Mã tài khoản", 100);
            this.lvDanhSach.Columns.Add("Tên khách hàng", 150);
            this.lvDanhSach.Columns.Add("Địa chỉ", 200);
            this.lvDanhSach.Columns.Add("Số tiền", 100);

            // lblSoTienGD
            this.lblSoTienGD.Text = "Số tiền giao dịch:";
            this.lblSoTienGD.Location = new Point(30, 480);
            this.lblSoTienGD.AutoSize = true;

            // txtSoTienGD
            this.txtSoTienGD.Location = new Point(160, 477);
            this.txtSoTienGD.Size = new Size(250, 23);

            // btnNap
            this.btnNap.Text = "Nạp tiền";
            this.btnNap.Location = new Point(430, 475);
            this.btnNap.Size = new Size(80, 30);
            this.btnNap.Click += new System.EventHandler(this.btnNap_Click);

            // btnRut
            this.btnRut.Text = "Rút tiền";
            this.btnRut.Location = new Point(520, 475);
            this.btnRut.Size = new Size(80, 30);
            this.btnRut.Click += new System.EventHandler(this.btnRut_Click);

            // frmTaiKhoan
            this.ClientSize = new Size(700, 530);
            this.Controls.AddRange(new Control[] {
                this.lblTitle, this.lblSoTK, this.txtSoTK,
                this.lblTenKH, this.txtTenKH,
                this.lblDiaChi, this.txtDiaChi,
                this.lblSoTien, this.txtSoTien,
                this.btnThem, this.btnXoa, this.btnThoat,
                this.lvDanhSach,
                this.lblSoTienGD, this.txtSoTienGD, this.btnNap, this.btnRut
            });
            this.Name = "frmTaiKhoan";
            this.Text = "Lab02-04 - Quản Lý Tài Khoản Ngân Hàng";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
