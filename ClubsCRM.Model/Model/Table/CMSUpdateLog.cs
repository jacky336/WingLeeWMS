using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace ClubsCRM.Model.Model.Table
{
    [Table("CMSUpdateLog")]
    public class CMSUpdateLog
    {
        [Key]
        public int id { get; set; }
        public string username { get; set; }
        public string operation { get; set; }
        public string pid { get; set; }
        public DateTime createTime { get; set; }
        public string ip_address { get; set; }
        public string type { get; set; }
    }
}
