namespace Lab02_01
{
    partial class frmMayTinh
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblNumber1;
        private System.Windows.Forms.Label lblNumber2;
        private System.Windows.Forms.Label lblAnswer;
        private System.Windows.Forms.TextBox txtNumber1;
        private System.Windows.Forms.TextBox txtNumber2;
        private System.Windows.Forms.TextBox txtAnswer;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnSub;
        private System.Windows.Forms.Button btnMul;
        private System.Windows.Forms.Button btnDiv;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblNumber1 = new System.Windows.Forms.Label();
            this.lblNumber2 = new System.Windows.Forms.Label();
            this.lblAnswer = new System.Windows.Forms.Label();
            this.txtNumber1 = new System.Windows.Forms.TextBox();
            this.txtNumber2 = new System.Windows.Forms.TextBox();
            this.txtAnswer = new System.Windows.Forms.TextBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnSub = new System.Windows.Forms.Button();
            this.btnMul = new System.Windows.Forms.Button();
            this.btnDiv = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblNumber1
            // 
            this.lblNumber1.AutoSize = true;
            this.lblNumber1.Location = new System.Drawing.Point(20, 20);
            this.lblNumber1.Text = "Number 1";
            // 
            // lblNumber2
            // 
            this.lblNumber2.AutoSize = true;
            this.lblNumber2.Location = new System.Drawing.Point(20, 60);
            this.lblNumber2.Text = "Number 2";
            // 
            // lblAnswer
            // 
            this.lblAnswer.AutoSize = true;
            this.lblAnswer.Location = new System.Drawing.Point(20, 100);
            this.lblAnswer.Text = "Answer";
            // 
            // txtNumber1
            // 
            this.txtNumber1.Location = new System.Drawing.Point(120, 18);
            this.txtNumber1.Width = 260;
            // 
            // txtNumber2
            // 
            this.txtNumber2.Location = new System.Drawing.Point(120, 58);
            this.txtNumber2.Width = 260;
            // 
            // txtAnswer
            // 
            this.txtAnswer.Location = new System.Drawing.Point(120, 98);
            this.txtAnswer.Width = 260;
            this.txtAnswer.ReadOnly = true;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(120, 140);
            this.btnAdd.Size = new System.Drawing.Size(60, 32);
            this.btnAdd.Text = "+";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnSub
            // 
            this.btnSub.Location = new System.Drawing.Point(190, 140);
            this.btnSub.Size = new System.Drawing.Size(60, 32);
            this.btnSub.Text = "-";
            this.btnSub.Click += new System.EventHandler(this.btnSub_Click);
            // 
            // btnMul
            // 
            this.btnMul.Location = new System.Drawing.Point(260, 140);
            this.btnMul.Size = new System.Drawing.Size(60, 32);
            this.btnMul.Text = "x";
            this.btnMul.Click += new System.EventHandler(this.btnMul_Click);
            // 
            // btnDiv
            // 
            this.btnDiv.Location = new System.Drawing.Point(330, 140);
            this.btnDiv.Size = new System.Drawing.Size(60, 32);
            this.btnDiv.Text = "/";
            this.btnDiv.Click += new System.EventHandler(this.btnDiv_Click);
            // 
            // frmMayTinh
            // 
            this.ClientSize = new System.Drawing.Size(420, 220);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblNumber1, this.lblNumber2, this.lblAnswer,
                this.txtNumber1, this.txtNumber2, this.txtAnswer,
                this.btnAdd, this.btnSub, this.btnMul, this.btnDiv
            });
            this.Name = "frmMayTinh";
            this.Text = "Lab02-01 Calculator";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
