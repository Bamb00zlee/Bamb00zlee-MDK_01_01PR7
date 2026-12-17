using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Canvas.Classes
{
    public abstract class Figure
    {
        public double CenterX { get; set; }
        public double CenterY { get; set; }

        public Figure(double centerX, double centerY)
        {
            CenterX = centerX;
            CenterY = centerY;
        }

        // конструктор для реализация рисования
        public abstract void Draw(System.Windows.Controls.Canvas canvas);
    }
}
