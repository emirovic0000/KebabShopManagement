namespace KebabShopManagement.Models;

public abstract class MenuItem
{
    public int Id { get; }
    public string Name { get; }
    public decimal Price { get; protected set; }
    public bool IsAvailable { get; private set; }

    protected MenuItem(int id, string name, decimal price)
    {
        if (id <= 0) throw new ArgumentException("ID must be positive.");
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Name is required.");
        if (price < 0) throw new ArgumentException("Price cannot be negative.");

        Id = id;
        Name = name;
        Price = price;
        IsAvailable = true;
    }

    public void SetAvailability(bool available) => IsAvailable = available;

    public virtual decimal CalculatePrice(int quantity)
    {
        if (quantity <= 0) throw new ArgumentException("Quantity must be positive.");
        return Price * quantity;
    }

    public abstract string GetDescription();
}
