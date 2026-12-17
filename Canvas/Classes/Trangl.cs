using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Canvas.Classes
{
    public class Trangl : Figure
    {
        public double SideA { get; set; }
        public double SideB { get; set; }
        public double SideC { get; set; }

        public Trangl(double centerX, double centerY, double sideA, double sideB, double sideC) : base(centerX, centerY)
        {
            SideA = sideA;
            SideB = sideB;
            SideC = sideC;
        }

        public override void Draw(System.Windows.Controls.Canvas canvas)
        {
            // проверка что треугольник сойдется
            if (SideA + SideB <= SideC || SideA + SideC <= SideB || SideB + SideC <= SideA)
                return;

            double x1 = 0;
            double y1 = 0;
            double x2 = SideA;
            double y2 = 0;

            // теорема косинусов для поиска 3 стороны
            double x3 = (SideA * SideA + SideB * SideB - SideC * SideC) / (2 * SideA);
            double y3 = Math.Sqrt(SideB * SideB - x3 * x3);

            // середина среднее арифметическое координат трёх вершин
            double cx = (x1 + x2 + x3) / 3.0;
            double cy = (y1 + y2 + y3) / 3.0;


            // сдвиг к центру
            double dx = CenterX - cx;
            double dy = CenterY - cy;


            // создание многоугольника
            Polygon poly = new Polygon
            {
                Fill = Brushes.LightGreen,
                Stroke = Brushes.ForestGreen,
                StrokeThickness = 2
            };

            // три вершины и сдвиг
            poly.Points.Add(new Point(x1 + dx, y1 + dy));
            poly.Points.Add(new Point(x2 + dx, y2 + dy));
            poly.Points.Add(new Point(x3 + dx, y3 + dy));

            canvas.Children.Add(poly);
        }

    }
}
