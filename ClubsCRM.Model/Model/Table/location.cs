using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.Table
{
    [Table("location")]
    public class location
    {
        [Key]
        public int id { get; set; }
        public string img_1 { get; set; }
        public string type { get; set; }
        [Required(ErrorMessage = "Please enter title tc")]
        public string title_tc { get; set; }

        [Required(ErrorMessage = "Please enter title en")]
        public string title_eng { get; set; }
        [Required(ErrorMessage = "Please enter address tc")]
        public string address_tc { get; set; }

        [Required(ErrorMessage = "Please enter address eng")]
        public string address_eng { get; set; }
        public string phone { get; set; }
        public string email { get; set; }
        public string remark { get; set; }
        public int lastModifiedBy { get; set; }
        public DateTime? lastModifiedTime { get; set; }
        public short status { get; set; }
        public string google_link_tc { get; set; }
        public string google_link_eng { get; set; }
        public int is_deleted { get; set; }
        public int? deleted_by { get; set; }
        public DateTime? deleted_datetime { get; set; }
    }
}
