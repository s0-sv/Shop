using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Models
{
    public class Tovar
    {
        public decimal Price { get; private set; }
        public string Country { get; private set; }
        public string Name { get; private set; }
        public DateTime PackagingDate { get; private set; }

        public string Description { get; set; }

        public virtual string ProductType => "General Goods";

        public Tovar(decimal price, string country, string name, DateTime packagingDate, string description)
        {
            Price = price;
            Country = country;
            Name = name;
            PackagingDate = packagingDate;
            Description = description;
        }
    }
}
