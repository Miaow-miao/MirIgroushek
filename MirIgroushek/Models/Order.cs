using System;
using System.Collections.Generic;

namespace MirIgroushek.Models
{
    public class Order
    {
        public int OrderId { get; set; }
        public int UserId { get; set; }
        public int StatusId { get; set; }
        public int PickupPointId { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string PickupCode { get; set; }

        public virtual User User { get; set; }
        public virtual OrderStatus Status { get; set; }
        public virtual PickupPoint PickupPoint { get; set; }
        public virtual ICollection<OrderItem> Items { get; set; } = new HashSet<OrderItem>();
    }
}
