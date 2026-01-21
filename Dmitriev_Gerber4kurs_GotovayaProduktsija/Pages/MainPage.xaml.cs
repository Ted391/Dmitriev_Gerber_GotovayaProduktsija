using Dmitriev_Gerber4kurs_GotovayaProduktsija.Model;
using Dmitriev_Gerber4kurs_GotovayaProduktsija.Services;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Navigation;

namespace Dmitriev_Gerber4kurs_GotovayaProduktsija.Pages
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        Dmitriev_Gerber_PR9GotovProdEntities _context;

        public MainPage()
        {
            InitializeComponent();
            _context = DBHelper.GetContext();

            var orders = _context.ProductionOrder.Include("Client").Include("OrderStatus").ToList();
            LVOrder.ItemsSource = orders;
        }

        private void btnMaterials_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new MaterialPage());
        }

        private void btnProducts_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ProductPage());
        }

        private void btnAddOrder_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditOrder(null));
        }

        private void LVOrder_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            ProductionOrder selectedOrder = LVOrder.SelectedItem as ProductionOrder;
            NavigationService.Navigate(new AddEditOrder(selectedOrder));
        }
    }
}
