using System.ComponentModel.DataAnnotations;

namespace EntityLayer.Concrete
{
    /// <summary>Portfolyodaki proje.</summary>
    public class Portfolio
    {
        [Key]
        public int PortfolioID { get; set; }

        [Display(Name = "Proje adı")]
        [Required(ErrorMessage = "Proje adı zorunludur.")]
        [StringLength(150)]
        public string PortfolioName { get; set; }

        [Display(Name = "Teknolojiler / platform")]
        [StringLength(250)]
        public string PortfolioPlatform { get; set; }

        [Display(Name = "Açıklama")]
        [StringLength(4000)]
        public string PortfolioDescription { get; set; }

        [Display(Name = "Kapak görseli")]
        [StringLength(500)]
        public string PortfolioImageUrl { get; set; }

        [Display(Name = "Canlı proje linki")]
        [Url(ErrorMessage = "Geçerli bir URL girin (https://...).")]
        [StringLength(500)]
        public string PortfolioProjectUrl { get; set; }

        [Display(Name = "Kaynak kod linki (GitHub)")]
        [Url(ErrorMessage = "Geçerli bir URL girin (https://...).")]
        [StringLength(500)]
        public string PortfolioSourceUrl { get; set; }

        [Display(Name = "Sitede göster")]
        public bool PortfolioStatus { get; set; } = true;

        [Display(Name = "Sıra")]
        [Range(0, 9999)]
        public int DisplayOrder { get; set; }

        public List<PortfolioImage> Images { get; set; } = new();
    }
}
