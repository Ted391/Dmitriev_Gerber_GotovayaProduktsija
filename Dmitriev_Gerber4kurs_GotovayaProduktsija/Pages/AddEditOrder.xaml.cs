using Dmitriev_Gerber4kurs_GotovayaProduktsija.Model;
using Dmitriev_Gerber4kurs_GotovayaProduktsija.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace Dmitriev_Gerber4kurs_GotovayaProduktsija.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddEditOrder.xaml
    /// </summary>
    public partial class AddEditOrder : Page
    {
        Dmitriev_Gerber_PR9GotovProdEntities _context;
        ProductionOrder _order = new ProductionOrder();

        public AddEditOrder(ProductionOrder order)
        {
            InitializeComponent();
            _context = DBHelper.GetContext();

            var clients = _context.Client.ToList();
            cbClient.ItemsSource = clients;

            var statuses = _context.OrderStatus.ToList();
            cbStatus.ItemsSource = statuses;

            if (order != null)
            {
                _order = order;
                btnAssiqnment.Visibility = Visibility.Visible;
                btnDelete.Visibility = Visibility.Visible;
            }

            DataContext = _order;
        }

        private void btnAssiqnment_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AssiqnmentPage(_order));
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (MessageBox.Show($"Вы действительно данный заказ?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
                {
                    if (_context.OrderProduct.Any(op => op.ProductionOrder_ID == _order.ProductionOrder_ID))
                    {
                        var orderProducts = _context.OrderProduct.Where(op => op.ProductionOrder_ID == _order.ProductionOrder_ID);

                        foreach (var product in orderProducts)
                        {
                            _context.OrderProduct.Remove(product);
                        }
                    }

                    var orderInDb = _context.ProductionOrder.FirstOrDefault(o => o.ProductionOrder_ID == _order.ProductionOrder_ID);

                    if (orderInDb == null)
                    {
                        MessageBox.Show("Заказ не найден в базе данных", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    _context.ProductionOrder.Remove(orderInDb);
                    _context.SaveChanges();
                    MessageBox.Show("Заказ успешно удален", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                    NavigationService.GoBack();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            List<string> errors = new List<string>();

            if (_order.Client_ID == 0)
                errors.Add("Укажите клиента");

            if (_order.StartDate == null)
                errors.Add("Укажите дату заказа");

            if (_order.EndDate != null && _order.EndDate < _order.StartDate)
                errors.Add("Дата окончания заказа не должна быть меньше даты заказа");

            if (_order.OrderStatus_ID == 0)
                errors.Add("Укажите статус");

            if (errors.Count != 0)
            {
                MessageBox.Show(string.Join("\n", errors), "Ошибки валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                if (_order.ProductionOrder_ID == 0)
                {
                    _context.ProductionOrder.Add(_order);
                    NavigationService.GoBack();
                }
                else
                {
                    var orderInDb = _context.ProductionOrder.FirstOrDefault(o => o.ProductionOrder_ID == _order.ProductionOrder_ID);

                    if (orderInDb == null)
                    {
                        MessageBox.Show("Заказ не найден в базе данных", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    orderInDb.Client_ID = _order.Client_ID;
                    orderInDb.StartDate = _order.StartDate;
                    orderInDb.EndDate = _order.EndDate;
                    orderInDb.OrderStatus_ID = _order.OrderStatus_ID;

                    _context.SaveChanges();
                    MessageBox.Show("Данные сохранены!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
