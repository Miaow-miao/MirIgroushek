using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using MirIgroushek.Data;
using MirIgroushek.Models;

namespace MirIgroushek.Windows
{
    public class ProductOption
    {
        public int ProductId { get; set; }
        public string Article { get; set; }
        public string Name { get; set; }
        public string DisplayText
        {
            get { return Article + " — " + Name; }
        }
    }

    public class OrderItemEditRow
    {
        public int ProductId { get; set; }
        public string Article { get; set; }
        public string Name { get; set; }
        public int Quantity { get; set; }
    }

    public partial class OrderEditWindow : Window
    {
        private readonly int? _orderId;
        private readonly ObservableCollection<OrderItemEditRow> _items = new ObservableCollection<OrderItemEditRow>();

        public OrderEditWindow(int? orderId)
        {
            InitializeComponent();
            _orderId = orderId;
            OrderItemsGrid.ItemsSource = _items;
            Loaded += OrderEditWindow_Loaded;
        }

        private void OrderEditWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                using (AppDbContext context = new AppDbContext())
                {
                    List<User> customers = context.Users.Include("Role")
                        .Where(user => user.Role.Name == "Авторизированный клиент")
                        .OrderBy(user => user.FullName).ToList();
                    CustomerComboBox.ItemsSource = customers;
                    List<OrderStatus> statuses = context.OrderStatuses.OrderBy(status => status.Name).ToList();
                    StatusComboBox.ItemsSource = statuses;
                    PickupPointComboBox.ItemsSource = context.PickupPoints.OrderBy(point => point.PickupPointId).ToList();
                    ProductComboBox.ItemsSource = context.Products.OrderBy(product => product.Article)
                        .Select(product => new ProductOption { ProductId = product.ProductId, Article = product.Article, Name = product.Name })
                        .ToList();

                    if (_orderId.HasValue)
                    {
                        Order order = context.Orders.Include("Items.Product").FirstOrDefault(item => item.OrderId == _orderId.Value);
                        if (order == null)
                        {
                            MessageBox.Show("Заказ не найден. Обновите список заказов.", "Запись не найдена", MessageBoxButton.OK, MessageBoxImage.Warning);
                            DialogResult = false;
                            return;
                        }

                        WindowTitleText.Text = "Редактирование заказа №" + order.OrderId;
                        OrderIdTextBox.Text = order.OrderId.ToString();
                        CustomerComboBox.SelectedValue = order.UserId;
                        StatusComboBox.SelectedValue = order.StatusId;
                        PickupPointComboBox.SelectedValue = order.PickupPointId;
                        OrderDatePicker.SelectedDate = order.OrderDate;
                        DeliveryDatePicker.SelectedDate = order.DeliveryDate;
                        PickupCodeTextBox.Text = order.PickupCode;
                        foreach (OrderItem item in order.Items)
                        {
                            _items.Add(new OrderItemEditRow
                            {
                                ProductId = item.ProductId,
                                Article = item.Product.Article,
                                Name = item.Product.Name,
                                Quantity = item.Quantity
                            });
                        }
                    }
                    else
                    {
                        WindowTitleText.Text = "Добавление заказа";
                        OrderIdTextBox.Text = "Назначится автоматически";
                        OrderDatePicker.SelectedDate = DateTime.Today;
                        PickupCodeTextBox.Text = (DateTime.Now.Ticks % 1000000).ToString("000000");
                        if (CustomerComboBox.Items.Count > 0) CustomerComboBox.SelectedIndex = 0;
                        OrderStatus newStatus = statuses.FirstOrDefault(status => status.Name == "Новый");
                        if (newStatus != null)
                        {
                            StatusComboBox.SelectedValue = newStatus.StatusId;
                        }
                        else if (StatusComboBox.Items.Count > 0)
                        {
                            StatusComboBox.SelectedIndex = 0;
                        }
                        if (PickupPointComboBox.Items.Count > 0) PickupPointComboBox.SelectedIndex = 0;
                        if (ProductComboBox.Items.Count > 0) ProductComboBox.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось открыть карточку заказа. Проверьте подключение к базе данных.\n\nПодробности: " + ex.Message, "Ошибка загрузки", MessageBoxButton.OK, MessageBoxImage.Error);
                DialogResult = false;
            }
        }

        private void AddItemButton_Click(object sender, RoutedEventArgs e)
        {
            ProductOption product = ProductComboBox.SelectedItem as ProductOption;
            int quantity;
            if (product == null)
            {
                MessageBox.Show("Выберите товар.", "Товар не выбран", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!int.TryParse(QuantityTextBox.Text.Trim(), out quantity) || quantity <= 0)
            {
                MessageBox.Show("Количество должно быть целым числом больше нуля.", "Некорректное количество", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            OrderItemEditRow existingItem = _items.FirstOrDefault(item => item.ProductId == product.ProductId);
            if (existingItem != null)
            {
                existingItem.Quantity += quantity;
            }
            else
            {
                _items.Add(new OrderItemEditRow
                {
                    ProductId = product.ProductId,
                    Article = product.Article,
                    Name = product.Name,
                    Quantity = quantity
                });
            }
            OrderItemsGrid.Items.Refresh();
        }

        private void RemoveItemButton_Click(object sender, RoutedEventArgs e)
        {
            OrderItemEditRow item = OrderItemsGrid.SelectedItem as OrderItemEditRow;
            if (item == null)
            {
                MessageBox.Show("Выберите позицию заказа, которую нужно убрать.", "Позиция не выбрана", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            _items.Remove(item);
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (CustomerComboBox.SelectedValue == null || StatusComboBox.SelectedValue == null || PickupPointComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите клиента, статус и пункт выдачи.", "Не заполнены обязательные поля", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (!OrderDatePicker.SelectedDate.HasValue)
            {
                MessageBox.Show("Укажите дату заказа.", "Не указана дата", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (DeliveryDatePicker.SelectedDate.HasValue && DeliveryDatePicker.SelectedDate.Value.Date < OrderDatePicker.SelectedDate.Value.Date)
            {
                MessageBox.Show("Дата доставки не может быть раньше даты заказа.", "Некорректные даты", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (_items.Count == 0)
            {
                MessageBox.Show("Добавьте хотя бы один товар в заказ.", "Пустой заказ", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (AppDbContext context = new AppDbContext())
                {
                    Order order;
                    if (_orderId.HasValue)
                    {
                        order = context.Orders.Include("Items").FirstOrDefault(item => item.OrderId == _orderId.Value);
                        if (order == null)
                        {
                            MessageBox.Show("Заказ не найден. Закройте форму и обновите список.", "Запись не найдена", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                    }
                    else
                    {
                        order = new Order();
                    }

                    order.UserId = (int)CustomerComboBox.SelectedValue;
                    order.StatusId = (int)StatusComboBox.SelectedValue;
                    order.PickupPointId = (int)PickupPointComboBox.SelectedValue;
                    order.OrderDate = OrderDatePicker.SelectedDate.Value.Date;
                    order.DeliveryDate = DeliveryDatePicker.SelectedDate;
                    order.PickupCode = PickupCodeTextBox.Text.Trim();
                    if (order.PickupCode.Length == 0)
                    {
                        order.PickupCode = "000000";
                    }

                    if (!_orderId.HasValue)
                    {
                        context.Orders.Add(order);
                        context.SaveChanges();
                        foreach (OrderItemEditRow row in _items)
                        {
                            context.OrderItems.Add(new OrderItem { OrderId = order.OrderId, ProductId = row.ProductId, Quantity = row.Quantity });
                        }
                    }
                    else
                    {
                        List<OrderItemEditRow> remainingItems = _items.ToList();
                        foreach (OrderItem oldItem in order.Items.ToList())
                        {
                            OrderItemEditRow match = remainingItems.FirstOrDefault(item => item.ProductId == oldItem.ProductId);
                            if (match == null)
                            {
                                context.OrderItems.Remove(oldItem);
                            }
                            else
                            {
                                oldItem.Quantity = match.Quantity;
                                remainingItems.Remove(match);
                            }
                        }

                        foreach (OrderItemEditRow row in remainingItems)
                        {
                            context.OrderItems.Add(new OrderItem { OrderId = order.OrderId, ProductId = row.ProductId, Quantity = row.Quantity });
                        }
                    }

                    context.SaveChanges();
                }

                MessageBox.Show("Заказ сохранён.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить заказ. Проверьте поля и подключение к базе данных.\n\nПодробности: " + ex.Message, "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
