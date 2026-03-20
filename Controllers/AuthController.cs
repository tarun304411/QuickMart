using Microsoft.AspNetCore.Mvc;
using QuickMart.Models;
using System.Linq;
using Microsoft.AspNetCore.Http;

namespace QuickMart.Controllers;

public class AuthController : Controller
{
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(string email, string password)
    {
        var user = DataStore.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
        
        if (user != null)
        {
            HttpContext.Session.SetString("UserId", user.Id.ToString());
            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("UserRole", user.Role);
            
            if (user.Role == "Admin")
            {
                return RedirectToAction("Index", "Dashboard");
            }
            else
            {
                return RedirectToAction("Index", "Product");
            }
        }
        
        ViewBag.Error = "Invalid email or password.";
        return View();
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login", "Auth");
    }

    [HttpGet]
    public IActionResult SignUp()
    {
        return View();
    }

    [HttpPost]
    public IActionResult SignUp(string name, string email, string phone, string address, string password)
    {
        // Check if email exists
        if (DataStore.Users.Any(u => u.Email.Equals(email, System.StringComparison.OrdinalIgnoreCase)))
        {
            ViewBag.Error = "Email is already registered.";
            return View();
        }

        // Create new User
        var newUser = new User
        {
            Id = DataStore.Users.Count > 0 ? DataStore.Users.Max(u => u.Id) + 1 : 1,
            Email = email,
            Password = password,
            Role = "Customer"
        };
        DataStore.Users.Add(newUser);

        // Create new Customer
        var newCustomer = new Customer
        {
            Id = DataStore.Customers.Count > 0 ? DataStore.Customers.Max(c => c.Id) + 1 : 1,
            Name = name,
            Email = email,
            Phone = phone,
            Address = address,
            TotalOrders = 0
        };
        DataStore.Customers.Add(newCustomer);
        DataStore.SaveData();

        // Auto login
        HttpContext.Session.SetString("UserId", newUser.Id.ToString());
        HttpContext.Session.SetString("UserEmail", newUser.Email);
        HttpContext.Session.SetString("UserRole", newUser.Role);

        return RedirectToAction("Index", "Product");
    }
}
