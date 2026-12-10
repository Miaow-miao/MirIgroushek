using System;
using System.Data.Entity;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using Microsoft.Win32;
using MirIgroushek.Data;
using MirIgroushek.Models;

namespace MirIgroushek.Windows
{
    public partial class ProductEditWindow : Window
    {
        private readonly int? _productId;
        private string _chosenImagePath;

        public ProductEditWindow(int? productId)
        {
            InitializeComponent();
            _productId = productId;
            Loaded += ProductEditWindow_Loaded;
        }

        private void ProductEditWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                using (AppDbContext context = new AppDbContext())
                {
                    CategoryComboBox.ItemsSource = context.Categories.OrderBy(item => item.Name).ToList();
                    SupplierComboBox.ItemsSource = context.Suppliers.OrderBy(item => item.Name).ToList();

                    if (_productId.HasValue)
                    {
                        Product product = context.Products.FirstOrDefault(item => item.ProductId == _productId.Value);
                        if (product == null)
                        {
                            MessageBox.Show("Товар не найден. Обновите список товаров.", "Запись не найдена", MessageBoxButton.OK, MessageBoxImage.Warning);
                            DialogResult = false;
                            return;
                        }

                        WindowTitleText.Text = "Редактирование товара";
                        ProductIdTextBox.Text = product.ProductId.ToString();
                        ArticleTextBox.Text = product.Article;
                        NameTextBox.Text = product.Name;
                        CategoryComboBox.SelectedValue = product.CategoryId;
                        DescriptionTextBox.Text = product.Description;
                        ManufacturerTextBox.Text = context.Manufacturers.Where(item => item.ManufacturerId == product.ManufacturerId).Select(item => item.Name).FirstOrDefault();
                        SupplierComboBox.SelectedValue = product.SupplierId;
                        PriceTextBox.Text = product.Price.ToString("0.00", CultureInfo.CurrentCulture);
                        UnitTextBox.Text = context.Units.Where(item => item.UnitId == product.UnitId).Select(item => item.Name).FirstOrDefault();
                        StockTextBox.Text = product.StockQuantity.ToString();
                        DiscountTextBox.Text = product.DiscountPercent.ToString();
                        ImagePathTextBox.Text = product.ImagePath;
                    }
                    else
                    {
                        WindowTitleText.Text = "Добавление товара";
                        ProductIdTextBox.Text = "Назначится автоматически";
                        PriceTextBox.Text = "0";
                        StockTextBox.Text = "0";
                        DiscountTextBox.Text = "0";
                        ImagePathTextBox.Text = "путь к фото";
                        if (CategoryComboBox.Items.Count > 0)
                        {
                            CategoryComboBox.SelectedIndex = 0;
                        }
                        if (SupplierComboBox.Items.Count > 0)
                        {
                            SupplierComboBox.SelectedIndex = 0;
                        }
                        UnitTextBox.Text = "шт.";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось открыть карточку товара. Проверьте подключение к базе данных.\n\nПодробности: " + ex.Message, "Ошибка загрузки", MessageBoxButton.OK, MessageBoxImage.Error);
                DialogResult = false;
            }
        }

        private void BrowseImageButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Выберите изображение товара";
            dialog.Filter = "Изображения|*.png;*.jpg;*.jpeg;*.bmp;*.gif";
            if (dialog.ShowDialog() == true)
            {
                _chosenImagePath = dialog.FileName;
                ImagePathTextBox.Text = dialog.FileName;
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string article = ArticleTextBox.Text.Trim();
            string name = NameTextBox.Text.Trim();
            string manufacturerName = ManufacturerTextBox.Text.Trim();
            string unitName = UnitTextBox.Text.Trim();
            decimal price;
            int stockQuantity;
            int discountPercent;

            if (article.Length == 0 || name.Length == 0 || manufacturerName.Length == 0 || unitName.Length == 0)
            {
                MessageBox.Show("Заполните артикул, наименование, производителя и единицу измерения.", "Не заполнены обязательные поля", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (CategoryComboBox.SelectedValue == null || SupplierComboBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите категорию и поставщика.", "Не заполнены обязательные поля", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!TryReadPrice(PriceTextBox.Text, out price) || price < 0)
            {
                MessageBox.Show("Цена должна быть числом и не может быть отрицательной.", "Некорректная цена", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(StockTextBox.Text.Trim(), out stockQuantity) || stockQuantity < 0)
            {
                MessageBox.Show("Количество на складе должно быть целым неотрицательным числом.", "Некорректное количество", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(DiscountTextBox.Text.Trim(), out discountPercent) || discountPercent < 0 || discountPercent > 100)
            {
                MessageBox.Show("Скидка должна быть целым числом от 0 до 100.", "Некорректная скидка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string oldImagePath = null;
            string imagePath = ImagePathTextBox.Text.Trim();
            try
            {
                using (AppDbContext context = new AppDbContext())
                {
                    bool articleExists = context.Products.Any(item => item.Article == article && item.ProductId != (_productId ?? 0));
                    if (articleExists)
                    {
                        MessageBox.Show("Товар с таким артикулом уже существует. Укажите другой артикул.", "Артикул занят", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }

                    Product product;
                    if (_productId.HasValue)
                    {
                        product = context.Products.FirstOrDefault(item => item.ProductId == _productId.Value);
                        if (product == null)
                        {
                            MessageBox.Show("Товар был удалён или не найден. Закройте окно и обновите список.", "Запись не найдена", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                        oldImagePath = product.ImagePath;
                    }
                    else
                    {
                        product = new Product();
                    }

                    if (!string.IsNullOrWhiteSpace(_chosenImagePath))
                    {
                        imagePath = SaveResizedImage(_chosenImagePath);
                    }
                    if (string.IsNullOrWhiteSpace(imagePath))
                    {
                        imagePath = "путь к фото";
                    }

                    product.Article = article;
                    product.Name = name;
                    product.CategoryId = (int)CategoryComboBox.SelectedValue;
                    product.Description = DescriptionTextBox.Text.Trim();
                    product.SupplierId = (int)SupplierComboBox.SelectedValue;
                    product.Price = price;
                    product.StockQuantity = stockQuantity;
                    product.DiscountPercent = discountPercent;
                    product.ImagePath = imagePath;
                    product.Manufacturer = FindOrCreateManufacturer(context, manufacturerName);
                    product.Unit = FindOrCreateUnit(context, unitName);

                    if (!_productId.HasValue)
                    {
                        context.Products.Add(product);
                    }

                    context.SaveChanges();
                }

                if (!string.IsNullOrWhiteSpace(oldImagePath) && oldImagePath != imagePath)
                {
                    DeleteOldApplicationImage(oldImagePath);
                }

                MessageBox.Show("Данные товара сохранены.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить товар. Проверьте значения полей и подключение к базе данных.\n\nПодробности: " + ex.Message, "Ошибка сохранения", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private Manufacturer FindOrCreateManufacturer(AppDbContext context, string name)
        {
            Manufacturer manufacturer = context.Manufacturers.FirstOrDefault(item => item.Name == name);
            if (manufacturer == null)
            {
                manufacturer = new Manufacturer { Name = name };
                context.Manufacturers.Add(manufacturer);
            }
            return manufacturer;
        }

        private Unit FindOrCreateUnit(AppDbContext context, string name)
        {
            Unit unit = context.Units.FirstOrDefault(item => item.Name == name);
            if (unit == null)
            {
                unit = new Unit { Name = name };
                context.Units.Add(unit);
            }
            return unit;
        }

        private bool TryReadPrice(string text, out decimal price)
        {
            if (decimal.TryParse(text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out price))
            {
                return true;
            }
            return decimal.TryParse(text.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out price);
        }

        private string SaveResizedImage(string sourcePath)
        {
            string imagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
            Directory.CreateDirectory(imagesFolder);
            string fileName = "Product_" + DateTime.Now.ToString("yyyyMMddHHmmssfff") + ".jpg";
            string destinationPath = Path.Combine(imagesFolder, fileName);

            using (Bitmap source = new Bitmap(sourcePath))
            using (Bitmap resized = new Bitmap(300, 200))
            using (Graphics graphics = Graphics.FromImage(resized))
            {
                graphics.Clear(Color.White);
                graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                graphics.DrawImage(source, 0, 0, 300, 200);
                resized.Save(destinationPath, ImageFormat.Jpeg);
            }
            return destinationPath;
        }

        private void DeleteOldApplicationImage(string path)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
                {
                    return;
                }

                string imagesFolder = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images"));
                string fullPath = Path.GetFullPath(path);
                if (fullPath.StartsWith(imagesFolder, StringComparison.OrdinalIgnoreCase))
                {
                    File.Delete(fullPath);
                }
            }
            catch
            {
                // Ошибка удаления старого файла не отменяет сохранение записи в базе данных.
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
