using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.Report
{
    [Serializable]
    public class rpt_CRMWorkshop_fullfillment
    {
        public int id { get; set; }
        public string date { get; set; }
        public string timeslot { get; set; }
        public string title_tc { get; set; }
        public int registed { get; set; }
        public int attended { get; set; }
        public int walk_in { get; set; }
        public int cancelled { get; set; }
        public int waiting_list { get; set; }
        public int quota { get; set; }
        public int location_id { get; set; }
    }
}
