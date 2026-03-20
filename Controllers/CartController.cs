using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using QuickMart.Models;
using System.Text.Json;

namespace QuickMart.Controllers;

public class CartController : Controller
{
    private const string CartSessionKey = "UserCart";

    private List<CartItem> GetCartItems()
    {
        var cartJson = HttpContext.Session.GetString(CartSessionKey);
        if (string.IsNullOrEmpty(cartJson))
            return new List<CartItem>();
            
        return JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new List<CartItem>();
    }

    private void SaveCartItems(List<CartItem> cart)
    {
        HttpContext.Session.SetString(CartSessionKey, JsonSerializer.Serialize(cart));
    }

    public IActionResult Index()
    {
        var role = HttpContext.Session.GetString("UserRole");
        if (role != "Customer") return RedirectToAction("Login", "Auth");

        var cart = GetCartItems();
        return View(cart);
    }

    [HttpPost]
    public IActionResult AddToCart(int productId, int quantity)
    {
        var role = HttpContext.Session.GetString("UserRole");
        if (role != "Customer") return RedirectToAction("Login", "Auth");

        var product = DataStore.Products.FirstOrDefault(p => p.Id == productId);
        if (product == null || product.Quantity < quantity)
        {
            TempData["ErrorMessage"] = "Could not add to cart. Invalid product or insufficient stock.";
            return RedirectToAction("Index", "Product");
        }

        var cart = GetCartItems();
        var existingItem = cart.FirstOrDefault(c => c.ProductId == productId);

        if (existingItem != null)
        {
            // Check if we exceed stock
            if (existingItem.Quantity + quantity > product.Quantity)
            {
                TempData["ErrorMessage"] = "Cannot add more. Exceeds available stock.";
                return RedirectToAction("Index", "Product");
            }
            existingItem.Quantity += quantity;
        }
        else
        {
            cart.Add(new CartItem
            {
                ProductId = product.Id,
                ProductName = product.ProductName,
                Price = product.Price,
                Quantity = quantity,
                ImageUrl = product.ImageUrl
            });
        }

        SaveCartItems(cart);
        TempData["SuccessMessage"] = $"{product.ProductName} added to cart.";
        return RedirectToAction("Index", "Product");
    }

    [HttpPost]
    public IActionResult Remove(int productId)
    {
        var cart = GetCartItems();
        var item = cart.FirstOrDefault(c => c.ProductId == productId);
        if (item != null)
        {
            cart.Remove(item);
            SaveCartItems(cart);
            TempData["SuccessMessage"] = "Item removed from cart.";
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Checkout(string paymentMethod)
    {
        var role = HttpContext.Session.GetString("UserRole");
        if (role != "Customer") return RedirectToAction("Login", "Auth");

        var email = HttpContext.Session.GetString("UserEmail");
        var customer = DataStore.Customers.FirstOrDefault(c => c.Email == email);
        if (customer == null) return RedirectToAction("Login", "Auth");

        var cart = GetCartItems();
        if (!cart.Any())
        {
            TempData["ErrorMessage"] = "Your cart is empty.";
            return RedirectToAction("Index");
        }

        foreach (var item in cart)
        {
            var product = DataStore.Products.FirstOrDefault(p => p.Id == item.ProductId);
            if (product != null && product.Quantity >= item.Quantity)
            {
                // Create Order
                var order = new Order
                {
                    Id = DataStore.Orders.Count > 0 ? DataStore.Orders.Max(o => o.Id) + 1 : 1,
                    CustomerId = customer.Id,
                    ProductId = item.ProductId,
                    Quantity = item.Quantity,
                    TotalPrice = item.Total,
                    Status = "Completed", // Automatically mark as completed for now, or could be 'Pending'
                    OrderDate = DateTime.Now
                };
                DataStore.Orders.Add(order);

                // Decrease Stock
                product.Quantity -= item.Quantity;
                
                // Update Customer Total Orders Count
                customer.TotalOrders++;
            }
        }

        DataStore.SaveData();
        SaveCartItems(new List<CartItem>()); // Clear cart
        
        TempData["SuccessMessage"] = $"Order placed successfully via {paymentMethod}!";
        return RedirectToAction("MyOrders", "Order");
    }
}
