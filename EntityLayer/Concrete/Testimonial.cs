using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace EntityLayer.Concrete
{
    public class Testimonial
    {
        [Key]
        public int TestimonialID { get; set; }
        public string TestimonialClientName { get; set; }
        public string TestimonialCompany { get; set; }
        public string TestimonialComment { get; set; }
        public string TestimonialImageUrl { get; set; }
        public string TestimonialTitle { get; set; }
    }
}
