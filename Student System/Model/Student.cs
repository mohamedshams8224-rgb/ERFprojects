using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Student_System.Model
{
    internal class Student
    {
        
        public int StudentId { get; set; }
        [MaxLength(100)]
        public string Name { get; set; }
        [Column(TypeName =("varchar(10)"))]
        public string? PhoneNumber { get; set; }
        public DateTime? RegisterOn { get; set; }
        public DateTime? BirthDay { get; set; }
        public ICollection<Student_Course>studentscourses { get; set; }
    }
}
