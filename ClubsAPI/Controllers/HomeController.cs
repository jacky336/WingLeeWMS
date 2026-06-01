using ClubsAPI.Models;
using ClubsCRM.Model.Model.Table;
using ClubsCRM.Services;
using ClubsCRM.Utilities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace ClubsAPI.Controllers
{
    public class HomeController : Controller
    {
        public StringUtil _string_util = new StringUtil();
        public string _gcrm_api = ConfigurationManager.AppSettings["gcrm_api"].ToString();
        public string _gcrm_token = ConfigurationManager.AppSettings["gcrm_token"].ToString();
        public string _gcrm_pid = ConfigurationManager.AppSettings["gcrm_pid"].ToString();
        public string _gcrm_country_code = ConfigurationManager.AppSettings["gcrm_country_code"].ToString();
        public string _gcrm_policy_id = ConfigurationManager.AppSettings["gcrm_policy_id"].ToString();
        public string upload_file_path = ConfigurationManager.AppSettings["API_SAVEFOLDER"].ToString();
        public MemberSevices _member_services = new MemberSevices();
        public ActionResult Index()
        {
            ViewBag.Title = "Home Page";

            //getUserProfile();

            return View();
        }



        [HttpPost]
        public ActionResult Upload(FileUploadModel model)
        {
            try
            {
                if (model.File != null && model.File.ContentLength > 0)
                {

                    var strNewName = _string_util.rename(DateTime.Now.ToString()).Substring(0, 10);
                    var strToken = DateTime.Now.ToString("yyyyMMdd") + strNewName;
                    string[] f = model.File.FileName.ToLower().Split('.');
                    strNewName = strToken + "." + f[f.Length - 1];


                    string uploadDirectory = upload_file_path + @"\NewImg\Clubs_revamp\";

                    // Create a unique file name to avoid overwriting
                    string filePath = Path.Combine(uploadDirectory, strNewName);

                    // Save the file
                    model.File.SaveAs(filePath);

                    ViewBag.Message = "Upload Success";
                }
                else
                {
                    ViewBag.Message = "No file selected.";
                }
            }
            catch (Exception ex)
            {
                ViewBag.Message = Request.ServerVariables["REMOTE_ADDR"] +" : " + ex.ToString();
            } 
            return View("Index");
        }



        public ActionResult GCRMTestGetBalance()
        {
            ViewBag.Title = "Home Page";

            //getUserProfile();

            return View();
        }

        [HttpPost]
        public ActionResult GCRMTestGetBalance(GCRMTest model)
        {
            User user = _member_services.GetUserByAccessToken(model.access_token);
            GCRMRewardsBalance hasRewardBalance = GetRewardBalance(model,user.sa_access_token);


            return View(hasRewardBalance);
        }


        public ActionResult GCRMTestConvertPoint()
        {
            ViewBag.Title = "Home Page";

            //getUserProfile();

            return View();
        }



        [HttpPost]
        public ActionResult GCRMTestConvertPoint(GCRMTest model)
        {
            User user = _member_services.GetUserByAccessToken(model.access_token);
            //GCRMConvertRewardsResponse convertPoint = ConvertPointToGCRM(model, user.sa_access_token);
            GCRMConvertRewardsResponse convertPoint = new GCRMConvertRewardsResponse();

            return View(convertPoint);
        }

        public class FileUploadModel
        {
            public HttpPostedFileBase File { get; set; }
        }


        public GCRMRewardsBalance GetRewardBalance(GCRMTest model,string sa_access_token)
        {
            GCRMRewardsBalance rewards_balance = new GCRMRewardsBalance();

            string apiUrl = _gcrm_api + "/sap/bc/ZRWD1103";
            string bearerToken = _gcrm_token;

            using (HttpClient client = new HttpClient())
            {
                // Set the Bearer token in the Authorization header
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);

                // Add custom headers if needed
                client.DefaultRequestHeaders.Add("x-smrs-cc2", _gcrm_country_code);
                client.DefaultRequestHeaders.Add("x-smrs-pid", _gcrm_pid);
                //client.DefaultRequestHeaders.Add("user-id", "apxDYJcMUok3jGgrUQVnCV3AW121");
                client.DefaultRequestHeaders.Add("user-id", sa_access_token);

                try
                {
                    HttpResponseMessage response = client.GetAsync(apiUrl).Result; // Synchronous call

                    // Check if the response is successful
                    if (response.IsSuccessStatusCode)
                    {
                        string jsonResponse = response.Content.ReadAsStringAsync().Result; // Synchronous read
                        rewards_balance = JsonConvert.DeserializeObject<GCRMRewardsBalance>(jsonResponse);
                        rewards_balance.errorCode = "200";
                        rewards_balance.errorMessage = "Success";
                        Console.WriteLine("Response received:");
                        Console.WriteLine(jsonResponse);
                    }
                    else
                    {
                        string jsonResponse = response.Content.ReadAsStringAsync().Result;
                        rewards_balance = JsonConvert.DeserializeObject<GCRMRewardsBalance>(jsonResponse);
                    }
                }
                catch (Exception ex)
                {
                    rewards_balance.errorCode = "500";
                    rewards_balance.errorMessage = ex.ToString();
                }
            }

            return rewards_balance;
        }


        public GCRMConvertRewardsResponse ConvertPointToGCRM(GCRMTest model, string sa_access_token)
        {
            //User user = _member_services.GetUserBySuaId(sua_id);


            string apiUrl = _gcrm_api + "/sap/bc/ZPNT5010"; // Replace with your API URL
            string bearerToken = _gcrm_token;

            GCRMConvertRewardsResponse convert_result = new GCRMConvertRewardsResponse();

            convert_result.errorCode = "500";
            convert_result.errorMessage = "api not avaliable";
            return convert_result;

            try
            {
                using (HttpClient httpClient = new HttpClient())
                {

                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", bearerToken);
                    // Add any additional headers if necessary
                    httpClient.DefaultRequestHeaders.Add("User-Agent", "Postman-Token");
                    httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
                    httpClient.DefaultRequestHeaders.Add("Connection", "keep-alive");
                    httpClient.DefaultRequestHeaders.Add("x-smrs-cc2", _gcrm_country_code);
                    httpClient.DefaultRequestHeaders.Add("x-smrs-pid", _gcrm_pid);
                    httpClient.DefaultRequestHeaders.Add("user-id", sa_access_token);
                    //httpClient.DefaultRequestHeaders.Add("user-id", "apxDYJcMUok3jGgrUQVnCV3AW");

                    // Serialize the data object to JSON

                    GCRMConvertRewardsRequest gcrm_post_data = new GCRMConvertRewardsRequest
                    {
                        id = model.gcrm_pid + model.redeem_id,
                        timestamp = ((DateTimeOffset)DateTime.Now).ToUnixTimeSeconds().ToString(),
                        requestType = "A",
                        contactIdOrigin = "ESTORE",
                        externalObjectType = "hk",
                        originalTransactionId = "",
                        transactionAmount = model.point,
                        policyId = _gcrm_policy_id,
                    };

                    var jsonContent = JsonConvert.SerializeObject(gcrm_post_data);
                    var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                    try
                    {
                        // Make the POST request synchronously
                        HttpResponseMessage response = httpClient.PostAsync(apiUrl, content).Result;

                        if (response.IsSuccessStatusCode)
                        {
                            response.EnsureSuccessStatusCode(); // Throw if not a success code.

                            // Read the response content
                            string jsonResponse = response.Content.ReadAsStringAsync().Result;
                            convert_result = JsonConvert.DeserializeObject<GCRMConvertRewardsResponse>(jsonResponse);
                            convert_result.errorCode = "200";
                            convert_result.errorMessage = "Success";
                        }
                        else
                        {
                            string jsonResponse = response.Content.ReadAsStringAsync().Result;
                            convert_result = JsonConvert.DeserializeObject<GCRMConvertRewardsResponse>(jsonResponse);
                        }
                    }
                    catch (HttpRequestException e)
                    {
                        Console.WriteLine($"Request error: {e.Message}");
                    }

                }
            }
            catch (Exception ex)
            {


            }

            return convert_result;

        }
        public class GCRMTest
        {
            public string access_token { get; set; }
            public string sign { get; set; }
            public string gcrm_token { get; set; }
            public string gcrm_api { get; set; }
            public string gcrm_pid { get; set; }
            public string gcrm_country_code { get; set; }
            public string gcrm_policy_id { get; set; }
            public int point { get; set; }
            public string redeem_id { get; set; }
        }
    }
}
