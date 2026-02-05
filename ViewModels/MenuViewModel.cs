using System.Collections.ObjectModel;
using CoffeeShopAppCA1.Models;
using CoffeeShopAppCA1.Services;

namespace CoffeeShopAppCA1.ViewModels;

public class MenuViewModel : BaseViewModel
{
    private readonly MenuService _menuService;
    private readonly CartService _cartService;

    public ObservableCollection<MenuItemModel> Items { get; } = new();

    public MenuViewModel(MenuService menuService, CartService cartService)
    {
        _menuService = menuService;
        _cartService = cartService;
    }

    public void Load(Category category)
    {
        Items.Clear();
        foreach (var item in _menuService.GetByCategory(category))
            Items.Add(item);
    }

    public void AddToCart(MenuItemModel item, int qty)
    {
        _cartService.Add(item, qty);
    }
}
