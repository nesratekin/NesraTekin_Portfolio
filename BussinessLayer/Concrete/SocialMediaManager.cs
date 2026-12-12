using BusinessLayer.Abstract;
using DataAccessLayer.Abstract;
using EntityLayer.Concrete;

namespace BusinessLayer.Concrete
{
    public class SocialMediaManager : GenericManager<SocialMedia>, ISocialMediaService
    {
        public SocialMediaManager(ISocialMediaDal socialMediaDal) : base(socialMediaDal)
        {
        }

        public List<SocialMedia> TGetActive() => TGetListbyFilter(x => x.SocialMediaStatus);
    }
}
