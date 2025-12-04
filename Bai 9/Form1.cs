using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai_9
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.Invalidate();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            if (comboBox1.SelectedItem == null) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            Pen pen = new Pen(Color.Blue, 3);
            Brush brush = new SolidBrush(Color.DarkRed);

            int width, height;
            string kieuHinh = comboBox1.SelectedItem.ToString();

            if (kieuHinh.Contains("Circle") || kieuHinh.Contains("Square"))
            {
                width = 150;
                height = 150;
            }
            else
            {
                width = 250;
                height = 150;
            }

            int x = (this.ClientSize.Width - width) / 2;
            int y = (this.ClientSize.Height - height) / 2;
            Rectangle rect = new Rectangle(x, y, width, height);

            switch (kieuHinh)
            {
                case "Circle":
                case "Ellipse":
                    g.DrawEllipse(pen, rect);
                    break;

                case "Filled Circle":
                case "Filled Ellipse":
                    g.FillEllipse(brush, rect);
                    break;

                case "Square":
                    g.DrawRectangle(pen, rect);
                    break;

                case "Filled Square":
                    g.FillRectangle(brush, rect);
                    break;

                case "Pie":
                    g.DrawPie(pen, rect, 0, 270);
                    break;

                case "Filled Pie":
                    g.FillPie(brush, rect, 0, 270);
                    break;
            }
        }
    }
}
