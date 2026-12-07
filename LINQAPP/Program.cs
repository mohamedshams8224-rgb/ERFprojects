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
        }
    }
}
