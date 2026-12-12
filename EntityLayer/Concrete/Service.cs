using System.ComponentModel.DataAnnotations;

namespace EntityLayer.Concrete
{
    /// <summary>Sunulan hizmet / uzmanlık alanı.</summary>
    public class Service
    {
        [Key]
        public int ServiceID { get; set; }

        [Display(Name = "Başlık")]
        [Required(ErrorMessage = "Başlık zorunludur.")]
        [StringLength(150)]
        public string ServiceTitle { get; set; }

        [Display(Name = "Kısa açıklama")]
        [StringLength(500)]
        public string ServiceDescription { get; set; }

        [Display(Name = "İkon / görsel")]
        [StringLength(500)]
        public string ServiceImageUrl { get; set; }

        [Display(Name = "Sıra")]
        [Range(0, 9999)]
        public int DisplayOrder { get; set; }
    }
}
