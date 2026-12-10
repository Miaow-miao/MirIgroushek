using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using MirIgroushek.Data;
using MirIgroushek.Models;
using MirIgroushek.Windows;

namespace MirIgroushek.Pages
{
    public partial class OrdersPage : Page
    {
        public OrdersPage()
        {
            InitializeComponent();
            if (Session.IsAdmin)
            {
                AddOrderButton.Visibility = Visibility.Visible;
                DeleteOrderButton.Visibility = Visibility.Visible;
            }
            Loaded += OrdersPage_Loaded;
        }

        private void OrdersPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                List<OrderListItem> rows = new List<OrderListItem>();
                using (AppDbContext context = new AppDbContext())
                {
                    List<Order> orders = context.Orders
                        .Include("User")
                        .Include("PickupPoint")
                        .Include("Status")
                        .Include("Items.Product")
                        .OrderBy(order => order.OrderId)
                        .ToList();

                    foreach (Order order in orders)
                    {
                        string articles = string.Join(", ", order.Items
                            .OrderBy(item => item.Product.Article)
                            .Select(item => item.Product.Article + " × " + item.Quantity));

                        rows.Add(new OrderListItem
                        {
                            OrderId = order.OrderId,
                            Articles = articles,
                            CustomerName = order.User.FullName,
                            StatusName = order.Status.Name,
                            PickupAddress = order.PickupPoint.Address,
                            OrderDate = order.OrderDate,
                            DeliveryDate = order.DeliveryDate,
                            PickupCode = order.PickupCode
                        });
                    }
                }
                OrderGrid.ItemsSource = rows;
            }
            catch (Exception ex)
            {
                OrderGrid.ItemsSource = null;
                MessageBox.Show("Не удалось загрузить заказы. Проверьте подключение к базе данных.\n\nПодробности: " + ex.Message, "Ошибка загрузки", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (!Session.IsAdmin)
            {
                return;
            }

            OrderEditWindow editWindow = new OrderEditWindow(null);
            editWindow.Owner = Window.GetWindow(this);
            bool? result = editWindow.ShowDialog();
            if (result == true)
            {
                LoadOrders();
            }
        }

        private void OrderGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (!Session.IsAdmin)
            {
                return;
            }

            OrderListItem selectedOrder = OrderGrid.SelectedItem as OrderListItem;
            if (selectedOrder == null)
            {
                return;
            }

            OrderEditWindow editWindow = new OrderEditWindow(selectedOrder.OrderId);
            editWindow.Owner = Window.GetWindow(this);
            bool? result = editWindow.ShowDialog();
            if (result == true)
            {
                LoadOrders();
            }
        }

        private void DeleteOrderButton_Click(object sender, RoutedEventArgs e)
        {
            if (!Session.IsAdmin)
            {
                return;
            }

            OrderListItem selectedOrder = OrderGrid.SelectedItem as OrderListItem;
            if (selectedOrder == null)
            {
                MessageBox.Show("Сначала выберите заказ в таблице.", "Заказ не выбран", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult answer = MessageBox.Show("Удалить заказ №" + selectedOrder.OrderId + "?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (answer != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                using (AppDbContext context = new AppDbContext())
                {
                    Order order = context.Orders.FirstOrDefault(item => item.OrderId == selectedOrder.OrderId);
                    if (order != null)
                    {
                        context.Orders.Remove(order);
                        context.SaveChanges();
                    }
                }
                LoadOrders();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить заказ.\n\nПодробности: " + ex.Message, "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
