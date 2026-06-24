using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace ClassLibrary
{
    public class Supply
    {
        public int Id {  get; set; }

        public int ProductId { get; set; }
        public virtual Product Product { get; set; }

        public int SuplierId { get; set; }
        public virtual Suplier Suplier { get; set; }

        public int TypeOfProductId { get; set; }
        public virtual TypeofProduct TypeOfProduct { get; set; }

        public int Quantity { get; set; }
        public double Cost { get; set; }
        public DateTime DeliveryDate { get; set; }

        public override string ToString()
        {
            return " Кількість: " + Quantity + "Собівартість: " + Cost + "Дата поставки" + DeliveryDate;
        }
    }
}
