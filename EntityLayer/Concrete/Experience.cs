using System.ComponentModel.DataAnnotations;

namespace EntityLayer.Concrete
{
    /// <summary>İş deneyimi.</summary>
    public class Experience
    {
        [Key]
        public int ExperienceID { get; set; }

        [Display(Name = "Pozisyon")]
        [Required(ErrorMessage = "Pozisyon zorunludur.")]
        [StringLength(150)]
        public string ExperienceTitle { get; set; }

        [Display(Name = "Şirket")]
        [Required(ErrorMessage = "Şirket adı zorunludur.")]
        [StringLength(150)]
        public string ExperienceCompany { get; set; }

        [Display(Name = "Tarih aralığı")]
        [Required(ErrorMessage = "Tarih aralığı zorunludur (ör. 2022 - Present).")]
        [StringLength(100)]
        public string ExperienceDate { get; set; }

        [Display(Name = "Açıklama")]
        [StringLength(2000)]
        public string ExperienceDescription { get; set; }

        [Display(Name = "Logo / ikon")]
        [StringLength(500)]
        public string ExperienceImageUrl { get; set; }

        [Display(Name = "Sıra")]
        [Range(0, 9999, ErrorMessage = "Sıra 0 ile 9999 arasında olmalıdır.")]
        public int DisplayOrder { get; set; }
    }
}
