using System.ComponentModel.DataAnnotations;

namespace EntityLayer.Concrete
{
    /// <summary>Sosyal medya bağlantısı.</summary>
    public class SocialMedia
    {
        [Key]
        public int SocialMediaID { get; set; }

        [Display(Name = "Platform adı")]
        [Required(ErrorMessage = "Platform adı zorunludur.")]
        [StringLength(50)]
        public string SocialMediaName { get; set; }

        [Display(Name = "Bağlantı")]
        [Required(ErrorMessage = "Bağlantı zorunludur.")]
        [Url(ErrorMessage = "Geçerli bir URL girin (https://...).")]
        [StringLength(500)]
        public string SocialMediaUrl { get; set; }

        [Display(Name = "İkon (Font Awesome sınıfı)")]
        [Required(ErrorMessage = "İkon zorunludur (ör. fab fa-github).")]
        [RegularExpression(@"^[a-z0-9\- ]{3,60}$", ErrorMessage = "Yalnızca küçük harf, rakam, tire ve boşluk kullanılabilir (ör. fab fa-linkedin).")]
        public string SocialMediaIcon { get; set; }

        [Display(Name = "Sitede göster")]
        public bool SocialMediaStatus { get; set; } = true;

        [Display(Name = "Sıra")]
        [Range(0, 9999)]
        public int DisplayOrder { get; set; }
    }
}
