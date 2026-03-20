using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using QuickMart.Models;
using Microsoft.AspNetCore.Http;

namespace QuickMart.Controllers;

public class OrderController : Controller
{
    // Admin: View all orders
    public IActionResult Index()
    {
        var role = HttpContext.Session.GetString("UserRole");
        if (role != "Admin") return RedirectToAction("Login", "Auth");
        
        var orders = DataStore.Orders.OrderByDescending(o => o.OrderDate).ToList();
        
        // Populate navigation properties for complete view
        foreach(var order in orders)
        {
            order.Customer = DataStore.Customers.FirstOrDefault(c => c.Id == order.CustomerId);
            order.Product = DataStore.Products.FirstOrDefault(p => p.Id == order.ProductId);
        }

        return View(orders);
    }

    // Admin: Update Status
    [HttpPost]
    public IActionResult UpdateStatus(int id, string status)
    {
        var role = HttpContext.Session.GetString("UserRole");
        if (role != "Admin") return RedirectToAction("Login", "Auth");

        var order = DataStore.Orders.FirstOrDefault(o => o.Id == id);
        if (order != null)
        {
            order.Status = status;
            DataStore.SaveData();
            TempData["SuccessMessage"] = "Order status updated to " + status;
        }
        return RedirectToAction("Index");
    }

    // Customer: View their own orders
    public IActionResult MyOrders()
    {
        var role = HttpContext.Session.GetString("UserRole");
        if (role != "Customer") return RedirectToAction("Login", "Auth");

        var userIdStr = HttpContext.Session.GetString("UserId");
        if (int.TryParse(userIdStr, out int userId))
        {
            // For safety, assuming UserId maps to CustomerId in this dummy app (1 for Admin, 2 for Customer)
            // Let's find customer by email from session instead
            var email = HttpContext.Session.GetString("UserEmail");
            var customer = DataStore.Customers.FirstOrDefault(c => c.Email == email);
            
            if (customer != null)
            {
                var orders = DataStore.Orders.Where(o => o.CustomerId == customer.Id)
                                             .OrderByDescending(o => o.OrderDate).ToList();
                
                foreach(var order in orders)
                {
                    order.Product = DataStore.Products.FirstOrDefault(p => p.Id == order.ProductId);
                }
                
                return View(orders);
            }
        }
        
        return View(new System.Collections.Generic.List<Order>());
    }

    // Customer: Place a new order
    [HttpPost]
    public IActionResult PlaceOrder(int productId, int quantity)
    {
        var role = HttpContext.Session.GetString("UserRole");
        if (role != "Customer") return RedirectToAction("Login", "Auth");

        var email = HttpContext.Session.GetString("UserEmail");
        var customer = DataStore.Customers.FirstOrDefault(c => c.Email == email);
        if (customer == null) return RedirectToAction("Login", "Auth");

        var product = DataStore.Products.FirstOrDefault(p => p.Id == productId);
        if (product != null && product.Quantity >= quantity)
        {
            // Create Order
            var order = new Order
            {
                Id = DataStore.Orders.Count > 0 ? DataStore.Orders.Max(o => o.Id) + 1 : 1,
                CustomerId = customer.Id,
                ProductId = productId,
                Quantity = quantity,
                TotalPrice = product.Price * quantity,
                Status = "Pending",
                OrderDate = DateTime.Now
            };
            DataStore.Orders.Add(order);

            // Decrease Stock
            product.Quantity -= quantity;
            
            // Update Customer Total Orders Count
            customer.TotalOrders++;

            DataStore.SaveData();

            TempData["SuccessMessage"] = "Your order has been placed.";
            return RedirectToAction("MyOrders");
        }

        TempData["ErrorMessage"] = "Could not place order. Invalid product or insufficient stock.";
        return RedirectToAction("Index", "Product");
    }
    [HttpPost]
    public IActionResult CancelOrder(int id)
    {
        var role = HttpContext.Session.GetString("UserRole");
        if (role != "Customer") return RedirectToAction("Login", "Auth");

        var email = HttpContext.Session.GetString("UserEmail");
        var customer = DataStore.Customers.FirstOrDefault(c => c.Email == email);
        if (customer == null) return RedirectToAction("Login", "Auth");

        var order = DataStore.Orders.FirstOrDefault(o => o.Id == id && o.CustomerId == customer.Id);
        if (order != null && order.Status == "Pending")
        {
            order.Status = "Cancelled";
            
            // Restore stock
            var product = DataStore.Products.FirstOrDefault(p => p.Id == order.ProductId);
            if (product != null)
            {
                product.Quantity += order.Quantity;
            }

            DataStore.SaveData();

            TempData["SuccessMessage"] = "Your order has been cancelled successfully.";
        }
        else if (order != null)
        {
            TempData["ErrorMessage"] = "You can only cancel pending orders.";
        }

        return RedirectToAction("MyOrders");
    }
}
