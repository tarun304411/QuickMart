using Microsoft.AspNetCore.Mvc;
using QuickMart.Models;
using System.Linq;
using Microsoft.AspNetCore.Http;

namespace QuickMart.Controllers;

public class DashboardController : Controller
{
    public IActionResult Index()
    {
        var role = HttpContext.Session.GetString("UserRole");
        if (role != "Admin") return RedirectToAction("Login", "Auth");

        ViewBag.TotalProducts = DataStore.Products.Count;
        ViewBag.TotalOrders = DataStore.Orders.Count;
        ViewBag.TotalCustomers = DataStore.Customers.Count;
        ViewBag.LowStock = DataStore.Products.Count(p => p.Quantity < 10);
        ViewBag.TotalRevenue = DataStore.Orders.Where(o => o.Status != "Cancelled").Sum(o => o.TotalPrice);

        // Chart Data (Simple mock values or derived)
        var categories = DataStore.Products.Select(p => p.Category).Distinct().ToList();
        ViewBag.Categories = categories;
        ViewBag.CategoryCounts = categories.Select(c => DataStore.Products.Count(p => p.Category == c)).ToList();

        var recentOrders = DataStore.Orders.OrderByDescending(o => o.OrderDate).Take(5).ToList();
        ViewBag.RecentOrders = recentOrders;

        var lowStockProducts = DataStore.Products.Where(p => p.Quantity < 10).ToList();
        ViewBag.LowStockProducts = lowStockProducts;

        return View();
    }

    public IActionResult Analytics()
    {
        var role = HttpContext.Session.GetString("UserRole");
        if (role != "Admin") return RedirectToAction("Login", "Auth");
        
        var orders = DataStore.Orders.Where(o => o.Status != "Cancelled").ToList();
        
        // Group by month and sum the total price
        var monthlySalesRaw = orders
            .GroupBy(o => o.OrderDate.Month)
            .Select(g => new { Month = g.Key, Total = g.Sum(o => o.TotalPrice) })
            .ToList();

        // Get month names and data in a sorted manner
        var monthsOrder = new[] { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };
        
        // We want to show at least some months even if they have 0 sales
        int currentMonth = DateTime.Now.Month;
        var labels = new List<string>();
        var data = new List<decimal>();

        for (int i = 1; i <= currentMonth; i++)
        {
            var monthName = monthsOrder[i - 1];
            var sale = monthlySalesRaw.FirstOrDefault(s => s.Month == i);
            labels.Add(monthName);
            data.Add(sale?.Total ?? 0);
        }

        ViewBag.Months = labels.ToArray();
        ViewBag.SalesData = data.ToArray();

        return View();
    }
}
