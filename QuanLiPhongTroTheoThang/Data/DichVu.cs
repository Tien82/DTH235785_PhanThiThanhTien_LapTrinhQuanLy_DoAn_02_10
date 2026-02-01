using System;
using System.Collections.Generic;
using System.Text;

namespace QuanLyPhongTro.Data
{
    public class DichVu
    {
        public int ID { get; set; }
        public string TenDichVu { get; set; }
        public int DonGia { get; set; }
        public string DonViTinh { get; set; }
        public virtual ICollection<ChiTietHoaDon> ChiTietHoaDons { get; set; } = new List<ChiTietHoaDon>();
    }
}
