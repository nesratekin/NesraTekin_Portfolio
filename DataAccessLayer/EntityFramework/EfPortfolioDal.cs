using DataAccessLayer.Abstract;
using DataAccessLayer.Concrete;
using DataAccessLayer.Repository;
using EntityLayer.Concrete;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.EntityFramework
{
    public class EfPortfolioDal : GenericRepository<Portfolio>, IPortfolioDal
    {
        public EfPortfolioDal(Context context) : base(context)
        {
        }

        public Portfolio GetWithImages(int id) =>
            Set.AsNoTracking()
               .Include(x => x.Images.OrderBy(i => i.DisplayOrder).ThenBy(i => i.PortfolioImageID))
               .FirstOrDefault(x => x.PortfolioID == id);

        public List<Portfolio> GetVisibleWithImages() =>
            Set.AsNoTracking()
               .Where(x => x.PortfolioStatus)
               .Include(x => x.Images.OrderBy(i => i.DisplayOrder).ThenBy(i => i.PortfolioImageID))
               .OrderBy(x => x.DisplayOrder).ThenBy(x => x.PortfolioID)
               .AsSplitQuery()
               .ToList();
    }
}
