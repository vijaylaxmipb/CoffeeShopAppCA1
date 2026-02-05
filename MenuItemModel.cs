namespace CoffeeShopAppCA1.Models;

public class MenuItemModel
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public Category Category { get; set; }
    public decimal Price { get; set; }
}
