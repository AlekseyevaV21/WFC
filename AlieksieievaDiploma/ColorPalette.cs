using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AlieksieievaDiploma
{
    internal class ColorPalette
    {
        private Panel panel;
        private List<Color> colors;
        private int colorSize = 30;
        private int padding = 5;
        private Color selectionColor = Color.Empty;


        public event Action<Color> ColorSelected;

        public ColorPalette(Panel targetPanel)
        {
            panel = targetPanel;

            //список цветов
            colors = new List<Color>
            {
                Color.Black
            };

            panel.Paint += Panel_Paint;
            panel.MouseClick += Panel_MouseClick;
        }

        //Методы для отрисовки ячеек
        private Rectangle GetCellRectangle(int index, int columns)
        {
            int row = index / columns;
            int col = index % columns;

            return new Rectangle(
                col * (colorSize + padding),
                row * (colorSize + padding),
                colorSize,
                colorSize);
        }
        private void DrawCell(PaintEventArgs e, int index, Color color, int columns)
        {
            Rectangle rect = GetCellRectangle(index, columns);

            using (SolidBrush brush = new SolidBrush(color))
            {
                e.Graphics.FillRectangle(brush, rect);
                e.Graphics.DrawRectangle(Pens.Black, rect);
            }
        }
        private void UpdateScrollArea(int columns)
        {
            int totalItems = colors.Count + 1; // +1 для "+"
            int rows = (int)Math.Ceiling((double)totalItems / columns);

            int height = rows * (colorSize + padding);

            panel.AutoScrollMinSize = new Size(0, height);
        }

        //обработчики
        private void Panel_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.TranslateTransform(panel.AutoScrollPosition.X, panel.AutoScrollPosition.Y);

            int columns = panel.ClientSize.Width / (colorSize + padding);
            if (columns == 0) columns = 1;

            //for (int i = 0; i < colors.Count; i++)
            //{
            //    int row = i / columns;
            //    int col = i % columns;

            //    Rectangle rect = new Rectangle(i * (colorSize + padding), 0, colorSize, colorSize);

            //    using (SolidBrush brush = new SolidBrush(colors[i]))
            //    {
            //        e.Graphics.FillRectangle(brush, rect);
            //        e.Graphics.DrawRectangle(Pens.Black, rect);
            //    }

            //    if (colors[i] == selectionColor)
            //    {
            //        e.Graphics.DrawRectangle(new Pen(Color.White, 3), rect);
            //    }
            //}

            //Существующие цвета
            for (int i = 0; i < colors.Count; i++)
            {
                DrawCell(e, i, colors[i], columns);

                if (colors[i] == selectionColor)
                {
                    Rectangle rect = GetCellRectangle(i, columns);
                    using (Pen pen = new Pen(Color.White, 3))
                    {
                        e.Graphics.DrawRectangle(pen, rect);
                    }
                }
            }

            //Ячейка для моего "+"
            int plusIndex = colors.Count;
            Rectangle plusRect = GetCellRectangle(plusIndex, columns);

            e.Graphics.FillRectangle(Brushes.LightGray, plusRect);
            e.Graphics.DrawRectangle(Pens.Black, plusRect);

            //Сам "+"
            using (Font font = new Font("Arial", 16, FontStyle.Bold))
            using (StringFormat sf = new StringFormat()
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                }
            )
            {
                e.Graphics.DrawString("+", font, Brushes.Black, plusRect, sf);
            }
            UpdateScrollArea(columns);
        }

        private void Panel_MouseClick(object sender, MouseEventArgs e) //удаление цвета тут
        {
            int columns = Math.Max(1, panel.ClientSize.Width / (colorSize + padding));
            Point adjustedPoint = new Point(e.X - panel.AutoScrollPosition.X, e.Y - panel.AutoScrollPosition.Y);
            if (columns == 0) columns = 1;

            //for (int i = 0; i < colors.Count; i++)
            //{
            //    int row = i / columns;
            //    int col = i % columns;

            //    Rectangle rect = new Rectangle(i * (colorSize + padding), 0, colorSize, colorSize);
            //    if (rect.Contains(e.Location))
            //    {
            //        selectionColor = colors[i];
            //        panel.Invalidate();         //перерисовываю
            //        if (ColorSelected != null)
            //        {
            //            ColorSelected(colors[i]);
            //        }
            //        break;
            //    }
            //}

            for (int i = 0; i <= colors.Count; i++)
            {
                Rectangle rect = GetCellRectangle(i, columns);

                if (rect.Contains(adjustedPoint))
                {
                    if (i == colors.Count)  //+
                    {
                        using (ColorDialog dialog = new ColorDialog())
                        {
                            if (dialog.ShowDialog() == DialogResult.OK)
                            {
                                Color newColor = dialog.Color;

                                //Проверка повторок
                                if (!colors.Contains(newColor))
                                {
                                    colors.Add(newColor);
                                    selectionColor = newColor;
                                    if (ColorSelected != null)
                                    {
                                        ColorSelected(colors[i]);
                                    }
                                }
                                else
                                {
                                    selectionColor = newColor;
                                }
                                panel.Invalidate();
                            }
                        }
                    }
                    else
                    {
                        if (e.Button == MouseButtons.Middle) //удаление цвета
                        {
                            Color removedColor = colors[i];
                            colors.RemoveAt(i);

                            if (selectionColor == removedColor)
                                selectionColor = Color.Empty;
                            panel.Invalidate();
                            return;
                        }
                        if (e.Button == MouseButtons.Left) //меню
                        {
                            selectionColor = colors[i];
                            if (ColorSelected != null)
                            {
                                ColorSelected(colors[i]);
                            }
                            panel.Invalidate();
                            break;
                        }
                    }
                }
            }
        }

        //методы связанные с изменением/добавлением/удалением цвета
        public void AddColor(Color color)
        {
            colors.Add(color);
            panel.Invalidate();
        }
    }
}
