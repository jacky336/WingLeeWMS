//using ClubsCRM.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.Table
{

    [Table("ProductRegistration")]
    public class ProductRegistration
    {
        [Key]
        public int id { get; set; }
        public string model_code { get; set; }
        public int product_id { get; set; }
        public string invoice_number { get; set; }
        public DateTime purchase_date { get; set; }
        public decimal purchase_price { get; set; }
        public string serial_number { get; set; }
        public string invoice_image { get; set; }
        public string warranty_card_image { get; set; }
        public int channel_id { get; set; }
        public short status { get; set; }
        public byte[] record_timestamp { get; set; }
        public string model_name { get; set; }
        public DateTime record_datetime {get;set;}
        public int point_gain { get; set; }
        public int quantity { get; set; }
        public string sua_id { get; set; }
        public bool approve_warranty { get; set; }
        public string invoice_image2 { get; set; }
    }



    [Table("RegistrationApproveRecord")]
    public class RegistrationApproveRecord
    {
        [Key]
        public int id { get; set; }
        public int product_registration_id { get; set; }
        public short status { get; set; }
        public string remark { get; set; }
        public string remark_en { get; set; }
        public int lastModifiedBy { get; set; }
        public DateTime lastModifiedTime { get; set; }
        public string sua_id { get; set; }
        public int? reject_id { get; set; }
    }


    [Table("ProductRegistrationRemarks")]
    public class ProductRegistrationRemarks
    {
        [Key]
        public int id { get; set; }
        public int pro_reg_id { get; set; }
        public string remarks { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
    }


    public class ApproveProductRegistrationModel : BaseFunction
    {
        private string _email; 
        private string _phone; 
        private string _first_name;
        private string _last_name;

        public int id { get; set; }
        public string sua_id { get; set; }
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
        public string email {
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

        public string phoneNumber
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

        public string default_language { get; set; }
        public string title_tc { get; set; }
        public string title_eng { get; set; }
    }

    public class ApproveDetailModel
    {
        public DateTime approve_datetime { get; set; }
        public string approve_by { get; set; }
        public string remark { get; set; }
        public string remark_en { get; set; }
    }

    public class ProductRemarksModel
    {
        public string username { get; set; }
        public string remarks { get; set; }
        public DateTime CreatedDate { get; set; }
    }

}
