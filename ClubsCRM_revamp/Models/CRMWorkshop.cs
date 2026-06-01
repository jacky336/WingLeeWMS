using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebApplication.Models
{
    public class CRMWorkshopModel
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
        public string desktop_en_src { get; set; }
        public string mobile_en_src { get; set; }
        public string desktop_tc_src { get; set; }
        public string mobile_tc_src { get; set; }
        public string thumbnail_tc_src { get; set; }
        public string thumbnail_en_src { get; set; }
        public HttpPostedFileBase desktop_en_img { get; set; }
        public HttpPostedFileBase mobile_en_img { get; set; }
        public HttpPostedFileBase desktop_tc_img { get; set; }
        public HttpPostedFileBase mobile_tc_img { get; set; }
        public HttpPostedFileBase thumbnail_tc_img { get; set; }
        public HttpPostedFileBase thumbnail_en_img { get; set; }
        public string campaign_code { get; set; }
        public short waiting_list { get; set; }
        public string publish_type { get; set; }
        public DateTime? close_datetime { get; set; }
        public int is_deleted { get; set; }
        public bool is_landing { get; set; }
        public List<string> selected_workshop_theme { get; set; }
        public List<System.Web.Mvc.SelectListItem> workshop_theme_items { get; set; }
        public List<string> selected_workshop_product { get; set; }
        public List<System.Web.Mvc.SelectListItem> workshop_product_items { get; set; }
        public string desc_hk { get; set; }
        public string desc_hk_en { get; set; }
        public string keywords_en { get; set; }
        public string keywords_tc { get; set; }

    }


    public class CRMWorkshopDashboardViewModel
    {

        public int? workshop_id { get; set; }
        public string worksop_date { get; set; }
        public int workshop_location { get; set; }
        public List<System.Web.Mvc.SelectListItem> ddlWorkshop { get; set; }
    }

    public class CRMWorkshopImportViewModel
    {

        public int? workshop_id { get; set; }
        //public string worksop_date { get; set; }
        //public int workshop_location { get; set; }
        public List<System.Web.Mvc.SelectListItem> ddlWorkshop { get; set; }
    }


    public class CRMWorkShopConfirmationMessage
    {
        public string title_en { get; set; }
        public string title_tc { get; set; }
        public string location_en { get; set; }
        public string location_tc { get; set; }
        public string date { get; set; }
        public string timeslot { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public string lang { get; set; }
        public int attend_type { get; set; }
        public int workshop_detail_id { get; set; }
        public string qr_code { get; set; }
        public string course_title_tc { get; set; }
        public string course_title_en { get; set; }
        public string google_url { get; set; }
    }
}