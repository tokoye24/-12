using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace Практическая_работа__12
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        DispatcherTimer timer = new DispatcherTimer();

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            timer.Tick += Timer_Tick;
            timer.Interval = new TimeSpan(0, 0, 0, 1, 0);
            timer.IsEnabled = true;
        }
        private void Timer_Tick (object sender, EventArgs e)
        {
            DateTime d = DateTime.Now;
            time.Text = d.ToString("HH:mm");
            data.Text = d.ToString("dd.MM.yyyy");
            Time.Text = d.ToString("HH:mm");
            date.Text = d.ToString("dd.MM.yyyy");
        }
        private void ClearInputFields()
        {
            tb_x1.Clear();
            tb_y1.Clear();
            tb_x2.Clear();
            tb_y2.Clear();
        }

        private void ClearInputFields_click(object sender, RoutedEventArgs e)
        {
            ClearInputFields();
        }

        private void ClearOutputFields_click(object sender, RoutedEventArgs e)
        {
            tb_Res.Clear();
        }

        private void ClearFields_click(object sender, RoutedEventArgs e)
        {
            ClearInputFields();
            tb_Res.Clear();
        }

        private void Description_click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Вариант 12. Реализовать расчет задачи:\r\nНайти расстояние между двумя точками с заданными координатами (x1, y1) и (x2, \r\ny2) на плоскости. Расстояние вычисляется по окноле \r\n2 2\r\n(x2 − x1) + ( y2 − y1) .\r\nБадайкин Артём ИСП-31 03.12.2025");
        }

        private void Exit_click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Count_click(object sender, RoutedEventArgs e)
        {
            bool fx1, fy1, fx2, fy2;
            fx1 = Double.TryParse(tb_x1.Text, out double x1);
            fy1 = Double.TryParse(tb_y1.Text, out double y1);
            fx2 = Double.TryParse(tb_x2.Text, out double x2);
            fy2 = Double.TryParse(tb_y2.Text, out double y2);
            if (fx1 == true && fy1 == true && fx2 == true && fy2 == true)
            {
                double distance = Math.Sqrt((x2 - x1) * (x2 - x1) + (y2 - y1) * (y2 - y1));
                tb_Res.Text = distance.ToString();
            }
            else
            {
                MessageBox.Show("Некорректные координаты");
                tb_x1.Focus();
            }
        }

        private void Generate_click(object sender, RoutedEventArgs e)
        {
            Random rand = new Random();
            tb_x1.Text = rand.Next(100).ToString();
            tb_y1.Text = rand.Next(100).ToString();
            tb_x2.Text = rand.Next(100).ToString();
            tb_y2.Text = rand.Next(100).ToString();
        }

        private void ResDelete_textchanged(object sender, TextChangedEventArgs e)
        {
            tb_Res.Clear();
        }

        private void Secret_click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Кнопка секретная, её нельзя было жмакать");
        }

        private void Description2_click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Вариант 12. Реализовать расчёт задачи:\r\nДано трехзначное число. Используя одну операцию деления нацело, вывести \r\nпервую цифру данного числа (сотни).\r\nБадайкин Артём ИСП-31");
        }

        private void Count2_click(object sender, RoutedEventArgs e)
        {
            bool f = Int32.TryParse(tb_num.Text, out int value);
            if (f == true && value < 1000 && value > 99)
            {
                int v = value / 100;
                tb_answer.Text = v.ToString();
            }
            else 
            { 
                MessageBox.Show("Ошибка ввода данных");
                tb_num.Focus();
            }
        }

        private void ClearInputFields2_click(object sender, RoutedEventArgs e)
        {
            tb_num.Clear();
        }

        private void Generate2_click(object sender, RoutedEventArgs e)
        {
            Random rnd = new Random();
            tb_num.Text = rnd.Next(100, 999).ToString();
        }

        private void ClearOutputFields2_click(object sender, RoutedEventArgs e)
        {
            tb_answer.Clear();
        }

        private void ClearFields2_click(object sender, RoutedEventArgs e)
        {
            tb_num.Clear();
            tb_answer.Clear();
        }

        private void SecretInfo_click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("У меня не хватило фантазии на очень много кнопок");
        }

        private void ResDelete2_textchanged(object sender, TextChangedEventArgs e)
        {
            tb_answer.Clear();
        }
    }
}