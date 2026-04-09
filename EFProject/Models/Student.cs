using System;
using System.Collections.Generic;
using System.Text;

namespace EFProject.Models
{
    public class Student
    {
        public int Id { set; get; }
        public string FName { set; get; }
        public string LName { set; get; }
        public string Phone { set; get; }


        public ICollection<Course_Student> Course_Students = new HashSet<Course_Student>();

        public ICollection<CourseSessionAttendance> CourseSessionAttendances = new HashSet<CourseSessionAttendance>();
    }
}
