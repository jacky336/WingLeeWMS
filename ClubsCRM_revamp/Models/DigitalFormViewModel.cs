using ClubsCRM.Model.Model.Table;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace WebApplication.Models
{
    public class DigitalFormViewModel
    {
        public string campaign_code { get; set; }
        public string title { get; set; }
        public string status { get; set; }
        public List<DigitalFormCampaign> lstCampaign { get; set; }
    }

    public class DigitalFormModel
    {
        [Key]
        public int id { get; set; }
        [Required]
        public string campaign_code { get; set; }
        [Required]
        public string campaign_name_tc { get; set; }
        [Required]
        public string campaign_name_en { get; set; }
        public HttpPostedFileBase kv_desktop_tc { get; set; }
        public string kv_desktop_tc_src { get; set; }
        public HttpPostedFileBase kv_desktop_en { get; set; }
        public string kv_desktop_en_src { get; set; }
        public HttpPostedFileBase kv_mobile_tc { get; set; }
        public string kv_mobile_tc_src { get; set; }
        public HttpPostedFileBase kv_mobile_en { get; set; }
        public HttpPostedFileBase model_list { get; set; }
        public string kv_mobile_en_src { get; set; }
        public string html_tc { get; set; }
        public string html_en    { get; set; }
        [Required]
        public string thankyou_tc { get; set; }
        [Required]
        public string thankyou_en { get; set; }
        public short display_consent { get; set; }
        public string consent_tc { get; set; }
        public string consent_en { get; set; }
        public short display_newsletter { get; set; }
        public string newsletter_tc { get; set; }
        public string newsletter_en { get; set; }
        public string close_date { get; set; }
        public short check_type { get; set; }
        public short display_imei { get; set; }
        public short check_imei { get; set; }
        public string non_referral_redirect_tc { get; set; }
        public string non_referral_redirect_en { get; set; }
        public short display_firstname { get; set; }
        public short firstname_mandatory { get; set; }
        public short display_lastname { get; set; }
        public short lastname_mandatory { get; set; }
        public short display_email { get; set; }
        public short email_mandatory { get; set; }
        public short display_phone { get; set; }
        public short phone_mandatory { get; set; }
        public string url_referral { get; set; }
        public short imei_mandatory { get; set; }
        public short display_file { get; set; }
        public string file_label_tc { get; set; }
        public string file_label_en { get; set; }
        public short file_mandatory { get; set; }
        public short display_interest { get; set; }
        public short interest_mandatory { get; set; }
        public short display_telecom { get; set; }
        public short telecom_mandatory { get; set; }
        public short display_cta { get; set; }
        public short cta_type { get; set; }
        public string cta_label_tc { get; set; }
        public string cta_label_en { get; set; }
        public string cta_url_tc { get; set; }
        public string cta_url_en { get; set; }
        public short display_join_clubs { get; set; }
        public short status { get; set; }
        public List<DigitalFormCampaignQuestionModel> lst_question { get; set; }
    }
    public class DigitalFormCampaignQuestionModel
    {
        [Key]
        public int id { get; set; }
        public int campaing_id { get; set; }
        public string input_type { get; set; }
        public string label_tc { get; set; }
        public string label_en { get; set; }
        public string option_tc { get; set; }
        public string option_en { get; set; }
        public short mandatory { get; set; }
        public DateTime? start_date { get; set; }
        public DateTime? end_date { get; set; }
        public short? max_option { get; set; }
        public int? maxlength { get; set; }  
        public int display_order { get; set; }
        public short status { get; set; }
        public short is_deleted { get; set; }
        public int pre_id { get; set; }
        public int next_id { get; set; }
    }

    public class DigitalFormCustomerViewModel
    {
        public string campaign_code { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public List<DigitalFormCampaignCustomer> lst_customer { get; set; }
    }


    public class DigitalFormCustomerDetailViewModel
    {
        public DigitalFormCampaignCustomer customer { get; set; }
        public List<DigitalFormQuestionAndAnswer> lst_answer { get; set; }
    }


    public class DigitalFormDashboardViewModel
    {
        public int? campaign_id { get; set; }
        public string start_date { get; set; }
        public string end_date { get; set; }
        public List<System.Web.Mvc.SelectListItem> ddlCampaign { get; set; }
    }

}