using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EFProject.Models
{
    public class CourseSessionAttendance
    {
        public int Id { get; set; }
        public int Grade { get; set; }
        public string Notes { get; set; }

        [ForeignKey(nameof(CourseSession))]
        public int CourseSessionId { get; set; }
        public CourseSession CourseSession { get; set; }

        [ForeignKey(nameof(Student))]
        public int StudentId { get; set; }
        public Student Student { get; set; }

    }
}
