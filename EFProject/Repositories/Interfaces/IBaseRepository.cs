using System;
using System.Collections.Generic;
using System.Text;

namespace EFProject.Repositories.Interfaces
{
    public interface IBaseRepository<T> where T:class
    {
        List<T> GetAll();
        T GetById(int id);
        void Add(T item);
        void Update(T item);
        void Delete(int id);
    }
}
