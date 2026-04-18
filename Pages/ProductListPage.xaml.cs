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
using ScladApp.DbConnection;

namespace ScladApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProductListPage.xaml
    /// </summary>
    public partial class ProductListPage : Page
    {
        public ProductListPage()
        {
            InitializeComponent();
            App.mainWindow.TitleTb.Text = "Список Продуктов";
            lvProduct.ItemsSource = DbConnection.Connection.db.Products.ToList();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditPage(new Products()));
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            var selectProduct = lvProduct.SelectedItem as Products;
            if (selectProduct != null)
            {
                NavigationService.Navigate(new AddEditPage(selectProduct));
            }
            else
            {
                MessageBox.Show("Необходимо выбрать продукт");
            }
        }
    }
}
