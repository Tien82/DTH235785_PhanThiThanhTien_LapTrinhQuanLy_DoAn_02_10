using QuanLiPhongTroTheoThang.Data;
using QuanLyPhongTro.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QuanLiPhongTroTheoThang
{
    public partial class frmQuanLyDichVu : Form
    {
        public frmQuanLyDichVu()
        {
            InitializeComponent();
        }
        QLPhongTroTheoThangDbContext context = new QLPhongTroTheoThangDbContext();
        bool xuLyThem = false;
        int id;

        private void BatTatChucNang(bool giaTri)
        {
            btnLuu.Enabled = giaTri;
            btnHuyBo.Enabled = giaTri;
            txtTenDichVu.Enabled = giaTri;
            txtDonGia.Enabled = giaTri;
            txtDonViTinh.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }
        private void frmQuanLyDichVu_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            List<DichVu> listDichVu = context.DichVu.ToList();
            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = listDichVu;

            txtTenDichVu.DataBindings.Clear();
            txtTenDichVu.DataBindings.Add("Text", bindingSource, "TenDichVu", false, DataSourceUpdateMode.Never);

            txtDonGia.DataBindings.Clear();
            txtDonGia.DataBindings.Add("Text", bindingSource, "DonGia", false, DataSourceUpdateMode.Never);

            txtDonViTinh.DataBindings.Clear();
            txtDonViTinh.DataBindings.Add("Text", bindingSource, "DonViTinh", false, DataSourceUpdateMode.Never);

            dgvDichVu.DataSource = bindingSource;

            if (dgvDichVu.Columns["DonGia"] != null)
                dgvDichVu.Columns["DonGia"].DefaultCellStyle.Format = "N0";
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);

            txtTenDichVu.Clear();
            txtDonGia.Clear();
            txtDonViTinh.Clear();
            txtTenDichVu.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvDichVu.CurrentRow == null) return;

            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dgvDichVu.CurrentRow.Cells["ID"].Value.ToString());
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvDichVu.CurrentRow == null) return;

            string ten = txtTenDichVu.Text;
            if (MessageBox.Show("Xác nhận xóa dịch vụ " + ten + "?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dgvDichVu.CurrentRow.Cells["ID"].Value.ToString());
                DichVu dv = context.DichVu.Find(id);
                if (dv != null)
                {
                    context.DichVu.Remove(dv);
                    context.SaveChanges();
                }
                frmQuanLyDichVu_Load(sender, e);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenDichVu.Text))
            {
                MessageBox.Show("Vui lòng nhập tên dịch vụ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (xuLyThem)
            {
                DichVu dv = new DichVu();
                dv.TenDichVu = txtTenDichVu.Text;
                dv.DonViTinh = txtDonViTinh.Text;

                if (int.TryParse(txtDonGia.Text, out int gia)) dv.DonGia = gia;
                else dv.DonGia = 0;

                context.DichVu.Add(dv);
                context.SaveChanges();
            }
            else
            {
                DichVu dv = context.DichVu.Find(id);
                if (dv != null)
                {
                    dv.TenDichVu = txtTenDichVu.Text;
                    dv.DonViTinh = txtDonViTinh.Text;

                    if (decimal.TryParse(txtDonGia.Text, out decimal gia)) dv.DonGia = (int)gia;

                    context.DichVu.Update(dv);
                    context.SaveChanges();
                }
            }
            frmQuanLyDichVu_Load(sender, e);
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmQuanLyDichVu_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult traloi = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (traloi == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
