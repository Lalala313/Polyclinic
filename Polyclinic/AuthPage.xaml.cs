
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Polyclinic
{
    public partial class AuthPage : Page
    {
        public AuthPage()
        {
            InitializeComponent();
        }

        private void LoginBtn_Click(object sender, RoutedEventArgs e)
        {
            string login = TBLogin.Text.Trim();
            string password = PBPassword.Password;

            if (string.IsNullOrWhiteSpace(login) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите логин и пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var user = PolyclinicEntities.GetContext().Users.FirstOrDefault(u => u.UsersLogin == login && u.UsersPassword == password);

            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль!","Ошибка авторизации",MessageBoxButton.OK,MessageBoxImage.Error);
                return;
            }

            Manager.MainFrame.Navigate(new ClientPage());
        }
    }
}
