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

namespace Bai_8
{
    public partial class Form1 : Form
    {
        Timer dongHoTimer = new Timer();
        int banKinhDongHo = 150;
        Point tamDongHo;
        public Form1()
        {
            InitializeComponent();

            dongHoTimer.Tick += new EventHandler(timer1_Tick);
            dongHoTimer.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            tamDongHo = new Point(this.ClientSize.Width / 2, this.ClientSize.Height / 2);

            Brush brushChamLon = Brushes.White;
            Brush brushChamNho = Brushes.Gray;

            for (int i = 0; i < 60; i++)
            {
                float goc = i * 6;
                double radian = goc * Math.PI / 180;

                float x = tamDongHo.X + (float)(banKinhDongHo * Math.Cos(radian));
                float y = tamDongHo.Y + (float)(banKinhDongHo * Math.Sin(radian));

                if (i % 5 == 0)
                    g.FillEllipse(brushChamLon, x - 5, y - 5, 10, 10);
                else
                    g.FillEllipse(brushChamNho, x - 2, y - 2, 4, 4);
            }

            DateTime gioHienTai = DateTime.Now;
            g.TranslateTransform(tamDongHo.X, tamDongHo.Y);

            float gocGio = (gioHienTai.Hour % 12) * 30 + gioHienTai.Minute * 0.5f;
            VeKim(g, gocGio, 80, Color.White, 6);

            float gocPhut = gioHienTai.Minute * 6;
            VeKim(g, gocPhut, 110, Color.White, 4);

            float gocGiay = gioHienTai.Second * 6;
            GraphicsState state = g.Save();
            g.RotateTransform(gocGiay - 90);
            g.DrawLine(new Pen(Color.White, 2), 0, 0, 120, 0);
            g.Restore(state);

            g.FillEllipse(Brushes.White, -5, -5, 10, 10);
        }

        private void VeKim(Graphics g, float gocDo, int doDai, Color mauSac, int doRong)
        {
            GraphicsState state = g.Save();

            g.RotateTransform(gocDo - 90);

            Point[] diemKim = {
                new Point(0, -doRong),
                new Point(doDai, 0),
                new Point(0, doRong),
                new Point(-20, 0)
            };

            using (Pen pen = new Pen(mauSac, 2))
            {
                g.DrawPolygon(pen, diemKim);
            }

            g.Restore(state);
        }
    }
}
