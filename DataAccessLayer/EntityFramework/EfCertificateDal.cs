using DataAccessLayer.Abstract;
using DataAccessLayer.Concrete;
using DataAccessLayer.Repository;
using EntityLayer.Concrete;

namespace DataAccessLayer.EntityFramework
{
    public class EfCertificateDal : GenericRepository<Certificate>, ICertificateDal
    {
        public EfCertificateDal(Context context) : base(context)
        {
        }
    }
}
