using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using ClubsCRM.Model.Model.General;

namespace ClubsCRM.Utilities
{
    public class ProductUtil
    {
        HttpRequestUtil http_request = new HttpRequestUtil();
        public product_model CheckImei(string serial_no)
        {

            product_model ProductModel = new product_model();
            ProductModel.status = 500;
            ProductModel.model_name = "";
            ProductModel.model_code = "";
            ProductModel.product_id = "";
            //get model code by imei
            string checkimei_url = "https://hkclubs.samsung.com/ClubsAPI/api/Product/CheckProductImei?serial_number=" + serial_no;
            string check_imei_json = http_request.GetResponse(checkimei_url);
            ResponseResult obj_imei = JsonConvert.DeserializeObject<ResponseResult>(check_imei_json);

            if (obj_imei.StatusCode == 200)
            {
                ProductModel.status = 200;
                check_imei_result purchase_info = JsonConvert.DeserializeObject<check_imei_result>(obj_imei.Data.ToString());

                //get model name by model code
                string checkmodel_code_url = "https://hkclubs.samsung.com/ClubsAPI/api/Product/GetProductInfoByModelCode?model_code=" + purchase_info.result[0].ModelCD;
                string check_mode_code_json = http_request.GetResponse(checkmodel_code_url);
                product_response obj_model = JsonConvert.DeserializeObject<product_response>(check_mode_code_json);



                ProductModel.model_code = purchase_info.result[0].ModelCD;
                ProductModel.product_id = obj_model.response.resultData.productInfo != null ? obj_model.response.resultData.productInfo.productList[0].modelIaCd : "";
                ProductModel.model_name = obj_model.response.resultData.productInfo != null ? obj_model.response.resultData.productInfo.productList[0].displayName : "";
            }

            return ProductModel;
        }
    }
}
