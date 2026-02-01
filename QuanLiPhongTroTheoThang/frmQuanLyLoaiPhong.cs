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
    public partial class frmQuanLyLoaiPhong : Form
    {
        public frmQuanLyLoaiPhong()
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

            txtTenLoai.Enabled = giaTri;
            txtDonGia.Enabled = giaTri;
            txtDienTich.Enabled = giaTri;
            txtSoNguoi.Enabled = giaTri;

            btnThem.Enabled = !giaTri;
            btnSua.Enabled = !giaTri;
            btnXoa.Enabled = !giaTri;
        }
        private void frmQuanLyLoaiPhong_Load(object sender, EventArgs e)
        {
            BatTatChucNang(false);

            List<LoaiPhong> listLP = context.LoaiPhong.ToList();
            BindingSource bindingSource = new BindingSource();
            bindingSource.DataSource = listLP;

            txtTenLoai.DataBindings.Clear();
            txtTenLoai.DataBindings.Add("Text", bindingSource, "TenLoaiPhong", false, DataSourceUpdateMode.Never);

            txtDonGia.DataBindings.Clear();
            txtDonGia.DataBindings.Add("Text", bindingSource, "DonGia", false, DataSourceUpdateMode.Never);

            txtDienTich.DataBindings.Clear();
            txtDienTich.DataBindings.Add("Text", bindingSource, "DienTich", false, DataSourceUpdateMode.Never);

            txtSoNguoi.DataBindings.Clear();
            txtSoNguoi.DataBindings.Add("Text", bindingSource, "SoNguoiToiDa", false, DataSourceUpdateMode.Never);

            dgvLoaiPhong.DataSource = bindingSource;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);

            txtTenLoai.Clear();
            txtDonGia.Clear();
            txtDienTich.Clear();
            txtSoNguoi.Clear();
            txtTenLoai.Focus();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvLoaiPhong.CurrentRow == null) return;
            xuLyThem = false;
            BatTatChucNang(true);
            id = Convert.ToInt32(dgvLoaiPhong.CurrentRow.Cells["ID"].Value.ToString());
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvLoaiPhong.CurrentRow == null) return;
            string ten = txtTenLoai.Text;
            if (MessageBox.Show("Xác nhận xóa " + ten + "?", "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dgvLoaiPhong.CurrentRow.Cells["ID"].Value.ToString());
                LoaiPhong lp = context.LoaiPhong.Find(id);
                if (lp != null)
                {
                    context.LoaiPhong.Remove(lp);
                    context.SaveChanges();
                }
                frmQuanLyLoaiPhong_Load(sender, e);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenLoai.Text))
            {
                MessageBox.Show("Vui lòng nhập tên loại phòng!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (xuLyThem)
            {
                LoaiPhong lp = new LoaiPhong();
                lp.TenLoaiPhong = txtTenLoai.Text;

                if (decimal.TryParse(txtDonGia.Text, out decimal gia)) lp.DonGia = gia;
                if (double.TryParse(txtDienTich.Text, out double dt)) lp.DienTich = dt;
                if (int.TryParse(txtSoNguoi.Text, out int sn)) lp.SoNguoiToiDa = sn;

                context.LoaiPhong.Add(lp);
                context.SaveChanges();
            }
            else
            {
                LoaiPhong lp = context.LoaiPhong.Find(id);
                if (lp != null)
                {
                    lp.TenLoaiPhong = txtTenLoai.Text;
                    if (decimal.TryParse(txtDonGia.Text, out decimal gia)) lp.DonGia = gia;
                    if (double.TryParse(txtDienTich.Text, out double dt)) lp.DienTich = dt;
                    if (int.TryParse(txtSoNguoi.Text, out int sn)) lp.SoNguoiToiDa = sn;

                    context.LoaiPhong.Update(lp);
                    context.SaveChanges();
                }
            }
            frmQuanLyLoaiPhong_Load(sender, e);
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmQuanLyLoaiPhong_Load(sender, e);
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

