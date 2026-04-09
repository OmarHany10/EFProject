using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace EFProject.Models
{
    public class Instructor
    {
        public int Id { get; set; }
        public string Fname { get; set; }
        public string LName { get; set; }
        public string Phone { get; set; }

        [ForeignKey("Department")]
        public int DepartmentId { get; set; }

        [InverseProperty("Instructors")]
        public  Department Department { get; set; }


        public ICollection<Course> Courses = new HashSet<Course>();
    }
}
