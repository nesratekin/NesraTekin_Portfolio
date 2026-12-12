using System.ComponentModel.DataAnnotations;

namespace NesraTekin_Portfolio.Models
{
    /// <summary>
    /// Ziyaretçi iletişim formu. Entity yerine ayrı bir model kullanılır; böylece
    /// formdan yalnızca izin verilen alanlar alınır (overposting koruması).
    /// </summary>
    public class ContactFormModel
    {
        [Display(Name = "Full Name")]
        [Required(ErrorMessage = "Please enter your name.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Name must be between {2} and {1} characters.")]
        public string Name { get; set; }

        [Display(Name = "E-Mail Address")]
        [Required(ErrorMessage = "Please enter your e-mail address.")]
        [EmailAddress(ErrorMessage = "Please enter a valid e-mail address.")]
        [StringLength(150)]
        public string Email { get; set; }

        [Display(Name = "Subject")]
        [StringLength(150, ErrorMessage = "Subject can be at most {1} characters.")]
        public string Subject { get; set; }

        [Display(Name = "Message")]
        [Required(ErrorMessage = "Please write a message.")]
        [StringLength(4000, MinimumLength = 10, ErrorMessage = "Message must be between {2} and {1} characters.")]
        public string Message { get; set; }

        /// <summary>Spam botları için gizli alan (honeypot). İnsanlar bu alanı görmez ve boş bırakır.</summary>
        public string Website { get; set; }
    }
}
