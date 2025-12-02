using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop.Models
{
    public class Books : Tovar
    {
        public int Pages { get; private set; }
        public string PublishingHouse { get; private set; }
        public List<string> AuthorsList { get; set; }
        public override string ProductType => "Book";

        public string Authors => string.Join(", ", AuthorsList);

        public Books(decimal price, string сountry, string name, DateTime packagingDate, string description,
                    int pages, string publishingHouse, List<string> authorsList)
            : base(price, сountry, name, packagingDate, description)
        {
            Pages = pages;
            PublishingHouse = publishingHouse;
            AuthorsList = authorsList;
        }
    }

}
