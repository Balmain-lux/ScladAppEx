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
    /// Логика взаимодействия для AddEditPage.xaml
    /// </summary>
    public partial class AddEditPage : Page
    {
        Products product;
        
        public AddEditPage(Products _product)
        {
            InitializeComponent();
            product = _product;
            this.DataContext = product;

         
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
               
                Connection.db.SaveChanges();
                MessageBox.Show("Операция прошла успешно!");
                NavigationService.Navigate(new ProductListPage());

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ProductListPage());
        }
    }
}
