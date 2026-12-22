using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using BUS;
using DTO;

namespace PVanh_Buoi6
{
    public partial class frmNhanVien : Form
    {
        private readonly NhanVienBUS bus = new();
        private readonly string? msnvCu; // null là đang thêm mới

        public frmNhanVien()
        {
            InitializeComponent();
        }
        public frmNhanVien(string msnv, string tenNV, string luongCB) : this()
        {
            msnvCu = msnv;
            txtMSNV.Text = msnv;
            txtTenNV.Text = tenNV;
            txtLuongCB.Text = luongCB;
        }
        private void btnDongY_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(txtLuongCB.Text.Trim(), out decimal luong))
            {
                MessageBox.Show("Lương căn bản phải là số!");
                return;
            }

            NhanVienDTO nv = new()
            {
                MSNV = txtMSNV.Text.Trim(),
                TenNV = txtTenNV.Text.Trim(),
                LuongCB = luong
            };

            string loi = msnvCu == null ? bus.Them(nv) : bus.Sua(msnvCu, nv);
            if (loi != "")
            {
                MessageBox.Show(loi);
                return;
            }
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnBoQua_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void frmNhanVien_Load(object sender, EventArgs e)
        {

        }
    }
}
