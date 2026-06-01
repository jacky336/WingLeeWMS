using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.Table
{
    [Table("Channel")]
    public class Channel
    {
        [Key]
        public int id { get; set; }

        [Required(ErrorMessage = "Title (TC) is required")]
        public string title_tc { get; set; }

        [Required(ErrorMessage = "Title (EN) is required")]
        public string title_eng { get; set; }
        public string channel_type { get; set; }
        public string description_tc { get; set; }
        public string description_eng { get; set; }
        public short? status { get; set; }
        public int sort_order { get; set; }
        public int? lastModifiedBy { get; set; }
        public DateTime? lastModifiedTime { get; set; }
        public string district { get; set; }

    }
}
