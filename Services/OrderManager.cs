using KebabShopManagement.Models;

namespace KebabShopManagement.Services;

public class OrderManager
{
    private readonly List<Order> _orders = new();
    private readonly List<MenuItem> _menu;

    public IReadOnlyList<Order> Orders => _orders.AsReadOnly();

    public OrderManager(IEnumerable<MenuItem> menu)
    {
        _menu = menu?.ToList() ?? throw new ArgumentNullException(nameof(menu));
    }

    public Order CreateOrder(int orderId, Customer customer)
    {
        if (_orders.Any(order => order.Id == orderId))
            throw new InvalidOperationException("An order with this ID already exists.");

        var order = new Order(orderId, customer);
        _orders.Add(order);
        return order;
    }

    public MenuItem? FindMenuItem(int itemId)
        => _menu.FirstOrDefault(item => item.Id == itemId);
}
