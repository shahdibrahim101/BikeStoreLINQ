using BikeStoreLINQ.Data;
using Microsoft.EntityFrameworkCore;

var options = new DbContextOptionsBuilder<BikeStoreContext>()
    .UseSqlServer("Server=localhost;Database=BikeStores538;Trusted_Connection=True;TrustServerCertificate=True;")
    .Options;

using var context = new BikeStoreContext(options);
// Q1: Display customer first name, last name and email
Console.WriteLine("\n--- Q1 ---");

var q1 = context.Customers
    .Select(c => new
    {
        c.FirstName,
        c.LastName,
        c.Email
    })
    .ToList();

foreach (var item in q1)
{
    Console.WriteLine($"{item.FirstName} {item.LastName} - {item.Email}");
}


// Q2: Display orders processed by staff ID = 3
Console.WriteLine("\n--- Q2 ---");

var q2 = context.Orders
    .Where(o => o.StaffId == 3)
    .ToList();

foreach (var order in q2)
{
    Console.WriteLine($"Order ID: {order.OrderId}");
}


// Q3: Display products in Mountain Bikes category
Console.WriteLine("\n--- Q3 ---");

var q3 = context.Products
    .Where(p => p.Category.CategoryName == "Mountain Bikes")
    .ToList();

foreach (var product in q3)
{
    Console.WriteLine(product.ProductName);
}


// Q4: Count orders per store
Console.WriteLine("\n--- Q4 ---");

var q4 = context.Orders
    .GroupBy(o => o.StoreId)
    .Select(g => new
    {
        StoreId = g.Key,
        OrdersCount = g.Count()
    })
    .ToList();

foreach (var item in q4)
{
    Console.WriteLine($"Store ID: {item.StoreId} - Orders: {item.OrdersCount}");
}


// Q5: Display orders that have no shipped date
Console.WriteLine("\n--- Q5 ---");

var q5 = context.Orders
    .Where(o => o.ShippedDate == null)
    .ToList();

foreach (var order in q5)
{
    Console.WriteLine($"Order ID: {order.OrderId}");
}

// Q6: Display customer full name and number of orders
Console.WriteLine("\n--- Q6 ---");

var q6 = context.Customers
    .Select(c => new
    {
        FullName = c.FirstName + " " + c.LastName,
        OrdersCount = c.Orders.Count()
    })
    .ToList();

foreach (var item in q6)
{
    Console.WriteLine($"{item.FullName} - Orders: {item.OrdersCount}");
}


// Q7: Display products that were never ordered
Console.WriteLine("\n--- Q7 ---");

var q7 = context.Products
    .Where(p => !p.OrderItems.Any())
    .ToList();

foreach (var product in q7)
{
    Console.WriteLine(product.ProductName);
}


// Q8: Display products that have quantity less than 5 in any store
Console.WriteLine("\n--- Q8 ---");

var q8 = context.Products
    .Where(p => p.Stocks.Any(s => s.Quantity < 5))
    .ToList();

foreach (var product in q8)
{
    Console.WriteLine(product.ProductName);
}


// Q9: Display the first product
Console.WriteLine("\n--- Q9 ---");

var q9 = context.Products.First();

Console.WriteLine($"Product ID: {q9.ProductId}");
Console.WriteLine($"Product Name: {q9.ProductName}");


// Q10: Group products by model year
Console.WriteLine("\n--- Q10 ---");

var q10 = context.Products
    .GroupBy(p => p.ModelYear)
    .ToList();

foreach (var group in q10)
{
    Console.WriteLine($"Model Year: {group.Key}");

    foreach (var product in group)
    {
        Console.WriteLine($"  {product.ProductName}");
    }
}


// Q11: Display each product and number of times ordered
Console.WriteLine("\n--- Q11 ---");
var q11 = context.Products.Select(p => new
{
    p.ProductName,
    TimesOrdered = p.OrderItems.Count()
}).ToList();

foreach (var item in q11)
    Console.WriteLine($"{item.ProductName} - Times Ordered: {item.TimesOrdered}");

// Q12: Count products in a category
Console.WriteLine("\n--- Q12 ---");
var q12 = context.Products.Count(p => p.Category.CategoryName == "Mountain Bikes");
Console.WriteLine($"Number of products: {q12}");

// Q13: Calculate average product list price
Console.WriteLine("\n--- Q13 ---");
var q13 = context.Products.Average(p => p.ListPrice);
Console.WriteLine($"Average List Price: {q13}");

// Q14: Display product by ID
Console.WriteLine("\n--- Q14 ---");
var q14 = context.Products.FirstOrDefault(p => p.ProductId == 1);

if (q14 != null)
    Console.WriteLine($"{q14.ProductId} - {q14.ProductName}");
else
    Console.WriteLine("Product not found");

// Q15: Display products ordered with quantity greater than 3
Console.WriteLine("\n--- Q15 ---");
var q15 = context.Products
    .Where(p => p.OrderItems.Any(oi => oi.Quantity > 3))
    .ToList();

foreach (var item in q15)
    Console.WriteLine(item.ProductName);

// Q16: Display staff names and number of orders processed
Console.WriteLine("\n--- Q16 ---");
var q16 = context.Staffs.Select(s => new
{
    FullName = s.FirstName + " " + s.LastName,
    OrdersCount = s.Orders.Count()
}).ToList();

foreach (var item in q16)
    Console.WriteLine($"{item.FullName} - Orders: {item.OrdersCount}");

// Q17: Display active staff and their phone numbers
Console.WriteLine("\n--- Q17 ---");
var q17 = context.Staffs
    .Where(s => s.Active == 1)
    .Select(s => new
    {
        s.FirstName,
        s.LastName,
        s.Phone
    }).ToList();

foreach (var item in q17)
    Console.WriteLine($"{item.FirstName} {item.LastName} - {item.Phone}");

// Q18: Display products with brand name and category name
Console.WriteLine("\n--- Q18 ---");
var q18 = context.Products.Select(p => new
{
    p.ProductName,
    BrandName = p.Brand.BrandName,
    CategoryName = p.Category.CategoryName
}).ToList();

foreach (var item in q18)
    Console.WriteLine($"{item.ProductName} - Brand: {item.BrandName} - Category: {item.CategoryName}");

// Q19: Display completed orders
Console.WriteLine("\n--- Q19 ---");
var q19 = context.Orders.Where(o => o.OrderStatus == 4).ToList();

foreach (var item in q19)
    Console.WriteLine($"Order ID: {item.OrderId}");

// Q20: Display products and total quantity sold
Console.WriteLine("\n--- Q20 ---");
var q20 = context.Products.Select(p => new
{
    p.ProductName,
    TotalQuantitySold = p.OrderItems.Sum(oi => (int?)oi.Quantity) ?? 0
}).ToList();

foreach (var item in q20)
    Console.WriteLine($"{item.ProductName} - Total Quantity Sold: {item.TotalQuantitySold}");
