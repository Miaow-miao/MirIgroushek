using System.Collections.Generic;

namespace MirIgroushek.Models
{
    public class OrderStatus
    {
        public int StatusId { get; set; }
        public string Name { get; set; }
        public virtual ICollection<Order> Orders { get; set; } = new HashSet<Order>();
    }
}
