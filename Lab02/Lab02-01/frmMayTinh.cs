using System;
using System.Windows.Forms;

namespace Lab02_01
{
    public partial class frmMayTinh : Form
    {
        public frmMayTinh()
        {
            InitializeComponent(); // gọi hàm Designer
        }

        private bool TryGetTwoNumbers(out float n1, out float n2)
        {
            n1 = n2 = 0;
            if (string.IsNullOrWhiteSpace(txtNumber1.Text) || string.IsNullOrWhiteSpace(txtNumber2.Text))
                throw new Exception("Vui lòng nhập đầy đủ thông tin!");
            if (!float.TryParse(txtNumber1.Text, out n1) || !float.TryParse(txtNumber2.Text, out n2))
                throw new Exception("Giá trị nhập không hợp lệ!");
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try { TryGetTwoNumbers(out float a, out float b); txtAnswer.Text = (a + b).ToString(); }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnSub_Click(object sender, EventArgs e)
        {
            try { TryGetTwoNumbers(out float a, out float b); txtAnswer.Text = (a - b).ToString(); }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnMul_Click(object sender, EventArgs e)
        {
            try { TryGetTwoNumbers(out float a, out float b); txtAnswer.Text = (a * b).ToString(); }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnDiv_Click(object sender, EventArgs e)
        {
            try
            {
                TryGetTwoNumbers(out float a, out float b);
                if (b == 0) throw new Exception("Không thể chia cho 0!");
                txtAnswer.Text = (a / b).ToString();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}
