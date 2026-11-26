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
using rakhmatullin_auto.Tables;

namespace rakhmatullin_auto
{
    /// <summary>
    /// Логика взаимодействия для Page1.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void BTCars_Click(object sender, RoutedEventArgs e)
        {
            MenuFrame.Navigate(new CarsTable());
        }

        private void BTClients_Click(object sender, RoutedEventArgs e)
        {
            MenuFrame.Navigate(new ClientsTable());
        }

        private void BTOrders_Click(object sender, RoutedEventArgs e)
        {
            MenuFrame.Navigate(new OrdersTable());
        }
        private void BTServices_Click(object sender, RoutedEventArgs e)
        {
            MenuFrame.Navigate(new ServicesTable());
        }

        private void BTRole_Click(object sender, RoutedEventArgs e)
        {
            MenuFrame.Navigate(new RolesTable());
        }

        private void BTUsers_Click(object sender, RoutedEventArgs e)
        {
            MenuFrame.Navigate(new UsersTable());
        }


        private void BTBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

    }
}
