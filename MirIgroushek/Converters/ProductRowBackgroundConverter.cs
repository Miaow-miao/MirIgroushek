using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;
using MirIgroushek.Models;

namespace MirIgroushek.Converters
{
    public class ProductRowBackgroundConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            Product product = value as Product;
            if (product == null)
            {
                return Brushes.White;
            }

            if (product.StockQuantity <= 0)
            {
                return new SolidColorBrush(Color.FromRgb(218, 238, 255));
            }

            if (product.DiscountPercent > 17)
            {
                return new SolidColorBrush(Color.FromRgb(255, 222, 173));
            }

            return Brushes.White;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
