
using System;
using System.Collections.Generic;
using System.Linq;

// Order class
class Order
{
    public int OrderId { get; set; }
    public string CustomerName { get; set; }
    public string Category { get; set; }
    public decimal TotalAmount { get; set; }
    public bool IsDelivered { get; set; }
}

class Program
{
    static void Main()
    {
        // Sample order data
        List<Order> orders = new List<Order>()
        {
            new Order { OrderId = 101, CustomerName = "Anbu", Category = "Electronics", TotalAmount = 1200, IsDelivered = true },
            new Order { OrderId = 102, CustomerName = "Babu", Category = "Books", TotalAmount = 45.50m, IsDelivered = true },
            new Order { OrderId = 103, CustomerName = "Chitra", Category = "Clothing", TotalAmount = 150, IsDelivered = false },
            new Order { OrderId = 104, CustomerName = "Riyaz", Category = "Electronics", TotalAmount = 350, IsDelivered = true },
            new Order { OrderId = 105, CustomerName = "David", Category = "Electronics", TotalAmount = 800, IsDelivered = false },
            new Order { OrderId = 106, CustomerName = "Bavani", Category = "Clothing", TotalAmount = 90, IsDelivered = true }
        };

        // 1. Display delivered orders
        var deliveredOrders = orders.Where(o => o.IsDelivered);

        Console.WriteLine("DELIVERED ORDERS");

        deliveredOrders.ToList().ForEach(o =>
            Console.WriteLine(o.CustomerName + " - Rs. " + o.TotalAmount));

        // 2. Calculate total sales
        decimal totalSales = orders.Sum(o => o.TotalAmount);

        Console.WriteLine("\nTOTAL SALES: Rs. " + totalSales);

        // 3. Calculate delivered sales
        decimal deliveredSales = orders
            .Where(o => o.IsDelivered)
            .Sum(o => o.TotalAmount);

        Console.WriteLine("DELIVERED SALES: Rs. " + deliveredSales);

        // 4. Group sales by category
        var categorySales = orders.GroupBy(o => o.Category);

        Console.WriteLine("\nCATEGORY-WISE SALES");

        categorySales.ToList().ForEach(group =>
            Console.WriteLine(group.Key + " - Rs. " +
            group.Sum(o => o.TotalAmount)));
    }
}
