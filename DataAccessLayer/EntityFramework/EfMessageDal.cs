using DataAccessLayer.Abstract;
using DataAccessLayer.Concrete;
using DataAccessLayer.Repository;
using EntityLayer.Concrete;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.EntityFramework
{
    public class EfMessageDal : GenericRepository<Message>, IMessageDal
    {
        public EfMessageDal(Context context) : base(context)
        {
        }

        public List<Message> GetNewestFirst(int? take = null)
        {
            IQueryable<Message> query = Set.AsNoTracking()
                .OrderByDescending(x => x.Date)
                .ThenByDescending(x => x.MessageID);

            if (take.HasValue)
            {
                query = query.Take(take.Value);
            }

            return query.ToList();
        }
    }
}
