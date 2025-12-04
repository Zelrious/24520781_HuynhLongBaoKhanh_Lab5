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

namespace Bai_11
{
    public partial class Form1 : Form
    {
        Bitmap mainBitmap;
        Color penColor = Color.Blue;
        Point pStart, pEnd;
        bool isDrawing = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            mainBitmap = new Bitmap(picCanvas.Width, picCanvas.Height);
            using (Graphics g = Graphics.FromImage(mainBitmap))
            {
                g.Clear(Color.White);
            }

            picCanvas.BackgroundImage = mainBitmap;
            picCanvas.BackgroundImageLayout = ImageLayout.None;

            typeof(Panel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty |
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic,
                null, picCanvas, new object[] { true });
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                penColor = colorDialog1.Color;
                btnColor.BackColor = penColor;
            }
        }

        private void picCanvas_MouseDown(object sender, MouseEventArgs e)
        {
            isDrawing = true;
            pStart = e.Location;
        }

        private void picCanvas_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDrawing)
            {
                pEnd = e.Location;
                picCanvas.Invalidate();
            }
        }

        private void picCanvas_MouseUp(object sender, MouseEventArgs e)
        {
            isDrawing = false;
            pEnd = e.Location;

            using (Graphics g = Graphics.FromImage(mainBitmap))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                VeHinh(g);
            }
            picCanvas.Invalidate();
        }

        private void picCanvas_Paint(object sender, PaintEventArgs e)
        {
            if (isDrawing)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                VeHinh(e.Graphics);
            }
        }

        private void VeHinh(Graphics g)
        {
            float penWidth = 1;
            float.TryParse(txtWidth.Text, out penWidth);

            Pen myPen = new Pen(penColor, penWidth);

            int x = Math.Min(pStart.X, pEnd.X);
            int y = Math.Min(pStart.Y, pEnd.Y);
            int w = Math.Abs(pStart.X - pEnd.X);
            int h = Math.Abs(pStart.Y - pEnd.Y);
            Rectangle rect = new Rectangle(x, y, w, h);

            if (radLine.Checked)
            {
                g.DrawLine(myPen, pStart, pEnd);
            }
            else
            {
                Brush myBrush = LayBrushTheoTuyChon(rect);

                if (radRect.Checked)
                {
                    g.FillRectangle(myBrush, rect);
                }
                else if (radEllipse.Checked)
                {
                    g.FillEllipse(myBrush, rect);
                }
            }
        }

        private Brush LayBrushTheoTuyChon(Rectangle rect)
        {
            if (radSolid.Checked)
                return new SolidBrush(Color.Green);

            if (radHatch.Checked)
                return new HatchBrush(HatchStyle.Horizontal, Color.Blue, Color.Green);
 

            if (radTexture.Checked)
            {
                Bitmap bmpTexture = TaoAnhTexture();
                return new TextureBrush(bmpTexture);
            }

            if (radGradient.Checked)
            {
                if (rect.Width == 0 || rect.Height == 0) return new SolidBrush(Color.Red);
                return new LinearGradientBrush(rect, Color.Red, Color.Green, LinearGradientMode.Vertical);
            }
            return Brushes.Black;
        }

        private Bitmap TaoAnhTexture()
        {
            Bitmap bmp = new Bitmap(20, 20);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.White);
                g.FillRectangle(Brushes.Gray, 0, 0, 10, 10);
                g.FillRectangle(Brushes.Gray, 10, 10, 10, 10);
            }
            return bmp;
        }

        private void picCanvas_Resize(object sender, EventArgs e)
        {
            if (mainBitmap == null) return;
            if (picCanvas.Width > mainBitmap.Width || picCanvas.Height > mainBitmap.Height)
            {
                Bitmap newBitmap = new Bitmap(picCanvas.Width, picCanvas.Height);

                using (Graphics g = Graphics.FromImage(newBitmap))
                {
                    g.Clear(Color.White);
                    g.DrawImage(mainBitmap, 0, 0);
                }
                mainBitmap.Dispose();
                mainBitmap = newBitmap;
                picCanvas.BackgroundImage = mainBitmap;
            }
        }
    }
}
