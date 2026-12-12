using System.ComponentModel.DataAnnotations;

namespace EntityLayer.Concrete
{
    /// <summary>"Hakkımda" bölümü ve kişisel bilgiler (tek kayıt).</summary>
    public class About
    {
        [Key]
        public int AboutID { get; set; }

        [Display(Name = "Başlık")]
        [Required(ErrorMessage = "Başlık zorunludur.")]
        [StringLength(150, ErrorMessage = "Başlık en fazla {1} karakter olabilir.")]
        public string AboutTitle { get; set; }

        [Display(Name = "Açıklama")]
        [Required(ErrorMessage = "Açıklama zorunludur.")]
        [StringLength(4000, ErrorMessage = "Açıklama en fazla {1} karakter olabilir.")]
        public string AboutDescription { get; set; }

        [Display(Name = "Yaş / Doğum yılı")]
        [StringLength(50)]
        public string AboutAge { get; set; }

        [Display(Name = "E-posta")]
        [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi girin.")]
        [StringLength(150)]
        public string AboutMail { get; set; }

        [Display(Name = "Telefon")]
        [StringLength(30)]
        public string AboutPhone { get; set; }

        [Display(Name = "Adres / Konum")]
        [StringLength(250)]
        public string AboutAddress { get; set; }

        [Display(Name = "Profil fotoğrafı")]
        [StringLength(500)]
        public string AboutImageUrl { get; set; }
    }
}
