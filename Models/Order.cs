using System;

namespace QuickMart.Models;

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = "Pending"; // "Pending", "Processing", "Completed"
    public DateTime OrderDate { get; set; } = DateTime.Now;
    
    // Navigation properties for convenience if needed later
    public Customer? Customer { get; set; }
    public Product? Product { get; set; }
}
