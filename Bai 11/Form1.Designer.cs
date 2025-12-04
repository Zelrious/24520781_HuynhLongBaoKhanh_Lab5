namespace Bai_11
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
            this.pnlTools = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnColor = new System.Windows.Forms.Button();
            this.txtWidth = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radEllipse = new System.Windows.Forms.RadioButton();
            this.radRect = new System.Windows.Forms.RadioButton();
            this.radLine = new System.Windows.Forms.RadioButton();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.radTexture = new System.Windows.Forms.RadioButton();
            this.radHatch = new System.Windows.Forms.RadioButton();
            this.radSolid = new System.Windows.Forms.RadioButton();
            this.radGradient = new System.Windows.Forms.RadioButton();
            this.picCanvas = new System.Windows.Forms.Panel();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog();
            this.pnlTools.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTools
            // 
            this.pnlTools.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.pnlTools.Controls.Add(this.groupBox3);
            this.pnlTools.Controls.Add(this.groupBox2);
            this.pnlTools.Controls.Add(this.groupBox1);
            this.pnlTools.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlTools.Location = new System.Drawing.Point(0, 0);
            this.pnlTools.Name = "pnlTools";
            this.pnlTools.Size = new System.Drawing.Size(232, 523);
            this.pnlTools.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.btnColor);
            this.groupBox2.Controls.Add(this.txtWidth);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.groupBox2.Location = new System.Drawing.Point(12, 136);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(200, 118);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Pen";
            // 
            // btnColor
            // 
            this.btnColor.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnColor.Location = new System.Drawing.Point(31, 66);
            this.btnColor.Name = "btnColor";
            this.btnColor.Size = new System.Drawing.Size(139, 30);
            this.btnColor.TabIndex = 2;
            this.btnColor.Text = "Color...";
            this.btnColor.UseVisualStyleBackColor = true;
            this.btnColor.Click += new System.EventHandler(this.btnColor_Click);
            // 
            // txtWidth
            // 
            this.txtWidth.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtWidth.Location = new System.Drawing.Point(56, 28);
            this.txtWidth.Multiline = true;
            this.txtWidth.Name = "txtWidth";
            this.txtWidth.Size = new System.Drawing.Size(100, 22);
            this.txtWidth.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.MenuText;
            this.label1.Location = new System.Drawing.Point(6, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Width:";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radEllipse);
            this.groupBox1.Controls.Add(this.radRect);
            this.groupBox1.Controls.Add(this.radLine);
            this.groupBox1.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(200, 118);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Shapes";
            // 
            // radEllipse
            // 
            this.radEllipse.AutoSize = true;
            this.radEllipse.ForeColor = System.Drawing.SystemColors.MenuText;
            this.radEllipse.Location = new System.Drawing.Point(6, 73);
            this.radEllipse.Name = "radEllipse";
            this.radEllipse.Size = new System.Drawing.Size(69, 20);
            this.radEllipse.TabIndex = 2;
            this.radEllipse.Text = "Ellipse";
            this.radEllipse.UseVisualStyleBackColor = true;
            // 
            // radRect
            // 
            this.radRect.AutoSize = true;
            this.radRect.ForeColor = System.Drawing.SystemColors.MenuText;
            this.radRect.Location = new System.Drawing.Point(6, 47);
            this.radRect.Name = "radRect";
            this.radRect.Size = new System.Drawing.Size(90, 20);
            this.radRect.TabIndex = 1;
            this.radRect.Text = "Rectangle";
            this.radRect.UseVisualStyleBackColor = true;
            // 
            // radLine
            // 
            this.radLine.AutoSize = true;
            this.radLine.Checked = true;
            this.radLine.ForeColor = System.Drawing.SystemColors.MenuText;
            this.radLine.Location = new System.Drawing.Point(6, 21);
            this.radLine.Name = "radLine";
            this.radLine.Size = new System.Drawing.Size(53, 20);
            this.radLine.TabIndex = 0;
            this.radLine.TabStop = true;
            this.radLine.Text = "Line";
            this.radLine.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.radGradient);
            this.groupBox3.Controls.Add(this.radTexture);
            this.groupBox3.Controls.Add(this.radHatch);
            this.groupBox3.Controls.Add(this.radSolid);
            this.groupBox3.ForeColor = System.Drawing.SystemColors.HotTrack;
            this.groupBox3.Location = new System.Drawing.Point(12, 269);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(200, 242);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Shapes";
            // 
            // radTexture
            // 
            this.radTexture.AutoSize = true;
            this.radTexture.ForeColor = System.Drawing.SystemColors.MenuText;
            this.radTexture.Location = new System.Drawing.Point(6, 117);
            this.radTexture.Name = "radTexture";
            this.radTexture.Size = new System.Drawing.Size(107, 20);
            this.radTexture.TabIndex = 2;
            this.radTexture.TabStop = true;
            this.radTexture.Text = "TextureBrush";
            this.radTexture.UseVisualStyleBackColor = true;
            // 
            // radHatch
            // 
            this.radHatch.AutoSize = true;
            this.radHatch.ForeColor = System.Drawing.SystemColors.MenuText;
            this.radHatch.Location = new System.Drawing.Point(6, 66);
            this.radHatch.Name = "radHatch";
            this.radHatch.Size = new System.Drawing.Size(97, 20);
            this.radHatch.TabIndex = 1;
            this.radHatch.TabStop = true;
            this.radHatch.Text = "HatchBrush";
            this.radHatch.UseVisualStyleBackColor = true;
            // 
            // radSolid
            // 
            this.radSolid.AutoSize = true;
            this.radSolid.ForeColor = System.Drawing.SystemColors.MenuText;
            this.radSolid.Location = new System.Drawing.Point(6, 21);
            this.radSolid.Name = "radSolid";
            this.radSolid.Size = new System.Drawing.Size(93, 20);
            this.radSolid.TabIndex = 0;
            this.radSolid.TabStop = true;
            this.radSolid.Text = "SolidBrush";
            this.radSolid.UseVisualStyleBackColor = true;
            // 
            // radGradient
            // 
            this.radGradient.AutoSize = true;
            this.radGradient.ForeColor = System.Drawing.SystemColors.MenuText;
            this.radGradient.Location = new System.Drawing.Point(6, 166);
            this.radGradient.Name = "radGradient";
            this.radGradient.Size = new System.Drawing.Size(147, 20);
            this.radGradient.TabIndex = 3;
            this.radGradient.TabStop = true;
            this.radGradient.Text = "LinearGradienBrush";
            this.radGradient.UseVisualStyleBackColor = true;
            // 
            // picCanvas
            // 
            this.picCanvas.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.picCanvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.picCanvas.Location = new System.Drawing.Point(232, 0);
            this.picCanvas.Name = "picCanvas";
            this.picCanvas.Size = new System.Drawing.Size(568, 523);
            this.picCanvas.TabIndex = 1;
            this.picCanvas.Paint += new System.Windows.Forms.PaintEventHandler(this.picCanvas_Paint);
            this.picCanvas.MouseDown += new System.Windows.Forms.MouseEventHandler(this.picCanvas_MouseDown);
            this.picCanvas.MouseMove += new System.Windows.Forms.MouseEventHandler(this.picCanvas_MouseMove);
            this.picCanvas.MouseUp += new System.Windows.Forms.MouseEventHandler(this.picCanvas_MouseUp);
            this.picCanvas.Resize += new System.EventHandler(this.picCanvas_Resize);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 523);
            this.Controls.Add(this.picCanvas);
            this.Controls.Add(this.pnlTools);
            this.Name = "Form1";
            this.Text = "Bai Thi";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.pnlTools.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlTools;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnColor;
        private System.Windows.Forms.TextBox txtWidth;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radEllipse;
        private System.Windows.Forms.RadioButton radRect;
        private System.Windows.Forms.RadioButton radLine;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.RadioButton radGradient;
        private System.Windows.Forms.RadioButton radTexture;
        private System.Windows.Forms.RadioButton radHatch;
        private System.Windows.Forms.RadioButton radSolid;
        private System.Windows.Forms.Panel picCanvas;
        private System.Windows.Forms.ColorDialog colorDialog1;
    }
}

