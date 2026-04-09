using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EFProject.Models
{
    public class Course
    {
        public int Id { get; set; }
        public int Duration { get; set; }
        public string Name { get; set; }


        [ForeignKey("Department")]
        public int DepartmentId { get; set; }
        public  Department Department { get; set; }

        [ForeignKey(nameof(Instructor))]
        public int InstructorId { get; set; }
        public Instructor Instructor { get; set; }

        public ICollection<Course_Student> Course_Students = new HashSet<Course_Student>();
        public ICollection<CourseSession> CourseSessions = new HashSet<CourseSession>();
    }
}
