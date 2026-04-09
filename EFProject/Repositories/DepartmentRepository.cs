using EFProject.Context;
using EFProject.Models;
using EFProject.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace EFProject.Repositories
{
    public class DepartmentRepository : BaseRepository<Department>, IDepartmentRepository
    {
        public DepartmentRepository(AppDbContext context) : base(context)
        {
        }
    }
}
