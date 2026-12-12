using System.ComponentModel.DataAnnotations;

namespace EntityLayer.Concrete
{
    /// <summary>İletişim bölümü bilgileri (tek kayıt).</summary>
    public class Contact
    {
        [Key]
        public int ContactID { get; set; }

        [Display(Name = "Başlık")]
        [Required(ErrorMessage = "Başlık zorunludur.")]
        [StringLength(150)]
        public string ContactTitle { get; set; }

        [Display(Name = "Açıklama")]
        [StringLength(1000)]
        public string ContactDescription { get; set; }

        [Display(Name = "E-posta")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        [StringLength(150)]
        public string ContactMail { get; set; }

        [Display(Name = "Telefon")]
        [StringLength(30)]
        public string ContactPhone { get; set; }

        [Display(Name = "Konum")]
        [StringLength(250)]
        public string ContactLocation { get; set; }
    }
}
