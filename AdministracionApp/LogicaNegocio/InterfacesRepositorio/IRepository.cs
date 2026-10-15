using System;
using System.Collections.Generic;
using System.Text;

namespace LogicaNegocio.InterfacesRepositorio
{
    public interface IRepository<T>
    {
        void Add(T item);
        IEnumerable<T> FindAll();
        T FindById(int id);
        void Update(int id, T item);
        void Delete(int id);
    }
}
