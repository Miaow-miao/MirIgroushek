using System;

namespace MirIgroushek.Pages
{
    public class OrderListItem
    {
        public int OrderId { get; set; }
        public string Articles { get; set; }
        public string StatusName { get; set; }
        public string PickupAddress { get; set; }
        public string CustomerName { get; set; }
        public DateTime OrderDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public string PickupCode { get; set; }
    }
}
