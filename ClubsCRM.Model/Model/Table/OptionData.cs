using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.Table
{
    [Table("OptionData")]
    [Serializable]
    public class OptionData
    {
        [Key]
        public int id { get; set; }
        public string option_key { get; set; }
        public string option_text_tc { get; set; }
        public string option_text_eng { get; set; }
        public string display_area_key { get; set; }
        public int lastModifiedBy { get; set; }
        public DateTime lastModifiedTime { get; set; }
    }
}
