using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ClubsAPI.Models
{
    public class LandingEventModel
    {
        public string thumbnail_hk { get; set; }
        public string thumbnail_hk_en { get; set; }
        public int id { get; set; }
        public string type { get; set; }
        public string html_hk { get; set; }
        public string html_hk_en { get; set; }
        public string title_hk { get; set; }
        public string title_hk_en { get; set; }
        public string product { get; set; }
        public string theme { get; set; }
        public int total_enrollment { get; set; }
        public string campaign_code { get; set; }
        public string location_id { get; set; }
        public string start_date { get; set; }
        public string end_date { get; set; }
        public string desc_hk { get; set; }
        public string desc_hk_en { get; set; }
    }


    public class rep_WorkshopListModel
    {
        public int id { get; set; }
        public string title_hk { get; set; }
        public string title_hk_en { get; set; }
        public string target { get; set; }
        public string html_hk { get; set; }
        public string html_hk_en { get; set; }
        public string tutor_name { get; set; }
        public string remark { get; set; }
        public int status { get; set; }
        public int sort_order { get; set; }
        public string desktop_tc_img { get; set; }
        public string desktop_en_img { get; set; }
        public string mobile_tc_img { get; set; }
        public string mobile_en_img { get; set; }
        public List<WorkShopLocation> workshop_location { get; set; }
        public int is_closed { get; set; }

    }


    public class req_WorkShopEnrollment
    {
        public int id { get; set; }
        public int workshop_detail_id { get; set; }
        public string workshop_code { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string workshop_date { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public string lang { get; set; }
        public int newsletter { get; set; }
        public string token { get; set; }
        public string action { get; set; }
        public string sign { get; set; }
        public string access_token { get; set; }
    }


    public class WorkShopeDate
    {
        public string date { get; set; }
        public List<TimeSlot> workshop_time { get; set; }
    }

    public class WorkShopLocation
    {
        public string address_hk { get; set; }
        public string address_hk_en { get; set; }
        public List<WorkShopeDate> workshop_date { get; set; }
    }

    public class TimeSlot
    {
        public int workshop_detail_id { get; set; }
        public string time_slot_hk { get; set; }
        public string time_slot_hk_en { get; set; }
        public int quota { get; set; }
    }
    public class ConfirmationMessage
    {
        public string title_en { get; set; }
        public string title_tc { get; set; }
        public string location_en { get; set; }
        public string location_tc { get; set; }
        public DateTime date { get; set; }
        public string timeslot { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public string lang { get; set; }
        public int attend_type { get; set; }
        public int workshop_detail_id { get; set; }
        public string qr_code { get; set; }
        public string google_url { get; set; }
    }
}