using EntityLayer.Concrete;

namespace BusinessLayer.Abstract
{
    public interface ISocialMediaService : IGenericService<SocialMedia>
    {
        /// <summary>Sitede gösterilmesi işaretlenmiş bağlantılar, sıralı.</summary>
        List<SocialMedia> TGetActive();
    }
}
