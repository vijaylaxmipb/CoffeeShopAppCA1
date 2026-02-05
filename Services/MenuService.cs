using CoffeeShopAppCA1.Models;

namespace CoffeeShopAppCA1.Services;

public class MenuService
{
    private readonly List<MenuItemModel> _items = new()
    {
        new MenuItemModel { Id = 1, Name = "Americano", Category = Category.HotDrinks, Price = 3.20m },
        new MenuItemModel { Id = 2, Name = "Latte", Category = Category.HotDrinks, Price = 3.80m },
        new MenuItemModel { Id = 3, Name = "Tea", Category = Category.HotDrinks, Price = 2.70m },

        new MenuItemModel { Id = 10, Name = "Croissant", Category = Category.Food, Price = 2.50m },
        new MenuItemModel { Id = 11, Name = "Muffin", Category = Category.Food, Price = 2.80m },

        new MenuItemModel { Id = 20, Name = "Water", Category = Category.ColdDrinks, Price = 1.50m },
        new MenuItemModel { Id = 21, Name = "Canned Coke", Category = Category.ColdDrinks, Price = 2.00m },
    };

    public List<MenuItemModel> GetByCategory(Category category)
    {
        return _items.Where(i => i.Category == category).ToList();
    }
}
