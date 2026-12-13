using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Linq;
using static System.Windows.Forms.AxHost;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Drawing.Printing;
using Microsoft.VisualBasic;

namespace AlieksieievaDiploma
{
    public partial class Form1 : Form
    {
        private Canvas canvas;
        private Canvas resultCanvas;
        private ColorPalette palette;

        public Form1()
        {
            InitializeComponent();
            canvas = new Canvas(panelCanvas, (int)numWidth.Value, (int)numHeight.Value);
            resultCanvas = new Canvas(panelResult, (int)numWidthRez.Value, (int)numHeightRez.Value);
            palette = new ColorPalette(panelPalette);
            palette.ColorSelected += color => canvas.SetPenColor(color);
        }

        private void panelCanvas_DoubleClick(object sender, EventArgs e)
        {
            panelCanvas.ContextMenuStrip = contextMenuStrip1;
        }

        private void clearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            canvas.Clear();
        }

        private void bttnReset_Click(object sender, EventArgs e)
        {
            canvas.ResizeCanvas((int)numWidth.Value, (int)numHeight.Value);
        }

        private void numHeight_ValueChanged(object sender, EventArgs e)
        {
            canvas.ResizeCanvas((int)numWidth.Value, (int)numHeight.Value);
        }

        private void numWidth_ValueChanged(object sender, EventArgs e)
        {
            canvas.ResizeCanvas((int)numWidth.Value, (int)numHeight.Value);
        }

        private void backgroundToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (ColorDialog dialog = new ColorDialog())
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    canvas.FillBackground(dialog.Color);
                }
            }
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "PNG Image|*.png";
                dialog.DefaultExt = "png";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    canvas.Save(dialog.FileName);
                }
            }
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "PNG Image|*.png";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    Bitmap bmp = new Bitmap(dialog.FileName);

                    numWidth.Value = bmp.Width;
                    numHeight.Value = bmp.Height;
                    canvas.ResizeCanvas(bmp.Width, bmp.Height);
                    canvas.Open(dialog.FileName);
                }
            }
        }

        private void btnSaveImage_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "PNG Image|*.png";
                dialog.DefaultExt = "png";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    resultCanvas.Save(dialog.FileName);
                }
            }
        }

        private void btnCreateImage_Click(object sender, EventArgs e)
        {

            Bitmap source = canvas.GetBitmap();
            TileExtractor extractor = new TileExtractor();

            //Ориги + повороті
            List<Tile> tiles = extractor.Extract(source, (int)numSizeTile.Value);

            panelResult.BackColor = Color.Red;

            WaveField result = null;
            int attempts = 0;

            while (result == null && attempts < 5)
            {
                attempts++;
                WFCSolver solver = new WFCSolver(tiles, (int)numWidthRez.Value, (int)numHeightRez.Value);
                solver.StateChanged += field =>
                {
                    Bitmap preview =solver.BuildPreviewBitmap((int)numSizeTile.Value);
                    resultCanvas.SetBitmap(preview);
                    Application.DoEvents();

                    System.Threading.Thread.Sleep(100);
                };
                result = solver.Run();

                // bitmap ВОТ ТУТ, хватит искать уже
                if (result != null)
                {
                    Bitmap generated = solver.BuildBitmap((int)numSizeTile.Value);
                    resultCanvas.SetBitmap(generated);
                }
            }

            //Оригинальный тайл без rotation
            Tile previewTile = tiles.FirstOrDefault(t => t.Rotation == 0);

            if (previewTile != null)
            {
                pbCreateImage.Image = previewTile.Image;
            }

            if (result == null)
            {
                MessageBox.Show("Не удалось сгенерировать изображение.\n" + "Возникло противоречие в правилах WFC.");
            }

        }
    }
}
