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
    public partial class AddServicesPage : Page
    {
        Cars cars;

        public AddServicesPage(Cars selectedCars)
        {
            InitializeComponent();
            cars = selectedCars;
            CBClientID.ItemsSource = App.DB.Clients.ToList();
            DataContext = cars;
        }

        public AddServicesPage()
        {
            InitializeComponent();
            cars = new Cars();
            CBClientID.ItemsSource = App.DB.Clients.ToList();
            DataContext = cars;
        }

        private void BTSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TBMake.Text) ||
                string.IsNullOrWhiteSpace(TBModel.Text) ||
                string.IsNullOrWhiteSpace(TBYear.Text) ||
                string.IsNullOrWhiteSpace(TBLicensePlate.Text) ||
                string.IsNullOrWhiteSpace(TBVIN.Text) ||
               
                CBClientID.SelectedItem == null)
            {
                MessageBox.Show("заполните все поля!");
                return;
            } else
            {
                App.DB.Cars.Add(cars);
            }
            App.DB.SaveChanges();
            MessageBox.Show("Успешно!");
            NavigationService.GoBack();
        }

        private void BTCansel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
