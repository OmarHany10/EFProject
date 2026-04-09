using EFProject.Context;
using EFProject.Models;
using EFProject.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFProject.Repositories
{
    public class StudentRepository : BaseRepository<Student>, IStudentRepository
    {
        public StudentRepository(AppDbContext context) : base(context)
        {
        }
    }
}
