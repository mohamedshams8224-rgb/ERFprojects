using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Sales_System.Model
{
    internal class Store
    {
        public int StoreId { get; set; }
        [MaxLength(80)]
        public string Name { get; set; }
        public ICollection<Sale> sales { get; set; }
    }
}
