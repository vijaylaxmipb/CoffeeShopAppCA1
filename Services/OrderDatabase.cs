using SQLite;
using CoffeeShopAppCA1.Models;

namespace CoffeeShopAppCA1.Services;

public class OrderDatabase
{
    private SQLiteAsyncConnection? _db;

    private async Task InitAsync()
    {
        if (_db != null) return;

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "orders.db3");
        _db = new SQLiteAsyncConnection(dbPath);

        await _db.CreateTableAsync<Order>();
        await _db.CreateTableAsync<OrderItem>();
    }

    public async Task SaveOrderAsync(Order order, IEnumerable<OrderItem> items)
    {
        await InitAsync();

        await _db!.InsertAsync(order);

        foreach (var item in items)
            await _db.InsertAsync(item);
    }

    public async Task<List<Order>> GetOrdersForDateAsync(DateTime date)
    {
        await InitAsync();

        var start = date.Date;
        var end = start.AddDays(1);

        return await _db!.Table<Order>()
            .Where(o => o.CreatedAt >= start && o.CreatedAt < end)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
    }
}
