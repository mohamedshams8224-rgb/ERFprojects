using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Sales_System.Model
{
    internal class Product
    {
        public int ProductId { get; set; }
        [MaxLength(50)]
        public int Name { get; set; }
        public int Quantity { get; set; }
        [Precision(8,2)]
        public decimal Price { get; set; }
        public ICollection<Sale> sales { get; set; }

    }
}
