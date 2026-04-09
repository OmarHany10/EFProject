using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EFProject.Models
{
    public class CourseSession
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Title { get; set; }

        [ForeignKey(nameof(Course))]
        public int CourseId { get; set; }
        public Course Course { get; set; }

        [ForeignKey(nameof(Instructor))]
        public int InstructorId { get; set; }
        public Instructor Instructor { get; set; }


        public ICollection<CourseSessionAttendance> CourseSessionAttendances = new HashSet<CourseSessionAttendance>();
    }
}
