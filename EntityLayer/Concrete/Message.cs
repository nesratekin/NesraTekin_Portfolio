using System.ComponentModel.DataAnnotations;

namespace EntityLayer.Concrete
{
    /// <summary>İletişim formundan gelen mesaj.</summary>
    public class Message
    {
        [Key]
        public int MessageID { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Mail { get; set; }

        [StringLength(150)]
        public string Subject { get; set; }

        [Required]
        [StringLength(4000)]
        public string Content { get; set; }

        /// <summary>Gönderim zamanı (UTC).</summary>
        public DateTime Date { get; set; }

        /// <summary>Admin tarafından okundu mu?</summary>
        public bool IsRead { get; set; }
    }
}
