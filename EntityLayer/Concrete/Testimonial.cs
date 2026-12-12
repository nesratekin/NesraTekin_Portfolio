using System.ComponentModel.DataAnnotations;

namespace EntityLayer.Concrete
{
    /// <summary>Referans / müşteri yorumu.</summary>
    public class Testimonial
    {
        [Key]
        public int TestimonialID { get; set; }

        [Display(Name = "Kişi adı")]
        [Required(ErrorMessage = "Kişi adı zorunludur.")]
        [StringLength(100)]
        public string TestimonialClientName { get; set; }

        [Display(Name = "Unvan")]
        [StringLength(150)]
        public string TestimonialTitle { get; set; }

        [Display(Name = "Şirket")]
        [StringLength(150)]
        public string TestimonialCompany { get; set; }

        [Display(Name = "Yorum")]
        [Required(ErrorMessage = "Yorum zorunludur.")]
        [StringLength(1500)]
        public string TestimonialComment { get; set; }

        [Display(Name = "Fotoğraf")]
        [StringLength(500)]
        public string TestimonialImageUrl { get; set; }

        [Display(Name = "Sıra")]
        [Range(0, 9999)]
        public int DisplayOrder { get; set; }
    }
}
