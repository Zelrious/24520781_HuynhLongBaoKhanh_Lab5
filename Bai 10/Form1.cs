using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai_10
{
    public partial class Form1 : Form
    {
        List<NetVe> lichSuVe = new List<NetVe>();
        NetVe netHienTai;
        bool dangVe = false;

        public Form1()
        {
            InitializeComponent();
            typeof(Panel).InvokeMember("DoubleBuffered",
               System.Reflection.BindingFlags.SetProperty |
               System.Reflection.BindingFlags.Instance |
               System.Reflection.BindingFlags.NonPublic,
               null, pnlVe, new object[] { true });
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            for (int i = 1; i <= 20; i++) cboWidth.Items.Add(i);

            cboDashStyle.DataSource = Enum.GetValues(typeof(DashStyle));
            cboLineJoin.DataSource = Enum.GetValues(typeof(LineJoin));
            cboDashCap.DataSource = Enum.GetValues(typeof(DashCap));
            cboStartCap.DataSource = Enum.GetValues(typeof(LineCap));
            cboEndCap.DataSource = Enum.GetValues(typeof(LineCap));

            cboDashStyle.SelectedItem = DashStyle.Solid;
            cboLineJoin.SelectedItem = LineJoin.Round;
            cboStartCap.SelectedItem = LineCap.Round;
            cboEndCap.SelectedItem = LineCap.Round;
            cboDashCap.SelectedItem = DashCap.Flat;
            cboWidth.SelectedItem = 5;
        }

        private void UpdateDrawing(object sender, EventArgs e)
        {
            pnlVe.Invalidate();
        }

        private void cboDashStyle_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateDrawing(sender, e);
        }

        private void cboWidth_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateDrawing(sender, e);
        }

        private void cboLineJoin_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateDrawing(sender, e);
        }

        private void cboDashCap_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateDrawing(sender, e);
        }

        private void cboStartCap_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateDrawing(sender, e);
        }

        private void cboEndCap_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateDrawing(sender, e);
        }

        private void pnlDraw_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            foreach (var net in lichSuVe)
            {
                VeMotNet(g, net);
            }

            if (dangVe && netHienTai != null)
            {
                VeMotNet(g, netHienTai);
            }
        }

        private void VeMotNet(Graphics g, NetVe net)
        {
            if (net.DanhSachDiem.Count < 2) return;

            using (Pen p = new Pen(Color.Red, net.DoDay))
            {
                p.DashStyle = net.KieuNet;
                p.LineJoin = net.KieuGoc;
                p.DashCap = net.KieuDauGach;
                p.StartCap = net.DauBut;
                p.EndCap = net.DuoiBut;

                g.DrawLines(p, net.DanhSachDiem.ToArray());
            }
        }

        private void pnlVe_MouseDown(object sender, MouseEventArgs e)
        {
            dangVe = true;

            float w = Convert.ToSingle(cboWidth.SelectedItem);
            DashStyle ds = (DashStyle)cboDashStyle.SelectedItem;
            LineJoin lj = (LineJoin)cboLineJoin.SelectedItem;
            DashCap dc = (DashCap)cboDashCap.SelectedItem;
            LineCap sc = (LineCap)cboStartCap.SelectedItem;
            LineCap ec = (LineCap)cboEndCap.SelectedItem;

            netHienTai = new NetVe(w, ds, lj, dc, sc, ec);
            netHienTai.DanhSachDiem.Add(e.Location);
        }

        private void pnlVe_MouseMove(object sender, MouseEventArgs e)
        {
            if (dangVe && netHienTai != null)
            {
                netHienTai.DanhSachDiem.Add(e.Location);
                pnlVe.Invalidate();
            }
        }

        private void pnlVe_MouseUp(object sender, MouseEventArgs e)
        {
            dangVe = false;
            if (netHienTai != null && netHienTai.DanhSachDiem.Count > 1)
            {
                lichSuVe.Add(netHienTai);
            }
            netHienTai = null;
            pnlVe.Invalidate();
        }
    }
}
