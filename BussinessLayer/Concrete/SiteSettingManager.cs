using BusinessLayer.Abstract;
using DataAccessLayer.Abstract;
using EntityLayer.Concrete;

namespace BusinessLayer.Concrete
{
    public class SiteSettingManager : GenericManager<SiteSetting>, ISiteSettingService
    {
        public SiteSettingManager(ISiteSettingDal siteSettingDal) : base(siteSettingDal)
        {
        }

        public SiteSetting TGetOrCreate()
        {
            var setting = TGetFirst();
            if (setting != null)
            {
                return setting;
            }

            setting = new SiteSetting { SiteTitle = "Portfolio", UpdatedAt = DateTime.UtcNow };
            base.TAdd(setting);
            return setting;
        }

        public override void TAdd(SiteSetting t)
        {
            if (TCount() > 0)
            {
                throw new InvalidOperationException("Site ayarları tek kayıttan oluşur; yeni kayıt eklenemez, mevcut kayıt güncellenmelidir.");
            }

            t.UpdatedAt = DateTime.UtcNow;
            base.TAdd(t);
        }

        public override void TUpdate(SiteSetting t)
        {
            t.UpdatedAt = DateTime.UtcNow;
            base.TUpdate(t);
        }
    }
}
