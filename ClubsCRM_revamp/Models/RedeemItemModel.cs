using ClubsCRM.Model.Model.Table;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebApplication.Models
{
    public class RedeemItemViewModel
    {
        public int id { get; set; }
        public string image { get; set; }
        public string title_hk { get; set; }
        public string title_hk_en { get; set; }
        public string html_tc { get; set; }
        public string html_eng { get; set; }
        public DateTime? start_date { get; set; }
        public DateTime? end_date { get; set; }
        public int inhand_qty { get; set; }
        public string item_type { get; set; }
        public int status { get; set; }
    }

    public class RedeemItemListViewModel
    {
        public string title_hk { get; set; }
        public string title_hk_en { get; set; }
        public string status { get; set; }
        public int selected_itemType { get; set; }
        public List<SelectListItem> lstItemType { get; set; }
        public List<SelectListItem> lstStatus { get; set; }
        public List<RedeemItemViewModel> lstRedeemItem { get; set; }
    }

    public class RedeemItemModel
    {
        [Key]
        public int id { get; set; }
        public int redeem_item_type_id { get; set; }
        [Required]
        public string title_tc { get; set; }
        [Required]
        public string title_eng { get; set; }
        [Required]
        public string html_tc { get; set; }
        [Required]
        public string html_eng { get; set; }
        public DateTime? start_date { get; set; }
        public DateTime? end_date { get; set; }
        public int point_required { get; set; }
        [Required]
        public decimal actual_cost { get; set; }
        [Required]
        public int inhand_qty { get; set; }
        [Required]
        public int limit_qty { get; set; }
        public HttpPostedFileBase img_1 { get; set; }
        public string img_1_src { get; set; }
        public HttpPostedFileBase img_2 { get; set; }
        public string img_2_src { get; set; }
        public string img_3_src { get; set; }
        public string img_4_src { get; set; }
        public int lastModifiedBy { get; set; }
        public DateTime lastModifiedTime { get; set; }
        public short status { get; set; }
        public string coupon_code { get; set; }
        public string email_template { get; set; }
        public string subject_eng { get; set; }
        public string subject_tc { get; set; }
        public List<SelectListItem> lstItemType { get; set; }
    }


    public class RedeemRecordListViewModel
    {
        public string email { get; set; }
        public string phone { get; set; }
        public string redeem_item {get;set;}
        public int status { get; set; }
        public List<SelectListItem> lstStatus { get; set; }
        public List<RedeemRecordViewModel> lstRedeemRecord { get; set; }
    }

}