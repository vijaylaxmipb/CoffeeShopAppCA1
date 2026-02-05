using CoffeeShopAppCA1.Services;

namespace CoffeeShopAppCA1.Views;

public partial class LoginPage : ContentPage
{
    private readonly CustomerService _customer;

    public LoginPage(CustomerService customer)
    {
        InitializeComponent();
        _customer = customer;
    }

    private async void OnContinueClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(nameEntry.Text) ||
            string.IsNullOrWhiteSpace(phoneEntry.Text))
        {
            await DisplayAlertAsync("Missing info", "Enter name and phone number.", "OK");
            return;
        }

        _customer.Name = nameEntry.Text.Trim();
        _customer.Phone = phoneEntry.Text.Trim();

        await Shell.Current.GoToAsync(nameof(CategoriesPage));
    }
}
