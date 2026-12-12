using DataAccessLayer.Abstract;
using DataAccessLayer.Concrete;
using DataAccessLayer.Repository;
using EntityLayer.Concrete;

namespace DataAccessLayer.EntityFramework
{
    public class EfSiteSettingDal : GenericRepository<SiteSetting>, ISiteSettingDal
    {
        public EfSiteSettingDal(Context context) : base(context)
        {
        }
    }
}
