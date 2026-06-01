using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ClubsAPI.Common
{
    public class SMSHelper
    {
        public static async Task<string> SendSMS(string phone, string msg)
        {
            try
            {
                string checkPhone = phone;
                if (phone.Length != 11)
                {
                    checkPhone = "852" + phone;
                }
                //var account = "11036023";
                //var pwd = "97777811";
                var account = System.Configuration.ConfigurationManager.AppSettings["AccessyouAC"].ToString();
                var pwd = System.Configuration.ConfigurationManager.AppSettings["AccessyouPW"].ToString();
                string url = System.Configuration.ConfigurationManager.AppSettings["AccessyouUrl"].ToString() + "?msg=" + msg + "&phone=" + checkPhone + "&accountno=" + account + "&pwd=" + pwd + "&size=l&from=SamsungHK";

                using (HttpClient httpClient = new HttpClient())
                {
                    HttpResponseMessage response = await httpClient.GetAsync(url);
                    response.EnsureSuccessStatusCode();
                    string responseBody = await response.Content.ReadAsStringAsync();

                    return responseBody;
                }
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
        }
    }
}