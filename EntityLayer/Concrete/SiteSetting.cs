using System.ComponentModel.DataAnnotations;

namespace EntityLayer.Concrete
{
    /// <summary>Genel site, SEO ve CV ayarları (tek kayıt).</summary>
    public class SiteSetting
    {
        [Key]
        public int SiteSettingID { get; set; }

        [Display(Name = "Site başlığı (Meta Title)")]
        [Required(ErrorMessage = "Site başlığı zorunludur.")]
        [StringLength(70, ErrorMessage = "Arama motorları için en fazla {1} karakter önerilir.")]
        public string SiteTitle { get; set; }

        [Display(Name = "Meta açıklama")]
        [StringLength(170, ErrorMessage = "Arama motorları için en fazla {1} karakter önerilir.")]
        public string MetaDescription { get; set; }

        [Display(Name = "Anahtar kelimeler")]
        [StringLength(250)]
        public string MetaKeywords { get; set; }

        /// <summary>
        /// Sitenin yayındaki adresi (ör. https://www.alanadiniz.com). Boş bırakılırsa
        /// canonical, sitemap ve Open Graph adresleri isteğin geldiği adresten üretilir.
        /// </summary>
        [Display(Name = "Site adresi (canonical URL)")]
        [Url(ErrorMessage = "Geçerli bir URL girin (https://...).")]
        [StringLength(200)]
        public string SiteUrl { get; set; }

        [Display(Name = "Paylaşım görseli (Open Graph)")]
        [StringLength(500)]
        public string OgImageUrl { get; set; }

        [Display(Name = "Meslek / unvan (yapısal veri)")]
        [StringLength(150)]
        public string JobTitle { get; set; }

        [Display(Name = "Footer metni")]
        [StringLength(250)]
        public string FooterText { get; set; }

        [Display(Name = "Hizmetler giriş metni")]
        [StringLength(500)]
        public string ServicesIntro { get; set; }

        [Display(Name = "Yetenekler giriş metni")]
        [StringLength(500)]
        public string SkillsIntro { get; set; }

        [Display(Name = "Google Search Console doğrulama kodu")]
        [StringLength(100)]
        [RegularExpression(@"^[A-Za-z0-9_\-]*$", ErrorMessage = "Yalnızca doğrulama kodunu girin (content=\"...\" içindeki değer).")]
        public string GoogleSiteVerification { get; set; }

        [StringLength(500)]
        public string CvFileUrl { get; set; }

        [Display(Name = "CV indirme dosya adı")]
        [StringLength(100)]
        [RegularExpression(@"^[A-Za-z0-9_\-\.]*$", ErrorMessage = "Yalnızca harf, rakam, tire, alt çizgi ve nokta kullanılabilir.")]
        public string CvDownloadName { get; set; }

        public DateTime? CvUpdatedAt { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
