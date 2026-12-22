using System;
using System.Windows.Forms;
using BUS;
using DTO;

namespace PVanh_Buoi6
{
    public partial class Form1 : Form
    {
        private readonly NhanVienBUS bus = new();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            if (dgvNhanVien.Columns.Count == 0)
            {
                dgvNhanVien.Columns.Add("MSNV", "MSNV");
                dgvNhanVien.Columns.Add("TenNV", "Tên NV");
                dgvNhanVien.Columns.Add("LuongCB", "Lương CB");
            }
            dgvNhanVien.AllowUserToAddRows = false;
            dgvNhanVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhanVien.ReadOnly = true;
            try
            {
                bus.TaoCSDL();
                TaiDanhSach();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không kết nối được CSDL: " + ex.Message);
                Close();
            }
        }

        private void TaiDanhSach()
        {
            dgvNhanVien.Rows.Clear();
            foreach (NhanVienDTO nv in bus.LayDanhSach())
                dgvNhanVien.Rows.Add(nv.MSNV, nv.TenNV, nv.LuongCB);
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            frmNhanVien frm = new frmNhanVien();
            if (frm.ShowDialog() == DialogResult.OK)
                TaiDanhSach();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.Rows.Count == 0 || dgvNhanVien.CurrentRow == null) return;

            DataGridViewRow row = dgvNhanVien.CurrentRow;
            string msnv = row.Cells[0].Value?.ToString() ?? "";
            string tenNV = row.Cells[1].Value?.ToString() ?? "";
            string luongCB = row.Cells[2].Value?.ToString() ?? "";

            frmNhanVien frm = new frmNhanVien(msnv, tenNV, luongCB);
            if (frm.ShowDialog() == DialogResult.OK)
                TaiDanhSach();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvNhanVien.Rows.Count == 0 || dgvNhanVien.CurrentRow == null) return;

            DialogResult dr = MessageBox.Show("Bạn có chắc muốn xóa nhân viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                bus.Xoa(dgvNhanVien.CurrentRow.Cells[0].Value?.ToString() ?? "");
                TaiDanhSach();
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
