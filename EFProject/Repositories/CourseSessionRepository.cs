using EFProject.Context;
using EFProject.Models;
using EFProject.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFProject.Repositories
{
    public class CourseSessionRepository : BaseRepository<CourseSession>, ICourseSessionRepository
    {
        public CourseSessionRepository(AppDbContext context) : base(context)
        {
        }
    }
}
