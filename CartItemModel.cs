namespace CoffeeShopAppCA1.Models;

public class CartItemModel
{
    public MenuItemModel Item { get; set; } = new();
    public int Quantity { get; set; }
    public decimal LineTotal => Item.Price * Quantity;
}
