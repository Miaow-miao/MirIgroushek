using System.Collections.Generic;

namespace MirIgroushek.Models
{
    public class Unit
    {
        public int UnitId { get; set; }
        public string Name { get; set; }
        public virtual ICollection<Product> Products { get; set; } = new HashSet<Product>();
    }
}
