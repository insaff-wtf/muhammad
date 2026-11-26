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

namespace rakhmatullin_auto.Tables
{
    /// <summary>
    /// Логика взаимодействия для Page2.xaml
    /// </summary>
    public partial class ClientsTable : Page
    {
        public ClientsTable()
        {
            InitializeComponent();
            DGProducts.ItemsSource = App.DB.Clients.ToList();
        }
        private void BTAdd_Click(object sender, RoutedEventArgs e)
        {

        }

        private void BTDelete_Click(object sender, RoutedEventArgs e)
        {

        }

        private void BTEdit_Click(object sender, RoutedEventArgs e)
        {

        }



    }
}
