using CoffeeShopAppCA1.Models;
using CoffeeShopAppCA1.Services;
using System.Text;

namespace CoffeeShopAppCA1.Views;

public partial class CheckoutPage : ContentPage
{
    private readonly CartService _cart;
    private readonly CustomerService _customer;
    private readonly OrderDatabase _db;

    private string _orderNumber = "";

    public CheckoutPage(CartService cart, CustomerService customer, OrderDatabase db)
    {
        InitializeComponent();
        _cart = cart;
        _customer = customer;
        _db = db;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        _orderNumber = GenerateOrderNumber();
        orderNumberLabel.Text = $"Order Number: {_orderNumber}";

        nameEntry.Text = _customer.Name;
        phoneEntry.Text = _customer.Phone;

        receiptEditor.Text = BuildReceiptText();
        totalLabel.Text = $"Total: €{_cart.Total:F2}";
    }

    private string BuildReceiptText()
    {
        var sb = new StringBuilder();
        foreach (var c in _cart.Items)
        {
            sb.AppendLine($"{c.Item.Name}  x{c.Quantity}  €{c.LineTotal:F2}");
        }
        return sb.ToString();
    }

    private static string GenerateOrderNumber()
    {
        // Unique enough for CA: timestamp + 3 random digits
        var rand = Random.Shared.Next(100, 999);
        return $"{DateTime.Now:yyyyMMddHHmmss}-{rand}";
    }

    private async void PlaceOrderClicked(object sender, EventArgs e)
    {
        var name = (nameEntry.Text ?? "").Trim();
        var phone = (phoneEntry.Text ?? "").Trim();

        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(phone))
        {
            await DisplayAlertAsync("Missing info", "Enter customer name and phone.", "OK");
            return;
        }

        if (_cart.Items.Count == 0)
        {
            await DisplayAlertAsync("Empty cart", "Add items before checkout.", "OK");
            return;
        }

        // Update stored customer
        _customer.Name = name;
        _customer.Phone = phone;

        var order = new Order
        {
            OrderNumber = _orderNumber,
            CustomerName = name,
            Phone = phone,
            CreatedAt = DateTime.Now,
            ReceiptText = BuildReceiptText(),
            Total = _cart.Total
        };

        var items = _cart.Items.Select(c => new OrderItem
        {
            OrderNumber = _orderNumber,
            ItemName = c.Item.Name,
            UnitPrice = c.Item.Price,
            Quantity = c.Quantity,
            LineTotal = c.LineTotal
        }).ToList();

        await _db.SaveOrderAsync(order, items);

        _cart.Clear();

        await DisplayAlertAsync("Order placed", $"Saved! Order #: {_orderNumber}", "OK");
        await Shell.Current.GoToAsync(nameof(CategoriesPage));
    }

    private async void BackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
