using System.ComponentModel.DataAnnotations;

namespace EntityLayer.Concrete
{
    /// <summary>Sertifika.</summary>
    public class Certificate
    {
        [Key]
        public int CertificateID { get; set; }

        [Display(Name = "Sertifika adı")]
        [Required(ErrorMessage = "Sertifika adı zorunludur.")]
        [StringLength(200)]
        public string Name { get; set; }

        [Display(Name = "Veren kurum")]
        [Required(ErrorMessage = "Veren kurum zorunludur.")]
        [StringLength(200)]
        public string Issuer { get; set; }

        [Display(Name = "Tarih")]
        [StringLength(50)]
        public string IssueDate { get; set; }

        [Display(Name = "Doğrulama linki")]
        [Url(ErrorMessage = "Geçerli bir URL girin (https://...).")]
        [StringLength(500)]
        public string CredentialUrl { get; set; }

        [Display(Name = "Görsel")]
        [StringLength(500)]
        public string ImageUrl { get; set; }

        [Display(Name = "Sıra")]
        [Range(0, 9999)]
        public int DisplayOrder { get; set; }
    }
}
