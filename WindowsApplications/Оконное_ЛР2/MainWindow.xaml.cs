using System.Globalization;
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

namespace Оконное_ЛР2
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
        private void FigureRadioButton_Checked(object sender, RoutedEventArgs e)
        {
            //скрытие всех панелей
            CirclePanel.Visibility = Visibility.Collapsed;
            TrianglePanel.Visibility = Visibility.Collapsed;
            RectanglePanel.Visibility = Visibility.Collapsed;

            //отображение панели выбранной фигуры
            InputPanel.Visibility = Visibility.Visible;

            ResultLabel.Content = "";

            if (CircleRadioButton.IsChecked == true)
            {
                CirclePanel.Visibility = Visibility.Visible;
            }
            else if (TriangleRadioButton.IsChecked == true)
            {
                TrianglePanel.Visibility = Visibility.Visible;
            }
            else if (RectangleRadioButton.IsChecked == true)
            {
                RectanglePanel.Visibility = Visibility.Visible;
            }
        }

        //проверка правильности ввода
        private bool CheckNumber(string input, out double number)
        {
            input = input.Trim().Replace(',', '.');

            //проверка на ноль в начале целого числа
            if (input.Length > 1 &&
                input[0] == '0' &&
                char.IsDigit(input[1]) &&
                !input.Contains("."))
            {
                number = 0;
                return false;
            }

            //проверка корректности числа
            if (double.TryParse(input,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out number) &&
                !double.IsInfinity(number) &&
                !double.IsNaN(number) &&
                number > 0)
            {
                return true;
            }

            return false;
        }

        //вычисление площади
        private void CalculateButton_Click(
            object sender, RoutedEventArgs e)
        {
            double area = 0;
            string figure = "";

            if (CircleRadioButton.IsChecked == true)
            {
                double radius;

                if (!CheckNumber(RadiusTextBox.Text, out radius))
                {
                    MessageBox.Show(
                        "Введите корректный положительный радиус!",
                        "Ошибка ввода",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                area = Math.PI * radius * radius;
                figure = "круга";
            }
            else if (TriangleRadioButton.IsChecked == true)
            {
                double baseValue;
                double height;

                if (!CheckNumber(BaseTextBox.Text, out baseValue) ||
                    !CheckNumber(HeightTextBox.Text, out height))
                {
                    MessageBox.Show(
                        "Введите корректные положительные значения основания и высоты!",
                        "Ошибка ввода",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                area = baseValue * height / 2;
                figure = "треугольника";
            }
            else if (RectangleRadioButton.IsChecked == true)
            {
                double length;
                double width;

                if (!CheckNumber(LengthTextBox.Text, out length) ||
                    !CheckNumber(WidthTextBox.Text, out width))
                {
                    MessageBox.Show(
                        "Введите корректные положительные значения длины и ширины!",
                        "Ошибка ввода",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                area = length * width;
                figure = "прямоугольника";
            }

            string result = $"Площадь {figure}: {area:F2}";

            ResultLabel.Content = result;

            MessageBox.Show(
                result,
                "Результат вычисления",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        //выход из программы
        private void ExitButton_Click(
            object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}