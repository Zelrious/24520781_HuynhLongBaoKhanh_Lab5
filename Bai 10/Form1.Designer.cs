namespace Bai_10
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlDieuKhien = new System.Windows.Forms.Panel();
            this.pnlVe = new System.Windows.Forms.FlowLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cboDashStyle = new System.Windows.Forms.ComboBox();
            this.cboWidth = new System.Windows.Forms.ComboBox();
            this.cboLineJoin = new System.Windows.Forms.ComboBox();
            this.cboDashCap = new System.Windows.Forms.ComboBox();
            this.cboStartCap = new System.Windows.Forms.ComboBox();
            this.cboEndCap = new System.Windows.Forms.ComboBox();
            this.pnlDieuKhien.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlDieuKhien
            // 
            this.pnlDieuKhien.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.pnlDieuKhien.Controls.Add(this.cboEndCap);
            this.pnlDieuKhien.Controls.Add(this.cboStartCap);
            this.pnlDieuKhien.Controls.Add(this.cboDashCap);
            this.pnlDieuKhien.Controls.Add(this.cboLineJoin);
            this.pnlDieuKhien.Controls.Add(this.cboWidth);
            this.pnlDieuKhien.Controls.Add(this.cboDashStyle);
            this.pnlDieuKhien.Controls.Add(this.label6);
            this.pnlDieuKhien.Controls.Add(this.label5);
            this.pnlDieuKhien.Controls.Add(this.label4);
            this.pnlDieuKhien.Controls.Add(this.label3);
            this.pnlDieuKhien.Controls.Add(this.label2);
            this.pnlDieuKhien.Controls.Add(this.label1);
            this.pnlDieuKhien.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlDieuKhien.Location = new System.Drawing.Point(0, 0);
            this.pnlDieuKhien.Name = "pnlDieuKhien";
            this.pnlDieuKhien.Size = new System.Drawing.Size(308, 450);
            this.pnlDieuKhien.TabIndex = 0;
            // 
            // pnlVe
            // 
            this.pnlVe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlVe.Location = new System.Drawing.Point(308, 0);
            this.pnlVe.Name = "pnlVe";
            this.pnlVe.Size = new System.Drawing.Size(492, 450);
            this.pnlVe.TabIndex = 1;
            this.pnlVe.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlDraw_Paint);
            this.pnlVe.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pnlVe_MouseDown);
            this.pnlVe.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pnlVe_MouseMove);
            this.pnlVe.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pnlVe_MouseUp);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Dash Style:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 85);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(57, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Width:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 155);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(82, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Line Join:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 226);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(89, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "Dash Cap:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(12, 292);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(85, 20);
            this.label5.TabIndex = 4;
            this.label5.Text = "Start Cap:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(12, 360);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(78, 20);
            this.label6.TabIndex = 5;
            this.label6.Text = "End Cap:";
            // 
            // cboDashStyle
            // 
            this.cboDashStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDashStyle.FormattingEnabled = true;
            this.cboDashStyle.Location = new System.Drawing.Point(114, 22);
            this.cboDashStyle.Name = "cboDashStyle";
            this.cboDashStyle.Size = new System.Drawing.Size(170, 28);
            this.cboDashStyle.TabIndex = 6;
            this.cboDashStyle.SelectedIndexChanged += new System.EventHandler(this.cboDashStyle_SelectedIndexChanged);
            // 
            // cboWidth
            // 
            this.cboWidth.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboWidth.FormattingEnabled = true;
            this.cboWidth.Location = new System.Drawing.Point(114, 77);
            this.cboWidth.Name = "cboWidth";
            this.cboWidth.Size = new System.Drawing.Size(170, 28);
            this.cboWidth.TabIndex = 7;
            this.cboWidth.SelectedIndexChanged += new System.EventHandler(this.cboWidth_SelectedIndexChanged);
            // 
            // cboLineJoin
            // 
            this.cboLineJoin.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboLineJoin.FormattingEnabled = true;
            this.cboLineJoin.Location = new System.Drawing.Point(114, 152);
            this.cboLineJoin.Name = "cboLineJoin";
            this.cboLineJoin.Size = new System.Drawing.Size(170, 28);
            this.cboLineJoin.TabIndex = 8;
            this.cboLineJoin.SelectedIndexChanged += new System.EventHandler(this.cboLineJoin_SelectedIndexChanged);
            // 
            // cboDashCap
            // 
            this.cboDashCap.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboDashCap.FormattingEnabled = true;
            this.cboDashCap.Location = new System.Drawing.Point(114, 223);
            this.cboDashCap.Name = "cboDashCap";
            this.cboDashCap.Size = new System.Drawing.Size(170, 28);
            this.cboDashCap.TabIndex = 9;
            this.cboDashCap.SelectedIndexChanged += new System.EventHandler(this.cboDashCap_SelectedIndexChanged);
            // 
            // cboStartCap
            // 
            this.cboStartCap.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboStartCap.FormattingEnabled = true;
            this.cboStartCap.Location = new System.Drawing.Point(114, 289);
            this.cboStartCap.Name = "cboStartCap";
            this.cboStartCap.Size = new System.Drawing.Size(170, 28);
            this.cboStartCap.TabIndex = 10;
            this.cboStartCap.SelectedIndexChanged += new System.EventHandler(this.cboStartCap_SelectedIndexChanged);
            // 
            // cboEndCap
            // 
            this.cboEndCap.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboEndCap.FormattingEnabled = true;
            this.cboEndCap.Location = new System.Drawing.Point(114, 357);
            this.cboEndCap.Name = "cboEndCap";
            this.cboEndCap.Size = new System.Drawing.Size(170, 28);
            this.cboEndCap.TabIndex = 11;
            this.cboEndCap.SelectedIndexChanged += new System.EventHandler(this.cboEndCap_SelectedIndexChanged);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pnlVe);
            this.Controls.Add(this.pnlDieuKhien);
            this.Name = "Form1";
            this.Text = "Pen Demo";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlDieuKhien.ResumeLayout(false);
            this.pnlDieuKhien.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlDieuKhien;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.FlowLayoutPanel pnlVe;
        private System.Windows.Forms.ComboBox cboEndCap;
        private System.Windows.Forms.ComboBox cboStartCap;
        private System.Windows.Forms.ComboBox cboDashCap;
        private System.Windows.Forms.ComboBox cboLineJoin;
        private System.Windows.Forms.ComboBox cboWidth;
        private System.Windows.Forms.ComboBox cboDashStyle;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
    }
}

