using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace EntityLayer.Concrete
{
   public class Contact
    {
        [Key]
        public int ContactID { get; set; }
        public string ContactTitle { get; set; }
        public string ContactDescription { get; set; }
        public string ContactMail { get; set; }
        public string ContactPhone { get; set; }
    }
}
