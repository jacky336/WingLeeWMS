using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ClubsAPI.Common
{
    public class ShortenUrlHelper
    {
        
        //private static string _getGuidApi = ConfigurationManager.AppSettings["bitlyGuidApi"].ToString();
        private static string _getGuidApi = System.Configuration.ConfigurationManager.AppSettings["AccessyouAC"].ToString();
        private static string _bitlyToken = System.Configuration.ConfigurationManager.AppSettings["bitlyToken"].ToString();
        private static string _bitlyShortenApi = System.Configuration.ConfigurationManager.AppSettings["bitlyShortenApi"].ToString();
        public static string ShortenUrl(string guid, string url)
        {
            try
            {

                ServicePointManager.Expect100Continue = true;
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                CookieContainer cookies = new CookieContainer();

                var URI = new Uri("https://api-ssl.bitly.com/v4/shorten");
                HttpWebRequest webRequest = (HttpWebRequest)WebRequest.Create("https://api-ssl.bitly.com/v4/shorten");

                webRequest.Method = "POST";
                webRequest.PreAuthenticate = true;
                webRequest.Headers["Authorization"] = "Bearer " + _bitlyToken;
                webRequest.ContentType = "application/json";
                webRequest.UseDefaultCredentials = true;

                // Create the JSON payload
                var jsonPayload = new
                {
                    // Add your JSON properties here
                    group_guid = guid,
                    domain = "bit.ly",
                    long_url = url
                };

                // Convert the JSON payload to a byte array
                byte[] payloadBytes = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(jsonPayload));

                // Set the request body
                using (Stream requestStream = webRequest.GetRequestStream())
                {
                    requestStream.Write(payloadBytes, 0, payloadBytes.Length);
                }

                using (HttpWebResponse response = (HttpWebResponse)webRequest.GetResponse())
                {
                    using (Stream receiveStream = response.GetResponseStream())
                    {
                        StreamReader readStream = new StreamReader(receiveStream, Encoding.UTF8);
                        string responseContent = readStream.ReadToEnd();
                        //Console.WriteLine(responseContent);

                        dynamic responseObj = JsonConvert.DeserializeObject(responseContent);
                        string link = responseObj.link;

                        return link;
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