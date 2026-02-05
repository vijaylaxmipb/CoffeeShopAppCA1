using CoffeeShopAppCA1.Models;
using CoffeeShopAppCA1.Services;

namespace CoffeeShopAppCA1.Views;

public partial class CartPage : ContentPage
{
    private readonly CartService _cartService;

    public CartPage(CartService cartService)
    {
        InitializeComponent();
        _cartService = cartService;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        cartList.ItemsSource = _cartService.Items;
        RefreshTotal();
    }

    private void RefreshTotal()
    {
        totalLabel.Text = $"€{_cartService.Total:F2}";
    }

    private async void OnRemoveInvoked(object sender, EventArgs e)
    {
        if (sender is SwipeItem swipe && swipe.CommandParameter is CartItemModel item)
        {
            _cartService.Remove(item);
            RefreshTotal();
        }

        await Task.CompletedTask;
    }

    private async void BackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(".."); // go back
    }

    // ✅ THIS IS THE FIXED CHECKOUT METHOD
    private async void CheckoutClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(CheckoutPage));
    }
}
