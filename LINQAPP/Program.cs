using LINQAPP.Data;
using LINQAPP.Models;
using Microsoft.EntityFrameworkCore;

namespace LINQAPP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ApplicationDbContext _context = new ApplicationDbContext();

            #region Multi Records
            //var customers = _context.Customers.AsQueryable();
            //customers = customers.Where(c=> c.State == "NY").Skip(2).Take(10);
            //foreach(Customer customer in customers)
            //{
            //    Console.WriteLine($"{customer.CustomerId}, {customer.FirstName}, {customer.State}");
            //} 
            #endregion


            #region single Record
            //var customer = _context.Customers.Where(c => c.State == "AB").FirstOrDefault();

            //if (customer != null)
            //    Console.WriteLine($"{customer.CustomerId}, {customer.FirstName}, {customer.State}");

            #endregion


            #region custom projection
            //var customers = _context.Customers.AsQueryable().Select(c => new
            //{
            //    c.CustomerId,
            //    c.FirstName,
            //    c.Phone
            //});
            //foreach (var customer in customers)
            //    Console.WriteLine($"{customer.CustomerId}, {customer.FirstName}, {customer.Phone}");

            #endregion


            #region join,include and gropby
            //var JoinProductCategory = _context.Products.Join(
            //                                                     _context.Categories,
            //                                                     p => p.CategoryId,
            //                                                     c => c.CategoryId,
            //                                                     (p, c) => new
            //                                                     {
            //                                                         p.ProductName,
            //                                                         c.CategoryName
            //                                                     }
            //                                                   );
            //foreach (var item in JoinProductCategory)
            //    Console.WriteLine($"{item.ProductName}, {item.CategoryName}");
            //var EagerLoading = _context.Products.Include(p => p.Category).Include(p => p.Brand)
            //                                    .Select(
            //                                           p => new
            //                                           {
            //                                               p.ProductName,
            //                                               p.Category.CategoryName,
            //                                               p.Brand.BrandName
            //                                           }
            //                                    );
            //foreach (var item in EagerLoading)
            //    Console.WriteLine($"{item.ProductName}, {item.CategoryName}, {item.BrandName}");

            //var groupingproduct = _context.Products.GroupBy(p => p.ModelYear)
            //                                        .Select(g =>
            //                                        new
            //                                        {
            //                                            g.Key,
            //                                            totalPrice = g.Sum(p=>p.ListPrice)
            //                                        }

            //                                        );
            //foreach (var item in groupingproduct)
            //    Console.WriteLine($"{item.Key}, {item.totalPrice}");
            #endregion

            #region insert,update
            //var customer = new Customer()
            //{
            //    FirstName = "mohamed",
            //    LastName = "shams",
            //    Email = "insertderecord@gmail.com"
            //};
            //_context.Customers.Add(customer);

            //var staff = _context.Staffs;
            //foreach (var s in staff)
            //    s.FirstName = "updated name";

            //_context.SaveChanges(); 
            #endregion




            int N, M;
            do
            {
                 N = Convert.ToInt32(Console.ReadLine());
                 M = Convert.ToInt32(Console.ReadLine());
                int sum = 0;
                if(N>0 && M > 0)
                {
                    for (int i = Math.Min(M, N); i <= Math.Max(M, N); i++)
                    {
                        Console.Write(i + " ");
                        sum += i;
                    }
                    Console.WriteLine($"sum = {sum}");

                }
            }
            while (N > 0 && M > 0);







        }
    }
}
