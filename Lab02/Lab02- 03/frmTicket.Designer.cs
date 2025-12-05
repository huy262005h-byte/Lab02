using System.Drawing;
using System.Windows.Forms;

namespace Lab02_03
{
    partial class frmTicket
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle;
        private Label lblManAnh;
        private GroupBox grpGhe;
        private TextBox txtThanhTien;
        private Label lblThanhTien;
        private Button btnChon;
        private Button btnHuy;
        private Button btnKetThuc;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.lblManAnh = new Label();
            this.grpGhe = new GroupBox();
            this.txtThanhTien = new TextBox();
            this.lblThanhTien = new Label();
            this.btnChon = new Button();
            this.btnHuy = new Button();
            this.btnKetThuc = new Button();

            this.SuspendLayout();

            // lblTitle
            this.lblTitle.Text = "BÁN VÉ RẠP CHIẾU PHIM";
            this.lblTitle.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            this.lblTitle.Location = new Point(220, 10);
            this.lblTitle.AutoSize = true;

            // lblManAnh
            this.lblManAnh.Text = "MÀN ẢNH";
            this.lblManAnh.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            this.lblManAnh.Location = new Point(270, 40);
            this.lblManAnh.AutoSize = true;

            // grpGhe
            this.grpGhe.Text = "Sơ đồ ghế";
            this.grpGhe.Location = new Point(40, 70);
            this.grpGhe.Size = new Size(520, 260);

            // lblThanhTien
            this.lblThanhTien.Text = "Thành Tiền:";
            this.lblThanhTien.Location = new Point(40, 350);
            this.lblThanhTien.AutoSize = true;

            // txtThanhTien
            this.txtThanhTien.Name = "txtThanhTien";
            this.txtThanhTien.Location = new Point(120, 346);
            this.txtThanhTien.Size = new Size(160, 23);
            this.txtThanhTien.ReadOnly = true;
            this.txtThanhTien.Text = "0";

            // btnChon
            this.btnChon.Text = "Chọn";
            this.btnChon.Location = new Point(320, 344);
            this.btnChon.Size = new Size(80, 30);
            this.btnChon.Click += new System.EventHandler(this.btnChon_Click);

            // btnHuy
            this.btnHuy.Text = "Hủy bỏ";
            this.btnHuy.Location = new Point(410, 344);
            this.btnHuy.Size = new Size(80, 30);
            this.btnHuy.Click += new System.EventHandler(this.btnHuy_Click);

            // btnKetThuc
            this.btnKetThuc.Text = "Kết thúc";
            this.btnKetThuc.Location = new Point(500, 344);
            this.btnKetThuc.Size = new Size(80, 30);
            this.btnKetThuc.Click += new System.EventHandler(this.btnKetThuc_Click);

            // frmTicket
            this.ClientSize = new Size(640, 400);
            this.Controls.AddRange(new Control[] {
                this.lblTitle, this.lblManAnh, this.grpGhe,
                this.lblThanhTien, this.txtThanhTien,
                this.btnChon, this.btnHuy, this.btnKetThuc
            });
            this.Name = "frmTicket";
            this.Text = "Lab02-03 - Bán Vé Rạp Chiếu Phim";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
