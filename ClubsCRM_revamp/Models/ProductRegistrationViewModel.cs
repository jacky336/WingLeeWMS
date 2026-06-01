using ClubsCRM.Model.Model.Table;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebApplication.Models
{
    public class ProductRegistrationViewModel
    {
        public string email { get; set; }
        public string model_name { get; set; }
        public string product_id { get; set; }
        public string imei { get; set; }
        public string sua_id { get; set; }
        public int status { get; set; }
        public List<SelectListItem> lst_status { get; set; }
        public List<ApproveProductRegistrationModel> lst_product { get; set; }
    }

    public class ApproveProductRegistrationViewModel
    {
        public int id { get; set; }
        public string model_code { get; set; }
        public DateTime purchase_date { get; set; }
        public decimal purchase_price { get; set; }
        public string serial_number { get; set; }
        public int point_gain { get; set; }
        public short status { get; set; }
        public string model_name { get; set; }
        public DateTime record_datetime { get; set; }
        public string invoice_number { get; set; }
        public string invoice_image { get; set; }
        public string invoice_image2 { get; set; }
        public string email { get; set; }
        public string phoneNumber { get; set; }
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string default_language { get; set; }
        public string channel_tc { get; set; }
        public string channel_en { get; set; }
        public string approve_by { get; set; }
        public DateTime? approve_datetime { get; set; }
        public string remark { get; set; }
        public string remark_en { get; set; }
        public string sua_id { get; set; }
        public int reject_reason { get; set; }
        public List<ProductRemarksModel> lst_remarks { get; set; }
        public List<RejectReason> lst_reason { get; set; }
    }

    public class UpdateProductRegistrationViewModel
    {
        public int id { get; set; }    
        public List<Channel> lst_channel { get; set; }
    }


    public class RegisterProductViewModel
    {
        [Required(ErrorMessage = "Sua ID is required")]
        public string sua_id { get; set; }

        [Required(ErrorMessage = "Model Code is required")]
        public string model_code { get; set; }

        [Required(ErrorMessage = "Product Cat ID is required")]
        public int product_id { get; set; }

        [Required(ErrorMessage = "Invoice No is required")]
        public string invoice_number { get; set; }

        [Required(ErrorMessage = "Purchase Date is required")]
        public DateTime purchase_date { get; set; }

        [Required(ErrorMessage = "Purchase Price is required")]
        public decimal purchase_price { get; set; }

        [Required(ErrorMessage = "Serial Number is required")]
        public string imei { get; set; }
        public int channel_id { get; set; }

        [Required(ErrorMessage = "Model Name is required")]
        public string model_name { get; set; }
        public HttpPostedFileBase image_1 { get; set; }
        public HttpPostedFileBase image_2 { get; set; }
        public List<Channel> lst_channel { get; set; }
    }

    public class UpdateProductRegistration
    {
        public int id { get; set; }
        public string imei { get; set; }
        public string model_name { get; set; }
        public string model_code { get; set; }
        public DateTime? purchase_date { get; set; }
        public decimal? purchase_price { get; set; }
        public string invoice_no { get; set; }
        public int product_id { get; set; }
        public int channel { get; set; }
    }

}