using Dmitriev_Gerber4kurs_GotovayaProduktsija.Model;
using Dmitriev_Gerber4kurs_GotovayaProduktsija.Services;
using System.Linq;
using System.Windows.Controls;

namespace Dmitriev_Gerber4kurs_GotovayaProduktsija.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProductPage.xaml
    /// </summary>
    public partial class ProductPage : Page
    {
        Dmitriev_Gerber_PR9GotovProdEntities _context;

        public ProductPage()
        {
            InitializeComponent();
            _context = DBHelper.GetContext();

            var products = _context.Product.ToList();
            LVProduct.ItemsSource = products;
        }
    }
}
