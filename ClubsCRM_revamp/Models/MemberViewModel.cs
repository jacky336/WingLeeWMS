using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using ClubsCRM.Model.Model.Table;

namespace WebApplication.Models
{

    public class MemberViewModel
    {
        public string email { get; set; }
        public string phone { get; set; }
        public string sua_id { get; set; }
        public string campaign_code { get; set; }
        public List<MemberDetailViewModel> lst_member { get; set; }
    }




    public class MemberDetailViewModel
    {
        public int id { get; set; }
        public string email { get; set; }
        public string gender { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string date_of_birth { get; set; }
        public string country { get; set; }
        public string promotion_message { get; set; }
        public DateTime? last_login_time { get; set; }
        public string member_code { get; set; }
        public Byte[] record_timestamp { get; set; }
        public DateTime? record_datetime { get; set; }
        public string inputPassword { get; set; }
        public string title { get; set; }
        public string newsLetter { get; set; }
        public string checkTerms { get; set; }
        public string phoneNumber { get; set; }
        public string postalCode { get; set; }
        public string city { get; set; }
        public string province { get; set; }
        public string address1 { get; set; }
        public string address2 { get; set; }
        public string affiliation { get; set; }
        public string sua_id { get; set; }
        public string password { get; set; }
        public short status { get; set; }
        public string remark { get; set; }
        public string email_code { get; set; }
        public string reset_password_code { get; set; }
        public string samsung_code { get; set; }
        public DateTime? password_timestamp { get; set; }
        public DateTime? try_login_date { get; set; }
        public short login_fail_counter { get; set; }
        public string active_account_code { get; set; }
        public DateTime? active_account_timestamp { get; set; }
        public string access_token { get; set; }
        public DateTime? token_expire_time { get; set; }
        public string clubs_email { get; set; }
        public string clubs_phone { get; set; }
        public string my_favour { get; set; }
        public int is_editable { get; set; }
        public string default_language { get; set; }
        public int member_type { get; set; }
        public string sa_access_token { get; set; }
        public short popup_count { get; set; }
        public DateTime? sa_link_datetime { get; set; }
        public string campaign_code { get; set; }       
        public int point_balance { get; set; }
        public List<ProductRegistration> lst_product_registation { get; set; }
        public List<RedeemRecordViewModel> lst_redeem_record { get; set; }
        public List<PointHistory> lst_point_history { get; set; }
        public List<ClubsPointCycle> lst_point_cycle {get;set;}
        public List<CRMWorkshopEnrollmentViewModel> lst_enrollment { get; set; }
    }
}