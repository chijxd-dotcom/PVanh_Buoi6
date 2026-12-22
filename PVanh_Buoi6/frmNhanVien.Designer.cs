namespace PVanh_Buoi6
{
    partial class frmNhanVien
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            txtMSNV = new TextBox();
            txtLuongCB = new TextBox();
            txtTenNV = new TextBox();
            btnDongY = new Button();
            btnBoQua = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(76, 145);
            label1.Name = "label1";
            label1.Size = new Size(59, 25);
            label1.TabIndex = 0;
            label1.Text = "MSNV";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(76, 275);
            label2.Name = "label2";
            label2.Size = new Size(124, 25);
            label2.TabIndex = 1;
            label2.Text = "Tên Nhân Viên";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(76, 397);
            label3.Name = "label3";
            label3.Size = new Size(132, 25);
            label3.TabIndex = 2;
            label3.Text = "Lương Căn Bản";
            // 
            // txtMSNV
            // 
            txtMSNV.Location = new Point(232, 145);
            txtMSNV.Name = "txtMSNV";
            txtMSNV.Size = new Size(495, 31);
            txtMSNV.TabIndex = 3;
            // 
            // txtLuongCB
            // 
            txtLuongCB.Location = new Point(232, 391);
            txtLuongCB.Name = "txtLuongCB";
            txtLuongCB.Size = new Size(495, 31);
            txtLuongCB.TabIndex = 4;
            // 
            // txtTenNV
            // 
            txtTenNV.Location = new Point(232, 272);
            txtTenNV.Name = "txtTenNV";
            txtTenNV.Size = new Size(495, 31);
            txtTenNV.TabIndex = 5;
            // 
            // btnDongY
            // 
            btnDongY.Location = new Point(232, 505);
            btnDongY.Name = "btnDongY";
            btnDongY.Size = new Size(112, 34);
            btnDongY.TabIndex = 6;
            btnDongY.Text = "Đồng ý";
            btnDongY.UseVisualStyleBackColor = true;
            btnDongY.Click += btnDongY_Click;
            // 
            // btnBoQua
            // 
            btnBoQua.Location = new Point(615, 505);
            btnBoQua.Name = "btnBoQua";
            btnBoQua.Size = new Size(112, 34);
            btnBoQua.TabIndex = 7;
            btnBoQua.Text = "Bỏ qua";
            btnBoQua.UseVisualStyleBackColor = true;
            btnBoQua.Click += btnBoQua_Click;
            // 
            // frmNhanVien
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(890, 645);
            Controls.Add(btnBoQua);
            Controls.Add(btnDongY);
            Controls.Add(txtTenNV);
            Controls.Add(txtLuongCB);
            Controls.Add(txtMSNV);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "frmNhanVien";
            Text = "Nhân Viên";
            Load += frmNhanVien_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtMSNV;
        private TextBox txtTenNV;
        private TextBox txtLuongCB;
        private Button btnDongY;
        private Button btnBoQua;

    }
}