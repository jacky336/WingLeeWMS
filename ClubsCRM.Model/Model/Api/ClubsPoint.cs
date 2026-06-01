using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.Api
{
    public class job_ClubsPointExpiryReminder
    {
        public string sua_id { get; set; }
        public int point { get; set; }
        public string first_name { get; set; }
        public string email { get; set; }
        public int expiry_point { get; set; }
        public string default_language { get; set; }
        public DateTime record_datetime { get; set; }
        public int redeem_point { get; set; }
    }
}
