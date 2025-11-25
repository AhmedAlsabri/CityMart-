using System.Linq.Expressions;

namespace SOOQ2025.Repository.Interface
{
    public interface IGenericRepositry<T>
    {
        T Add(T entity);
       // T AddAsync(T entity);
        T Update(T entity);
        bool Delete(T entity);
        T GetById(int id);
        IEnumerable<T> GetAll();
        Task<IEnumerable<T>> GetAll(Expression<Func<T, bool>> expression);
        int SaveChange();
        //Task<IEnumerable<T>> AddAsync(Expression<Func<T, bool>> expression, T entity);

    }

}
