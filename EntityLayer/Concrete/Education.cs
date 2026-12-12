using System.ComponentModel.DataAnnotations;

namespace EntityLayer.Concrete
{
    /// <summary>Eğitim bilgisi.</summary>
    public class Education
    {
        [Key]
        public int EducationID { get; set; }

        [Display(Name = "Okul")]
        [Required(ErrorMessage = "Okul adı zorunludur.")]
        [StringLength(200)]
        public string School { get; set; }

        [Display(Name = "Derece / Program")]
        [Required(ErrorMessage = "Derece / program zorunludur.")]
        [StringLength(200)]
        public string Degree { get; set; }

        [Display(Name = "Tarih aralığı")]
        [Required(ErrorMessage = "Tarih aralığı zorunludur (ör. 2019 - 2023).")]
        [StringLength(100)]
        public string Period { get; set; }

        [Display(Name = "Açıklama")]
        [StringLength(2000)]
        public string Description { get; set; }

        [Display(Name = "Sıra")]
        [Range(0, 9999)]
        public int DisplayOrder { get; set; }
    }
}
