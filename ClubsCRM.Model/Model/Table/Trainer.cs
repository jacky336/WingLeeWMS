using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.Table
{
    [Table("CPTHK_Trainer")]
    public class CPTHK_Trainer
    {
        [Key]
        public int id { get; set; }
        public string name_hk { get; set; }
        public string name_hk_en { get; set; }
        public string profile_img { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
        public int is_deleted { get; set; }

    }
}
