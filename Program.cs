using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static List<Product> products = new List<Product>();
    static List<Order> orders = new List<Order>();

    static void Main(string[] args)
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n=== MINI ECOMARKET SYSTEM ===");
            Console.WriteLine("1. Add Product");
            Console.WriteLine("2. View Products");
            Console.WriteLine("3. Buy Product");
            Console.WriteLine("4. View Orders");
            Console.WriteLine("5. Save Products");
            Console.WriteLine("6. Load Products");
            Console.WriteLine("7. Exit");

            Console.Write("Choose: ");

            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    AddProduct();
                    break;

                case 2:
                    ViewProducts();
                    break;

                case 3:
                    BuyProduct();
                    break;

                case 4:
                    ViewOrders();
                    break;

                case 5:
                    SaveProducts();
                    break;

                case 6:
                    LoadProducts();
                    break;

                case 7:
                    running = false;
                    break;
            }
        }
    }

    static void AddProduct()
    {
        Console.Write("Product ID: ");
        int id = Convert.ToInt32(Console.ReadLine());

        Console.Write("Product Name: ");
        string name = Console.ReadLine();

        Console.Write("Price: ");
        double price = Convert.ToDouble(Console.ReadLine());

        Console.Write("Stock: ");
        int stock = Convert.ToInt32(Console.ReadLine());

        Console.Write("Category: ");
        string category = Console.ReadLine();

        products.Add(new Product(id, name, price, stock, category));

        Console.WriteLine("Product Added!");
    }

    static void ViewProducts()
    {
        foreach (Product p in products)
        {
            p.DisplayProduct();
        }
    }

    static void BuyProduct()
    {
        try
        {
            Console.Write("Enter Product ID: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Product selected = products.Find(p => p.Id == id);

            if (selected == null)
            {
                throw new Exception("Invalid Product ID!");
            }

            Console.Write("Quantity: ");
            int qty = Convert.ToInt32(Console.ReadLine());

            if (qty > selected.Stock)
            {
                throw new Exception("Not enough stock!");
            }

            selected.Stock -= qty;

            orders.Add(new Order("Customer1", selected.ProductName, qty));

            Console.WriteLine("Purchase Successful!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    static void ViewOrders()
    {
        foreach (Order o in orders)
        {
            o.DisplayOrder();
        }
    }

    static void SaveProducts()
    {
        StreamWriter writer = new StreamWriter("products.txt");

        foreach (Product p in products)
        {
            writer.WriteLine($"{p.Id},{p.ProductName},{p.Price},{p.Stock},{p.Category}");
        }

        writer.Close();

        Console.WriteLine("Products Saved!");
    }

    static void LoadProducts()
    {
        try
        {
            StreamReader reader = new StreamReader("products.txt");

            string line;

            while ((line = reader.ReadLine()) != null)
            {
                string[] data = line.Split(',');

                Product p = new Product(
                    Convert.ToInt32(data[0]),
                    data[1],
                    Convert.ToDouble(data[2]),
                    Convert.ToInt32(data[3]),
                    data[4]
                );

                products.Add(p);
            }

            reader.Close();

            Console.WriteLine("Products Loaded!");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error loading file: " + ex.Message);
        }
    }
}