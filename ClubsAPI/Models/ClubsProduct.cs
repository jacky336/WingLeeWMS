using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ClubsAPI.Models
{
    public class ProductRegistrationModel
    {
        public string product_name { get; set; }
        public DateTime registration_date { get; set; }
        public string invoice_no { get; set; }
        public string purchase_date { get; set; }
        public string serial_no { get; set; }
        public int status { get; set; }
        public string point_earn { get; set; }
        public decimal price { get; set; }
        public string reject_reason_tc {get;set;}
        public string reject_reason_en { get; set; }
    }
}