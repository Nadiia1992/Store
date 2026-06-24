using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace ClassLibrary
{
    public class Suplier
    {
        public int Id { get; set; }
        public string? NameSup { get; set; }
        
        public virtual ICollection<Supply>? Supplies { get; set; }

        public override string ToString()
        {
            return " Постачальник товару: " + NameSup;
        }
    }
}

