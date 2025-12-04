using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bài_4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            FontFamily[] fontFamilies = FontFamily.Families;
            foreach (FontFamily font in fontFamilies)
            {
                cboFont.Items.Add(font.Name);
            }
            cboFont.SelectedIndex = 0;
            string[] sizes = { "8", "9", "10", "11", "12", "14", "16", "18", "20", "22", "24", "26", "28", "36", "48", "72" };
            cboSize.Items.AddRange(sizes);
            cboSize.SelectedIndex = 0;
        }

        private void CapNhatDinhDang()
        {
            if (cboFont.SelectedItem == null | cboSize.SelectedItem == null) return;
            string fontName = cboFont.SelectedItem.ToString();
            float sizeName = float.Parse(cboSize.SelectedItem.ToString());
            FontStyle fontstyle = FontStyle.Regular;
            if (chkBold.Checked) fontstyle = fontstyle | FontStyle.Bold;
            if (chkItalic.Checked) fontstyle = fontstyle | FontStyle.Italic;
            if (chkUnderline.Checked) fontstyle |= FontStyle.Underline;
            txtVanBan.Font = new Font(fontName, sizeName, fontstyle);
        }

        private void cboFont_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatDinhDang();
        }

        private void cboSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            CapNhatDinhDang();
        }

        private void chkBold_CheckedChanged(object sender, EventArgs e)
        {
            CapNhatDinhDang();
        }

        private void chkItalic_CheckedChanged(object sender, EventArgs e)
        {
            CapNhatDinhDang();
        }

        private void chkUnderline_CheckedChanged(object sender, EventArgs e)
        {
            CapNhatDinhDang();
        }

        private void radLeft_CheckedChanged(object sender, EventArgs e)
        {
            if (radLeft.Checked) txtVanBan.TextAlign = HorizontalAlignment.Left;
        }

        private void radCenter_CheckedChanged(object sender, EventArgs e)
        {
            if (radCenter.Checked) txtVanBan.TextAlign = HorizontalAlignment.Center;
        }

        private void radRight_CheckedChanged(object sender, EventArgs e)
        {
            if (radRight.Checked) txtVanBan.TextAlign = HorizontalAlignment.Right;
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                txtVanBan.ForeColor = colorDialog1.Color;
                btnColor.BackColor = colorDialog1.Color;
            }
        }
    }
}
