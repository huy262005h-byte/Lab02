using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Lab02_03
{
    public partial class frmTicket : Form
    {
        public frmTicket()
        {
            InitializeComponent();
            TaoGhe(); // tạo ghế sau khi khởi tạo giao diện
        }

        private void TaoGhe()
        {
            int soGhe = 1;
            for (int hang = 0; hang < 4; hang++)
            {
                for (int cot = 0; cot < 5; cot++)
                {
                    Button btn = new Button();
                    btn.Text = soGhe.ToString();
                    btn.Size = new Size(80, 40);
                    btn.Location = new Point(20 + cot * 100, 30 + hang * 50);
                    btn.BackColor = Color.White;
                    btn.Click += new EventHandler(this.btnChooseASeat);
                    grpGhe.Controls.Add(btn);
                    soGhe++;
                }
            }
        }

        private void btnChooseASeat(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn.BackColor == Color.White)
                btn.BackColor = Color.Blue;
            else if (btn.BackColor == Color.Blue)
                btn.BackColor = Color.White;
            else if (btn.BackColor == Color.Yellow)
                MessageBox.Show("Ghế đã được bán!!");
            CapNhatTienTamTinh();
        }

        private int TinhGiaVe(int soGhe)
        {
            if (soGhe >= 1 && soGhe <= 5) return 30000;
            if (soGhe >= 6 && soGhe <= 10) return 40000;
            if (soGhe >= 11 && soGhe <= 15) return 50000;
            return 80000; // ghế 16–20
        }

        private void btnChon_Click(object sender, EventArgs e)
        {
            int tong = 0;
            foreach (var btn in grpGhe.Controls.OfType<Button>())
            {
                if (btn.BackColor == Color.Blue)
                {
                    btn.BackColor = Color.Yellow;
                    int soGhe = int.Parse(btn.Text);
                    tong += TinhGiaVe(soGhe);
                }
            }
            txtThanhTien.Text = tong.ToString();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            foreach (var btn in grpGhe.Controls.OfType<Button>())
            {
                if (btn.BackColor == Color.Blue)
                    btn.BackColor = Color.White;
            }
            txtThanhTien.Text = "0";
        }

        private void btnKetThuc_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CapNhatTienTamTinh()
        {
            int tamTinh = 0;
            foreach (var btn in grpGhe.Controls.OfType<Button>())
            {
                if (btn.BackColor == Color.Blue)
                {
                    int soGhe = int.Parse(btn.Text);
                    tamTinh += TinhGiaVe(soGhe);
                }
            }
            txtThanhTien.Text = tamTinh.ToString();
        }
    }
}
