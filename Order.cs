using SQLite;

namespace CoffeeShopAppCA1.Models;

public class Order
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string OrderNumber { get; set; } = "";
    public string CustomerName { get; set; } = "";
    public string Phone { get; set; } = "";

    public DateTime CreatedAt { get; set; }

    public string ReceiptText { get; set; } = "";
    public decimal Total { get; set; }
}
