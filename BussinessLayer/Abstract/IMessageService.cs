using EntityLayer.Concrete;

namespace BusinessLayer.Abstract
{
    public interface IMessageService : IGenericService<Message>
    {
        List<Message> TGetNewestFirst(int? take = null);
        int TGetUnreadCount();
        void TMarkAsRead(int id);
        void TMarkAsUnread(int id);
    }
}
