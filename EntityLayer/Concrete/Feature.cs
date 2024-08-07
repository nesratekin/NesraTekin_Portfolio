using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace EntityLayer.Concrete
{
    public class Feature
    {
        [Key]
        public int FeatureID { get; set; }
        public string FeatureHeader { get; set; }
        public string FeatureName { get; set; }
        public string FeatureTitle { get; set; }
    }
}
