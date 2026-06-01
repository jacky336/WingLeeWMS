using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.Table
{
    [Table("DigitalFormCampaign")]
    public class DigitalFormCampaign
    {
        [Key]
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
        public string non_referral_redirect_tc { get; set; }
        public string non_referral_redirect_en { get; set; }
        public string url_referral { get; set; }
        public short display_firstname { get; set; }
        public short firstname_mandatory { get; set; }
        public short display_lastname { get; set; }
        public short lastname_mandatory { get; set; }
        public short display_email { get; set; }
        public short email_mandatory { get; set; }
        public short display_phone { get; set; }
        public short phone_mandatory { get; set; }
        public string thankyou_tc { get; set; }
        public string thankyou_en { get; set; }
        public short display_consent { get; set; }
        public string consent_tc { get; set; }
        public string consent_en { get; set; }
        public short display_newsletter { get; set; }
        public string newsletter_tc { get; set; }
        public string newsletter_en { get; set; }
        public DateTime? close_date { get; set; }
        public short check_type { get; set; }
        public short display_imei { get; set; }
        public short check_imei { get; set; }
        public short imei_mandatory { get; set; }
        public short display_file { get; set; }
        public short file_mandatory { get; set; }
        public short display_interest { get; set; }
        public short interest_mandatory { get; set; }
        public short telecom_mandatory { get; set; }
        public short display_telecom { get; set; }
        public short display_join_clubs { get; set; }
        public short display_cta { get; set; }
        public short cta_type { get; set; }
        public string cta_label_tc { get; set; }
        public string cta_label_en { get; set; }
        public string cta_url_tc { get; set; }
        public string cta_url_en { get; set; }
        public string file_label_tc { get; set;}
        public string file_label_en { get; set;}
        public short status { get; set; }
        public int created_by { get; set; }
        public DateTime created_datetime { get; set; }
        public int? updated_by { get; set; }
        public DateTime? updated_datetime { get; set; }
        public int? deleted_by { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public short is_deleted { get; set; }
    }


    [Table("DigitalFormCampaignQuestion")]
    public class DigitalFormCampaignQuestion
    {
        [Key]
        public int id { get; set; }
        public int campaign_id { get; set; }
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
        public string error_msg_tc { get; set; }
        public string error_msg_en { get; set; }
        public int display_order { get; set; }
        public short status { get; set; }
        public int created_by { get; set; }
        public DateTime created_datetime { get; set; }
        public int? updated_by { get; set; }
        public DateTime? updated_datetime { get; set; }
        public int? deleted_by { get; set; }
        public DateTime? deleted_datetime { get; set; }
        public short is_deleted { get; set; }
    }


    [Table("DigitalFormCustomer")]
    [Serializable]
    public class DigitalFormCustomer
    {
        [Key]
        public int id { get; set; }
        public int campaign_id { get; set; }
        public string email { get; set; }
        public string phone { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string imei { get; set; }
        public string images { get; set; }
        public string interest_product { get; set; }
        public string telecom { get; set; }
        public short newsletter { get; set; }
        public string lang { get; set; }
        public string sua_id { get; set; }
        public DateTime record_datetime { get; set; }      
    }




    public class DigitalFormCampaignCustomer : BaseFunction
    {
        private string _email;
        private string _phone;
        private string _first_name;
        private string _last_name;

        [Key]
        public int id { get; set; }
        public int campaign_id { get; set; }
        public string email
        {
            set
            {
                _email = value;
            }

            get
            {
                _email = Decrypt(_email);
                return _email;
            }
        }
        public string phone
        {
            set
            {
                _phone = value;
            }

            get
            {
                _phone = Decrypt(_phone);
                return _phone;
            }
        }
        public string first_name
        {
            set
            {
                _first_name = value;
            }

            get
            {
                _first_name = Decrypt(_first_name);
                return _first_name;
            }
        }

        public string last_name
        {
            set
            {
                _last_name = value;
            }

            get
            {
                _last_name = Decrypt(_last_name);
                return _last_name;
            }
        }
        public string imei { get; set; }
        public string images { get; set; }
        public string interest_product { get; set; }
        public string telecom { get; set; }
        public short newsletter { get; set; }
        public string lang { get; set; }
        public string sua_id { get; set; }
        public DateTime record_datetime { get; set; }
        public string campaign_code { get; set; }
        public string campaign_name_tc { get; set; }
        public string campaign_name_en { get; set; }
    }



    [Table("DigitalFormCustomerAnswer")]
    public class DigitalFormCustomerAnswer
    {
        [Key]
        public int id { get; set; }
        public int customer_id {get;set;}
        public int question_id { get; set; }
        public string answer { get; set; }
    }


    [Table("DigitalFormDeviceModel")]
    public class DigitalFormDeviceModel
    {
        [Key]
        public int id { get; set; }
        public int campaign_id { get; set; }
        public string model { get; set; }
    }

    public class DigitalFormQuestionAndAnswer
    {
        public string label_tc { get; set; }
        public string answer { get; set; }
    }



    [Table("CE_Handraise_2026")]
    public class CE_Handraise_2026
    {
        [Key]
        public int id { get; set; }
        [Required]
        public string first_name { get; set; }
        [Required]
        public string last_name { get; set; }
        [Required]
        public string email { get; set; }
        [Required]
        public string phone { get; set; }
        public string lang { get; set; }
        public string q1 { get; set; }
        public string q2 { get; set; }
        public short newsletter { get; set; }
        public DateTime record_datetime { get; set; }
    }
}

