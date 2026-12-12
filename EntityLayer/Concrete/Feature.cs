using System.ComponentModel.DataAnnotations;

namespace EntityLayer.Concrete
{
    /// <summary>Ana sayfadaki karşılama (hero) alanı (tek kayıt).</summary>
    public class Feature
    {
        [Key]
        public int FeatureID { get; set; }

        [Display(Name = "Büyük başlık")]
        [Required(ErrorMessage = "Başlık zorunludur.")]
        [StringLength(150)]
        public string FeatureHeader { get; set; }

        [Display(Name = "Ad Soyad")]
        [Required(ErrorMessage = "Ad Soyad zorunludur.")]
        [StringLength(100)]
        public string FeatureName { get; set; }

        [Display(Name = "Alt başlık / unvan")]
        [StringLength(300)]
        public string FeatureTitle { get; set; }

        [Display(Name = "Karşılama görseli")]
        [StringLength(500)]
        public string FeatureImageUrl { get; set; }
    }
}
