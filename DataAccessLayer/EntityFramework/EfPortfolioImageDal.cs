using DataAccessLayer.Abstract;
using DataAccessLayer.Concrete;
using DataAccessLayer.Repository;
using EntityLayer.Concrete;

namespace DataAccessLayer.EntityFramework
{
    public class EfPortfolioImageDal : GenericRepository<PortfolioImage>, IPortfolioImageDal
    {
        public EfPortfolioImageDal(Context context) : base(context)
        {
        }
    }
}
