using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Linq;

namespace QuickMart.Models;

public class AppData
{
    public List<User> Users { get; set; } = new();
    public List<Product> Products { get; set; } = new();
    public List<Customer> Customers { get; set; } = new();
    public List<Order> Orders { get; set; } = new();
}

public static class DataStore
{
    private static readonly string dataPath = "app_data.json";

    public static List<User> Users { get; set; } = new();
    public static List<Product> Products { get; set; } = new();
    public static List<Customer> Customers { get; set; } = new();
    public static List<Order> Orders { get; set; } = new();

    static DataStore()
    {
        LoadData();
    }

    public static void LoadData()
    {
        if (File.Exists(dataPath))
        {
            try
            {
                var json = File.ReadAllText(dataPath);
                var data = JsonSerializer.Deserialize<AppData>(json);
                if (data != null && (data.Users.Any() || data.Products.Any()))
                {
                    Users = data.Users;
                    Products = data.Products;
                    Customers = data.Customers;
                    Orders = data.Orders;
                    return;
                }
            }
            catch (Exception)
            {
                // Fallback to defaults if file is corrupted
            }
        }
        
        InitializeDefaults();
    }

    public static void SaveData()
    {
        var data = new AppData
        {
            Users = Users,
            Products = Products,
            Customers = Customers,
            Orders = Orders
        };
        try
        {
            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(dataPath, json);
        }
        catch (Exception)
        {
            // Suppress save errors in this simple demo
        }
    }

    private static void InitializeDefaults()
    {
        Users = new List<User>
        {
            new User { Id = 1, Email = "admin@quickmart.com", Password = "admin123", Role = "Admin" },
            new User { Id = 2, Email = "customer@quickmart.com", Password = "1234", Role = "Customer" },
            new User { Id = 3, Email = "tarun304411@gmail.com", Password = "304411", Role = "Customer" }
        };

        Products = new List<Product>
        {
            new Product { Id = 1, ProductName = "Organic Apples", Category = "Produce", Price = 120.00m, Quantity = 100, Supplier = "Fresh Farms", ImageUrl = "https://images.unsplash.com/photo-1567306226416-28f0efdc88ce?auto=format&fit=crop&w=400&q=80", CreatedDate = DateTime.Now.AddDays(-10) },
            new Product { Id = 2, ProductName = "Fresh Paneer 500g", Category = "Dairy", Price = 250.00m, Quantity = 50, Supplier = "Dairy Co.", ImageUrl = "https://images.unsplash.com/photo-1559561853-08451507cbe7?auto=format&fit=crop&w=400&q=80", CreatedDate = DateTime.Now.AddDays(-5) },
            new Product { Id = 3, ProductName = "Whole Wheat Bread", Category = "Bakery", Price = 45.00m, Quantity = 30, Supplier = "Daily Bakes", ImageUrl = "https://images.unsplash.com/photo-1509440159596-0249088772ff?auto=format&fit=crop&w=400&q=80", CreatedDate = DateTime.Now.AddDays(-1) },
            new Product { Id = 4, ProductName = "Basmati Rice 5kg", Category = "Pantry", Price = 850.00m, Quantity = 40, Supplier = "Pantry Staples", ImageUrl = "https://images.unsplash.com/photo-1586201375761-83865001e8ac?auto=format&fit=crop&w=400&q=80", CreatedDate = DateTime.Now.AddDays(-2) },
            new Product { Id = 5, ProductName = "Toor Dal 1kg", Category = "Pantry", Price = 180.00m, Quantity = 5, Supplier = "Pantry Staples", ImageUrl = "https://images.unsplash.com/photo-1515543237350-b3eea1ec8082?auto=format&fit=crop&w=400&q=80", CreatedDate = DateTime.Now.AddDays(-1) },
            new Product { Id = 6, ProductName = "Farm Fresh Spinach", Category = "Produce", Price = 40.00m, Quantity = 25, Supplier = "Fresh Farms", ImageUrl = "https://images.unsplash.com/photo-1576045057995-568f588f82fb?auto=format&fit=crop&w=400&q=80", CreatedDate = DateTime.Now.AddDays(-1) },
            new Product { Id = 7, ProductName = "Almonds 250g", Category = "Pantry", Price = 350.00m, Quantity = 15, Supplier = "NutriChoice", ImageUrl = "https://images.unsplash.com/photo-1508061253366-f7da158b6d46?auto=format&fit=crop&w=400&q=80", CreatedDate = DateTime.Now.AddDays(-3) }
        };

        Customers = new List<Customer>
        {
            new Customer { Id = 1, Name = "John Doe", Email = "customer@quickmart.com", Phone = "555-1234", Address = "123 Main St", TotalOrders = 1 },
            new Customer { Id = 2, Name = "Jane Smith", Email = "jane@example.com", Phone = "555-5678", Address = "456 Oak Avenue", TotalOrders = 0 },
            new Customer { Id = 3, Name = "Tarun", Email = "tarun304411@gmail.com", Phone = "N/A", Address = "N/A", TotalOrders = 0 }
        };

        Orders = new List<Order>
        {
            new Order { Id = 1, CustomerId = 1, ProductId = 1, Quantity = 2, TotalPrice = 240.00m, Status = "Completed", OrderDate = DateTime.Now.AddDays(-1) }
        };
        
        SaveData();
    }
}
