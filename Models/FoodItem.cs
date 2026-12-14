namespace KebabShopManagement.Models;

public class FoodItem : MenuItem
{
    public string Size { get; }
    public bool IsSpicy { get; }

    public FoodItem(int id, string name, decimal price, string size, bool isSpicy)
        : base(id, name, price)
    {
        if (string.IsNullOrWhiteSpace(size)) throw new ArgumentException("Size is required.");
        Size = size;
        IsSpicy = isSpicy;
    }

    public override string GetDescription()
    {
        string spiceLabel = IsSpicy ? "Spicy" : "Not spicy";
        return $"[Food] {Name} | {Size} | {spiceLabel} | {Price:C}";
    }
}
