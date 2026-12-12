using System.Linq.Expressions;

namespace DataAccessLayer.Abstract
{
    public interface IGenericDal<T> where T : class
    {
        void Insert(T t);
        void Delete(T t);
        void Update(T t);

        /// <summary>Tüm kayıtlar; DisplayOrder kolonu varsa ona, yoksa ID'ye göre sıralı.</summary>
        List<T> GetList();

        /// <summary>ID ile kayıt (değişiklik takibi açık; güncelleme için kullanılır).</summary>
        T GetByID(int id);

        List<T> GetListByFilter(Expression<Func<T, bool>> filter);

        /// <summary>Sıralamaya göre ilk kayıt (tekil ayar kayıtları için).</summary>
        T GetFirst();

        int Count(Expression<Func<T, bool>> filter = null);
    }
}
