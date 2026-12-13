using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AlieksieievaDiploma
{
    public partial class CanvasSizeForm : Form
    {
        public int CanvasWidth { get; private set; }
        public int CanvasHeight { get; private set; }

        public CanvasSizeForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBoxWidth.Text, out int w) &&
                int.TryParse(textBoxHeight.Text, out int h))
            {
                CanvasWidth = w;
                CanvasHeight = h;

                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("Please enter correct numbers");
            }
        }

        public CanvasSizeForm(int width, int height)
        {
            InitializeComponent();

            textBoxWidth.Text = width.ToString();
            textBoxHeight.Text = height.ToString();
        }
    }
}
