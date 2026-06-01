using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WebApplication.Models
{
    public class DoublePointReportModel
    {
        public int redeem_id { get; set; }
        public string sua_id { get; set; }
        public int double_point_id { get; set; }
        public int total_point_used { get; set; }
        public int double_point_used { get; set; }
        public DateTime redeem_date { get; set; }
    }
}