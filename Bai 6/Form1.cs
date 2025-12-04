using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bai_6
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InstalledFontCollection installedFonts = new InstalledFontCollection();

            foreach (FontFamily font in installedFonts.Families)
            {
                listBox1.Items.Add(font.Name);
            }
        }

        private void listBox1_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            e.DrawBackground();

            string fontName = listBox1.Items[e.Index].ToString();

            Font fontToDraw;
            FontFamily family = new FontFamily(fontName);

            if (family.IsStyleAvailable(FontStyle.Regular))
                fontToDraw = new Font(family, 12, FontStyle.Regular);
            else if (family.IsStyleAvailable(FontStyle.Bold))
                fontToDraw = new Font(family, 12, FontStyle.Bold);
            else if (family.IsStyleAvailable(FontStyle.Italic))
                fontToDraw = new Font(family, 12, FontStyle.Italic);
            else
                fontToDraw = new Font("Arial", 12, FontStyle.Regular);

            Brush brushColor = new SolidBrush(e.ForeColor);
            e.Graphics.DrawString(fontName, fontToDraw, brushColor, e.Bounds.X, e.Bounds.Y);

            e.DrawFocusRectangle();
        }
    }
}
