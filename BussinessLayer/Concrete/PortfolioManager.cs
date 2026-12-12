using BusinessLayer.Abstract;
using DataAccessLayer.Abstract;
using EntityLayer.Concrete;

namespace BusinessLayer.Concrete
{
    public class PortfolioManager : GenericManager<Portfolio>, IPortfolioService
    {
        private readonly IPortfolioDal _portfolioDal;

        public PortfolioManager(IPortfolioDal portfolioDal) : base(portfolioDal)
        {
            _portfolioDal = portfolioDal;
        }

        public Portfolio TGetWithImages(int id) => _portfolioDal.GetWithImages(id);

        public List<Portfolio> TGetVisibleWithImages() => _portfolioDal.GetVisibleWithImages();
    }
}
