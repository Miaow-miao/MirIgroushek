
using System.Collections.Generic;

namespace MirIgroushek.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string Article { get; set; }
        public string Name { get; set; }
        public int CategoryId { get; set; }
        public string Description { get; set; }
        public int ManufacturerId { get; set; }
        public int SupplierId { get; set; }
        public decimal Price { get; set; }
        public int UnitId { get; set; }
        public int StockQuantity { get; set; }
        public int DiscountPercent { get; set; }
        public string ImagePath { get; set; }

        public virtual Category Category { get; set; }
        public virtual Manufacturer Manufacturer { get; set; }
        public virtual Supplier Supplier { get; set; }
        public virtual Unit Unit { get; set; }

        public virtual ICollection<OrderItem> OrderItems { get; set; }
            = new HashSet<OrderItem>();

        public decimal FinalPrice
        {
            get
            {
                return Price - (Price * DiscountPercent / 100m);
            }
        }

        public bool HasDiscount
        {
            get
            {
                return DiscountPercent > 0;
            }
        }
    }
}
