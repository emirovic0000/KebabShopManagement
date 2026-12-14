using KebabShopManagement.Models;
using KebabShopManagement.Services;

var menu = new List<MenuItem>
{
    new FoodItem(1, "Classic Kebab", 25.00m, "Large", false),
    new FoodItem(2, "Spicy Kebab", 28.00m, "Large", true),
    new DrinkItem(3, "Ayran", 6.00m, 330)
};

var customer = new Customer(1, "Alex");
var orderManager = new OrderManager(menu);

var order = orderManager.CreateOrder(1001, customer);
order.AddItem(menu[0], 2);
order.AddItem(menu[2], 2);
order.AddItem(menu[1], 1);

Console.WriteLine("=== KEBAB SHOP MANAGEMENT SYSTEM ===");
Console.WriteLine($"Customer: {order.Customer.Name}");
Console.WriteLine($"Order number: {order.Id}");
Console.WriteLine();

Console.WriteLine("Menu:");
foreach (MenuItem item in menu)
{
    Console.WriteLine(item.GetDescription());
}

Console.WriteLine();
Console.WriteLine("Receipt:");
foreach (OrderItem item in order.Items)
{
    Console.WriteLine($"{item.Quantity} x {item.MenuItem.Name} = {item.LineTotal:C}");
}

Console.WriteLine($"TOTAL: {order.Total:C}");
Console.WriteLine();
Console.WriteLine($"Orders managed by the system: {orderManager.Orders.Count}");
