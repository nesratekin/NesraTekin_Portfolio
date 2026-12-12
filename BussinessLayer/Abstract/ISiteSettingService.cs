using EntityLayer.Concrete;

namespace BusinessLayer.Abstract
{
    public interface ISiteSettingService : IGenericService<SiteSetting>
    {
        /// <summary>Tekil ayar kaydını döndürür; yoksa varsayılanlarla oluşturur.</summary>
        SiteSetting TGetOrCreate();
    }
}
