
using System;
using System.Collections.Generic;
using System.Text;

namespace ClassLibrary
{
    public class TypeofProduct
    {
        public int Id { get; set; }
        public string? TypeName { get; set; }

        public virtual ICollection<Supply>? Suplies { get; set; }

        public override string ToString()
        {
            return " Тип товару: " + TypeName;
        }
    }
}
