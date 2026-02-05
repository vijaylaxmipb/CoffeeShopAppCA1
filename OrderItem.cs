using SQLite;

namespace CoffeeShopAppCA1.Models;

public class OrderItem
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string OrderNumber { get; set; } = "";
    public string ItemName { get; set; } = "";
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }
}
