using ClubsAPI.Common;
using ClubsAPI.Models;
using ClubsCRM.Model.Model.General;
using ClubsCRM.Model.Model.Table;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Xml;

namespace ClubsAPI.Controllers
{
    public class ProductController : BaseController
    {
        HTTPRequest http_request = new HTTPRequest();
        // GET api/values
        //public IEnumerable<string> Get()
        //{
        //    return new string[] { "value1", "value2" };
        //}

        // GET api/values/5
        //public string Get(int id)
        //{
        //    return "value";
        //}

        //// POST api/values
        //public void Post([FromBody] string value)
        //{
        //}

        //// PUT api/values/5
        //public void Put(int id, [FromBody] string value)
        //{
        //}

        //// DELETE api/values/5
        //public void Delete(int id)
        //{
        //}

        // GET api/values/5
        [HttpGet]
        [ActionName("GetProductInfoByModelCode")]
        public product_response GetProductInfoByModelCode(string model_code)
        {
            product_response result = new product_response();
            try
            {
                var product_info_api = "https://www.samsung.com/aemapi/v6/support/ds.do/front/front/support/product/modelInfoList?requestSiteCode=hk&requestIaCode=19&requestTellSomeUseYn=&requestWcmsUser=&requestSortType=S23&requestListCnt=5000&requestSearchKeyWord=" + model_code + "&requestPage=&requestCarrierCd="; // Replace with your API endpoint URL
                var resultjson = http_request.GetResponse(product_info_api);
                result = JsonConvert.DeserializeObject<product_response>(resultjson);

            }
            catch(Exception ex)
            {

            }
            return result;
        }


        //[loginAuthorize]
        [HttpPost]
        [ActionName("Registration")]
        public ResultMsg Registration()
        {
            ResultMsg result = new ResultMsg();

            string access_token = HttpContext.Current.Request.Form["access_token"];
            string sign = HttpContext.Current.Request.Form["sign"];

            User user = _member_services.LoginAuthenication(access_token, sign);

            if(user == null)
            {
                result.Message = "Invalid token";
                result.StatusCode = 301;
                return result;
            }

            if (HttpContext.Current.Request.Files.Count == 0)
            {
                result.Message = "please fill all field";
                result.StatusCode = 500;
                return result;
            }

            if (HttpContext.Current.Request.Form["invoice_no"] == null ||
               HttpContext.Current.Request.Form["purchase_date"] == null ||
               HttpContext.Current.Request.Form["purchase_price"] == null ||
               HttpContext.Current.Request.Form["channel_id"] == null ||
               HttpContext.Current.Request.Form["serial_no"] == null
               )
            {
                result.Message = "please fill all field";
                result.StatusCode = 500;
                return result;
            }

            // Retrieve the string parameter
            string invoice_no = HttpContext.Current.Request.Form["invoice_no"];

            string purchase_date = HttpContext.Current.Request.Form["purchase_date"];

            string purchase_price = HttpContext.Current.Request.Form["purchase_price"];

            int channel_id = Convert.ToInt32(HttpContext.Current.Request.Form["channel_id"]);

            string serial_no = HttpContext.Current.Request.Form["serial_no"];



            ProductRegistration reg_product = _product_servies.GetProductByImei(serial_no);

            if(reg_product != null)
            {
                if(reg_product.status == 1 || reg_product.status == 0)
                {
                    result.Message = "Imei duplication";
                    result.StatusCode = 401;
                    return result;
                }
            }

            DateTime purchaseDate = DateTime.Parse(purchase_date);
            TimeSpan dateDifference = DateTime.Now - purchaseDate;

            if (dateDifference.Days >= 60)
            {
                result.Message = "purchase date exceed 60 days";
                result.StatusCode = 403;
                return result;
            }

            ClubsPointCycle point_cycle = _point_log_services.GetValidPointCycle(user.sua_id);

            int product_reg_point = 0;

            if(point_cycle != null)
            {
                product_reg_point = _point_log_services.GetPointLogBySuaId(user.sua_id).Where(p => p.record_datetime >= point_cycle.start_date && p.record_datetime <= point_cycle.end_date && (p.related_table == "gain_product_reg" || p.related_table == "gain_bday")).Sum(p => p.point);
            }

            
            if (product_reg_point >= 100000)
            {
                result.Message = "clubs point gain over";
                result.StatusCode = 404;
                return result;
            }

            // Process files
            HttpPostedFile file = HttpContext.Current.Request.Files["invoice_image"];


            
            //get model code by imei
            //string checkimei_url = "https://hkclubs.samsung.com/ClubsAPI/api/Product/CheckProductImei?serial_number=" + serial_no;
            //string check_imei_json = http_request.GetResponse(checkimei_url);
            //ResultMsg obj_imei = JsonConvert.DeserializeObject<ResultMsg>(check_imei_json);

            product_model productModel = _product_util.CheckImei(serial_no);

            if (productModel.status == 200)
            {
                //check_imei_result purchase_info = JsonConvert.DeserializeObject<check_imei_result>(obj_imei.Data.ToString());


                ////get model name by model code
                //string checkmodel_code_url = "https://hkclubs.samsung.com/ClubsAPI/api/Product/GetProductInfoByModelCode?model_code=" + purchase_info.result[0].ModelCD;
                //string check_mode_code_json = http_request.GetResponse(checkmodel_code_url);
                //product_response obj_model = JsonConvert.DeserializeObject<product_response>(check_mode_code_json);


                //string desktop_tc_src = _file_util.HttpPostedFileConvertFileBase64(file);
                //string json = "{\"base64Str\":\"" + desktop_tc_src + "\", \"path\":\"edm_banner\"}";
                //json = json.Replace("edm_banner", @"..\hkclubs_upload\NewImg\Clubs\");
                //string upload_file_respone= http_request.posturl_with_response(domian_name + upload_image_api, json);
                //UploadImageResponse upload_file_json = JsonConvert.DeserializeObject<UploadImageResponse>(upload_file_respone);
                //string filename = upload_file_json.filefordb;



                //string apiUrl = "https://hkclubs.local.opentide.com.cn/api/Files";
                //string apiUrl = "http://localhost:5758/api/Files";

                //using (var httpClient = new HttpClient())
                //{
                //    using (var form = new MultipartFormDataContent())
                //    {
                //        // Get the files from the current request
                //        //var files = HttpContext.Current.Request.Files;

                //        //foreach (string fileKey in files)
                //        //{
                //        HttpPostedFile postedFile = HttpContext.Current.Request.Files["invoice_image"];

                //        if (postedFile != null && postedFile.ContentLength > 0)
                //        {
                //            using (var fileStream = postedFile.InputStream)
                //            {
                //                var fileContent = new StreamContent(fileStream);
                //                fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse(postedFile.ContentType);
                //                form.Add(fileContent, "files", postedFile.FileName);
                //            }
                //        }
                //        //}

                //        // Send the POST request
                //        HttpResponseMessage response = await httpClient.PostAsync(apiUrl, form);

                //        string responseContent = response.Content.ReadAsStringAsync().Result;

                //        if (!response.IsSuccessStatusCode)
                //        {
                //            result.Message = "product registration failure";
                //            result.StatusCode = 500;
                //            return result;
                //        }
                //    }
                //}

                //product register
                ProductRegistration product = new ProductRegistration();

                HttpPostedFile postedFile = HttpContext.Current.Request.Files["invoice_image"];
                var strNewName = "";

                if (postedFile.ContentLength > 0)
                {
                    strNewName = Guid.NewGuid().ToString().ToLower();
                    var strToken = DateTime.Now.ToString("yyyyMMdd") + strNewName;
                    string[] f = postedFile.FileName.ToLower().Split('.');
                    strNewName = strToken + "." + f[f.Length - 1];

                    if (postedFile != null && postedFile.ContentLength > 0)
                    {
                        // Specify the directory where you want to save the file
                        string uploadDirectory = upload_file_path + @"\NewImg\Clubs\";

                        // Create a unique file name to avoid overwriting
                        string filePath = Path.Combine(uploadDirectory, strNewName);

                        // Save the file
                        postedFile.SaveAs(filePath);

                        // Optionally return a success message or perform additional actions
                        Console.WriteLine("File uploaded successfully to: " + filePath);
                    }

                    product.invoice_image = @"\NewImg\Clubs\" + strNewName;
                }

                if (HttpContext.Current.Request.Files["invoice_image2"] != null)
                {
                    HttpPostedFile postedFile2 = HttpContext.Current.Request.Files["invoice_image2"];
                    var strNewName2 = "";
                    if (postedFile2.ContentLength > 0)
                    {

                        strNewName2 = Guid.NewGuid().ToString().ToLower();
                        var strToken2 = DateTime.Now.ToString("yyyyMMdd") + strNewName2 + "2";
                        string[] f2 = postedFile2.FileName.ToLower().Split('.');
                        strNewName2 = strToken2 + "." + f2[f2.Length - 1];

                        if (postedFile2 != null && postedFile2.ContentLength > 0)
                        {
                            // Specify the directory where you want to save the file
                            string uploadDirectory = upload_file_path + @"\NewImg\Clubs\";

                            // Create a unique file name to avoid overwriting
                            string filePath = Path.Combine(uploadDirectory, strNewName2);

                            // Save the file
                            postedFile2.SaveAs(filePath);

                            // Optionally return a success message or perform additional actions
                            Console.WriteLine("File uploaded successfully to: " + filePath);
                        }

                        product.invoice_image2 = @"\NewImg\Clubs\" + strNewName2;
                    }
                }


                product.model_code = productModel.model_code;
                product.product_id = !String.IsNullOrEmpty(productModel.product_id) ? Convert.ToInt32(productModel.product_id) : 9999;
                product.model_name = !String.IsNullOrEmpty(productModel.model_name) ? productModel.model_name : "samsung product";
                //if (obj_model.response.resultData.productInfo == null)
                //{
                //    product.product_id = 9999;
                //    product.model_name = "samsung product";
                //}
                //else
                //{
                //    product.product_id = Convert.ToInt32(obj_model.response.resultData.productInfo.productList[0].modelIaCd);
                //    product.model_name = obj_model.response.resultData.productInfo.productList[0].displayName;
                //}

                double doubleNumber = double.Parse(purchase_price); // or Convert.ToDouble(strNumber);
                int int_purchase_price = (int)Math.Floor(doubleNumber);

                product.invoice_number = invoice_no;
                product.purchase_date = DateTime.Parse(purchase_date);
                product.purchase_price = int_purchase_price;
                product.serial_number = serial_no;
                product.channel_id = channel_id;
                product.status = 0;
                //product.model_name = obj_model.response.resultData.productInfo.productList[0].displayName;
                product.record_datetime = DateTime.Now;
                product.point_gain = 0;
                product.quantity = 1;
                product.sua_id = user.sua_id;
                product.approve_warranty = false;

                int product_id = _product_servies.ProductRegister(product);

                GCDM_DataLog gcdm_datalog = new GCDM_DataLog
                {
                    Name = "product",
                    DataId = product_id.ToString(),
                    Last_datetime = DateTime.Now,
                    Is_Sub = false
                };

                _gcdm_services.AddGCDMRecord(gcdm_datalog);

                if (product_id == -1)
                {
                    result.Message = "product registration failure";
                    result.StatusCode = 500;
                }
                else
                {
                    result.Message = "Success";
                    result.StatusCode = 200;
                }
            }
            else
            {
                result.Message = "invalid imei";
                result.StatusCode = 402;
            }


            // Save the file
            //var filePath = Path.Combine("uploads", file.FileName);
            //file.SaveAs(filePath);
            return result;
        }

        [HttpGet]
        public ResultMsg CheckProductImei(string serial_number)
        {

            ResultMsg result = new ResultMsg();
            string json = "";
            string xml = "";
            String final_url = "";

            try
            {
                String url = "https://www.samsungmcs.com/mcs/GspnIFController.do";
                String SerialNo = "10000";


                final_url = url;
                String callback = "";

                if (_string_util.Checktxt(serial_number).Length > 20)
                {
                    string resu = "result:have not result";
                    var ss = callback + "({" + Newtonsoft.Json.JsonConvert.SerializeObject(resu) + "})";
                    result.Message = "invalid imei";
                    result.Data = null;
                    result.StatusCode = 500;
                    return result;

                }
                if (_string_util.Checktxt(serial_number).Length < 5)
                {
                    string resu = "result:have not result";
                    var ss = callback + "({" + Newtonsoft.Json.JsonConvert.SerializeObject(resu) + "})";
                    result.Message = "invalid imei";
                    result.Data = null;
                    result.StatusCode = 500;
                    return result;
                }

                Regex reg = new Regex(@"^[a-z0-9A-Z]+$");
                if (!reg.IsMatch(_string_util.Checktxt(serial_number).Replace("/", "")))
                {
                    string resu = "result:have not result";
                    var ss = callback + "({" + Newtonsoft.Json.JsonConvert.SerializeObject(resu) + "})";
                    result.Message = "invalid imei";
                    result.Data = null;
                    result.StatusCode = 500;
                    return result;
                }

                final_url = String.Format("{0}?SerialNo={1}",
                      url, SerialNo
                    );
                final_url = "https://www.samsungmcs.com/mcs/GspnIFController.do?SerialNo={{SerialNo}}";
                final_url = final_url.Replace("{{SerialNo}}", _string_util.Checktxt(serial_number));

                xml = http_request.GetResponse(final_url);
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(xml);
                json = Newtonsoft.Json.JsonConvert.SerializeXmlNode(doc);
                json = callback + json.Replace("\"?xml\":{\"@version\":\"1.0\",\"@encoding\":\"UTF-8\"},", "");
                json = json.Replace("\"result\":{", "\"result\":[{");
                json = json.Replace("}}", "}]}");

                //string test = "{\"result\":[{\"SerialNo\":\"353754571457402\",\"ShipToParty\":\"0006293956\",\"ShipToPartyNm\":\"HONG KONG Telecommunications(H\",\"CustName\":\"\",\"Delivery\":\"7292470867\",\"DeliveryDT\":\"20250612\",\"ModelCD\":\"SM-S9380ZBGTGY\",\"Model\":\"BSM-S9380V/512\",\"Serial\":\"R5CY60D9V9L\",\"Color\":\"BLUE\"}]}";
                //string test = "{\"result\":\"have not result.\\n\"}";

                check_imei_result rootObject = JsonConvert.DeserializeObject<check_imei_result>(json);

                result.Message = "success";
                result.Data = rootObject;
                result.StatusCode = 200;

                return result;
            }
            catch(Exception ex)
            {
                result.Message = ex.Message;
                result.Data = final_url;
                result.StatusCode = 500;
                return result;
            }
        }
    }
}
