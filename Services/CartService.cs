using System.Collections.ObjectModel;
using CoffeeShopAppCA1.Models;

namespace CoffeeShopAppCA1.Services;

public class CartService
{
    public ObservableCollection<CartItemModel> Items { get; } = new();

    public decimal Total => Items.Sum(i => i.LineTotal);

    public void Add(MenuItemModel item, int quantity)
    {
        if (quantity <= 0) return;

        var existing = Items.FirstOrDefault(c => c.Item.Id == item.Id);
        if (existing != null)
        {
            existing.Quantity += quantity;
        }
        else
        {
            Items.Add(new CartItemModel
            {
                Item = item,
                Quantity = quantity
            });
        }
    }

    public void Remove(CartItemModel cartItem)
    {
        Items.Remove(cartItem);
    }

    public void Clear()
    {
        Items.Clear();
    }
}
