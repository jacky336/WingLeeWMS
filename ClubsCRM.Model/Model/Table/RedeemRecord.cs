using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.Table
{
    [Table("RedeemItem")]
    public class RedeemItem
    {
        [Key]
        public int id { get; set; }
        public int redeem_item_type_id { get; set; }
        public string title_tc { get; set; }
        public string title_eng { get; set; }
        public string html_tc { get; set; }
        public string html_eng { get; set; }
        public DateTime? start_date { get; set; }
        public DateTime? end_date { get; set; }
        public int point_required { get; set; }
        public decimal actual_cost { get; set; }
        public int inhand_qty { get; set; }
        public int limit_qty { get; set; }
        public string img_1 { get; set; }
        public string img_2 { get; set; }
        public string img_3 { get; set; }
        public string img_4 { get; set; }
        public int lastModifiedBy { get; set; }
        public DateTime lastModifiedTime { get; set; }
        public short status { get; set; }
        public string coupon_code { get; set; }
        public string email_template { get; set; }
        public string subject_eng { get; set; }
        public string subject_tc { get; set; }
        public short is_deleted { get; set; }
        public int? deleted_by { get; set; }
        public DateTime? deleted_datetime { get; set; }
    }


    [Table("RedeemItemType")]
    public class RedeemItemType
    {
        [Key]
        public int id { get; set; }
        public string img_1 { get; set; }
        public string img_2 { get; set; }
        public string title_tc { get; set; }
        public string title_eng { get; set; }
        public short status { get; set; }
        public decimal point_exchange_rate { get; set; }
        public int lastModifiedBy { get; set; }
        public DateTime lastModifiedTime { get; set; }
    }


    [Table("RedeemRecord")]
    public class RedeemRecord
    {
        [Key]
        public int id { get; set; }
        public int? location_id { get; set; }
        public int redeem_item_id { get; set; }
        public int quantity { get; set; }
        public short status { get; set; }
        public string remark { get; set; }
        public int lastModifiedBy { get; set; }
        public DateTime lastModifiedTime { get; set; }
        public int point_used { get; set; }
        public string sua_id { get; set; }
        public DateTime record_datetime { get; set; }
        public DateTime? approve_datetime { get; set; }
        public DateTime? redeem_datetime { get; set; }
    }


    [Table("php_ecoupon_code")]
    public class php_ecoupon_code
    {
        [Key]
        public int id { get; set; }
        public string code_key { get; set; }
        public string code { get; set; }
        public string sua_id { get; set; }
        public string product_cat { get; set; }
        public string product_model_name { get; set; }
        public string product_model_code { get; set; }
        public string product_reg_serial { get; set; }
        public int product_reg_status { get; set; }
        public DateTime create_datetime { get; set; }
        public DateTime modify_datetime { get; set; }
        public DateTime code_start_time { get; set; }
        public DateTime code_end_time { get; set; }
        public string event_code { get; set; }
        public int event_enroll_id { get; set; }
        public int code_status { get; set; }
        public string code_type { get; set; }
        public string remark { get; set; }
    }


    public class RedeemRecordViewModel
    {
        [Key]
        public int id { get; set; }
        public int quantity { get; set; }
        public int point_used { get; set; }
        public DateTime record_datetime { get; set; }
        public string title_tc { get; set; }
        public string title_eng { get; set; }
        public int lastModifiedBy { get; set; }
        public string email { get; set; }
        public string phoneNumber { get; set; }
        public string RedeemType { get; set; }
        public string last_name { get; set; }
        public string first_name { get; set; }
        public int redeem_item_id { get; set; }
        public string sua_id { get; set; }
        public DateTime code_end_time { get; set; }
        public DateTime code_start_time { get; set; }
        public string code_key { get; set; }
        public string code { get; set; }
        public string code_type { get; set; }
        public short status { get; set; }
    }
}
