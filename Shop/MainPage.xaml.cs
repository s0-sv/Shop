using System.Collections.ObjectModel;
using Shop.Models;

namespace Shop;

public partial class MainPage : ContentPage
{
    public ObservableCollection<Tovar> Products { get; set; }

    public MainPage()
    {
        InitializeComponent();

        Products = new ObservableCollection<Tovar>();

        LoadInitialData();

        this.BindingContext = this;

        ItemsCollectionView.ItemsSource = Products;
    }

    private void LoadInitialData()
    {
        Products.Add(new Books(
            price: 450.00m,
            сountry: "Україна",
            name: "Майстер і Маргарита",
            packagingDate: new DateTime(2023, 10, 15),
            description: "Класичний роман",
            pages: 480,
            publishingHouse: "А-БА-БА-ГА-ЛА-МА-ГА",
            authorsList: new List<string> { "Михайло Булгаков" }
        ));

        Products.Add(new FoodProduct(
            price: 75.50m,
            country: "Польща",
            name: "Сир Гауда",
            packagingDate: new DateTime(2024, 11, 20),
            description: "Натуральний сир",
            expirationDate: new DateTime(2025, 02, 01),
            quantity: 500,
            unitOfMeasure: "г"
        ));
    }

    private void AddBookButton_Clicked(object sender, EventArgs e)
    {
        var newBook = new Books(
            price: 250.00m,
            сountry: "США",
            name: "Чистий Код",
            packagingDate: DateTime.Now,
            description: "Бестселер про програмування",
            pages: 400,
            publishingHouse: "Фабула",
            authorsList: new List<string> { "Роберт Мартін" }
        );

        Products.Add(newBook);
        DisplayAlert("Успіх", $"Додано книгу: {newBook.Name}", "ОК");
    }

    private void AddFoodProductButton_Clicked(object sender, EventArgs e)
    {

        var newProduct = new FoodProduct(
            price: 35.99m,
            country: "Німеччина",
            name: "Хліб Житній",
            packagingDate: DateTime.Now,
            description: "Свіжоспечений",
            expirationDate: DateTime.Now.AddDays(5),
            quantity: 1,
            unitOfMeasure: "шт"
        );

        Products.Add(newProduct);
        DisplayAlert("Успіх", $"Додано продукт: {newProduct.Name}", "ОК");
    }

    private void RemoveItemButton_Clicked(object sender, EventArgs e)
    {
        if (ItemsCollectionView.SelectedItem is Tovar selectedProduct)
        {
            Products.Remove(selectedProduct);
            ItemsCollectionView.SelectedItem = null;
            DisplayAlert("Успіх", $"Видалено товар: {selectedProduct.Name}", "ОК");
        }
        else
        {
            DisplayAlert("Помилка", "Будь ласка, оберіть товар для видалення.", "ОК");
        }
    }
}
