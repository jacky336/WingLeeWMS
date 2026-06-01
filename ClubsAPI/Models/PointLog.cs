using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ClubsAPI.Models
{
    public class PointLogModel
    {
        public int point_type { get; set; }
        public string point_date { get; set; }
        public string point { get; set; }
        public int intPoint { get; set; }
        public int group_id { get; set; }
        public string remarks { get; set; }
    }

    public class OldPointBalanceModel
    {
        public string expiry_date { get; set; }
        public string point { get; set; }
    }

    public class PointHistoryModel
    {
        public OldPointWallet old_point_wallet { get; set; }
        public NewPointWallet new_point_wallet { get; set; }
        public List<PointLogModel> point_history { get; set; }
        public int total_balance { get; set; }
    }

    public class OldPointWallet
    {
        public int balance { get; set; }
        public List<OldPointBalanceModel> point_expire { get; set; }
    }

    public class NewPointWallet
    {
        public string point_cycle_start { get; set; }
        public string point_cycle_end { get; set; }
        public int point_use_ceiling { get; set; }
        public int reward_convert_ceiling { get; set; }
        public int point_used { get; set; }
        public int reward_converted { get; set; }
        public int balance { get; set; }
    }

}