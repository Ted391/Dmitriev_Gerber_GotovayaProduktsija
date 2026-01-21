using Dmitriev_Gerber4kurs_GotovayaProduktsija.Model;
using Dmitriev_Gerber4kurs_GotovayaProduktsija.Services;
using System.Linq;
using System.Windows.Controls;

namespace Dmitriev_Gerber4kurs_GotovayaProduktsija.Pages
{
    /// <summary>
    /// Логика взаимодействия для MaterialPage.xaml
    /// </summary>
    public partial class MaterialPage : Page
    {
        Dmitriev_Gerber_PR9GotovProdEntities _context;

        public MaterialPage()
        {
            InitializeComponent();
            _context = DBHelper.GetContext();

            var materials = _context.Material.Include("Unit").ToList();
            LVMaterial.ItemsSource = materials;
        }
    }
}
