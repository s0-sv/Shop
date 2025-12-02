using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Models
{
    public class FoodProduct : Tovar
    {
        public DateTime ExpirationDate { get; private set; }
        public int Quantity { get; set; }
        public string UnitOfMeasure { get; private set; }

        public override string ProductType => "Food Product";

        public FoodProduct(decimal price, string country, string name, DateTime packagingDate, string description,
                           DateTime expirationDate, int quantity, string unitOfMeasure)
            : base(price, country, name, packagingDate, description)
        {

            ExpirationDate = expirationDate;
            Quantity = quantity;
            UnitOfMeasure = unitOfMeasure;
        }
    }

}
