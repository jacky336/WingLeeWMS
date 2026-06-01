using ClubsAPI.Common;
using ClubsAPI.Constant;
using ClubsAPI.Models;
using ClubsCRM.Model.Model.Api;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Repository;
using ClubsCRM.Services;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using System.Web.Script.Serialization;
using System.Xml;

namespace ClubsAPI.Controllers
{
    public class NPSSurveyController : ApiController
    {
        private dbContext db = new dbContext();

        HTTPRequest http_request = new HTTPRequest();
        ShortenUrlHelper shortenUrl_helper = new ShortenUrlHelper();
        SMSHelper sendSMS_helper = new SMSHelper();
        private WriteLog _writelog = new WriteLog();
        private string _token = HttpContext.Current.Server.UrlEncode(System.Configuration.ConfigurationManager.AppSettings["api_token"].ToString());
        private string _get_survey_api = HttpContext.Current.Server.UrlEncode(System.Configuration.ConfigurationManager.AppSettings["nps_get_survey_api"].ToString());
        private string _get_nps_access_token = HttpContext.Current.Server.UrlEncode(System.Configuration.ConfigurationManager.AppSettings["nps_access_token"].ToString());
        private static string _getGuidApi = System.Configuration.ConfigurationManager.AppSettings["AccessyouAC"].ToString();
        private static string _bitlyToken = System.Configuration.ConfigurationManager.AppSettings["bitlyToken"].ToString();
        private NPSSurveySevices _services = new NPSSurveySevices();
        // GET: ClubsPoint

        [ActionName("Test")]
        [HttpGet]
        public ResultMsg Test()
        {
            ResultMsg result = new ResultMsg();
            result.StatusCode = 200;
            result.Message = "success";
            return result;
        }

        [ActionName("GetNPSSurveyInfo")]
        [HttpGet]
        public async Task<ResultMsg> GetNPSSurveyInfo(string token)
        {
            string guid = GetGuid();

            ResultMsg result = new ResultMsg();
            if (token != _token)
            {
                result.StatusCode = 501;
                result.Message = "invalid token";
                return result;
            }

            try
            {
                string requestUrl = "https://cndev.ipaas.samsung.com/cn/gcic_ccp/gcic_ccp_send_surveyinfo/1.0/ImportSet";
                //string post_message = "{\"company\":\"" + NPS_constant.company_code + "\",\"country\":\"" + NPS_constant.country + "\",\"frdate\":\"20240329\",\"todate\":\"20240418\",\"Return\":{\"retCode\":\"\",\"retMsg\":\"\"},\"EtInfo\":[]}";
                string post_message = "{\"company\":\"" + NPS_constant.company_code + "\",\"country\":\"" + NPS_constant.country + "\",\"Return\":{\"retCode\":\"\",\"retMsg\":\"\"},\"EtInfo\":[]}";
                //ResultMsg response = http_request.PostUrlWithResponse(_get_survey_api, post_message);

                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;

                string response;

                //using (WebClient client = new WebClient())
                //{
                //    // Set the Authorization header with the bearer token
                //    client.Headers[HttpRequestHeader.Authorization] = "Bearer " + _get_nps_access_token;
                //    // Set the Content-Type header for JSON
                //    client.Headers[HttpRequestHeader.ContentType] = "application/json";
                //    client.Headers.Add("X-Requested-With", "X");
                //    client.Encoding = Encoding.UTF8;
                //    //client.Headers[HttpRequestHeader.Accept] = "application/xml";
                //    client.Headers[HttpRequestHeader.Accept] = "application/json";
                //    // Send the POST request with the JSON body
                //    response = client.UploadString(requestUrl, "POST", post_message);
                //}

                response = "{\"d\":{\"__metadata\":{\"id\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/ImportSet('C610')\",\"uri\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/ImportSet('C610')\",\"type\":\"ZGW_SEND_SURVEY_INFO_SRV.Import\"},\"company\":\"C610\",\"country\":\"HK\",\"frdate\":\"\",\"todate\":\"\",\"Return\":{\"__metadata\":{\"id\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/ExportSet('0')\",\"uri\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/ExportSet('0')\",\"type\":\"ZGW_SEND_SURVEY_INFO_SRV.Export\"},\"retCode\":\"0\",\"retMsg\":\"Success\"},\"EtInfo\":{\"results\":[{\"__metadata\":{\"id\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/InfoSet('1520005215')\",\"uri\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/InfoSet('1520005215')\",\"type\":\"ZGW_SEND_SURVEY_INFO_SRV.Info\"},\"company\":\"C610\",\"country\":\"HK\",\"objectId\":\"1520005215\",\"custName\":\"TEST E\",\"mobileNo\":\"97026595\",\"email\":\"\",\"survUrl\":\"https://survey3.medallia.com/?cs-call&lng=EN&c=hk&oid=1520005215&product=MON_CDT&SC=03&RC=CWCO\"},{\"__metadata\":{\"id\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/InfoSet('1520005216')\",\"uri\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/InfoSet('1520005216')\",\"type\":\"ZGW_SEND_SURVEY_INFO_SRV.Info\"},\"company\":\"C610\",\"country\":\"HK\",\"objectId\":\"1520005216\",\"custName\":\"TEST C\",\"mobileNo\":\"67449370\",\"email\":\"\",\"survUrl\":\"https://survey3.medallia.com/?cs-call&lng=zh_TW&c=hk&oid=1520005216&product=MON_CDT&SC=03&RC=CWCO\"},{\"__metadata\":{\"id\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/InfoSet('1520005207')\",\"uri\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/InfoSet('1520005207')\",\"type\":\"ZGW_SEND_SURVEY_INFO_SRV.Info\"},\"company\":\"C610\",\"country\":\"HK\",\"objectId\":\"1520005207\",\"custName\":\"Test e\",\"mobileNo\":\"21246715\",\"email\":\"\",\"survUrl\":\"https://survey3.medallia.com/?cs-call&lng=EN&c=hk&oid=1520005207&product=MON_PAT&SC=03&RC=CWCO\"},{\"__metadata\":{\"id\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/InfoSet('1520005209')\",\"uri\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/InfoSet('1520005209')\",\"type\":\"ZGW_SEND_SURVEY_INFO_SRV.Info\"},\"company\":\"C610\",\"country\":\"HK\",\"objectId\":\"1520005209\",\"custName\":\"Test c\",\"mobileNo\":\"95123573\",\"email\":\"\",\"survUrl\":\"https://survey3.medallia.com/?cs-call&lng=zh_TW&c=hk&oid=1520005209&product=HKE_MWO&SC=03&RC=CWCO\"},{\"__metadata\":{\"id\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/InfoSet('1520005211')\",\"uri\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/InfoSet('1520005211')\",\"type\":\"ZGW_SEND_SURVEY_INFO_SRV.Info\"},\"company\":\"C610\",\"country\":\"HK\",\"objectId\":\"1520005211\",\"custName\":\"Test c\",\"mobileNo\":\"93238331\",\"email\":\"\",\"survUrl\":\"https://survey3.medallia.com/?cs-call&lng=zh_TW&c=hk&oid=1520005211&product=ACN_SPL&SC=03&RC=CWCO\"},{\"__metadata\":{\"id\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/InfoSet('1520005212')\",\"uri\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/InfoSet('1520005212')\",\"type\":\"ZGW_SEND_SURVEY_INFO_SRV.Info\"},\"company\":\"C610\",\"country\":\"HK\",\"objectId\":\"1520005212\",\"custName\":\"TEST E\",\"mobileNo\":\"93238333\",\"email\":\"\",\"survUrl\":\"https://survey3.medallia.com/?cs-call&lng=EN&c=hk&oid=1520005212&product=COM_DTC&SC=03&RC=CWCO\"},{\"__metadata\":{\"id\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/InfoSet('1520005147')\",\"uri\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/InfoSet('1520005147')\",\"type\":\"ZGW_SEND_SURVEY_INFO_SRV.Info\"},\"company\":\"C610\",\"country\":\"HK\",\"objectId\":\"1520005147\",\"custName\":\"曹女士\",\"mobileNo\":\"13466357285\",\"email\":\"\",\"survUrl\":\"https://survey3.medallia.com/?cs-call&lng=en&c=hk&oid=1520005147&product=HHP_HHP\"},{\"__metadata\":{\"id\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/InfoSet('2100002860')\",\"uri\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/InfoSet('2100002860')\",\"type\":\"ZGW_SEND_SURVEY_INFO_SRV.Info\"},\"company\":\"C610\",\"country\":\"HK\",\"objectId\":\"2100002860\",\"custName\":\"金女士\",\"mobileNo\":\"18701619505\",\"email\":\"\",\"survUrl\":\"https://survey3.medallia.com/?cs-call&lng=zh_TW&c=hk&oid=2100002860&product=HHP_HHP\"},{\"__metadata\":{\"id\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/InfoSet('1520005148')\",\"uri\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/InfoSet('1520005148')\",\"type\":\"ZGW_SEND_SURVEY_INFO_SRV.Info\"},\"company\":\"C610\",\"country\":\"HK\",\"objectId\":\"1520005148\",\"custName\":\"全女士\",\"mobileNo\":\"13439095404\",\"email\":\"\",\"survUrl\":\"https://survey3.medallia.com/?cs-call&lng=M&c=hk&oid=1520005148&product=VDE_LED\"},{\"__metadata\":{\"id\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/InfoSet('2100002861')\",\"uri\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/InfoSet('2100002861')\",\"type\":\"ZGW_SEND_SURVEY_INFO_SRV.Info\"},\"company\":\"C610\",\"country\":\"HK\",\"objectId\":\"2100002861\",\"custName\":\"全女士\",\"mobileNo\":\"13439095404\",\"email\":\"\",\"survUrl\":\"https://survey3.medallia.com/?cs-call&lng=M&c=hk&oid=2100002861&product=VDE_LED\"},{\"__metadata\":{\"id\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/InfoSet('2100002862')\",\"uri\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/InfoSet('2100002862')\",\"type\":\"ZGW_SEND_SURVEY_INFO_SRV.Info\"},\"company\":\"C610\",\"country\":\"HK\",\"objectId\":\"2100002862\",\"custName\":\"曹女士\",\"mobileNo\":\"13466357285\",\"email\":\"\",\"survUrl\":\"https://survey3.medallia.com/?cs-call&lng=M&c=hk&oid=2100002862&product=HHP_HHP\"},{\"__metadata\":{\"id\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/InfoSet('1520005150')\",\"uri\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/InfoSet('1520005150')\",\"type\":\"ZGW_SEND_SURVEY_INFO_SRV.Info\"},\"company\":\"C610\",\"country\":\"HK\",\"objectId\":\"1520005150\",\"custName\":\"曹女士\",\"mobileNo\":\"13466357285\",\"email\":\"\",\"survUrl\":\"https://survey3.medallia.com/?cs-call&lng=M&c=hk&oid=1520005150&product=HHP_HHP\"},{\"__metadata\":{\"id\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/InfoSet('2100002864')\",\"uri\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/InfoSet('2100002864')\",\"type\":\"ZGW_SEND_SURVEY_INFO_SRV.Info\"},\"company\":\"C610\",\"country\":\"HK\",\"objectId\":\"2100002864\",\"custName\":\"金女士\",\"mobileNo\":\"18701619505\",\"email\":\"\",\"survUrl\":\"https://survey3.medallia.com/?cs-call&lng=M&c=hk&oid=2100002864&product=VDE_LCD\"},{\"__metadata\":{\"id\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/InfoSet('1520005213')\",\"uri\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/InfoSet('1520005213')\",\"type\":\"ZGW_SEND_SURVEY_INFO_SRV.Info\"},\"company\":\"C610\",\"country\":\"HK\",\"objectId\":\"1520005213\",\"custName\":\"Test e\",\"mobileNo\":\"51699306\",\"email\":\"\",\"survUrl\":\"https://survey3.medallia.com/?cs-call&lng=EN&c=hk&oid=1520005213&product=HKE_MWO&SC=03&RC=CWCO\"},{\"__metadata\":{\"id\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/InfoSet('1520005214')\",\"uri\":\"http://swcicbqa02.sec.samsung.net:8040/sap/opu/odata/sap/ZGW_SEND_SURVEY_INFO_SRV/InfoSet('1520005214')\",\"type\":\"ZGW_SEND_SURVEY_INFO_SRV.Info\"},\"company\":\"C610\",\"country\":\"HK\",\"objectId\":\"1520005214\",\"custName\":\"Test C\",\"mobileNo\":\"63735422\",\"email\":\"\",\"survUrl\":\"https://survey3.medallia.com/?cs-call&lng=zh_TW&c=hk&oid=1520005214&product=MON_CDT&SC=03&RC=CWCO\"}]}}}";

                if (String.IsNullOrEmpty(response))
                {
                    //return error
                    result.StatusCode = 500;
                    result.Message = "Get NPS list failed";
                }
                else
                {
                    // Create an instance of JavaScriptSerializer
                    JavaScriptSerializer serializer = new JavaScriptSerializer();

                    // Deserialize the JSON response to a dictionary
                    Dictionary<string, object> responseDict = serializer.Deserialize<Dictionary<string, object>>(response);

                    // Check if "Info" object is null
                    if (responseDict.ContainsKey("d") && responseDict["d"] is Dictionary<string, object> dDict)
                    {

                        if (dDict.TryGetValue("EtInfo", out object infoObj) && infoObj is Dictionary<string, object> infoDict)
                        {
                            if (infoDict.ContainsKey("results"))
                            {
                                var resultsObj = infoDict["results"];
                                //var mobileNo = firstResult["mobileNo"].ToString();

                                if (resultsObj is System.Collections.ArrayList arrayList)
                                {
                                    var resList = arrayList.Cast<object>().ToList();

                                    // Loop through the "results" array
                                    foreach (var resultObj in resList)
                                    {
                                        // Access properties of each result dictionary
                                        if (resultObj is Dictionary<string, object> resultDict)
                                        {
                                            string company = resultDict["company"].ToString();
                                            string country = resultDict["country"].ToString();
                                            string objId = resultDict["objectId"].ToString();
                                            string custName = resultDict["custName"].ToString();
                                            string mobileNo = resultDict["mobileNo"].ToString();
                                            string email = resultDict["email"].ToString();
                                            string survUrl = resultDict["survUrl"].ToString();

                                                NPSSMSLog smsLog = new NPSSMSLog()
                                                {
                                                    objectId = objId,
                                                    custName = custName,
                                                    mobileNo = mobileNo,
                                                    email = email,
                                                    survUrl = survUrl,
                                                    record_datetime = DateTime.Now,
                                                    is_send = 0,
                                                    updateStatus = 0
                                                };

                                                db.NPS_SMS_Log.Add(smsLog);
                                                db.SaveChanges();

                                        } else
                                        {
                                            var resultsType = resultObj.GetType();
                                            result.Data = resultsType;
                                            return result;
                                        }
                                    }

                                    //get list from db
                                    List<NPSSMSLog> send_list = _services.GetSurveyListBySendStatus(0);

                                    foreach(NPSSMSLog send_record in send_list)
                                    {
                                        List<string> phoneList = new List<string>
                                            {
                                                "51699306",
                                                "63735422",
                                                "97026595",
                                                "67449370"
                                            };

                                        string shortenUrl = ShortenUrlHelper.ShortenUrl(guid, send_record.survUrl);

                                        //string encodedSurvUrl = System.Web.HttpUtility.UrlEncode(survUrl);

                                        string msg = $"感謝閣下聯絡三星電子。如果滿意本次對話的服務，可以點擊連結並選擇10分，感謝您的支持! %0A%0AThank you for using our service. We would like to invite you to share your opinions. Please kindly rate 10 if you are satisfied with our service. We would be grateful to receive your encouragement. Once again thank you for your support! %0A%0A{shortenUrl}";



                                        if (phoneList.Contains(send_record.mobileNo))
                                        {
                                            var sendRes = await SMSHelper.SendSMS(send_record.mobileNo, msg);

                                            ////var sendRes = "123456";
                                            sendRes = sendRes.Replace("\n", "").Replace("\r", "").Replace("\t", "");

                                            if (int.TryParse(sendRes, out _))
                                            {
                                                send_record.is_send = 1;
                                                int update_result = _services.UpdateSurveyById(send_record);
                                            }
                                        }
                                    }

                                    //get list from db where is_sned = 1 and updatestatus = null
                                    List<NPSSMSLog> update_list = _services.GetSurveyListByUpdateStatus(1, 0);
                                    List<ObjId> smsIdList = new List<ObjId>();
                                    foreach (NPSSMSLog update_record in update_list)
                                    {
                                        smsIdList.Add(new ObjId() { objectId = update_record.objectId });
                                        update_record.updateStatus = 1;
                                        int update_result = _services.UpdateSurveyById(update_record);

                                    }

                                    //call nps update api
                                    string sendNPSStatus = SendNPSStatus(smsIdList);

                                    result.Data = send_list;
                                }
                            }
                        } else
                        {
                            result.Data = "No data";
                        }
                    }
                }



            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.ToString();
                _writelog.CwLog("nps", "error : " + ex.ToString());
            }
            return result;
        }

        public class EtInfoResObjMeta
        {
            public string id { get; set; }
            public string uri { get; set; }
            public string type { get; set; }
        }

        public class EtInfoResObj
        {
            public EtInfoResObjMeta __metadata { get; set; }
            public string company { get; set; }
            public string country { get; set; }
            public string objectId { get; set; }
            public string custName { get; set; }
            public string mobileNo { get; set; }
            public string email { get; set; }
            public string survUrl { get; set; }
        }

        public class ObjId
        {
            public string objectId { get; set; }
        }

        public string SendNPSStatus(List<ObjId> idList)
        {
            // Create the JSON object
            var jsonObject = new
            {
                company = "C610",
                country = "HK",
                ItObjId = idList,
                Return = new
                {
                    retCode = "",
                    retMsg = ""
                }
            };

            // Serialize the JSON object to a string
            var jsonString = Newtonsoft.Json.JsonConvert.SerializeObject(jsonObject);

            // URL-encode the JSON string
            //var postString = HttpUtility.UrlEncode(jsonString);

            try
            {
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;

                string response;

                using (WebClient client = new WebClient())
                {
                    // Set the Authorization header with the bearer token
                    client.Headers[HttpRequestHeader.Authorization] = "Bearer " + _get_nps_access_token;
                    // Set the Content-Type header for JSON
                    client.Headers[HttpRequestHeader.ContentType] = "application/json";
                    client.Headers.Add("X-Requested-With", "X");
                    client.Encoding = Encoding.UTF8;
                    //client.Headers[HttpRequestHeader.Accept] = "application/xml";
                    client.Headers[HttpRequestHeader.Accept] = "application/json";
                    // Send the POST request with the JSON body
                    response = client.UploadString("https://cndev.ipaas.samsung.com/cn/gcic_ccp/gcic_ccp_get_survey_status/1.0/ImportSet", "POST", jsonString);

                    //_writelog.CwLog("npsStatus", "error : " + response.ToString());
                }
                if (String.IsNullOrEmpty(response))
                {
                    //return error
                    return "gcic_ccp_get_survey_status failed";
                }
                else
                {
                    // Create an instance of JavaScriptSerializer
                    JavaScriptSerializer serializer = new JavaScriptSerializer();

                    // Deserialize the JSON response to a dictionary
                    Dictionary<string, object> responseDict = serializer.Deserialize<Dictionary<string, object>>(response);

                    // Check if "Info" object is null
                    if (responseDict.ContainsKey("d") && responseDict["d"] is Dictionary<string, object> dDict)
                    {

                        if (dDict.TryGetValue("Return", out object infoObj) && infoObj is Dictionary<string, object> infoDict)
                        {
                            var test = infoDict;
                            string retMsg = infoDict["retMsg"].ToString();
                            if (retMsg == "Success")
                            {
                                foreach (var item in idList)
                                {
                                    var result = db.NPS_SMS_Log.Where(x => x.objectId == item.objectId).OrderByDescending(o => o.id).FirstOrDefault();
                                    if (result != null)
                                    {
                                        result.updateStatus = 1;
                                        db.SaveChanges();
                                    }
                                }

                                return "gcic_ccp_get_survey_status success";
                            }
                            else
                            {
                                return "gcic_ccp_get_survey_status failed";
                            }
                        }
                        else
                        {
                            return "No data";
                        }
                    }
                    else
                    {
                        return "No data";
                    }
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
         

        public static string GetGuid()
        {
            try
            {

                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                CookieContainer cookies = new CookieContainer();

                var URI = new Uri("https://api-ssl.bitly.com/v4/groups");
                HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create("https://api-ssl.bitly.com/v4/groups");

                webRequest.Method = "GET";
                webRequest.PreAuthenticate = true;
                //webRequest.Headers.Add("Authorization", "Bearer " + _bitlyToken);
                webRequest.Headers["Authorization"] = "Bearer " + _bitlyToken;
                //webRequest.ContentType = "application/json";
                //webRequest.Accept = "application/json";
                webRequest.UseDefaultCredentials = true;

                using (HttpWebResponse response = (HttpWebResponse)webRequest.GetResponse())
                {
                    using (Stream receiveStream = response.GetResponseStream())
                    {
                        StreamReader readStream = new StreamReader(receiveStream, Encoding.UTF8);
                        string responseContent = readStream.ReadToEnd();
                        //Console.WriteLine(responseContent);

                        dynamic responseObj = JsonConvert.DeserializeObject(responseContent);
                        string guid = responseObj.groups[0].guid;

                        return guid;
                    }

                }
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }
    }
}