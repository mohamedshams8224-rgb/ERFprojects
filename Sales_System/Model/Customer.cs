using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Sales_System.Model
{
    internal class Customer
    {
        public int CustomerId { get; set; }
        [MaxLength(100)]
        public string Name { get; set; }
        public string CreditCardNumber { get; set; }
        [Column(TypeName =("varchar(80)"))]
        public int Email { get; set; }
        public ICollection<Sale> sales { get; set; }

    }
}
