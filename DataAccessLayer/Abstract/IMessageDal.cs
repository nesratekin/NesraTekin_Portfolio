using EntityLayer.Concrete;

namespace DataAccessLayer.Abstract
{
    public interface IMessageDal : IGenericDal<Message>
    {
        /// <summary>Mesajlar, en yeni en üstte.</summary>
        List<Message> GetNewestFirst(int? take = null);
    }
}
