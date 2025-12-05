using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Lab02_02
{
    public partial class frmQLSV : Form
    {
        private class SinhVien
        {
            public string Ma { get; set; }
            public string Ten { get; set; }
            public string GioiTinh { get; set; }
            public double Diem { get; set; }
            public string Khoa { get; set; }
        }

        private List<SinhVien> danhSach = new List<SinhVien>();

        public frmQLSV()
        {
            InitializeComponent();
            // Khởi tạo dữ liệu cho combobox
            cboKhoa.Items.AddRange(new[] { "QTKD", "CNTT", "Kế Toán", "Marketing" });
            cboKhoa.SelectedIndex = 0;

            cboLoc.Items.AddRange(new[] { "Tất cả", "QTKD", "CNTT", "Kế Toán", "Marketing" });
            cboLoc.SelectedIndex = 0;

            cboLocGioiTinh.Items.AddRange(new[] { "Tất cả", "Nam", "Nữ" });
            cboLocGioiTinh.SelectedIndex = 0;

            LoadDuLieuMau();
            CapNhatListView(danhSach);
        }

        private void LoadDuLieuMau()
        {
            danhSach.Add(new SinhVien { Ma = "SV01", Ten = "Nguyễn Văn A", GioiTinh = "Nam", Diem = 8.5, Khoa = "QTKD" });
            danhSach.Add(new SinhVien { Ma = "SV02", Ten = "Trần Thị B", GioiTinh = "Nữ", Diem = 7.0, Khoa = "CNTT" });
            danhSach.Add(new SinhVien { Ma = "SV03", Ten = "Lê Văn C", GioiTinh = "Nam", Diem = 9.0, Khoa = "Kế Toán" });
            danhSach.Add(new SinhVien { Ma = "SV04", Ten = "Phạm Thị D", GioiTinh = "Nữ", Diem = 6.5, Khoa = "Marketing" });
            danhSach.Add(new SinhVien { Ma = "SV05", Ten = "Hoàng Văn E", GioiTinh = "Nam", Diem = 7.8, Khoa = "CNTT" });
            danhSach.Add(new SinhVien { Ma = "SV06", Ten = "Đặng Thị F", GioiTinh = "Nữ", Diem = 8.2, Khoa = "QTKD" });
        }

        private void CapNhatListView(IEnumerable<SinhVien> ds, string tuKhoa = "")
        {
            lvDanhSach.Items.Clear();
            foreach (var sv in ds)
            {
                var item = new ListViewItem(sv.Ma);
                item.SubItems.Add(sv.Ten);
                item.SubItems.Add(sv.GioiTinh);
                item.SubItems.Add(sv.Diem.ToString());
                item.SubItems.Add(sv.Khoa);

                if (!string.IsNullOrWhiteSpace(tuKhoa))
                {
                    string kw = tuKhoa.ToLower();
                    if (sv.Ma.ToLower().Contains(kw) || sv.Ten.ToLower().Contains(kw) || sv.Khoa.ToLower().Contains(kw))
                        item.BackColor = Color.Yellow;
                }

                lvDanhSach.Items.Add(item);
            }

            lblNam.Text = "Nam: " + ds.Count(s => s.GioiTinh == "Nam");
            lblNu.Text = "Nữ: " + ds.Count(s => s.GioiTinh == "Nữ");
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtMa.Text == "" || txtTen.Text == "" || txtDiem.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!");
                return;
            }

            if (!double.TryParse(txtDiem.Text, out double diem))
            {
                MessageBox.Show("Điểm không hợp lệ!");
                return;
            }

            string gioiTinh = radNam.Checked ? "Nam" : "Nữ";
            string khoa = cboKhoa.SelectedItem.ToString();

            var sv = danhSach.FirstOrDefault(s => s.Ma == txtMa.Text);
            if (sv != null)
            {
                // Sửa
                sv.Ten = txtTen.Text;
                sv.GioiTinh = gioiTinh;
                sv.Diem = diem;
                sv.Khoa = khoa;
            }
            else
            {
                // Thêm mới
                danhSach.Add(new SinhVien
                {
                    Ma = txtMa.Text,
                    Ten = txtTen.Text,
                    GioiTinh = gioiTinh,
                    Diem = diem,
                    Khoa = khoa
                });
            }

            CapNhatListView(danhSach);
            ClearFields();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (lvDanhSach.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn dòng cần xóa!");
                return;
            }

            string ma = lvDanhSach.SelectedItems[0].Text;
            var sv = danhSach.FirstOrDefault(s => s.Ma == ma);
            if (sv != null)
            {
                danhSach.Remove(sv);
                CapNhatListView(danhSach);
            }
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            string khoa = cboLoc.SelectedItem.ToString();
            string gt = cboLocGioiTinh.SelectedItem.ToString();

            IEnumerable<SinhVien> dsLoc = danhSach;

            if (khoa != "Tất cả")
                dsLoc = dsLoc.Where(s => s.Khoa == khoa);

            if (gt != "Tất cả")
                dsLoc = dsLoc.Where(s => s.GioiTinh == gt);

            CapNhatListView(dsLoc);
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            CapNhatListView(danhSach, tuKhoa);
        }

        private void ClearFields()
        {
            txtMa.Text = "";
            txtTen.Text = "";
            txtDiem.Text = "";
            radNam.Checked = true;
            cboKhoa.SelectedIndex = 0;
        }
    }
}
