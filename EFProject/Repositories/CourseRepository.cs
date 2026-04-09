using EFProject.Context;
using EFProject.Models;
using EFProject.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFProject.Repositories
{
    public class CourseRepository : BaseRepository<Course>, ICourseRepository
    {
        public CourseRepository(AppDbContext context) : base(context)
        {
        }
    }
}
