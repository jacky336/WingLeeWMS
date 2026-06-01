using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.Table
{
    [Table("RejectReason")]
    public class RejectReason
    {
        [Key]
        public int id { get; set; }

        [Required(ErrorMessage = "Please enter name")]
        public string name { get; set; }

        [Required(ErrorMessage = "Please enter reason tc")]
        public string reason_tc { get; set; }

        [Required(ErrorMessage = "Please enter reason en")]
        public string reason_en { get; set; }
        public short status { get; set; }
        public int created_by { get; set; }
        public DateTime created_datetime { get; set; }
        public int? updated_by { get; set; }
        public DateTime? updated_datetime { get; set; }
        public byte is_deleted { get; set; }
        public int? deleted_by { get; set; }
        public DateTime? deleted_datetime { get; set; }
    }
}
