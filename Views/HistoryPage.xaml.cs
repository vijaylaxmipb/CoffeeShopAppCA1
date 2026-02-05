using CoffeeShopAppCA1.Services;

namespace CoffeeShopAppCA1.Views;

public partial class HistoryPage : ContentPage
{
    private readonly OrderDatabase _db;

    public HistoryPage(OrderDatabase db)
    {
        InitializeComponent();
        _db = db;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        ordersList.ItemsSource = await _db.GetOrdersForDateAsync(DateTime.Today);
    }

    private async void BackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
