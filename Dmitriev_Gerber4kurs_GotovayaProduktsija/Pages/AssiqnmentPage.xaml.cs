using Dmitriev_Gerber4kurs_GotovayaProduktsija.Model;
using Dmitriev_Gerber4kurs_GotovayaProduktsija.Services;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Runtime.Remoting.Contexts;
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

namespace Dmitriev_Gerber4kurs_GotovayaProduktsija.Pages
{
    /// <summary>
    /// Логика взаимодействия для AssiqnmentPage.xaml
    /// </summary>
    public partial class AssiqnmentPage : Page
    {
        Dmitriev_Gerber_PR9GotovProdEntities _context;

        public AssiqnmentPage(ProductionOrder order)
        {
            InitializeComponent();
            _context = DBHelper.GetContext();

            var employees = _context.Employee.ToList();
            cbEmployee.ItemsSource = employees;

            var equipments = _context.Equipment.ToList();
            cbEquipment.ItemsSource = equipments;

            var orderAssiqnments = _context.OrderAssignment.Where(oa => oa.ProductionOrder_ID == order.ProductionOrder_ID).Include("Employee").Include("Equipment").ToList();
            LVAssiqnment.ItemsSource = orderAssiqnments;
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            OrderAssignment selectedAssiqnment = LVAssiqnment.SelectedItem as OrderAssignment;

            try
            {
                var assiqnmentInDb = _context.OrderAssignment.FirstOrDefault(oa => oa.ProductionOrder_ID == selectedAssiqnment.ProductionOrder_ID && oa.Employee_ID == selectedAssiqnment.Employee_ID);

                if (MessageBox.Show($"Вы действительно снять сотрудника с данного заказа?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    if (assiqnmentInDb == null)
                    {
                        MessageBox.Show("Запись не найдена в базе данных", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    _context.OrderAssignment.Remove(assiqnmentInDb);
                    _context.SaveChanges();
                    MessageBox.Show("Сотрудник успешно снят", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (long.Parse(cbEmployee.SelectedValue.ToString()) == 0)
            {
                MessageBox.Show("Выберите сотрудника", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                OrderAssignment orderAssignment = new OrderAssignment();

                orderAssignment.Employee_ID = int.Parse(cbEmployee.SelectedValue.ToString());
                orderAssignment.Equipment_ID = int.Parse(cbEquipment.SelectedValue.ToString());

                _context.OrderAssignment.Add(orderAssignment);
                _context.SaveChanges();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
