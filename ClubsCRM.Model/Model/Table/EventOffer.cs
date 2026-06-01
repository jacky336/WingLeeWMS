using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ClubsCRM.Model.Model.Table
{
    [Table("Event")]
    public class Event
    {
        [Key]
        public int id { get; set; }

        [Required]
        public string event_code { get; set; }

        public string title_tc { get; set; }
        public string title_eng { get; set; }

        [Required]
        public string html_tc { get; set; }
        [Required]
        public string html_eng { get; set; }
        public string img_1 { get; set; }
        public string img_2 { get; set; }
        public string img_3 { get; set; }
        public string img_4 { get; set; }
        [Required]
        public DateTime start_date { get; set; }
        [Required]
        public DateTime end_date { get; set; }
        public string link_tc { get; set; }
        public string link_eng { get; set; }
        public short status { get; set; }
        public int sort_order { get; set; }
        public int lastModifiedBy { get; set; }
        public DateTime lastModifiedTime { get; set; }
        public int redeem_point { get; set; }
        public string special_code { get; set; }
        public int allow_times { get; set; }

    }


    [Table("EventOfferList")]
    public class EventOfferList
    {
        [Key]
        public int id { get; set; }
        [Required]
        public int event_id { get; set; }
        [Required]
        public string offer_name { get; set; }
        [Required]
        public string offer_field { get; set; }
        [Required]
        public string pick_up_field { get; set; }
        public string color_field { get; set; }
        public string email_template { get; set; }
        public string email_template_ses { get; set; }
        public string email_subject_en { get; set; }
        public string email_subject_tc { get; set; }
        public string approve_date { get; set; }
        public string approve_by { get; set; }
        public string coupon_table { get; set; }
        public int? type { get; set; }
        public int status { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? location_type { get; set; }
        public int? coupon_quantity { get; set; }
        public string offer_code { get; set; }
        public DateTime? start_date { get; set; }
        public DateTime? end_date { get; set; }
        public int? is_online { get; set; }
        public int? is_mc { get; set; }
        public int? is_preorder { get; set; }
        public int? offer_quota { get; set; }
        public string offer_group { get; set; }
        public int? additional_charge { get; set; }
        public string device_type { get; set; }
        public string remark_field { get; set; }
    }
}
