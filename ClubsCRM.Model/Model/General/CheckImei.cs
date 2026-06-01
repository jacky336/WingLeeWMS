using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Model.Model.General
{
    public class product_list
    {
        public string siteCode { get; set; }
        public string iaCode { get; set; }
        public string displayName { get; set; }
        public string modelCode { get; set; }
        public string modelIaCd { get; set; }
        public string modelImageUrl { get; set; }
        public string modelName { get; set; }
        public string modelRowNum { get; set; }
        public string omnitureDisplayName { get; set; }
        public string cnt { get; set; }
    }

    public class product_model
    {
        public int status { get; set; }
        public string model_code { get; set; }
        public string model_name { get; set; }
        public string product_id { get; set; }
    }

    public class product_info_detail
    {
        public string totalCnt { get; set; }
        public string matchedModelCdYN { get; set; }
        public List<product_list> productList { get; set; }
    }

    public class product_info
    {
        public product_info_detail productInfo { get; set; }

    }

    public class product_data
    {
        public string statusCode { get; set; }
        public string statusMessage { get; set; }
        public string siteCode { get; set; }
        public product_info resultData { get; set; }
    }

    public class product_response
    {
        public product_data response { get; set; }
    }

    public class check_imei_result
    {
        public List<check_imei_content> result { get; set; }
    }

    public class check_imei_content
    {
        public string SerialNo { get; set; }
        public string ShipToParty { get; set; }
        public string ShipToPartyNm { get; set; }
        public string CustName { get; set; }
        public string Delivery { get; set; }
        public string DeliveryDT { get; set; }
        public string ModelCD { get; set; }
        public string Model { get; set; }
        public string Serial { get; set; }
        public string Color { get; set; }
    }
}
