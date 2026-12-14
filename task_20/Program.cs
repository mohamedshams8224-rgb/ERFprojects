using Microsoft.EntityFrameworkCore;
using task_20.Data;
using task_20.Models;

namespace task_20
{
    internal class Program
    {
        static void Main(string[] args)
        {

            ApplicationDbContext _context = new ApplicationDbContext();
            #region 1-List all customers' first and last names along with their email addresses.
            var customers = _context.Customers.AsQueryable().Select(c => new
            {
                c.FirstName,
                c.LastName,
                c.Email
            });
            foreach (var customer in customers)
                Console.WriteLine($"{customer.FirstName}, {customer.LastName}, {customer.Email}");

            #endregion

            #region 2- Retrieve all orders processed by a specific staff member (e.g., staff_id = 3).
            var orders = _context.Orders.AsQueryable().Where(o => o.StaffId == 3);
            foreach (var order in orders)
                Console.WriteLine(order.OrderId);
            #endregion

            #region 3- Get all products that belong to a category named "Mountain Bikes". 
            var Products_Join_Category = _context.Products.Join(
                _context.Categories,
                p => p.CategoryId,
                c => c.CategoryId,
                (p, c) => new
                {
                    p,
                    c.CategoryName
                }
                );
            var MountainBikes = Products_Join_Category.Where(c => c.CategoryName == "Mountain Bikes");
            //foreach(var record in MountainBikes)
            //    Console.WriteLine($"{record.p.ProductName}, {record.CategoryName}"); 
            #endregion

            #region 4-Count the total number of orders per store. 

            var orders = _context.Orders.GroupBy(o => o.StoreId).Select(
                o => new
                {
                    o.Key,
                    count = o.Count()
                });
            foreach (var rec in orders)
                Console.WriteLine($"{rec.Key}, {rec.count}");
            #endregion

            #region 5- List all orders that have not been shipped yet (shipped_date is null). 

            var nullShippedDate = _context.Orders.AsQueryable();
            nullShippedDate = nullShippedDate.Where(o => o.ShippedDate == null);
            foreach (var rec in nullShippedDate)
                Console.WriteLine($"{rec.OrderId}, {rec.ShippedDate}");
            #endregion

            #region 6- Display each customer’s full name and the number of orders they have placed. 

            var customerss = _context.Customers.Select(
                c => new
                {
                    FullName = c.FirstName + " " + c.LastName,
                    NumberOfOrders = _context.Orders.Count(o => o.CustomerId == c.CustomerId)
                }
                );
            foreach (var rec in customerss)
                Console.WriteLine($"{rec.FullName} , {rec.NumberOfOrders}");
            #endregion

            #region 7- List all products that have never been ordered (not found in order_items). 
            var productWithOrderItems = _context.Products.Join(
                    _context.OrderItems,
                    p => p.ProductId,
                    o => o.ProductId,
                    (p, o) => new
                    {
                        p,
                        o.ProductId
                    }
                    );
            productWithOrderItems = productWithOrderItems.Where(pwo => pwo.ProductId == null)
            foreach (var item in productWithOrderItems)
            {
                Console.WriteLine(item.p);
            }
            #endregion

            #region 8- Display products that have a quantity of less than 5 in any store stock. 
            var productInStock = _context.Products.Include(p => p.Stocks)
                .Where(p => p.Stocks.Any(s => s.Quantity > 5));
            #endregion

            #region 9- Retrieve the first product from the products table. 
            var FirstProduct = _context.Products.FirstOrDefault();
            if (FirstProduct != null)
                Console.WriteLine(FirstProduct);
            #endregion

            #region 10- Retrieve all products from the products table with a certain model year. 
            var products = _context.Products.Where(p => p.ModelYear == 2017);
            foreach (var product in products)
            {
                Console.WriteLine($"{product.ModelYear}");
            }

            #endregion

            #region 11- Display each product with the number of times it was ordered. 
            var productJoinOrderItem = _context.OrderItems.Join(
                _context.Products,
                o => o.ProductId,
                p => p.ProductId,
                (o, p) => new
                {
                    o,
                    p
                }
                );
            var ProductNumberOfTimes = productJoinOrderItem.GroupBy(j => j.p.ProductName)
                .Select(g => new
                {
                    g.Key,
                    timesOfOrders = g.Count()

                }
                );
            foreach (var item in ProductNumberOfTimes)
            {
                Console.WriteLine($"{item.Key}, {item.timesOfOrders}");
            }
            #endregion

            #region 12- Count the number of products in a specific category. 
            var category = _context.Categories.GroupBy(c => c.CategoryName).Select(g => new
            {
                g.Key,
                numberOfProduct = g.Sum(c => c.Products.Count())
            });
            foreach (var item in category)
            {
                Console.WriteLine($"{item.Key}, {item.numberOfProduct}");
            }
            #endregion

            #region 13- Calculate the average list price of products. 
            var avgListPrice = _context.Products.Average(
                p => p.ListPrice);
            Console.WriteLine($"average list price : {avgListPrice}");

            #endregion

            #region 14- Retrieve a specific product from the products table by ID.
            var product = _context.Products.Find(3);
            Console.WriteLine(product);
            #endregion

            #region 15- List all products that were ordered with a quantity greater than 3 in any order. 
            var products = _context.Products.Join(
                _context.OrderItems,
                p => p.ProductId,
                o => o.ProductId,
                (p, o) => new
                {
                    p.ProductName,
                    quantity = o.Quantity
                }
                ).Where(o => o.quantity > 3);
            #endregion

            #region 16- Display each staff member’s name and how many orders they processed. 
            var staf = _context.Staffs.Select(
                s => new
                {
                    fullName = s.FirstName + " " + s.LastName,
                    orders = s.Orders.Count()
                }
                );

            #endregion

            #region 17- List active staff members only (active = true) along with their phone numbers.
            var staff = _context.Staffs.Where(s => s.Active == 1).Select(
                s => new
                {
                    name = s.FirstName + " " + s.LastName,
                    phone = s.Phone
                });
            #endregion

            #region 18- List all products with their brand name and category name. 
            var product = _context.Products.Join(
                _context.Brands,
                p => p.BrandId,
                b => b.BrandId,
                (p, b) => new
                {
                    p,
                    b
                }
                ).Join(
                _context.Categories,
                pb => pb.p.CategoryId,
                c => c.CategoryId,
                (pb, c) => new
                {
                    pb.p.ProductName,
                    pb.b.BrandName,
                    c.CategoryName
                }
                );

            #endregion

            #region 19- Retrieve orders that are completed. 
            var orderCompleted = _context.Orders.Where(o => o.OrderStatus == 4);

            #endregion

            #region 20- List each product with the total quantity sold (sum of quantity from order_items). 
            var products = _context.Products.Select(
                p => new
                {
                    p.ProductName,
                    totalQuantity = p.OrderItems.Sum(o => o.Quantity)
                }
                );
            #endregion
        }
    }

}
