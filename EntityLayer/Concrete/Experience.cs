using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace EntityLayer.Concrete
{
  public  class Experience
    {
        [Key]
        public int ExprerienceID { get; set; }
        public string ExprerienceName { get; set; }
        public string ExprerienceDate { get; set; }
        public string ExprerienceImageUrl { get; set; }
        public string ExprerienceDescription { get; set; }
    }
}
