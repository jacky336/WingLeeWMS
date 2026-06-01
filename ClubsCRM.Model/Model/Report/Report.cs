using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.Report
{
    public class rpt_ProductRegistration
    {
        public string id { get; set; }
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
        public string model_name { get; set; }
        public int point_gain { get; set; }
        public int quantity { get; set; }
        public string sua_id { get; set; }
        public string channel { get; set; }
        public string FromSES { get; set; }
        public string remarks { get; set; }
        public DateTime record_datetime { get; set; }
        public DateTime? approve_datetime { get; set; }
    }

    public class rpt_RedeemRecord
    {
        public int id { get; set; }
        public int quantity { get; set; }
        public int point_used { get; set; }
        public short status { get; set; }
        public string sua_id { get; set; }
        public DateTime record_datetime { get; set; }
        public DateTime? approve_datetime { get; set; }
        public DateTime? redeem_datetime { get; set; }
        public string title_tc { get; set; }
        public string code { get; set; }
        public string code_key { get; set; }
        public DateTime code_start_time { get; set; }
        public DateTime code_end_time { get; set; }
        public string item { get; set; }
        public string title_en { get; set; }
        public string code_type { get; set; }      
    }

    public class rpt_oldPointExpire
    {
        public int id {get; set;}
        public int point { get; set; }
        public string  description { get; set; }
        public int? record_id { get; set; }
        public string related_table { get; set; }
        public DateTime record_datetime { get; set; }
        public string sua_id { get; set; }
        public int? point_cycle_id { get; set; }
    }


    public class rpt_ClubsPointProductReg
    {
        public string sua_id { get; set; }
        public string model_name { get; set; }
        public string model_code { get; set; }
        public DateTime purchase_date { get; set; }
        public DateTime product_regdate { get; set; }
        public int purchase_price { get; set; }
        public int point_gain { get; set; }
        public string title_tc { get; set; }
        public string serial_number { get; set; }
        public int status { get; set; }
    }

}
