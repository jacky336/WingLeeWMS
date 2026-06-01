using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;
using WebApplication.Attributes;


namespace ClubsCRM.Model.Model.Table
{
    [Table("CRMWorkShop")]
    public class CRMWorkshop
    {
        [Key]
        public int id { get; set; }

        [Required]
        public string title_tc { get; set; }

        [Required]
        public string title_eng { get; set; }
        public string html_tc { get; set; }
        public string html_eng { get; set; }
        public string tutor_name { get; set; }
        public string remark { get; set; }
        public short status { get; set; }
        public int sort_order { get; set; }
        public int lastModifiedBy { get; set; }
        public DateTime lastModifiedTime { get; set; }
        public string img_1 { get; set; }
        public string img_2 { get; set; }
        public string img_3 { get; set; }
        public string img_4 { get; set; }     
        public string campaign_code { get; set; }
        public short waiting_list { get; set; }
        public string publish_type { get; set; }
        public DateTime? close_datetime { get; set; }
        public int is_deleted { get; set; }
        public short is_landing { get; set; }
        public string thumbnail_tc { get; set; }
        public string thumbnail_en { get; set; }
        public string theme { get; set; }
        public string product { get; set; }
        public string desc_hk { get; set; }
        public string desc_hk_en { get; set; }
        public string keywords_tc { get; set; }
        public string keywords_en { get; set; }
    }



    [Table("CRMWorkShopDetail")]
    public class CRMWorkshopDetail
    {
        [Key]
        public int id { get; set; }
        public int workshop_id { get; set; }

        [Required]
        public DateTime date { get; set; }

        [Required]
        [RegularExpression(@"^(?:[01]\d|2[0-3]):[0-5]\d\s-\s(?:[01]\d|2[0-3]):[0-5]\d$", ErrorMessage = "Invalid time range format")]
        public string timeslot { get; set; }
        public int quota { get; set; }
        public int seat_remain { get; set; }
        public int lastModifiedBy { get; set; }
        public DateTime lastModifiedTime { get; set; }
        public short status { get; set; }
        public int location_id { get; set; }
        public int is_deleted { get; set; }
        public string workshop_code { get; set; }
        public int sort_order { get; set; }

    }


    [Table("CRMWorkShopEnrollment")]
    public class CRMWorkshopEnrollment
    {
        [Key]
        public int id { get; set; }
        public int workshop_detail_id { get; set; }
        public short attend_status { get; set; }
        public DateTime workshop_date { get; set; }
        public DateTime enroll_timestamp { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Lang { get; set; }
        public int Newsletter { get; set; }
        public string sua_id { get; set; }
        public int change_count { get; set; }
        public string qr_code { get; set; }
        public DateTime? attend_datetime { get; set; }
        public int send_reminder { get; set; }
        public string remarks { get; set; }

    }

    [Table("RSVP_Exclusive_Email")]
    public class RSVP_Exclusive_Email
    {
        [Key]
        public int id { get; set; }
        public string email { get; set; }
        public string remarks { get; set; }
    }


    [Table("MysteryGiftGame2024_IMEI_LIST")]
    public class MysteryGiftGame2024_IMEI_LIST
    {
        [Key]
        public int id { get; set; }
        public string imei { get; set; }
        public int status { get; set; }
    }



    [Table("RSVP_TimeSlot_Log")]
    public class RSVP_TimeSlot_Log
    {
        [Key]
        public int id { get; set; }
        public int enrollment_id { get; set; }
        public int org_course_id { get; set; }
        public int new_course_id { get; set; }
        public int updated_by { get; set; }
        public DateTime updated_datetime { get; set; }
    }


    public class CRMWorkshopListViewModel
    {
        public string title { get; set;}
        public string campaign_code { get; set; }
        public string status { get; set; }
        public string publish_type { get; set; }
        public List<SelectListItem> lstStatus { get; set; }
        public List<SelectListItem> lstPublishType { get; set; }
        public List<CRMWorkshopViewModel> lstWorkshop { get; set; }
    }

    public class CRMWorkshopViewModel
    {
        public int id { get; set; }
        public string title { get; set; }
        public string campaign_code { get; set; }
        public int status { get; set; }
        public string publish_type { get; set; }
        public string waiting_list { get; set; }
        public int pre_id { get; set; }
        public int next_id { get; set; }

    }


    public class CRMWorkshopDetailListViewModel
    {
        public string title { get; set; }
        public string campaign_code { get; set; }
        public string status { get; set; }
        public string publish_type { get; set; }
        public int? selectedLocation_id { get; set; }
        public List<SelectListItem> lstStatus { get; set; }
        public List<location> lstLocation { get; set; }
        public List<CRMWorkshopDetailViewModel> selectedLstWorkshopDetail { get; set; }
        public List<CRMWorkshopDetailViewModel> lstWorkshopDetail { get; set; }
    }


    public class CRMWorkshopDetailViewModel
    {
        public int id { get; set; }
        public int workshop_id { get; set; }
        public string title { get; set; }
        public string timeslot { get; set; }
        public int quota { get; set; }
        public string location { get; set; }
        public int seat_remain { get; set; }
        public int waiting_list { get; set; }
        public string date { get; set; }
        public short status { get; set; }
        public int pre_id { get; set; }
        public int next_id { get; set; }
        public int location_id { get; set; }
        public List<SelectListItem> lstLocation { get; set; }

    }

    public class CRMWorkshopEnrollmentListViewModel
    {
        public string title { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public List<CRMWorkshopViewModel> lstWorkshop { get; set; }
        public List<CRMWorkshopEnrollmentViewModel> lstEnrollment { get; set; }
    }


    public class CRMWorkshopEnrollmentViewModel
    {
        [Key]
        public int id { get; set; }
        public int workshop_detail_id { get; set; }
        public string campaign_code { get; set; }
        public string title_tc { get; set; }
        public string title_en { get; set; }
        public string location_tc { get; set; }
        public string location_en { get; set; }
        public short attend_status { get; set; }
        public string timeslot { get; set; }
        public string date { get; set; }
        public DateTime enroll_timestamp { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Lang { get; set; }
        public int Newsletter { get; set; }
        public string sua_id { get; set; }
        public int change_count { get; set; }
        public string qr_code { get; set; }
        public DateTime? attend_datetime { get; set; }
        public string remarks { get; set; }
        public string remarks2 { get; set; }
        public string google_link_tc { get; set; }
        public string google_link_eng { get; set; }
        public int workshop_id { get; set; }
        public string course_title_tc { get; set; }
        public string course_title_en { get; set; }
        public int location_id { get; set; }
        public int is_editable { get; set; }
        public int is_cancel { get; set; }
    }


    public class CRMWorkShopWithLocation
    {
        public int id { get; set; }
        public int workshop_id { get; set; }
        public DateTime date { get; set; }
        public string timeslot { get; set; }
        public int quota { get; set; }
        public int avalible { get; set; }
        public int seat_remain { get; set; }
        public short status { get; set; }
        public int location_id { get; set; }
        public string title_tc { get; set; }
        public string title_eng { get; set; }
        public string address_tc { get; set; }
        public string address_eng { get; set; }
        public string workshop_title_en { get; set; }
        public string workshop_title_tc { get; set; }
        public int quota_remain { get; set; }

    }

}
