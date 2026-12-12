using BusinessLayer.Abstract;
using DataAccessLayer.Abstract;
using EntityLayer.Concrete;

namespace BusinessLayer.Concrete
{
    public class PortfolioImageManager : GenericManager<PortfolioImage>, IPortfolioImageService
    {
        public PortfolioImageManager(IPortfolioImageDal portfolioImageDal) : base(portfolioImageDal)
        {
        }
    }
}
