using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ClubsAPI.Models
{
    public class DigitalFormCampaignView
    {
        public int id { get; set; }
        public string campaign_code { get; set; }
        public string campaign_name_tc { get; set; }
        public string campaign_name_en { get; set; }
        public string kv_desktop_tc { get; set; }
        public string kv_desktop_en { get; set; }
        public string kv_mobile_tc { get; set; }
        public string kv_mobile_en { get; set; }
        public string html_tc { get; set; }
        public string html_en { get; set; }
        public string url_referral { get; set; }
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
        public short display_consent { get; set; }
        public string consent_tc { get; set; }
        public string consent_en { get; set; }
        public short display_newsletter { get; set; }
        public string newsletter_tc { get; set; }
        public string newsletter_en { get; set; }
        public string thankyou_tc { get; set; }
        public string thankyou_en { get; set; }
        public DateTime? close_date { get; set; }
        public short check_type { get; set; }
        public short display_imei { get; set; }
        public short check_imei { get; set; }
        public short imei_mandatory { get; set; }
        public short display_file { get; set; }
        public short file_mandatory { get; set; }
        public short display_interest { get; set; }
        public short interest_mandatory { get; set; }
        public short display_telecom { get; set; }
        public short telecom_mandatory { get; set; }
        public short display_join_clubs { get; set; }
        public string file_label_tc { get; set; }
        public string file_label_en { get; set; }
        public short display_cta { get; set; }
        public string cta_label_tc { get; set; }
        public string cta_label_en { get; set; }
        public string cta_url_tc { get; set; }
        public string cta_url_en { get; set; }

        public List<DigitalFormQuestion> lst_question { get; set; }
    }


    public class DigitalFormQuestion
    { 
        public string id { get; set; }
        public string input_type { get; set; }
        public string label_tc { get; set; }
        public string label_en { get; set; }
        public short mandatory { get; set; }
        public DateTime? start_date { get; set; }
        public DateTime? end_date { get; set; }
        public short? max_option { get; set; }
        public int? maxlength { get; set; }
        public string error_msg_tc { get; set; }
        public string error_msg_en { get; set; }      
        public List<DigitalFormQuestionOption> lst_option { get; set; }
    }


    public class DigitalFormQuestionOption
    {
        public string text_en { get; set; }
        public string text_tc { get; set; }
        public string value { get; set; }
    }
}