using CoffeeShopAppCA1.Models;

namespace CoffeeShopAppCA1.Views;

public partial class CategoriesPage : ContentPage
{
    public CategoriesPage()
    {
        InitializeComponent();
    }

    private async void HotClicked(object sender, EventArgs e)
        => await Shell.Current.GoToAsync($"{nameof(MenuPage)}?cat={Category.HotDrinks}");

    private async void FoodClicked(object sender, EventArgs e)
        => await Shell.Current.GoToAsync($"{nameof(MenuPage)}?cat={Category.Food}");

    private async void ColdClicked(object sender, EventArgs e)
        => await Shell.Current.GoToAsync($"{nameof(MenuPage)}?cat={Category.ColdDrinks}");

    private async void HistoryClicked(object sender, EventArgs e)
        => await Shell.Current.GoToAsync(nameof(HistoryPage));

}
