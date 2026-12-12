using System.ComponentModel.DataAnnotations;

namespace EntityLayer.Concrete
{
    /// <summary>Projeye ait ek görsel (Portfolio 1 - N PortfolioImage).</summary>
    public class PortfolioImage
    {
        [Key]
        public int PortfolioImageID { get; set; }

        public int PortfolioID { get; set; }
        public Portfolio Portfolio { get; set; }

        [Required]
        [StringLength(500)]
        public string ImageUrl { get; set; }

        [Display(Name = "Açıklama")]
        [StringLength(250)]
        public string Caption { get; set; }

        [Range(0, 9999)]
        public int DisplayOrder { get; set; }
    }
}
