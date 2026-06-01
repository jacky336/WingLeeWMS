using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ClubsAPI.Models
{
    public class MemberModel
    {
        public string sua_id { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public string bday_month_hk { get; set; }
        public string bday_month_hk_en { get; set; }
        public int pont_balance { get; set; }
        public int member_type { get; set; }
        public string gender { get; set; }
        public string my_favour { get; set; }
        public int is_editable { get; set; }
        public int reward_point { get; set; }
        public string lang { get; set; }
        public string country_code { get; set; }
        public string mobile { get; set; }
        public int popup_type { get; set; }
        public int reward_limit { get; set; }
    }
  

    public class EditMemberModel
    {
        public string phone { get; set; }
        public string lang { get; set; }
        public string my_favour { get; set; }
        public string sign { get; set; }
        public string access_token { get; set; }
    }


    public class ResetPasswordModel
    {
        public string reset_code { get; set; }
        public string sua_id { get; set; }
        public string password { get; set; }
    }

    public class MemberZoneRequest
    {
        public string access_token { get; set; }
        public string sign { get; set; }
    }

}