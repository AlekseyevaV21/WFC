namespace AlieksieievaDiploma
{
    partial class CanvasSizeForm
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            OK = new Button();
            textBoxWidth = new TextBox();
            textBoxHeight = new TextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(55, 9);
            label1.Name = "label1";
            label1.Size = new Size(109, 23);
            label1.TabIndex = 0;
            label1.Text = "Canvas Size";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 50);
            label2.Name = "label2";
            label2.Size = new Size(70, 23);
            label2.TabIndex = 1;
            label2.Text = "Width:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(8, 81);
            label3.Name = "label3";
            label3.Size = new Size(74, 23);
            label3.TabIndex = 1;
            label3.Text = "Height:";
            // 
            // OK
            // 
            OK.Location = new Point(55, 110);
            OK.Name = "OK";
            OK.Size = new Size(123, 55);
            OK.TabIndex = 2;
            OK.Text = "OK";
            OK.UseVisualStyleBackColor = true;
            OK.Click += button1_Click;
            // 
            // textBoxWidth
            // 
            textBoxWidth.Location = new Point(88, 44);
            textBoxWidth.Name = "textBoxWidth";
            textBoxWidth.Size = new Size(131, 29);
            textBoxWidth.TabIndex = 3;
            textBoxWidth.Text = "16";
            // 
            // textBoxHeight
            // 
            textBoxHeight.Location = new Point(88, 75);
            textBoxHeight.Name = "textBoxHeight";
            textBoxHeight.Size = new Size(131, 29);
            textBoxHeight.TabIndex = 3;
            textBoxHeight.Text = "16";
            // 
            // CanvasSizeForm
            // 
            AutoScaleDimensions = new SizeF(11F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(231, 171);
            Controls.Add(textBoxHeight);
            Controls.Add(textBoxWidth);
            Controls.Add(OK);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Georgia", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(5);
            Name = "CanvasSizeForm";
            Text = "CanvasSizeForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Button OK;
        private TextBox textBoxWidth;
        private TextBox textBoxHeight;
    }
}