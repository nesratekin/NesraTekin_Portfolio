using DataAccessLayer.Abstract;
using DataAccessLayer.Concrete;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DataAccessLayer.Repository
{
    /// <summary>
    /// EF Core tabanlı genel repository. Context DI ile (istek başına bir tane) verilir;
    /// tüm sorgular parametreli üretildiği için SQL Injection'a karşı güvenlidir.
    /// </summary>
    public class GenericRepository<T> : IGenericDal<T> where T : class
    {
        protected readonly Context Context;

        public GenericRepository(Context context)
        {
            Context = context;
        }

        protected DbSet<T> Set => Context.Set<T>();

        public void Insert(T t)
        {
            Set.Add(t);
            Context.SaveChanges();
        }

        public void Delete(T t)
        {
            Set.Remove(t);
            Context.SaveChanges();
        }

        public void Update(T t)
        {
            Set.Update(t);
            Context.SaveChanges();
        }

        public List<T> GetList() => Ordered(Set.AsNoTracking()).ToList();

        public T GetByID(int id) => Set.Find(id);

        public List<T> GetListByFilter(Expression<Func<T, bool>> filter) =>
            Ordered(Set.AsNoTracking().Where(filter)).ToList();

        public T GetFirst() => Ordered(Set.AsNoTracking()).FirstOrDefault();

        public int Count(Expression<Func<T, bool>> filter = null) =>
            filter == null ? Set.Count() : Set.Count(filter);

        /// <summary>DisplayOrder kolonu olan tabloları önce ona, sonra birincil anahtara göre sıralar.</summary>
        protected IQueryable<T> Ordered(IQueryable<T> query)
        {
            var entityType = Context.Model.FindEntityType(typeof(T));
            var keyName = entityType.FindPrimaryKey().Properties[0].Name;

            if (entityType.FindProperty("DisplayOrder") != null)
            {
                return query
                    .OrderBy(e => EF.Property<int>(e, "DisplayOrder"))
                    .ThenBy(e => EF.Property<int>(e, keyName));
            }

            return query.OrderBy(e => EF.Property<int>(e, keyName));
        }
    }
}
