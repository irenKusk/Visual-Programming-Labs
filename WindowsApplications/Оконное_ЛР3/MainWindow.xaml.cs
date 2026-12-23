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

namespace Оконное_ЛР3
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private const string ResultMarker = "--- Результаты вычислений ---";
        public MainWindow()
        {
            InitializeComponent();
        }

        //проверка правильности введённого числа
        private bool CheckNumber(string input, out double number)
        {
            input = input.Trim().Replace(',', '.');

            //проверка нуля в начале числа
            if (input.Length > 1 &&
                input[0] == '0' &&
                char.IsDigit(input[1]) &&
                !input.Contains("."))
            {
                number = 0;
                return false;
            }

            return double.TryParse(
                input,
                NumberStyles.Float,
                CultureInfo.InvariantCulture,
                out number)
                && number > 0
                && !double.IsInfinity(number)
                && !double.IsNaN(number);
        }

        private void Calculate_Click(object sender, RoutedEventArgs e)
        {
            if (CircleCheckBox.IsChecked != true &&
                TriangleCheckBox.IsChecked != true &&
                RectangleCheckBox.IsChecked != true)
            {
                MessageBox.Show(
                    "Выберите хотя бы одну фигуру!",
                    "Ошибка",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            string input = InputOutputTextBox.Text;

            int markerIndex = input.IndexOf(
                ResultMarker,
                StringComparison.Ordinal);

            if (markerIndex >= 0)
            {
                input = input.Substring(0, markerIndex);
            }

            string[] lines = input.Split(
                new[] { '\r', '\n' },
                StringSplitOptions.RemoveEmptyEntries);

            int requiredCount = 0;

            if (CircleCheckBox.IsChecked == true)
                requiredCount++;

            if (TriangleCheckBox.IsChecked == true)
                requiredCount += 2;

            if (RectangleCheckBox.IsChecked == true)
                requiredCount += 2;

            if (lines.Length != requiredCount)
            {
                MessageBox.Show(
                    "Количество введённых чисел не соответствует выбранным фигурам!\n" +
                    "Необходимо ввести чисел: " + requiredCount,
                    "Ошибка ввода",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            double[] numbers = new double[lines.Length];

            for (int i = 0; i < lines.Length; i++)
            {
                if (!CheckNumber(lines[i], out numbers[i]))
                {
                    MessageBox.Show(
                        $"Ошибка в строке  - {i + 1}. Введите положительное число!",
                        "Ошибка ввода",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);

                    return;
                }
            }

            int index = 0;

            string result = ResultMarker + Environment.NewLine;

            if (CircleCheckBox.IsChecked == true)
            {
                double radius = numbers[index++];

                double area = Math.PI * radius * radius;
                result += "Площадь круга: " + area.ToString("F2") + Environment.NewLine;
            }

            if (TriangleCheckBox.IsChecked == true)
            {
                double baseValue = numbers[index++];
                double height = numbers[index++];

                double area = baseValue * height / 2;
                result += "Площадь треугольника: " + area.ToString("F2") + Environment.NewLine;
            }

            if (RectangleCheckBox.IsChecked == true)
            {
                double length = numbers[index++];
                double width = numbers[index++];

                double area = length * width;
                result += "Площадь прямоугольника: " + area.ToString("F2") + Environment.NewLine;
            }

            InputOutputTextBox.AppendText(Environment.NewLine + result);
            InputOutputTextBox.ScrollToEnd();
        }

        //очистка поля и выбора фигуры
        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            InputOutputTextBox.Clear();

            CircleCheckBox.IsChecked = false;
            TriangleCheckBox.IsChecked = false;
            RectangleCheckBox.IsChecked = false;
        }

        //выход из программы
        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        //открытие окна с информацией
        private void About_Click(object sender, RoutedEventArgs e)
        {
            AboutWindow aboutWindow = new AboutWindow();
            aboutWindow.ShowDialog();
        }
    }
}