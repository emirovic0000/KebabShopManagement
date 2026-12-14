# Kebab Shop Management System

## 1. Project topic

This is a simple console application for managing orders in a kebab shop. The application stores menu items, creates customer orders, adds food and drinks to an order, and calculates the final price. It is a small educational model, not a complete commercial point-of-sale system.

## 2. Technologies

- C#
- .NET 8
- Console application
- Object-Oriented Programming (OOP)

## 3. Classes and responsibilities

| Class | Responsibility | Main properties | Main methods |
|---|---|---|---|
| `MenuItem` (abstract) | Defines common data and behavior for menu products. | `Id`, `Name`, `Price`, `IsAvailable` | `CalculatePrice()`, `SetAvailability()`, `GetDescription()` |
| `FoodItem` | Represents food sold by the shop. | `Size`, `IsSpicy` | `GetDescription()` |
| `DrinkItem` | Represents a drink sold by the shop. | `VolumeMl` | `GetDescription()` |
| `Customer` | Stores customer information. | `Id`, `Name` | `ChangeName()` |
| `OrderItem` | Represents one menu item and its quantity in an order. | `MenuItem`, `Quantity`, `LineTotal` | Constructor |
| `Order` | Represents a customer's order and calculates its total. | `Id`, `Customer`, `Items`, `Total` | `AddItem()` |
| `OrderManager` | Creates orders and keeps the order collection. | `Orders` | `CreateOrder()`, `FindMenuItem()` |

## 4. Relationships between classes

1. **Inheritance:** `FoodItem` and `DrinkItem` inherit from `MenuItem`. They are both types of menu item.
2. **Association:** `Order` has a reference to one `Customer`.
3. **Composition:** `Order` creates and owns its `OrderItem` objects. The order's item collection is managed inside the `Order` class.
4. **Association through a property:** `OrderItem` refers to a `MenuItem`.
5. **Aggregation / collection:** `OrderManager` stores a collection of `Order` objects and receives the menu collection from outside through its constructor.

## 5. The four OOP principles

### Encapsulation

- The order's internal list is stored in the private field `_items`.
- Other classes cannot directly add or remove elements from this list. They must use `AddItem()`.
- `MenuItem.IsAvailable` has a private setter and is changed through `SetAvailability()`.
- `Customer.Name` has a private setter and is changed through the validated `ChangeName()` method.

### Inheritance

`FoodItem` and `DrinkItem` inherit common properties and behavior from the abstract `MenuItem` class. This avoids repeating shared code.

### Polymorphism

The menu is stored as `List<MenuItem>`, but it contains different concrete types: `FoodItem` and `DrinkItem`. The program calls `GetDescription()` through the common `MenuItem` type. C# executes the overridden method belonging to the actual object.

### Abstraction

`MenuItem` is an abstract class. It defines shared properties and the abstract method `GetDescription()`. A general `MenuItem` object cannot be created directly; each concrete menu type must provide its own description implementation.

## 6. Example program flow

1. The application creates two food items and one drink.
2. It creates a customer.
3. `OrderManager` creates an order for that customer.
4. The order receives products and quantities.
5. The application displays menu descriptions and a receipt with the calculated total.

## 7. How to run

Install the .NET 8 SDK, open a terminal in the project directory, and run:

```bash
dotnet run
```

The program prints the menu, customer information, order number, receipt, and total price.

## 8. Example output

The exact currency format depends on the computer's regional settings. The example uses these values:

- 2 × Classic Kebab: 50.00
- 2 × Ayran: 12.00
- 1 × Spicy Kebab: 28.00
- Total: 90.00

## 9. Use of AI

AI was used as a learning assistant to help plan the classes, organize relationships, explain OOP principles, and review the project structure. The student should review the code and be able to explain how the main classes and methods work.
