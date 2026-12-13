using System.Windows.Forms;

namespace AlieksieievaDiploma
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            btnCreateImage = new Button();
            colorDialog1 = new ColorDialog();
            panelCanvas = new Panel();
            gbWorkZone = new GroupBox();
            panelTools = new Panel();
            bttnReset = new Button();
            label2 = new Label();
            numHeight = new NumericUpDown();
            numWidth = new NumericUpDown();
            label1 = new Label();
            panelPalette = new FlowLayoutPanel();
            gbResult = new GroupBox();
            panelResult = new Panel();
            btnSaveImage = new Button();
            panelToolsRez = new Panel();
            numWidthRez = new NumericUpDown();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            numHeightRez = new NumericUpDown();
            numSizeTile = new NumericUpDown();
            contextMenuStrip1 = new ContextMenuStrip(components);
            backgroundToolStripMenuItem = new ToolStripMenuItem();
            clearToolStripMenuItem = new ToolStripMenuItem();
            openToolStripMenuItem = new ToolStripMenuItem();
            saveToolStripMenuItem = new ToolStripMenuItem();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            pbCreateImage = new PictureBox();
            gbWorkZone.SuspendLayout();
            panelTools.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numHeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numWidth).BeginInit();
            gbResult.SuspendLayout();
            panelResult.SuspendLayout();
            panelToolsRez.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numWidthRez).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numHeightRez).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSizeTile).BeginInit();
            contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbCreateImage).BeginInit();
            SuspendLayout();
            // 
            // btnCreateImage
            // 
            btnCreateImage.Location = new Point(5, 315);
            btnCreateImage.Name = "btnCreateImage";
            btnCreateImage.Size = new Size(106, 36);
            btnCreateImage.TabIndex = 0;
            btnCreateImage.Text = "Create";
            btnCreateImage.UseVisualStyleBackColor = true;
            btnCreateImage.Click += btnCreateImage_Click;
            // 
            // panelCanvas
            // 
            panelCanvas.BackColor = Color.White;
            panelCanvas.Location = new Point(3, 25);
            panelCanvas.Name = "panelCanvas";
            panelCanvas.Size = new Size(256, 354);
            panelCanvas.TabIndex = 3;
            panelCanvas.DoubleClick += panelCanvas_DoubleClick;
            // 
            // gbWorkZone
            // 
            gbWorkZone.Controls.Add(panelTools);
            gbWorkZone.Controls.Add(panelPalette);
            gbWorkZone.Controls.Add(panelCanvas);
            gbWorkZone.Location = new Point(12, 12);
            gbWorkZone.Name = "gbWorkZone";
            gbWorkZone.Size = new Size(262, 382);
            gbWorkZone.TabIndex = 4;
            gbWorkZone.TabStop = false;
            gbWorkZone.Text = "PaintZone";
            // 
            // panelTools
            // 
            panelTools.Controls.Add(bttnReset);
            panelTools.Controls.Add(label2);
            panelTools.Controls.Add(numHeight);
            panelTools.Controls.Add(numWidth);
            panelTools.Controls.Add(label1);
            panelTools.Dock = DockStyle.Top;
            panelTools.Location = new Point(3, 25);
            panelTools.Name = "panelTools";
            panelTools.Size = new Size(256, 45);
            panelTools.TabIndex = 5;
            // 
            // bttnReset
            // 
            bttnReset.Font = new Font("Georgia", 12F);
            bttnReset.Location = new Point(193, 10);
            bttnReset.Name = "bttnReset";
            bttnReset.Size = new Size(60, 29);
            bttnReset.TabIndex = 8;
            bttnReset.Text = "Reset";
            bttnReset.UseVisualStyleBackColor = true;
            bttnReset.Click += bttnReset_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Georgia", 12F);
            label2.Location = new Point(98, 14);
            label2.Name = "label2";
            label2.Size = new Size(25, 18);
            label2.TabIndex = 7;
            label2.Text = "H:";
            // 
            // numHeight
            // 
            numHeight.Font = new Font("Georgia", 12F);
            numHeight.Location = new Point(129, 10);
            numHeight.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numHeight.Name = "numHeight";
            numHeight.Size = new Size(58, 26);
            numHeight.TabIndex = 6;
            numHeight.Value = new decimal(new int[] { 16, 0, 0, 0 });
            numHeight.ValueChanged += numHeight_ValueChanged;
            // 
            // numWidth
            // 
            numWidth.Font = new Font("Georgia", 12F);
            numWidth.Location = new Point(37, 10);
            numWidth.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numWidth.Name = "numWidth";
            numWidth.Size = new Size(58, 26);
            numWidth.TabIndex = 6;
            numWidth.Value = new decimal(new int[] { 16, 0, 0, 0 });
            numWidth.ValueChanged += numWidth_ValueChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Georgia", 12F);
            label1.Location = new Point(3, 14);
            label1.Name = "label1";
            label1.Size = new Size(28, 18);
            label1.TabIndex = 7;
            label1.Text = "W:";
            // 
            // panelPalette
            // 
            panelPalette.AutoScroll = true;
            panelPalette.Dock = DockStyle.Bottom;
            panelPalette.Location = new Point(3, 332);
            panelPalette.Name = "panelPalette";
            panelPalette.Size = new Size(256, 47);
            panelPalette.TabIndex = 4;
            // 
            // gbResult
            // 
            gbResult.Controls.Add(panelResult);
            gbResult.Location = new Point(455, 12);
            gbResult.Name = "gbResult";
            gbResult.Size = new Size(268, 382);
            gbResult.TabIndex = 5;
            gbResult.TabStop = false;
            gbResult.Text = "Result";
            // 
            // panelResult
            // 
            panelResult.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            panelResult.BackColor = Color.White;
            panelResult.Controls.Add(btnSaveImage);
            panelResult.Controls.Add(panelToolsRez);
            panelResult.Controls.Add(btnCreateImage);
            panelResult.Location = new Point(3, 25);
            panelResult.Name = "panelResult";
            panelResult.Size = new Size(262, 354);
            panelResult.TabIndex = 6;
            // 
            // btnSaveImage
            // 
            btnSaveImage.Location = new Point(132, 315);
            btnSaveImage.Name = "btnSaveImage";
            btnSaveImage.Size = new Size(124, 36);
            btnSaveImage.TabIndex = 0;
            btnSaveImage.Text = "Save";
            btnSaveImage.UseVisualStyleBackColor = true;
            btnSaveImage.Click += btnSaveImage_Click;
            // 
            // panelToolsRez
            // 
            panelToolsRez.BackColor = SystemColors.Control;
            panelToolsRez.Controls.Add(numWidthRez);
            panelToolsRez.Controls.Add(label3);
            panelToolsRez.Controls.Add(label4);
            panelToolsRez.Controls.Add(label5);
            panelToolsRez.Controls.Add(numHeightRez);
            panelToolsRez.Controls.Add(numSizeTile);
            panelToolsRez.Dock = DockStyle.Top;
            panelToolsRez.Location = new Point(0, 0);
            panelToolsRez.Name = "panelToolsRez";
            panelToolsRez.Size = new Size(262, 56);
            panelToolsRez.TabIndex = 8;
            // 
            // numWidthRez
            // 
            numWidthRez.Font = new Font("Georgia", 12F);
            numWidthRez.Location = new Point(5, 27);
            numWidthRez.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numWidthRez.Name = "numWidthRez";
            numWidthRez.Size = new Size(58, 26);
            numWidthRez.TabIndex = 6;
            numWidthRez.Value = new decimal(new int[] { 8, 0, 0, 0 });
            numWidthRez.ValueChanged += numWidth_ValueChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Georgia", 12F);
            label3.Location = new Point(5, 6);
            label3.Name = "label3";
            label3.Size = new Size(28, 18);
            label3.TabIndex = 7;
            label3.Text = "W:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Georgia", 12F);
            label4.Location = new Point(69, 6);
            label4.Name = "label4";
            label4.Size = new Size(25, 18);
            label4.TabIndex = 7;
            label4.Text = "H:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Georgia", 12F);
            label5.Location = new Point(182, 6);
            label5.Name = "label5";
            label5.Size = new Size(74, 18);
            label5.TabIndex = 7;
            label5.Text = "Size tiles:";
            // 
            // numHeightRez
            // 
            numHeightRez.Font = new Font("Georgia", 12F);
            numHeightRez.Location = new Point(69, 27);
            numHeightRez.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numHeightRez.Name = "numHeightRez";
            numHeightRez.Size = new Size(58, 26);
            numHeightRez.TabIndex = 6;
            numHeightRez.Value = new decimal(new int[] { 8, 0, 0, 0 });
            numHeightRez.ValueChanged += numHeight_ValueChanged;
            // 
            // numSizeTile
            // 
            numSizeTile.Font = new Font("Georgia", 12F);
            numSizeTile.Location = new Point(182, 27);
            numSizeTile.Maximum = new decimal(new int[] { 1024, 0, 0, 0 });
            numSizeTile.Name = "numSizeTile";
            numSizeTile.Size = new Size(74, 26);
            numSizeTile.TabIndex = 6;
            numSizeTile.Value = new decimal(new int[] { 4, 0, 0, 0 });
            numSizeTile.ValueChanged += numHeight_ValueChanged;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { backgroundToolStripMenuItem, clearToolStripMenuItem, openToolStripMenuItem, saveToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(139, 92);
            // 
            // backgroundToolStripMenuItem
            // 
            backgroundToolStripMenuItem.Name = "backgroundToolStripMenuItem";
            backgroundToolStripMenuItem.Size = new Size(138, 22);
            backgroundToolStripMenuItem.Text = "Background";
            backgroundToolStripMenuItem.Click += backgroundToolStripMenuItem_Click;
            // 
            // clearToolStripMenuItem
            // 
            clearToolStripMenuItem.Name = "clearToolStripMenuItem";
            clearToolStripMenuItem.Size = new Size(138, 22);
            clearToolStripMenuItem.Text = "Clear";
            clearToolStripMenuItem.Click += clearToolStripMenuItem_Click;
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.Size = new Size(138, 22);
            openToolStripMenuItem.Text = "Open";
            openToolStripMenuItem.Click += openToolStripMenuItem_Click;
            // 
            // saveToolStripMenuItem
            // 
            saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            saveToolStripMenuItem.Size = new Size(138, 22);
            saveToolStripMenuItem.Text = "Save";
            saveToolStripMenuItem.Click += saveToolStripMenuItem_Click;
            // 
            // pbCreateImage
            // 
            pbCreateImage.Location = new Point(280, 23);
            pbCreateImage.Name = "pbCreateImage";
            pbCreateImage.Size = new Size(169, 160);
            pbCreateImage.TabIndex = 6;
            pbCreateImage.TabStop = false;
            pbCreateImage.Visible = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(735, 400);
            Controls.Add(pbCreateImage);
            Controls.Add(gbWorkZone);
            Controls.Add(gbResult);
            Font = new Font("Georgia", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(5);
            Name = "Form1";
            Text = "Diploma AlieksieievaV";
            gbWorkZone.ResumeLayout(false);
            panelTools.ResumeLayout(false);
            panelTools.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numHeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)numWidth).EndInit();
            gbResult.ResumeLayout(false);
            panelResult.ResumeLayout(false);
            panelToolsRez.ResumeLayout(false);
            panelToolsRez.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numWidthRez).EndInit();
            ((System.ComponentModel.ISupportInitialize)numHeightRez).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSizeTile).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbCreateImage).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnCreateImage;
        private ColorDialog colorDialog1;
        private Panel panelCanvas;
        private GroupBox gbWorkZone;
        private GroupBox gbResult;
        private Button btnSaveImage;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem backgroundToolStripMenuItem;
        private ToolStripMenuItem clearToolStripMenuItem;
        private ToolStripMenuItem openToolStripMenuItem;
        private FlowLayoutPanel panelPalette;
        private ToolStripMenuItem saveToolStripMenuItem;
        private Panel panelTools;
        private Button bttnReset;
        private Label label2;
        private NumericUpDown numHeight;
        private NumericUpDown numWidth;
        private Label label1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Panel panelResult;
        private Label label5;
        private Label label4;
        private NumericUpDown numSizeTile;
        private NumericUpDown numHeightRez;
        private NumericUpDown numWidthRez;
        private Label label3;
        private Panel panelToolsRez;
        private PictureBox pbCreateImage;
    }
}
