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
using rakhmatullin_auto.Models;


namespace rakhmatullin_auto
{
    /// <summary>
    /// Логика взаимодействия для Page1.xaml
    /// </summary>
    public partial class RegistrationPage : Page
    {
        Users user = new Users();

        

        public RegistrationPage()
        {
            InitializeComponent();

        }
        private void BTRegistration_Click(object sender, RoutedEventArgs e)
        {
            string fio = TBFIO.Text.Trim();
            string login = BLogin.Text.Trim();
            string password = BPassword.Password.Trim();
            string second_password = SBPassword.Password.Trim();

            if (string.IsNullOrEmpty(fio) || string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(second_password))
            {
                MessageBox.Show("заполните все поля");
                return;
            }
            else
            {
                if (password == second_password) { 
                    user.Login = login;
                    user.Password = password;
                    user.RoleID = 3;

                    App.DB.Users.Add(user);
                    App.DB.SaveChanges();

                    NavigationService.GoBack();
                } else
                {
                    MessageBox.Show("пароли не совпадают");
                    return;
                }
            }
        }

        private void BTBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
