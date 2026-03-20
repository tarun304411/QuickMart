using System;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using QuickMart.Models;
using Microsoft.AspNetCore.Http;

namespace QuickMart.Controllers;

public class ProductController : Controller
{
    public IActionResult Index(string search)
    {
        var role = HttpContext.Session.GetString("UserRole");
        if (string.IsNullOrEmpty(role)) return RedirectToAction("Login", "Auth");
        ViewBag.UserRole = role;

        var products = DataStore.Products.AsEnumerable();
        if (!string.IsNullOrEmpty(search))
        {
            products = products.Where(p => p.ProductName.Contains(search, StringComparison.OrdinalIgnoreCase) || p.Category.Contains(search, StringComparison.OrdinalIgnoreCase));
            ViewBag.SearchTerm = search;
        }

        return View(products.OrderByDescending(p => p.Id).ToList());
    }

    [HttpGet]
    public IActionResult Create()
    {
        var role = HttpContext.Session.GetString("UserRole");
        if (role != "Admin") return RedirectToAction("Index");
        return View(new Product());
    }

    [HttpPost]
    public IActionResult Create(Product product)
    {
        var role = HttpContext.Session.GetString("UserRole");
        if (role != "Admin") return RedirectToAction("Index");

        product.Id = DataStore.Products.Count > 0 ? DataStore.Products.Max(p => p.Id) + 1 : 1;
        product.CreatedDate = DateTime.Now;
        DataStore.Products.Add(product);
        DataStore.SaveData();
        TempData["SuccessMessage"] = "Product added successfully!";
        return RedirectToAction("Index");
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var role = HttpContext.Session.GetString("UserRole");
        if (role != "Admin") return RedirectToAction("Index");

        var product = DataStore.Products.FirstOrDefault(p => p.Id == id);
        if (product == null) return NotFound();

        return View(product);
    }

    [HttpPost]
    public IActionResult Edit(Product model)
    {
        var role = HttpContext.Session.GetString("UserRole");
        if (role != "Admin") return RedirectToAction("Index");

        var product = DataStore.Products.FirstOrDefault(p => p.Id == model.Id);
        if (product != null)
        {
            product.ProductName = model.ProductName;
            product.Category = model.Category;
            product.Price = model.Price;
            product.Quantity = model.Quantity;
            product.Supplier = model.Supplier;
            product.ImageUrl = model.ImageUrl;
            DataStore.SaveData();
            TempData["SuccessMessage"] = "Product updated successfully!";
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Delete(int id)
    {
        var role = HttpContext.Session.GetString("UserRole");
        if (role != "Admin") return RedirectToAction("Index");

        var product = DataStore.Products.FirstOrDefault(p => p.Id == id);
        if (product != null)
        {
            DataStore.Products.Remove(product);
            DataStore.SaveData();
            TempData["SuccessMessage"] = "Product deleted successfully!";
        }
        return RedirectToAction("Index");
    }
}
