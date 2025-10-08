using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Text.RegularExpressions;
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

namespace TriangleTest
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
        private void hide_interface()
        {
            main_title.Visibility = Visibility.Collapsed;
            fstside.Visibility = Visibility.Collapsed;
            sndside.Visibility = Visibility.Collapsed;
            trdside.Visibility = Visibility.Collapsed;
            check_bttn.Visibility = Visibility.Collapsed;
            reset_bttn.IsEnabled = true;
            reset_bttn.Visibility = Visibility.Visible;
            result.Visibility = Visibility.Visible;
        }

        private void check_bttn_Click(object sender, RoutedEventArgs e)
        {
            int a, b, c;
            try
            {
                a = int.Parse(fstside.Text);
                b = int.Parse(sndside.Text);
                c = int.Parse(trdside.Text);

            }
            catch (System.FormatException)
            {
                hide_interface();
                result.Text = "Введено некорерктное значение.\nВведите неотрицательное число.";
                return;
            }

            if ((a + b) <= c | (b + c) <= a | (a + c) <= b)
            {
                hide_interface();
                result.Text = "Такого треугольника не существует";
            }
            else if (a == b & b == c)
            {
                hide_interface();
                result.Text = "Треугольник равносторонний";
            }
            else if (a == b | b == c | a == c)
            {
                hide_interface();
                result.Text = "Треугольник равнобедренный";
            }
            else
            {
                hide_interface();
                result.Text = "Треугольник разносторонний";
            }
        }

        private void reset_bttn_Click(object sender, RoutedEventArgs e)
        {
            main_title.Visibility = Visibility.Visible;
            fstside.Visibility = Visibility.Visible;
            sndside.Visibility = Visibility.Visible;
            trdside.Visibility = Visibility.Visible;
            check_bttn.Visibility = Visibility.Visible;
            result.Visibility = Visibility.Collapsed;
            reset_bttn.Visibility = Visibility.Collapsed;
            reset_bttn.IsEnabled = false;
            fstside.Text = string.Empty; sndside.Text = string.Empty; trdside.Text = string.Empty;
        }
    }
}
