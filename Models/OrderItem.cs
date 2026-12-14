namespace KebabShopManagement.Models;

public class OrderItem
{
    public MenuItem MenuItem { get; }
    public int Quantity { get; }
    public decimal LineTotal => MenuItem.CalculatePrice(Quantity);

    public OrderItem(MenuItem menuItem, int quantity)
    {
        MenuItem = menuItem ?? throw new ArgumentNullException(nameof(menuItem));
        if (quantity <= 0) throw new ArgumentException("Quantity must be positive.");
        Quantity = quantity;
    }
}
