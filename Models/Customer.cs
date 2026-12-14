namespace KebabShopManagement.Models;

public class Customer
{
    public int Id { get; }
    public string Name { get; private set; }

    public Customer(int id, string name)
    {
        if (id <= 0) throw new ArgumentException("Customer ID must be positive.");
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Customer name is required.");

        Id = id;
        Name = name;
    }

    public void ChangeName(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
            throw new ArgumentException("Customer name cannot be empty.");

        Name = newName;
    }
}
