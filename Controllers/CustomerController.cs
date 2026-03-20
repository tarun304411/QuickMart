using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using QuickMart.Models;
using Microsoft.AspNetCore.Http;

namespace QuickMart.Controllers;

public class CustomerController : Controller
{
    public IActionResult Index(string search)
    {
        var role = HttpContext.Session.GetString("UserRole");
        if (role != "Admin") return RedirectToAction("Login", "Auth");

        var customers = DataStore.Customers.AsEnumerable();
        if (!string.IsNullOrEmpty(search))
        {
            customers = customers.Where(c => c.Name.Contains(search, StringComparison.OrdinalIgnoreCase) || c.Email.Contains(search, StringComparison.OrdinalIgnoreCase));
            ViewBag.SearchTerm = search;
        }

        return View(customers.OrderByDescending(c => c.Id).ToList());
    }

    [HttpGet]
    public IActionResult Create()
    {
        var role = HttpContext.Session.GetString("UserRole");
        if (role != "Admin") return RedirectToAction("Index");
        return View(new Customer());
    }

    [HttpPost]
    public IActionResult Create(Customer customer)
    {
        var role = HttpContext.Session.GetString("UserRole");
        if (role != "Admin") return RedirectToAction("Index");

        customer.Id = DataStore.Customers.Count > 0 ? DataStore.Customers.Max(c => c.Id) + 1 : 1;
        customer.TotalOrders = 0;
        DataStore.Customers.Add(customer);
        DataStore.SaveData();
        TempData["SuccessMessage"] = "Customer added successfully!";
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var role = HttpContext.Session.GetString("UserRole");
        if (role != "Admin") return RedirectToAction("Index");

        var customer = DataStore.Customers.FirstOrDefault(c => c.Id == id);
        if (customer == null) return NotFound();

        return View(customer);
    }

    [HttpPost]
    public IActionResult Edit(Customer model)
    {
        var role = HttpContext.Session.GetString("UserRole");
        if (role != "Admin") return RedirectToAction("Index");

        var customer = DataStore.Customers.FirstOrDefault(c => c.Id == model.Id);
        if (customer != null)
        {
            customer.Name = model.Name;
            customer.Email = model.Email;
            customer.Phone = model.Phone;
            customer.Address = model.Address;
            DataStore.SaveData();
            TempData["SuccessMessage"] = "Customer updated successfully!";
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        var role = HttpContext.Session.GetString("UserRole");
        if (role != "Admin") return RedirectToAction("Index");

        var customer = DataStore.Customers.FirstOrDefault(c => c.Id == id);
        if (customer != null)
        {
            DataStore.Customers.Remove(customer);
            DataStore.SaveData();
            TempData["SuccessMessage"] = "Customer deleted successfully!";
        }
        return RedirectToAction("Index");
    }
}
