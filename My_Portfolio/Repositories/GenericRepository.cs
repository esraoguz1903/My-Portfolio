using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using My_Portfolio.Models.Classes;
using System.Linq.Expressions;

namespace My_Portfolio.Repositories
{
    public class GenericRepository<T> where T : class, new()
    {
        Context c = new Context();
        public List<T> Listele()
        {
            return c.Set<T>().ToList();
        }

        public List<T> Listele(Expression<Func<T, bool>> where)
        {
            return c.Set<T>().Where(where).ToList();
        }

        public void TAdd(T p)
        {
            c.Set<T>().Add(p);
            c.SaveChanges();
        }

        public void TRemove(T p)
        {
            c.Set<T>().Remove(p);
            c.SaveChanges();
        }

        public T TGet(int id)
        {
            return c.Set<T>().Find(id);
        }

        public void TUpdate(T p)
        {
            {
                c.SaveChanges();
            }

        }

        public T Find(Expression<Func<T, bool>> where)
        {
            return c.Set<T>().FirstOrDefault(where);
        }
    }
}