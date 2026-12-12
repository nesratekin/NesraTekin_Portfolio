using EntityLayer.Concrete;

namespace BusinessLayer.Abstract
{
    public interface IPortfolioService : IGenericService<Portfolio>
    {
        Portfolio TGetWithImages(int id);
        List<Portfolio> TGetVisibleWithImages();
    }
}
