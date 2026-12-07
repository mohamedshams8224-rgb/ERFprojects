using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Student_System.Model
{
    internal class Course
    {
        public int CourseId { get; set; }
        [MaxLength(80)]
        public string Name { get; set; }
        public string? Description { get; set; }
        public DateTime StratDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Price { get; set; }
        public ICollection<Student_Course> studentscourses { get; set; }

    }
}
