using ClubsCRM.Model.Model.General;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace ClubsCRM.Utilities
{
    public class Whatsapp
    {
        public bool SendWhatsApp(OmnichatContent content)
        {
            bool result = false;

            try
            {

                if(content.to == "68888888" || content.to == "85268888888" || content.to == "+85268888888" || content.to == "63735422" || content.to == "85263735422" || content.to == "+85263735422")
                {
                    return false;
                }

                string jsonString = JsonConvert.SerializeObject(content);

                string requestUrl = "https://open-api.omnichat.ai/v1/direct-messages";
                string bearerToken = "GsayeyLambJI1ZMcg7lTcWo5M07kaj3ZvNQHHvHFTKlFP7WWsQUP3TbBbmFHLg0d";
                string jsonBody = jsonString;


                //ServicePointManager.Expect100Continue = true;
                //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls;
                //ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };

                //string domain = HttpContext.Current.Request.Url.Host;
                //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;

                using (WebClient client = new WebClient())
                {
                    // Set the Authorization header with the bearer token
                    client.Headers[HttpRequestHeader.Authorization] = "Bearer " + bearerToken;
                    // Set the Content-Type header for JSON
                    client.Headers[HttpRequestHeader.ContentType] = "application/json";
                    client.Encoding = Encoding.UTF8;
                    // Send the POST request with the JSON body
                    string response = client.UploadString(requestUrl, "POST", jsonBody);

                    // Display the response
                    Console.WriteLine("Response: " + response);
                }
                return result;
            }
            catch (Exception ex)
            {
                return result;
            }

        }
    }
}
