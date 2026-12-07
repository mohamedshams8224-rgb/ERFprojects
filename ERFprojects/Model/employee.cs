using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ERFprojects.Model
{
    //[Table("Customers")]
    internal class Employee
    {
        public int Id { get; set; }
        public int DepartmentId { get; set; }

        //[Column(TypeName = "varchar(100)")]
        //[Unicode(false)]
        //[MaxLength(100)]
        public string Name { get; set; }
        public decimal Salary { get; set; }
    }
}
