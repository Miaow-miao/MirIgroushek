using System.Collections.Generic;

namespace MirIgroushek.Models
{
    public class PickupPoint
    {
        public int PickupPointId { get; set; }
        public string Address { get; set; }
        public virtual ICollection<Order> Orders { get; set; } = new HashSet<Order>();
    }
}
