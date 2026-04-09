using EFProject.Context;
using EFProject.Models;
using EFProject.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFProject.Repositories
{
    public class CourseSessionAttendanceRepository : BaseRepository<CourseSessionAttendance>, ICourseSessionAttendenceRepository
    {
        public CourseSessionAttendanceRepository(AppDbContext context) : base(context)
        {
        }
    }
}
