using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Canvas.Classes
{
    public class Circle : Figure
    {
        public double Diameter { get; set; }

        public Circle(double centerX, double centerY, double diameter)
            : base(centerX, centerY)
        {
            Diameter = diameter;
        }

        public override void Draw(System.Windows.Controls.Canvas canvas)
        {
            Ellipse ellipse = new Ellipse
            {
                Width = Diameter,
                Height = Diameter,
                Fill = Brushes.LightBlue,
                Stroke = Brushes.SteelBlue,
                StrokeThickness = 2
            };

            System.Windows.Controls.Canvas.SetLeft(ellipse, CenterX - Diameter / 2);
            System.Windows.Controls.Canvas.SetTop(ellipse, CenterY - Diameter / 2);
            canvas.Children.Add(ellipse);
        }

    }
}
