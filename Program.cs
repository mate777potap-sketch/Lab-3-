
using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;

class Product
{
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int Stock { get; set; }

    public Product(string name, decimal price, int stock)
    {
        Name = name;
        Price = price;
        Stock = stock;
    }
}

class Program
{
    static List<Product> products = new List<Product>
    {
        new Product("Phone", 12000.00m, 5),
        new Product("Headphones", 1500.50m, 10),
        new Product("Mouse", 750.00m, 15),
        new Product("Keyboard", 1200.00m, 8),
        new Product("Monitor", 6500.00m, 4)
    };

    static List<Product> cart = new List<Product>();

    static string FormatPrice(decimal price)
    {
        return price.ToString("F2", CultureInfo.InvariantCulture) + " UAH";
    }

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n=== MINI SHOP ===");
            Console.WriteLine("1. Show catalog");
            Console.WriteLine("2. Add product to cart");
            Console.WriteLine("3. Remove product from cart");
            Console.WriteLine("4. Show cart");
            Console.WriteLine("5. Buy products");
            Console.WriteLine("6. Admin login");
            Console.WriteLine("0. Exit");

            Console.Write("Your choice: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ShowCatalog();
                    break;

                case "2":
                    AddToCart();
                    break;

                case "3":
                    RemoveFromCart();
                    break;

                case "4":
                    ShowCart();
                    break;

                case "5":
                    BuyProducts();
                    break;

                case "6":
                    AdminLogin();
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        }
    }

    static void ShowCatalog()
    {
        Console.WriteLine("\n=== PRODUCT CATALOG ===");

        for (int i = 0; i < products.Count; i++)
        {
            Console.WriteLine(
                $"{i + 1}. {products[i].Name} | " +
                $"{FormatPrice(products[i].Price)} | " +
                $"Stock: {products[i].Stock}");
        }
    }

    static void AddToCart()
    {
        ShowCatalog();

        Console.Write("Enter product number: ");

        if (!int.TryParse(Console.ReadLine(), out int number))
        {
            Console.WriteLine("Please enter a number!");
            return;
        }

        if (number < 1 || number > products.Count)
        {
            Console.WriteLine("Product not found!");
            return;
        }

        Product selected = products[number - 1];

        int inCart = cart.Count(p => p == selected);

        if (inCart >= selected.Stock)
        {
            Console.WriteLine("Not enough products in stock!");
            return;
        }

        cart.Add(selected);
        Console.WriteLine("Product added to cart!");
    }

    static void RemoveFromCart()
    {
        ShowCart();

        if (cart.Count == 0)
            return;

        Console.Write("Enter product number to remove: ");

        if (!int.TryParse(Console.ReadLine(), out int number))
        {
            Console.WriteLine("Please enter a number!");
            return;
        }

        if (number < 1 || number > cart.Count)
        {
            Console.WriteLine("Invalid number!");
            return;
        }

        cart.RemoveAt(number - 1);
        Console.WriteLine("Product removed from cart!");
    }

    static void ShowCart()
    {
        Console.WriteLine("\n=== YOUR CART ===");

        if (cart.Count == 0)
        {
            Console.WriteLine("Your cart is empty!");
            return;
        }

        for (int i = 0; i < cart.Count; i++)
        {
            Console.WriteLine(
                $"{i + 1}. {cart[i].Name} - {FormatPrice(cart[i].Price)}");
        }

        decimal total = cart.Sum(p => p.Price);

        Console.WriteLine($"Total price: {FormatPrice(total)}");
    }

    static void BuyProducts()
    {
        if (cart.Count == 0)
        {
            Console.WriteLine("Your cart is empty!");
            return;
        }

        var quantities = cart
            .GroupBy(p => p)
            .Select(g => new { Product = g.Key, Quantity = g.Count() });

        bool enoughStock = quantities.All(
            x => x.Product.Stock >= x.Quantity);

        if (!enoughStock)
        {
            Console.WriteLine("Not enough products in stock!");
            return;
        }

        decimal total = cart.Sum(p => p.Price);

        Console.WriteLine($"Total to pay: {FormatPrice(total)}");
        Console.Write("Confirm purchase? (yes/no): ");

        string answer = Console.ReadLine();

        if (answer.ToLower() == "yes")
        {
            foreach (var item in quantities)
            {
                item.Product.Stock -= item.Quantity;
            }

            cart.Clear();

            Console.WriteLine("Purchase completed successfully!");
        }
        else
        {
            Console.WriteLine("Purchase cancelled.");
        }
    }

    static void AdminLogin()
    {
        Console.Write("Admin login: ");
        string login = Console.ReadLine();

        Console.Write("Admin password: ");
        string password = Console.ReadLine();

        if (login == "admin" && password == "1234")
        {
            Console.WriteLine("\n=== PRODUCT STOCK ===");

            foreach (Product product in products)
            {
                Console.WriteLine(
                    $"{product.Name} - Stock: {product.Stock}");
            }
        }
        else
        {
            Console.WriteLine("Incorrect login or password!");
        }
    }
}
