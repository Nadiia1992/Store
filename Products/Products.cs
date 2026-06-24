using System.Collections.Generic;
using System.Diagnostics.Metrics;

namespace ClassLibrary
{
    public class Product
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        
        public virtual ICollection<Supply>? Suplies { get; set; }

        public override string ToString()
        {
            return " Назва: " + Name;
        }
    }
}