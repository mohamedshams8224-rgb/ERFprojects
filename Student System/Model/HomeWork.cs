using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.IO.Compression;
using System.Text;

namespace Student_System.Model
{
    enum ContentType
    {
        application,
        pdf,
        zip
    }
    internal class HomeWork
    {
        public int HomeWorkId { get; set; }
        public string Content { get; set; }
        public ContentType ContentType { get; set; }
        public int SubmissionTime { get; set; }
        public int StudentId { get; set; }
        [ForeignKey(nameof(StudentId))]
        public Student Student { get; set; }
        public int CourseId { get; set; }
        [ForeignKey(nameof(CourseId))]
        public Course course { get; set; }
    }
}
