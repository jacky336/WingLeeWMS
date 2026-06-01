using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.Table
{

    public class Testing_SendList
    {
        public int id { get; set; }
        [Required]
        public string name { get; set; }
        [Required]
        public string contact { get; set; }
        [Required]
        public int type { get; set; }
    }
}
