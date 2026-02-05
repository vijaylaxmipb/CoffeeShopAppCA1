using CoffeeShopAppCA1.Models;
using CoffeeShopAppCA1.Services;

namespace CoffeeShopAppCA1.Views;

[QueryProperty(nameof(Cat), "cat")]
public partial class MenuPage : ContentPage
{
    private readonly MenuService _menuService;
    private readonly CartService _cartService;

    public string Cat { get; set; } = "";

    public MenuPage(MenuService menuService, CartService cartService)
    {
        InitializeComponent();
        _menuService = menuService;
        _cartService = cartService;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (Enum.TryParse<Category>(Cat, out var category))
        {
            categoryLabel.Text = category.ToString();
            menuList.ItemsSource = _menuService.GetByCategory(category);
        }
    }

    private async void AddClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var item = (MenuItemModel)button.BindingContext;

        var layout = (HorizontalStackLayout)button.Parent;
        var qtyEntry = (Entry)layout.Children[1];

        int qty = 1;
        int.TryParse(qtyEntry.Text, out qty);
        if (qty <= 0) qty = 1;

        _cartService.Add(item, qty);
        await DisplayAlertAsync("Added", $"{item.Name} x{qty} added to cart.", "OK");
    }

    // ✅ CART BUTTON HANDLER
    private async void ViewCartClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(CartPage));
    }
}
