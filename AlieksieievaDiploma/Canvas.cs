using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace AlieksieievaDiploma
{
    public class Canvas
    {
        private Panel panel;
        private Bitmap bmp;
        private Graphics g;

        private int canvasWidth;
        private int canvasHeight;

        private bool isDrawing;
        private Point lastpoint;

        //Для Зума
        private float zoom = 1f;
        private Point panOffset = Point.Empty;  // смещение холста (пан)
        private bool isPanning = false;
        private Point lastPanPoint;             // последняя точка мыши при пане


        private Pen currentPen = new Pen(Color.Black, 1);

        public Canvas(Panel targetPanel, int width, int height)
        {
            panel = targetPanel;
            canvasWidth = width;
            canvasHeight = height;
            InitializeBitmap(canvasWidth, canvasHeight);
            
            panel.Paint += Panel_Paint;
            panel.MouseDown += Panel_MouseDown; 
            panel.MouseUp += Panel_MouseUp;
            panel.MouseMove += Panel_MouseMove;
            panel.MouseWheel += Panel_MouseWheel;
            panel.Focus();

            AutoFitZoom();
        }
        ~Canvas()
        {
            currentPen.Dispose();
        }

        private void InitializeBitmap(int width, int height)
        {
            bmp = new Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            g = Graphics.FromImage(bmp);
            g.Clear(Color.Transparent);
        }

        /*private void Panel_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
            e.Graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;

            int drawWidth = (int)(bmp.Width * zoom);
            int drawHeight = (int)(bmp.Height * zoom);

            e.Graphics.TranslateTransform(panOffset.X, panOffset.Y);
            e.Graphics.DrawImage(bmp, new Rectangle(0, 0, drawWidth, drawHeight));

            //Сетка
            for (int x = 0; x < bmp.Width; x++)
                e.Graphics.DrawLine(Pens.LightGray, x * zoom, 0, x * zoom, drawHeight);
            for (int y = 0; y < bmp.Height; y++)
                e.Graphics.DrawLine(Pens.LightGray, 0, y * zoom, drawWidth, y * zoom);
        }*/
        private void Panel_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(Color.White);

            e.Graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.Half;

            e.Graphics.TranslateTransform(panOffset.X, panOffset.Y);
            e.Graphics.ScaleTransform(zoom, zoom);

            e.Graphics.DrawImage(bmp, 0, 0);

            // сетка
            using (Pen gridPen = new Pen(Color.LightGray, 0))
            {
                for (int x = 0; x <= bmp.Width; x++)
                    e.Graphics.DrawLine(gridPen, x, 0, x, bmp.Height);

                for (int y = 0; y <= bmp.Height; y++)
                    e.Graphics.DrawLine(gridPen, 0, y, bmp.Width, y);
            }
        }
        private void Panel_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
            {
                isPanning = true;
                lastPanPoint = e.Location;
            }
            else if (e.Button == MouseButtons.Left)
            {
                isDrawing = true;
                lastpoint = ScreenToBitmap(e.Location);
            }
        }
        private void Panel_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Middle)
                isPanning = false;

            if (e.Button == MouseButtons.Left)
                isDrawing = false;
        }
        private void Panel_MouseMove(object sender, MouseEventArgs e)
        {
            if (isPanning)
            {
                panOffset.X += e.X - lastPanPoint.X;
                panOffset.Y += e.Y - lastPanPoint.Y;
                lastPanPoint = e.Location;
                panel.Invalidate();
                return;
            }

            if (!isDrawing) return;

            Point currentPoint = ScreenToBitmap(e.Location);
            g.DrawLine(currentPen, lastpoint, currentPoint);

            if (lastpoint == currentPoint)
            {
                g.FillRectangle(new SolidBrush(currentPen.Color), currentPoint.X, currentPoint.Y, 1, 1);
            }

            lastpoint = currentPoint;
            panel.Invalidate();
        }
        private void Panel_MouseWheel(object sender, MouseEventArgs e)
        {
            float oldZoom = zoom;

            if (e.Delta > 0)
                zoom *= 1.25f;
            else
                zoom /= 1.25f;

            if (zoom < 1f) zoom = 1f;
            if (zoom > 20f) zoom = 20f;

            // Zoom вокруг курсора
            panOffset.X = (int)(e.X - ((e.X - panOffset.X) * (zoom / oldZoom)));
            panOffset.Y = (int)(e.Y - ((e.Y - panOffset.Y) * (zoom / oldZoom)));

            panel.Invalidate();
        }

      /*  public void ResizeCanvas(int width, int height)
        {
            Bitmap newBmp = new Bitmap(width, height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);

            using (Graphics g2 = Graphics.FromImage(newBmp))
            {
                g2.Clear(Color.Transparent);
                g2.DrawImage(bmp, 0, 0); // переносим старый рисунок
            }

            g.Dispose();
            bmp.Dispose();

            bmp = newBmp;
            g = Graphics.FromImage(bmp);

            panel.Width = width;
            panel.Height = height;

            AutoFitZoom();
            panel.Invalidate();
        }*/

        public void ResizeCanvas(int width, int height)
        {
            Bitmap newBmp = new Bitmap(width, height, PixelFormat.Format32bppArgb);

            using (Graphics g2 = Graphics.FromImage(newBmp))
            {
                g2.Clear(Color.Transparent);

                int copyWidth = Math.Min(bmp.Width, width);
                int copyHeight = Math.Min(bmp.Height, height);

                g2.DrawImage(bmp,
                    new Rectangle(0, 0, copyWidth, copyHeight),
                    new Rectangle(0, 0, copyWidth, copyHeight),
                    GraphicsUnit.Pixel);
            }

            g.Dispose();
            bmp.Dispose();

            bmp = newBmp;
            g = Graphics.FromImage(bmp);

            AutoFitZoom();
            panel.Invalidate();
        }
        private Point ScreenToBitmap(Point screenPoint)
        {
            return new Point(
                (int)((screenPoint.X - panOffset.X) / zoom),
                (int)((screenPoint.Y - panOffset.Y) / zoom)
            );
        }

        //То, что я смогу делать внутри
        public void SetPenColor(Color color)
        {
            currentPen.Color = color;
            //if (currentPen != null)
            //{
            //    currentPen.Dispose();
            //}
            //currentPen = new Pen(color, currentPen.Width);
        }
        public void SetPenWidth(float width)
        {
            currentPen.Width = width;
        }
        public void FillBackground(Color color)
        {
            using (Graphics g2 = Graphics.FromImage(bmp))
            {
                g2.Clear(color);
            }

            panel.Invalidate();
        }

        //инструменты
        public void ZoomIn()
        {
            zoom *= 2f;
            panel.Invalidate();
        }
        public void ZoomOut()
        {
            zoom /= 2f;

            if (zoom < 1f)
                zoom = 1f;

            panel.Invalidate();
        }
        private void AutoFitZoom()
        {
            if (canvasWidth == 0 || canvasHeight == 0) return;

            float zoomX = (float)panel.Width / canvasWidth;
            float zoomY = (float)panel.Height / canvasHeight;

            zoom = Math.Min(zoomX, zoomY);

            // Чтобы был целый zoom
            zoom = Math.Min(zoomX, zoomY);

            // Центрируем холст
            panOffset.X = (int)Math.Round((panel.Width - canvasWidth * zoom) / 2f);
            panOffset.Y = (int)Math.Round((panel.Height - canvasHeight * zoom) / 2f);

            panel.Invalidate();
        }


        public Bitmap GetBitmap()
        {
            return (Bitmap)bmp.Clone();
        }
        public void SetBitmap(Bitmap bitmap)
        {
            g.Dispose();
            bmp.Dispose();

            bmp = (Bitmap)bitmap.Clone();
            g = Graphics.FromImage(bmp);

            canvasWidth = bmp.Width;
            canvasHeight = bmp.Height;

            AutoFitZoom();

            panel.Invalidate();
        }

        public void Clear()
        {
            Bitmap newBmp = new Bitmap(bmp.Width, bmp.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            using (Graphics g2 = Graphics.FromImage(newBmp))
            {
                g2.Clear(Color.Transparent);
            }

            g.Dispose();
            bmp.Dispose();

            bmp = newBmp;
            g = Graphics.FromImage(bmp);

            panel.Invalidate();
        }
        public void Open(string path)
        {
            using (Bitmap loaded = new Bitmap(path))
            {
                // старые ресурсы освобождаем
                g.Dispose();
                bmp.Dispose();

                bmp = new Bitmap(loaded.Width, loaded.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);

                using (Graphics g2 = Graphics.FromImage(bmp))
                {
                    g2.DrawImage(loaded, 0, 0);
                }

                g = Graphics.FromImage(bmp);

                canvasWidth = bmp.Width;
                canvasHeight = bmp.Height;

                AutoFitZoom();
                panel.Invalidate();
            }
        }
        public void Save(string path)
        {
            bmp.Save(path, System.Drawing.Imaging.ImageFormat.Png);
        }
    }
}
