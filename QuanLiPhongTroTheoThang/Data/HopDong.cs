using System;
using System.Collections.Generic;
using System.Text;
using System;

namespace QuanLyPhongTro.Data
{
    public class HopDong
    {
        public int ID { get; set; }
        public int PhongID { get; set; }
        public int NguoiThueID { get; set; }

        public DateTime NgayBatDau { get; set; }
        public DateTime NgayKetThuc { get; set; }
        public int TienCoc { get; set; }
        public bool DaKetThuc { get; set; }

        public virtual Phong Phong { get; set; } = null!;
        public virtual NguoiThue NguoiThue { get; set; } = null!;
    }
}
