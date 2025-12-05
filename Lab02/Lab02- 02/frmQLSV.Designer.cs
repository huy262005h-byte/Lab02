using System.Drawing;
using System.Windows.Forms;

namespace Lab02_02
{
    partial class frmQLSV
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblMa;
        private Label lblTen;
        private Label lblDiem;
        private Label lblKhoa;
        private TextBox txtMa;
        private TextBox txtTen;
        private TextBox txtDiem;
        private ComboBox cboKhoa;
        private GroupBox grpGioiTinh;
        private RadioButton radNam;
        private RadioButton radNu;
        private Button btnThem;
        private Button btnXoa;
        private ListView lvDanhSach;
        private Label lblNam;
        private Label lblNu;
        private TextBox txtTimKiem;
        private Button btnTim;
        private ComboBox cboLoc;
        private ComboBox cboLocGioiTinh;
        private Button btnLoc;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.lblMa = new Label();
            this.lblTen = new Label();
            this.lblDiem = new Label();
            this.lblKhoa = new Label();
            this.txtMa = new TextBox();
            this.txtTen = new TextBox();
            this.txtDiem = new TextBox();
            this.cboKhoa = new ComboBox();
            this.grpGioiTinh = new GroupBox();
            this.radNam = new RadioButton();
            this.radNu = new RadioButton();
            this.btnThem = new Button();
            this.btnXoa = new Button();
            this.lvDanhSach = new ListView();
            this.lblNam = new Label();
            this.lblNu = new Label();
            this.txtTimKiem = new TextBox();
            this.btnTim = new Button();
            this.cboLoc = new ComboBox();
            this.cboLocGioiTinh = new ComboBox();
            this.btnLoc = new Button();

            this.grpGioiTinh.SuspendLayout();
            this.SuspendLayout();

            // lblTitle
            this.lblTitle.Text = "QUẢN LÝ THÔNG TIN SINH VIÊN";
            this.lblTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            this.lblTitle.Location = new Point(250, 10);
            this.lblTitle.AutoSize = true;

            // lblMa
            this.lblMa.Text = "Mã SV:";
            this.lblMa.Location = new Point(30, 50);
            this.lblMa.AutoSize = true;

            // txtMa
            this.txtMa.Location = new Point(120, 47);
            this.txtMa.Size = new Size(200, 23);

            // lblTen
            this.lblTen.Text = "Họ Tên:";
            this.lblTen.Location = new Point(30, 80);
            this.lblTen.AutoSize = true;

            // txtTen
            this.txtTen.Location = new Point(120, 77);
            this.txtTen.Size = new Size(200, 23);

            // grpGioiTinh
            this.grpGioiTinh.Text = "Giới Tính";
            this.grpGioiTinh.Location = new Point(30, 110);
            this.grpGioiTinh.Size = new Size(290, 55);

            // radNam
            this.radNam.Text = "Nam";
            this.radNam.Location = new Point(15, 22);
            this.radNam.AutoSize = true;
            this.radNam.Checked = true;

            // radNu
            this.radNu.Text = "Nữ";
            this.radNu.Location = new Point(100, 22);
            this.radNu.AutoSize = true;

            this.grpGioiTinh.Controls.Add(this.radNam);
            this.grpGioiTinh.Controls.Add(this.radNu);

            // lblDiem
            this.lblDiem.Text = "Điểm TB:";
            this.lblDiem.Location = new Point(30, 180);
            this.lblDiem.AutoSize = true;

            // txtDiem
            this.txtDiem.Location = new Point(120, 177);
            this.txtDiem.Size = new Size(200, 23);

            // lblKhoa
            this.lblKhoa.Text = "Chuyên Ngành:";
            this.lblKhoa.Location = new Point(30, 210);
            this.lblKhoa.AutoSize = true;

            // cboKhoa
            this.cboKhoa.Location = new Point(120, 207);
            this.cboKhoa.Size = new Size(200, 23);
            this.cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;

            // btnThem
            this.btnThem.Text = "Thêm / Sửa";
            this.btnThem.Location = new Point(30, 240);
            this.btnThem.Size = new Size(120, 30);
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);

            // btnXoa
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Location = new Point(200, 240);
            this.btnXoa.Size = new Size(120, 30);
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            // lvDanhSach
            this.lvDanhSach.Location = new Point(350, 47);
            this.lvDanhSach.Size = new Size(500, 250);
            this.lvDanhSach.View = View.Details;
            this.lvDanhSach.FullRowSelect = true;
            this.lvDanhSach.GridLines = true;
            this.lvDanhSach.Columns.Add("MSSV", 80);
            this.lvDanhSach.Columns.Add("Họ Tên", 150);
            this.lvDanhSach.Columns.Add("Giới Tính", 80);
            this.lvDanhSach.Columns.Add("ĐTB", 80);
            this.lvDanhSach.Columns.Add("Khoa", 100);

            // lblNam
            this.lblNam.Text = "Nam: 0";
            this.lblNam.Location = new Point(700, 310);
            this.lblNam.AutoSize = true;

            // lblNu
            this.lblNu.Text = "Nữ: 0";
            this.lblNu.Location = new Point(780, 310);
            this.lblNu.AutoSize = true;

            // txtTimKiem
            this.txtTimKiem.Location = new Point(30, 290);
            this.txtTimKiem.Size = new Size(200, 23);

            // btnTim
            this.btnTim.Text = "Tìm kiếm";
            this.btnTim.Location = new Point(240, 288);
            this.btnTim.Size = new Size(80, 27);
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);

            // cboLoc
            this.cboLoc.Location = new Point(30, 320);
            this.cboLoc.Size = new Size(200, 23);
            this.cboLoc.DropDownStyle = ComboBoxStyle.DropDownList;

            // cboLocGioiTinh
            this.cboLocGioiTinh.Location = new Point(30, 350);
            this.cboLocGioiTinh.Size = new Size(200, 23);
            this.cboLocGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;

            // btnLoc
            this.btnLoc.Text = "Lọc";
            this.btnLoc.Location = new Point(240, 348);
            this.btnLoc.Size = new Size(80, 27);
            this.btnLoc.Click += new System.EventHandler(this.btnLoc_Click);

            // frmQLSV
            this.ClientSize = new Size(880, 390);
            this.Controls.AddRange(new Control[] {
                lblTitle, lblMa, txtMa, lblTen, txtTen,
                grpGioiTinh,
                lblDiem, txtDiem, lblKhoa, cboKhoa,
                btnThem, btnXoa,
                lvDanhSach, lblNam, lblNu,
                txtTimKiem, btnTim, cboLoc, cboLocGioiTinh, btnLoc
            });
            this.Name = "frmQLSV";
            this.Text = "Quản Lý Sinh Viên";
            this.grpGioiTinh.ResumeLayout(false);
            this.grpGioiTinh.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
