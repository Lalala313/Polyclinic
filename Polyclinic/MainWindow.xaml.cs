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

namespace Polyclinic
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new AuthPage());
            Manager.MainFrame = MainFrame;
        }

        private void MainFrame_ContentRendered(object sender, EventArgs e)
        {
            bool isStartPage = MainFrame.Content is AuthPage || MainFrame.Content is ClientPage;

            // Кнопка нужна на всех страницах, кроме авторизации и самой страницы пациентов
            BtnBack.Visibility = isStartPage ? Visibility.Collapsed : Visibility.Visible;

            // Чистим историю переходов, чтобы она не копилась
            if (isStartPage)
            {
                while (MainFrame.CanGoBack) MainFrame.RemoveBackEntry();
            }
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new ClientPage());
        }
    }
}
