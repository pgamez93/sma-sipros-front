using System;
using System.Collections.Generic;

namespace DataAccessLayer
{
    public interface ICrud<T>
    {
        T GetById(int id);
        T Add(T objDto);
        Boolean Update(T objDto);
        void Delete(int id);
        IList<T> FetchAll();
    }
}