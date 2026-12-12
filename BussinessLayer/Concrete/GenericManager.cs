using BusinessLayer.Abstract;
using DataAccessLayer.Abstract;
using System.Linq.Expressions;

namespace BusinessLayer.Concrete
{
    /// <summary>
    /// Tüm manager sınıflarının ortak CRUD davranışı. Varlığa özel iş kuralları
    /// alt sınıflarda ilgili metot override edilerek eklenir.
    /// </summary>
    public abstract class GenericManager<T> : IGenericService<T> where T : class
    {
        private readonly IGenericDal<T> _dal;

        protected GenericManager(IGenericDal<T> dal)
        {
            _dal = dal;
        }

        public virtual void TAdd(T t) => _dal.Insert(t);
        public virtual void TDelete(T t) => _dal.Delete(t);
        public virtual void TUpdate(T t) => _dal.Update(t);
        public virtual List<T> TGetList() => _dal.GetList();
        public virtual T TGetByID(int id) => _dal.GetByID(id);
        public virtual List<T> TGetListbyFilter(Expression<Func<T, bool>> filter) => _dal.GetListByFilter(filter);
        public virtual T TGetFirst() => _dal.GetFirst();
        public virtual int TCount(Expression<Func<T, bool>> filter = null) => _dal.Count(filter);
    }
}
