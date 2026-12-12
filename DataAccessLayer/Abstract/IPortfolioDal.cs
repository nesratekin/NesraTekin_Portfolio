using EntityLayer.Concrete;

namespace DataAccessLayer.Abstract
{
    public interface IPortfolioDal : IGenericDal<Portfolio>
    {
        /// <summary>Proje ve görselleri (salt okunur).</summary>
        Portfolio GetWithImages(int id);

        /// <summary>Sitede gösterilecek projeler ve görselleri, sıralı.</summary>
        List<Portfolio> GetVisibleWithImages();
    }
}
