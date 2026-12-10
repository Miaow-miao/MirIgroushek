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
    public partial class CatalogPage : Page
    {
        private List<Product> _allProducts = new List<Product>();
        private bool _isLoading;

        public CatalogPage()
        {
            InitializeComponent();
            ConfigurePermissions();
            Loaded += CatalogPage_Loaded;
        }

        private void ConfigurePermissions()
        {
            if (Session.CanManageCatalog)
            {
                FiltersPanel.Visibility = Visibility.Visible;
            }
            if (Session.IsAdmin)
            {
                AddProductButton.Visibility = Visibility.Visible;
                DeleteProductButton.Visibility = Visibility.Visible;
            }
        }

        private void CatalogPage_Loaded(object sender, RoutedEventArgs e)
        {
            LoadProducts();
        }

        private void LoadProducts()
        {
            _isLoading = true;
            try
            {
                using (AppDbContext context = new AppDbContext())
                {
                    _allProducts = context.Products
                        .Include("Category")
                        .Include("Supplier")
                        .Include("Manufacturer")
                        .Include("Unit")
                        .OrderBy(product => product.ProductId)
                        .ToList();
                }

                List<string> suppliers = _allProducts
                    .Select(product => product.Supplier.Name)
                    .Distinct()
                    .OrderBy(name => name)
                    .ToList();
                suppliers.Insert(0, "Все поставщики");
                SupplierComboBox.ItemsSource = suppliers;
                SupplierComboBox.SelectedIndex = 0;
                SortComboBox.SelectedIndex = 0;
                SearchTextBox.Text = string.Empty;
                ProductGrid.ItemsSource = _allProducts;
            }
            catch (Exception ex)
            {
                _allProducts = new List<Product>();
                ProductGrid.ItemsSource = null;
                MessageBox.Show("Не удалось загрузить товары. Убедитесь, что база MirIgroushekDB создана скриптом database.sql и строка подключения указана в App.config.\n\nПодробности: " + ex.Message, "Ошибка загрузки", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                _isLoading = false;
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void SupplierComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            if (_isLoading || ProductGrid == null)
            {
                return;
            }

            IEnumerable<Product> filteredProducts = _allProducts;
            string searchText = SearchTextBox.Text.Trim();
            if (searchText.Length > 0 && Session.CanManageCatalog)
            {
                filteredProducts = filteredProducts.Where(product =>
                    ContainsText(product.Article, searchText) ||
                    ContainsText(product.Name, searchText) ||
                    ContainsText(product.Description, searchText) ||
                    ContainsText(product.Category.Name, searchText) ||
                    ContainsText(product.Manufacturer.Name, searchText) ||
                    ContainsText(product.Supplier.Name, searchText) ||
                    ContainsText(product.Unit.Name, searchText));
            }

            string selectedSupplier = SupplierComboBox.SelectedItem as string;
            if (Session.CanManageCatalog && !string.IsNullOrWhiteSpace(selectedSupplier) && selectedSupplier != "Все поставщики")
            {
                filteredProducts = filteredProducts.Where(product => product.Supplier.Name == selectedSupplier);
            }

            ComboBoxItem sortItem = SortComboBox.SelectedItem as ComboBoxItem;
            string sortText = string.Empty;
            if (sortItem != null)
            {
                sortText = sortItem.Content.ToString();
            }

            if (Session.CanManageCatalog)
            {
                switch (sortText)
                {
                    case "Цена: по возрастанию":
                        filteredProducts = filteredProducts.OrderBy(product => product.Price);
                        break;
                    case "Цена: по убыванию":
                        filteredProducts = filteredProducts.OrderByDescending(product => product.Price);
                        break;
                    case "Остаток: по возрастанию":
                        filteredProducts = filteredProducts.OrderBy(product => product.StockQuantity);
                        break;
                    case "Остаток: по убыванию":
                        filteredProducts = filteredProducts.OrderByDescending(product => product.StockQuantity);
                        break;
                    default:
                        break;
                }
            }

            ProductGrid.ItemsSource = filteredProducts.ToList();
        }

        private bool ContainsText(string source, string searchText)
        {
            if (string.IsNullOrEmpty(source))
            {
                return false;
            }
            return source.IndexOf(searchText, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void AddProductButton_Click(object sender, RoutedEventArgs e)
        {
            if (!Session.IsAdmin)
            {
                return;
            }

            ProductEditWindow editWindow = new ProductEditWindow(null);
            editWindow.Owner = Window.GetWindow(this);
            bool? result = editWindow.ShowDialog();
            if (result == true)
            {
                LoadProducts();
            }
        }

        private void ProductGrid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (!Session.IsAdmin)
            {
                return;
            }

            Product selectedProduct = ProductGrid.SelectedItem as Product;
            if (selectedProduct == null)
            {
                return;
            }

            ProductEditWindow editWindow = new ProductEditWindow(selectedProduct.ProductId);
            editWindow.Owner = Window.GetWindow(this);
            bool? result = editWindow.ShowDialog();
            if (result == true)
            {
                LoadProducts();
            }
        }

        private void DeleteProductButton_Click(object sender, RoutedEventArgs e)
        {
            if (!Session.IsAdmin)
            {
                return;
            }

            Product selectedProduct = ProductGrid.SelectedItem as Product;
            if (selectedProduct == null)
            {
                MessageBox.Show("Сначала выберите товар в таблице.", "Товар не выбран", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            MessageBoxResult answer = MessageBox.Show("Удалить товар «" + selectedProduct.Name + "»?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (answer != MessageBoxResult.Yes)
            {
                return;
            }

            try
            {
                using (AppDbContext context = new AppDbContext())
                {
                    Product product = context.Products.FirstOrDefault(item => item.ProductId == selectedProduct.ProductId);
                    if (product == null)
                    {
                        LoadProducts();
                        return;
                    }

                    bool hasOrders = context.OrderItems.Any(item => item.ProductId == product.ProductId);
                    if (hasOrders)
                    {
                        MessageBox.Show("Этот товар присутствует в заказе, поэтому его нельзя удалить.", "Удаление запрещено", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    context.Products.Remove(product);
                    context.SaveChanges();
                }
                LoadProducts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить товар. Проверьте данные и повторите попытку.\n\nПодробности: " + ex.Message, "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
