using Microsoft.EntityFrameworkCore;

namespace task_LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var db = new BikestoreContext();

            // 1- All customers' first and last names with email
            var q1 = db.Customers
                .Select(c => new { c.FirstName, c.LastName, c.Email })
                .ToList();
            Console.WriteLine("1- Customers:");
            foreach (var c in q1) Console.WriteLine($"{c.FirstName} {c.LastName} - {c.Email}");

            // 2- Orders processed by a specific staff member (staff_id = 3)
            int staffId = 3;
            var q2 = db.Orders
                .Where(o => o.StaffId == staffId)
                .ToList();
            Console.WriteLine($"\n2- Orders by staff {staffId}:");
            foreach (var o in q2) Console.WriteLine($"Order #{o.OrderId} - {o.OrderDate:d}");

            // 3- Products in category "Mountain Bikes"
            var q3 = db.Products
                .Where(p => p.Category.CategoryName == "Mountain Bikes")
                .ToList();
            Console.WriteLine("\n3- Mountain Bikes:");
            foreach (var p in q3) Console.WriteLine(p.ProductName);

            // 4- Total number of orders per store
            var q4 = db.Stores
                .Select(s => new { s.StoreName, OrdersCount = s.Orders.Count() })
                .ToList();
            Console.WriteLine("\n4- Orders per store:");
            foreach (var s in q4) Console.WriteLine($"{s.StoreName}: {s.OrdersCount}");

            // 5- Orders not shipped yet (shipped_date is null)
            var q5 = db.Orders
                .Where(o => o.ShippedDate == null)
                .ToList();
            Console.WriteLine("\n5- Not shipped orders:");
            foreach (var o in q5) Console.WriteLine($"Order #{o.OrderId}");

            // 6- Each customer's full name and number of orders
            var q6 = db.Customers
                .Select(c => new
                {
                    FullName = c.FirstName + " " + c.LastName,
                    OrdersCount = c.Orders.Count()
                })
                .ToList();
            Console.WriteLine("\n6- Customers & orders count:");
            foreach (var c in q6) Console.WriteLine($"{c.FullName}: {c.OrdersCount}");

            // 7- Products never ordered (not found in order_items)
            var q7 = db.Products
                .Where(p => !db.OrderItems.Any(oi => oi.ProductId == p.ProductId))
                .ToList();
            Console.WriteLine("\n7- Never ordered products:");
            foreach (var p in q7) Console.WriteLine(p.ProductName);

            // 8- Products with quantity < 5 in any store stock
            var q8 = db.Products
                .Where(p => p.Stocks.Any(s => s.Quantity < 5))
                .ToList();
            Console.WriteLine("\n8- Low stock products (< 5):");
            foreach (var p in q8) Console.WriteLine(p.ProductName);

            // 9- First product in the products table
            var q9 = db.Products
                .OrderBy(p => p.ProductId)
                .First();
            Console.WriteLine($"\n9- First product: {q9.ProductName}");

            // 10- Products with a certain model year
            short modelYear = 2018;
            var q10 = db.Products
                .Where(p => p.ModelYear == modelYear)
                .ToList();
            Console.WriteLine($"\n10- Products of model year {modelYear}:");
            foreach (var p in q10) Console.WriteLine(p.ProductName);

            // 11- Each product with the number of times it was ordered
            var q11 = db.Products
                .Select(p => new { p.ProductName, TimesOrdered = p.OrderItems.Count() })
                .ToList();
            Console.WriteLine("\n11- Times each product was ordered:");
            foreach (var p in q11) Console.WriteLine($"{p.ProductName}: {p.TimesOrdered}");

            // 12- Count products in a specific category
            string categoryName = "Mountain Bikes";
            int q12 = db.Products
                .Count(p => p.Category.CategoryName == categoryName);
            Console.WriteLine($"\n12- Products in '{categoryName}': {q12}");

            // 13- Average list price of products
            decimal q13 = db.Products.Average(p => p.ListPrice);
            Console.WriteLine($"\n13- Average list price: {q13:F2}");

            // 14- Specific product by ID
            int productId = 10;
            var q14 = db.Products.FirstOrDefault(p => p.ProductId == productId);
            Console.WriteLine($"\n14- Product #{productId}: {q14?.ProductName ?? "Not found"}");

            // 15- Products ordered with quantity > 3 in any order
            var q15 = db.Products
                .Where(p => p.OrderItems.Any(oi => oi.Quantity > 3))
                .ToList();
            Console.WriteLine("\n15- Products ordered with quantity > 3:");
            foreach (var p in q15) Console.WriteLine(p.ProductName);

            // 16- Each staff member's name and number of orders processed
            var q16 = db.Staffs
                .Select(s => new
                {
                    FullName = s.FirstName + " " + s.LastName,
                    OrdersCount = s.Orders.Count()
                })
                .ToList();
            Console.WriteLine("\n16- Staff & orders processed:");
            foreach (var s in q16) Console.WriteLine($"{s.FullName}: {s.OrdersCount}");

            // 17- Active staff members only with phone numbers (active: 1 = true)
            var q17 = db.Staffs
                .Where(s => s.Active == 1)
                .Select(s => new { FullName = s.FirstName + " " + s.LastName, s.Phone })
                .ToList();
            Console.WriteLine("\n17- Active staff:");
            foreach (var s in q17) Console.WriteLine($"{s.FullName} - {s.Phone}");

            // 18- All products with brand name and category name
            var q18 = db.Products
                .Select(p => new
                {
                    p.ProductName,
                    p.Brand.BrandName,
                    p.Category.CategoryName
                })
                .ToList();
            Console.WriteLine("\n18- Products with brand & category:");
            foreach (var p in q18) Console.WriteLine($"{p.ProductName} | {p.BrandName} | {p.CategoryName}");

            // 19- Completed orders (order_status: 4 = Completed)
            var q19 = db.Orders
                .Where(o => o.OrderStatus == 4)
                .ToList();
            Console.WriteLine("\n19- Completed orders:");
            foreach (var o in q19) Console.WriteLine($"Order #{o.OrderId}");

            // 20- Each product with total quantity sold
            var q20 = db.Products
                .Select(p => new
                {
                    p.ProductName,
                    TotalSold = p.OrderItems.Sum(oi => (int?)oi.Quantity) ?? 0
                })
                .ToList();
            Console.WriteLine("\n20- Total quantity sold per product:");
            foreach (var p in q20) Console.WriteLine($"{p.ProductName}: {p.TotalSold}");
        }
    }
}
