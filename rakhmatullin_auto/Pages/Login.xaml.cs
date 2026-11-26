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

namespace rakhmatullin_auto
{
    /// <summary>
    /// Логика взаимодействия для Page2.xaml
    /// </summary>
    public partial class Login : Page
    {
        public Login()
        {
            InitializeComponent();
        }

        private void BTRegistration_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegistrationPage());
        }

        private void BTLogin_Click(object sender, RoutedEventArgs e)
        {
            string login = BLogin.Text.Trim();
            string password = BPassword.Password.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("заполните все поля");
                return;
            }
            else
            {
                var user = App.DB.Users.FirstOrDefault(x => x.Login == login && x.Password == password);

                if (user != null)
                {
                    NavigationService.Navigate(new MainPage());
                }
                else
                {
                    MessageBox.Show("неправельный логин или пароль");
                }
            }
        }
    }
}
