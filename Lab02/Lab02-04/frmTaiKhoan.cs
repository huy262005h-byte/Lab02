using System;
using System.Windows.Forms;

namespace Lab02_04
{
    public partial class frmTaiKhoan : Form
    {
        public frmTaiKhoan()
        {
            InitializeComponent();
            ThemDuLieuMau();
        }

        // Thêm/Cập nhật
        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (txtSoTK.Text == "" || txtTenKH.Text == "" || txtDiaChi.Text == "" || txtSoTien.Text == "")
                    throw new Exception("Vui lòng nhập đầy đủ thông tin!");

                if (!decimal.TryParse(txtSoTien.Text, out decimal soTien))
                    throw new Exception("Số tiền không hợp lệ!");

                int stt = lvDanhSach.Items.Count + 1;
                ListViewItem item = new ListViewItem(stt.ToString());
                item.SubItems.Add(txtSoTK.Text);
                item.SubItems.Add(txtTenKH.Text);
                item.SubItems.Add(txtDiaChi.Text);
                item.SubItems.Add(soTien.ToString());
                lvDanhSach.Items.Add(item);

                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xóa
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (lvDanhSach.SelectedItems.Count > 0)
            {
                lvDanhSach.Items.Remove(lvDanhSach.SelectedItems[0]);
                CapNhatSTT();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa!");
            }
        }

        // Thoát
        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Nạp tiền
        private void btnNap_Click(object sender, EventArgs e)
        {
            if (lvDanhSach.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần nạp tiền!");
                return;
            }

            if (!decimal.TryParse(txtSoTienGD.Text, out decimal soTienNap) || soTienNap <= 0)
            {
                MessageBox.Show("Số tiền nạp không hợp lệ!");
                return;
            }

            ListViewItem item = lvDanhSach.SelectedItems[0];
            decimal soTienCu = decimal.Parse(item.SubItems[4].Text);
            decimal soTienMoi = soTienCu + soTienNap;
            item.SubItems[4].Text = soTienMoi.ToString();

            txtSoTienGD.Text = "";
        }

        // Rút tiền
        private void btnRut_Click(object sender, EventArgs e)
        {
            if (lvDanhSach.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần rút tiền!");
                return;
            }

            if (!decimal.TryParse(txtSoTienGD.Text, out decimal soTienRut) || soTienRut <= 0)
            {
                MessageBox.Show("Số tiền rút không hợp lệ!");
                return;
            }

            ListViewItem item = lvDanhSach.SelectedItems[0];
            decimal soTienCu = decimal.Parse(item.SubItems[4].Text);

            if (soTienRut > soTienCu)
            {
                MessageBox.Show("Không đủ số dư để rút!");
                return;
            }

            decimal soTienMoi = soTienCu - soTienRut;
            item.SubItems[4].Text = soTienMoi.ToString();

            txtSoTienGD.Text = "";
        }

        private void ClearFields()
        {
            txtSoTK.Text = "";
            txtTenKH.Text = "";
            txtDiaChi.Text = "";
            txtSoTien.Text = "";
        }

        private void CapNhatSTT()
        {
            for (int i = 0; i < lvDanhSach.Items.Count; i++)
            {
                lvDanhSach.Items[i].Text = (i + 1).ToString();
            }
        }

        private void ThemDuLieuMau()
        {
            string[,] duLieu = new string[,]
            {
                { "02130131", "Nguyễn Thái Công", "123 Trương Định P3 TP.HCM", "2012012" },
                { "010292914", "Nguyễn Quốc Anh", "219/21 Trần Thái Tông Q1", "1000000" },
                { "030145678", "Trần Văn Minh", "45 Nguyễn Trãi Q5", "1500000" },
                { "040298765", "Lê Thị Hoa", "78 Lý Thường Kiệt Q10", "2200000" },
                { "050312345", "Phạm Văn Hùng", "12A Cách Mạng Tháng 8 Q3", "1800000" },
                { "060456789", "Đỗ Thị Lan", "99 Pasteur Q1", "2500000" },
                { "070567890", "Nguyễn Văn Tâm", "34 Hoàng Văn Thụ Q.Phú Nhuận", "1750000" },
                { "080678901", "Lê Văn Bình", "56 Nguyễn Văn Cừ Q5", "1300000" },
                { "090789012", "Trần Thị Mai", "88 Hai Bà Trưng Q1", "2100000" },
                { "100890123", "Phan Văn Khánh", "101 Võ Thị Sáu Q3", "1950000" },
                { "110901234", "Nguyễn Thị Hạnh", "67 Điện Biên Phủ Q.Bình Thạnh", "1600000" }
            };

            for (int i = 0; i < duLieu.GetLength(0); i++)
            {
                ListViewItem item = new ListViewItem((i + 1).ToString());
                item.SubItems.Add(duLieu[i, 0]);
                item.SubItems.Add(duLieu[i, 1]);
                item.SubItems.Add(duLieu[i, 2]);
                item.SubItems.Add(duLieu[i, 3]);
                lvDanhSach.Items.Add(item);
            }
        }
    }
}
