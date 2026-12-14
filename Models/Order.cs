namespace KebabShopManagement.Models;

public class Order
{
    private readonly List<OrderItem> _items = new();

    public int Id { get; }
    public Customer Customer { get; }
    public IReadOnlyList<OrderItem> Items => _items.AsReadOnly();
    public decimal Total => _items.Sum(item => item.LineTotal);

    public Order(int id, Customer customer)
    {
        if (id <= 0) throw new ArgumentException("Order ID must be positive.");
        Id = id;
        Customer = customer ?? throw new ArgumentNullException(nameof(customer));
    }

    public void AddItem(MenuItem menuItem, int quantity)
    {
        if (menuItem is null) throw new ArgumentNullException(nameof(menuItem));
        if (!menuItem.IsAvailable)
            throw new InvalidOperationException($"{menuItem.Name} is currently unavailable.");

        _items.Add(new OrderItem(menuItem, quantity));
    }
}
