using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.Table
{
    [Table("Location")]
    public class WarehouseLocation
    {
        [Key]
        public int id { get; set; }

        [Required(ErrorMessage = "Please enter location")]
        public string Location { get; set; }
        public string Remarks { get; set; }
        public int wh_id { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
        public int isDeleted { get; set; }
    }
}
