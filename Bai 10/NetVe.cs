using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bai_10
{
    internal class NetVe
    {
        public List<Point> DanhSachDiem { get; set; } = new List<Point>();
        public float DoDay { get; set; }
        public DashStyle KieuNet { get; set; }
        public LineJoin KieuGoc { get; set; }
        public DashCap KieuDauGach { get; set; }
        public LineCap DauBut { get; set; }
        public LineCap DuoiBut { get; set; }

        public NetVe(float w, DashStyle ds, LineJoin lj, DashCap dc, LineCap sc, LineCap ec)
        {
            DoDay = w;
            KieuNet = ds;
            KieuGoc = lj;
            KieuDauGach = dc;
            DauBut = sc;
            DuoiBut = ec;
        }
    }
}
