using ClubsAPI.Common;
using ClubsAPI.Models;
using ClubsCRM.Model.Model.Api;
using ClubsCRM.Services;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web;
using System.Web.Http;

namespace ClubsAPI.Controllers
{
    public class ClubsPointController : BaseController
    {
        private ClubsPointSevices _services = new ClubsPointSevices();
        HTTPRequest http_request = new HTTPRequest();
        //private string gems_url = ConfigurationManager.AppSettings["gems_url"].ToString();
        //private string email_folder = ConfigurationManager.AppSettings["email_template"].ToString();
        //private string strKeyEnc = ConfigurationManager.AppSettings["enc_key"].ToString();
        //private string from_name = HttpContext.Current.Server.UrlEncode(System.Configuration.ConfigurationManager.AppSettings["mail_fromname"].ToString());
        //private string from_mail = HttpContext.Current.Server.UrlEncode(System.Configuration.ConfigurationManager.AppSettings["mail_from"].ToString());
        private WriteLog _writelog = new WriteLog();
        private EmailHelper _email = new EmailHelper();
        //private string _token = HttpContext.Current.Server.UrlEncode(System.Configuration.ConfigurationManager.AppSettings["api_token"].ToString());
        // GET: ClubsPoint
        [HttpGet]
        [ActionName("SendExpirePointReminder")]
        public ResultMsg SendExpirePointReminder(string token,string system_date="")
        {
            ResultMsg result = new ResultMsg();
            if (token != _token)
            {
                result.StatusCode = 501;
                result.Message = "invalid token";
                return result;
            }

            _writelog.CwLog("point_reminder", "---------------------start-------------------");
            try
            {

                List<job_ClubsPointExpiryReminder> lst_user = _services.GetPointExpiryBefore30Days(system_date);
                foreach (job_ClubsPointExpiryReminder user in lst_user)
                {
                    string strSotagePage = HttpContext.Current.Server.MapPath("~/mailtpl/");
                    user.first_name = DataEncryption.Decrypt(user.first_name, strKeyEnc);
                    user.email = DataEncryption.Decrypt(user.email, strKeyEnc);
                    string email_template = email_folder + "Clubs_point_expiry_nocentive_eDM(TC)_v2.html";
                    string subject = "您的 S Dollars 快將到期，欲換從速！";

                    if (user.default_language == "en" || user.default_language == "eng")
                    {
                        email_template = email_folder + "Clubs_point_expiry_nocentive_eDM(EN)_v2.html";
                        subject = "Your S Dollars will expire soon! Redeem the rewards now!";
                    }
                    DateTime threeMonthsLater = DateTime.Now.AddMonths(2);
                    DateTime firstDateOfNextMonth = new DateTime(threeMonthsLater.Year, threeMonthsLater.Month, 1);

                    string message = File.ReadAllText(email_template);
                    message = message.Replace("{{first_name}}", user.first_name);
                    message = message.Replace("{{redeem_point}}", user.redeem_point.ToString());
                    message = message.Replace("{{expiry_point}}", user.expiry_point.ToString());
                    message = message.Replace("{{expiry_date}}", firstDateOfNextMonth.ToString("yyyy-MM-dd"));
                    message = HttpContext.Current.Server.UrlEncode(message);
                    string postString = string.Format("mail_code=01&from_name={0}&to_mail={1}&from_mail={2}&to_name={3}&subject={4}&message={5}", from_name, user.email, from_mail, user.first_name, subject, message);


                    //if (user.email == "jackylee336@yahoo.com" || user.email == "jackylee336@gmail.com")
                    //{
                        _email.SendEmail(postString);
                        
                    //}
                }


                result.StatusCode = 200;
                result.Message = "success";
                result.Data = lst_user;
                _writelog.CwLog("point_reminder", "total record sent out : " + lst_user.Count);

            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.ToString();
                _writelog.CwLog("point_reminder", "error : " + ex.ToString());
            }
            return result;
        }



        [HttpGet]
        [ActionName("log_test")]
        public ResultMsg log_test()
        {
                string log_folder = ConfigurationManager.AppSettings["logs_folder"].ToString();
                 ResultMsg result = new ResultMsg();
                try {
                string logPath = log_folder + "point_reminder";
                if (!Directory.Exists(logPath))
                {
                    DirectoryInfo di1 = Directory.CreateDirectory(logPath);
                }

                if (!String.IsNullOrEmpty("test"))
                {
                    Console.WriteLine(DateTime.Now + " : " + "test");
                }
                else
                {
                    Console.WriteLine("");
                }

                using (StreamWriter sw = new StreamWriter(Path.Combine(logPath + @"\", DateTime.Now.ToString("yyyyMMdd") + ".log"), true, Encoding.UTF8))
                {
                    sw.Write("test" + "\r\n");
                    sw.Close();
                }
            }
            catch (Exception ex)
            {
                result.StatusCode = 500;
                result.Message = ex.ToString();
                //_writelog.CwLog("point_reminder", "error : " + ex.ToString());
            }
            return result;
        }
    }
}