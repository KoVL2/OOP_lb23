using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace FunctionPlotter
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            //подія Paint для панелі
            panelGraph.Paint += PanelGraph_Paint;
            // При зміні параметра або натисканні кнопки – перемальовуємо
            btnDraw.Click += (s, e) => panelGraph.Invalidate();
            numA.ValueChanged += (s, e) => panelGraph.Invalidate();
        }

        private void PanelGraph_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int width = panelGraph.Width;
            int height = panelGraph.Height;

            // Центр координат (можна налаштувати)
            float originX = width / 2f;
            float originY = height / 2f;

            // Масштаб (скільки пікселів в одиниці)
            float scale = 50f; // 1 одиниця = 50 пікселів

            // Отримуємо параметр a
            double a = (double)numA.Value;

            // Малюємо осі
            DrawAxes(g, width, height, originX, originY, scale);

            // Генеруємо точки кривої
            PointF[] points = GenerateCurvePoints(a, originX, originY, scale);

            if (points.Length > 1)
            {
                using (Pen curvePen = new Pen(Color.Red, 2))
                {
                    g.DrawLines(curvePen, points);
                }
            }
        }

        private void DrawAxes(Graphics g, int width, int height, float ox, float oy, float scale)
        {
            Pen axisPen = new Pen(Color.Black, 1);
            // Вісь X
            g.DrawLine(axisPen, 0, oy, width, oy);
            // Вісь Y
            g.DrawLine(axisPen, ox, 0, ox, height);

            // Стрілки
            AdjustableArrowCap arrowCap = new AdjustableArrowCap(4, 6);
            using (Pen arrowPen = new Pen(Color.Black, 1) { CustomEndCap = arrowCap })
            {
                // Стрілка X (вправо)
                g.DrawLine(arrowPen, width - 10, oy, width, oy);
                // Стрілка Y (вгору)
                g.DrawLine(arrowPen, ox, 0, ox, 10);
            }

            // Підписи осей
            Font font = new Font("Arial", 10);
            g.DrawString("X", font, Brushes.Black, width - 20, oy + 5);
            g.DrawString("Y", font, Brushes.Black, ox + 5, 5);

            // Підписи значень на осях (наприклад, ±1, ±2)
            for (int i = -4; i <= 4; i++)
            {
                if (i == 0) continue;
                float xPos = ox + i * scale;
                float yPos = oy - i * scale;
                // X
                if (xPos > 0 && xPos < width)
                    g.DrawString(i.ToString(), font, Brushes.Black, xPos - 5, oy + 5);
                // Y
                if (yPos > 0 && yPos < height)
                    g.DrawString(i.ToString(), font, Brushes.Black, ox + 5, yPos - 8);
            }
        }

        private PointF[] GenerateCurvePoints(double a, float ox, float oy, float scale)
        {
            // Параметр t від 0 до 2π (для замкненої кривої)
            double tMin = 0;
            double tMax = 2 * Math.PI;
            double step = 0.05; // чим менше крок, тим гладкіша крива
            int count = (int)((tMax - tMin) / step) + 1;
            PointF[] points = new PointF[count];

            for (int i = 0; i < count; i++)
            {
                double t = tMin + i * step;
                // Формули з варіанту 11
                double x = a * Math.Cos(t) * (1 + Math.Cos(t));
                double y = a * Math.Sin(t) * Math.Pow(1 + Math.Cos(t), a);
                // Перетворення в екранні координати
                float screenX = ox + (float)(x * scale);
                float screenY = oy - (float)(y * scale);// Y вісь направлена вниз
                points[i] = new PointF(screenX, screenY);
            }
            return points;
        }
        
    }
}