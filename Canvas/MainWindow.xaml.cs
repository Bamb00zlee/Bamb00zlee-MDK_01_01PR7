using Canvas.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Canvas
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Get_Circle(object sender, RoutedEventArgs e)
        {
            double x = double.Parse(txtX.Text);   // координата центра X
            double y = double.Parse(txtY.Text);   // координата центра Y
            double d = double.Parse(txtD.Text);   // диаметр

            new Circle(x, y, d).Draw(Canvas);
        }

        private void Get_Trangl(object sender, RoutedEventArgs e)
        {
            double x = double.Parse(txtX.Text);   // центр X
            double y = double.Parse(txtY.Text);   // центр Y
            double a = double.Parse(txtA.Text);   // сторона A
            double b = double.Parse(txtB.Text);   // сторона B
            double c = double.Parse(txtC.Text);   // сторона C

            new Trangl(x, y, a, b, c).Draw(Canvas);
        }

        private void Clear(object sender, RoutedEventArgs e)
        {
            Canvas.Children.Clear();
        }
    }
}
