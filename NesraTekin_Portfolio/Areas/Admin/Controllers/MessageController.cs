using BusinessLayer.Abstract;
using Microsoft.AspNetCore.Mvc;

namespace NesraTekin_Portfolio.Areas.Admin.Controllers
{
    /// <summary>İletişim formundan gelen mesajlar. /Admin/Message</summary>
    public class MessageController : AdminControllerBase
    {
        private readonly IMessageService _messageService;

        public MessageController(IMessageService messageService)
        {
            _messageService = messageService;
        }

        [HttpGet]
        public IActionResult Index() => View(_messageService.TGetNewestFirst());

        [HttpGet]
        public IActionResult Detail(int id)
        {
            var message = _messageService.TGetByID(id);
            if (message == null)
            {
                return NotFound();
            }

            if (!message.IsRead)
            {
                _messageService.TMarkAsRead(id);
            }

            return View(message);
        }

        [HttpPost]
        public IActionResult MarkUnread(int id)
        {
            _messageService.TMarkAsUnread(id);
            Success("Mesaj okunmadı olarak işaretlendi.");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var message = _messageService.TGetByID(id);
            if (message == null)
            {
                return NotFound();
            }

            _messageService.TDelete(message);
            Success("Mesaj silindi.");
            return RedirectToAction(nameof(Index));
        }
    }
}
