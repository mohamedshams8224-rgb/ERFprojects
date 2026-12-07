using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Student_System.Model
{
    [PrimaryKey(nameof(StudentId),nameof(CourseId))]
    internal class Student_Course
    {
        public int StudentId { get; set; }
        [ForeignKey(nameof(StudentId))]
        public Student student { get; set; }
        public int CourseId { get; set; }
        [ForeignKey(nameof(CourseId))]
        public Course course { get; set; }
    }
}
