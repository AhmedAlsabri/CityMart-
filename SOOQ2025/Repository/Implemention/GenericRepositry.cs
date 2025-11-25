using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

using SOOQ2025.Date;
using SOOQ2025.Repository.Interface;
using System.Linq.Expressions;

namespace SOOQ2025.Repository.Implemention
{
    public class GenericRepositry<T> : IGenericRepositry<T> where T : class

    {
        private readonly SOOQ2025Context context;

        public GenericRepositry(SOOQ2025Context context)
        {
            this.context = context;
        }
        //========  Add ==========================
        public T Add(T entity)
        {
            try
            {
                var res = context.Add(entity);
                return res.Entity;
            }
            catch (Exception ex)
            {
                return default;
            }
        }

        //==================================================
        public T Update(T entity)
        {
            try
            {
                var result = context.Update(entity);
                if (result.State == EntityState.Modified)
                {
                    return result.Entity;
                }
                return default(T);
            }
            catch (Exception ex)
            {
                return default(T);
            }
           
        }
        //=========================================
        public bool Delete(T entity)
        {
            try
            {
                var res = context.Remove(entity);
                if (res.State == EntityState.Deleted)
                { return true; }
                return false;
            }
            catch (Exception ex)
            { return false; }
        }

        //===========  ststechange  ========
        public IEnumerable<T> GetAll()
        {
            return context.Set<T>().ToList();
        }

        public async Task<IEnumerable<T>> GetAll(Expression<Func<T, bool>> expression)
        {
            return await context.Set<T>().Where(expression).AsNoTracking().ToListAsync();

        }
     

        public T GetById(int id)
        {
            return context.Set<T>().Find(id);
          
        }

        public int SaveChange()
        {

            try
            {
                return context.SaveChanges();
            }
            catch (Exception ex)
            {
                return 0;
            }
        }

     

        //public Task<IEnumerable<T>> AddAsync(Expression<Func<T, bool>> expression,T entity)
        //{
        //    try
        //    {
        //        var res = context.AddAsync(entity);
        //        return res.Entity;
        //    }
        //    catch (Exception ex)
        //    {
        //        return default;
        //    }
        //}
    }
}
