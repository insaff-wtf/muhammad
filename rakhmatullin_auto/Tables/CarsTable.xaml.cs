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

namespace rakhmatullin_auto.Tables
{
    /// <summary>
    /// Логика взаимодействия для Page1.xaml
    /// </summary>
    public partial class CarsTable : Page
    {
        public CarsTable()
        {
            InitializeComponent();
            DGProducts.ItemsSource = App.DB.Cars.ToList();
        }

        private void BTAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddCarsPage());
        }

        private void BTDelete_Click(object sender, RoutedEventArgs e)
        {
            var selectedCars = (Cars)DGProducts.SelectedItem;

            if (selectedCars == null)
            {
                MessageBox.Show("Выберите товар!");
            }
            else
            {
                App.DB.Cars.Remove(selectedCars);
                App.DB.SaveChanges();
                DGProducts.ItemsSource = App.DB.Cars.ToList();
            }
        }

        private void BTEdit_Click(object sender, RoutedEventArgs e)
        {
            var selectedCars = (Cars)DGProducts.SelectedItem;

            if (selectedCars != null)
            {
                NavigationService.Navigate(new AddCarsPage(selectedCars));
                return;
            }
            MessageBox.Show("Выберите товар!");
        }

    }
}
