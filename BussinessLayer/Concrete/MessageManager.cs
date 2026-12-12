using BusinessLayer.Abstract;
using DataAccessLayer.Abstract;
using EntityLayer.Concrete;

namespace BusinessLayer.Concrete
{
    public class MessageManager : GenericManager<Message>, IMessageService
    {
        private readonly IMessageDal _messageDal;

        public MessageManager(IMessageDal messageDal) : base(messageDal)
        {
            _messageDal = messageDal;
        }

        /// <summary>Yeni mesaj: alanlar temizlenir, tarih sunucuda (UTC) atanır, okunmamış olarak kaydedilir.</summary>
        public override void TAdd(Message t)
        {
            ArgumentNullException.ThrowIfNull(t);

            t.MessageID = 0;
            t.Name = t.Name?.Trim();
            t.Mail = t.Mail?.Trim();
            t.Subject = string.IsNullOrWhiteSpace(t.Subject) ? null : t.Subject.Trim();
            t.Content = t.Content?.Trim();
            t.Date = DateTime.UtcNow;
            t.IsRead = false;

            base.TAdd(t);
        }

        public List<Message> TGetNewestFirst(int? take = null) => _messageDal.GetNewestFirst(take);

        public int TGetUnreadCount() => _messageDal.Count(x => !x.IsRead);

        public void TMarkAsRead(int id) => SetReadState(id, true);

        public void TMarkAsUnread(int id) => SetReadState(id, false);

        private void SetReadState(int id, bool isRead)
        {
            var message = _messageDal.GetByID(id);
            if (message == null || message.IsRead == isRead)
            {
                return;
            }

            message.IsRead = isRead;
            _messageDal.Update(message);
        }
    }
}
