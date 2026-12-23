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
using System;

namespace Оконное_ЛР1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        //флажок для определения текущей фотографии
        private bool isFirstPhoto = true;

        public MainWindow()
        {
            InitializeComponent();
        }

        //кнопка переключения фотографий
        private void SwitchPhotoButton_Click(
            object sender, RoutedEventArgs e)
        {
            if (isFirstPhoto)
            {
                FirstImage.Visibility = Visibility.Collapsed;
                SecondImage.Visibility = Visibility.Visible;

                isFirstPhoto = false;
            }
            else
            {
                FirstImage.Visibility = Visibility.Visible;
                SecondImage.Visibility = Visibility.Collapsed;

                isFirstPhoto = true;
            }
        }

        //кнопка удаления фотографий
        private void RemovePhotoButton_Click(
            object sender, RoutedEventArgs e)
        {
            FirstImage.Visibility = Visibility.Collapsed;
            SecondImage.Visibility = Visibility.Collapsed;

            SwitchPhotoButton.IsEnabled = false;
            RemovePhotoButton.IsEnabled = false;
        }

        //кнопка выхода из приложения
        private void ExitButton_Click(
            object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

    }
}