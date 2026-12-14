namespace KebabShopManagement.Models;

public class DrinkItem : MenuItem
{
    public int VolumeMl { get; }

    public DrinkItem(int id, string name, decimal price, int volumeMl)
        : base(id, name, price)
    {
        if (volumeMl <= 0) throw new ArgumentException("Volume must be positive.");
        VolumeMl = volumeMl;
    }

    public override string GetDescription()
        => $"[Drink] {Name} | {VolumeMl} ml | {Price:C}";
}
