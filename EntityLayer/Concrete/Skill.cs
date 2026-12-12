using System.ComponentModel.DataAnnotations;

namespace EntityLayer.Concrete
{
    /// <summary>Teknik yetkinlik veya yetenek.</summary>
    public class Skill
    {
        [Key]
        public int SkillID { get; set; }

        [Display(Name = "Yetenek")]
        [Required(ErrorMessage = "Yetenek adı zorunludur.")]
        [StringLength(100)]
        public string SkillTitle { get; set; }

        [Display(Name = "Seviye (%)")]
        [Range(0, 100, ErrorMessage = "Seviye 0 ile 100 arasında olmalıdır.")]
        public int SkillValue { get; set; }

        [Display(Name = "Kategori")]
        [StringLength(100)]
        public string SkillCategory { get; set; }

        [Display(Name = "Sıra")]
        [Range(0, 9999)]
        public int DisplayOrder { get; set; }
    }
}
