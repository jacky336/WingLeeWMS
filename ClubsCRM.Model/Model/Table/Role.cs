using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.Table
{
    [Table("Role")]
    [Serializable]
    public class Role
    {
        public int id { get; set; }
        [Required]
        public string name { get; set; }
        public string remark { get; set; }
        public int lastModifiedBy { get; set; }
        public DateTime lastModifiedTime { get; set; }
        public int userlevel { get; set; }
        public short status { get; set; }
    }
}

