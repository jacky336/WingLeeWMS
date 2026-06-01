using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.Report
{
    [Serializable]
    public class rpt_DigitalForm_Dashboard
    {
        public OtpIn opt_in { get; set; }
        public JoinMember join_member { get; set; }
        public CountryCode conutry_code { get; set; }
        public Telecom telecom { get; set; }
        public InterestProduct interest_product { get; set; }
    }


    public class OtpIn
    {
        public int opt_out { get; set; }
        public int opt_in { get; set; }
    }

    public class JoinMember
    {
        public int join_member { get; set; }
        public int guest { get; set; }
    }

    public class CountryCode
    {
        public int china { get; set; }
        public int hk { get; set; }
        public int macau { get; set; }
    }

    public class Telecom
    {
        public int threehk { get; set; }
        public int cmhk { get; set; }
        public int chinaunicom { get; set; }
        public int csl { get; set; }
        public int hkt { get; set; }
        public int smartone { get; set; }
        public int summobile { get; set; }
        public int ctm { get; set; }
    }

    public class InterestProduct
    {
        public int fold { get; set; }
        public int flip { get; set; }
        public int barphone { get; set; }
        public int smartwatch { get; set; }
        public int earbuds { get; set; }
        public int tablet { get; set; }
        public int laptop { get; set; }
        public int ring { get; set; }
        public int tv { get; set; }
        public int appliance { get; set; }
    }
}
