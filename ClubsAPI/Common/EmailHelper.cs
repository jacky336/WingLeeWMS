using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Web;

namespace ClubsAPI.Common
{
    public class EmailHelper
    {
        public void SendEmail(string post_string)
        {
            using (HttpClient client = new HttpClient())
            {
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                // Prepare the JSON data to be sent in the request body
                string jsonData = "{\"message\": \"" + post_string + "\"}";

                // Create the StringContent object with the JSON data
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                // Send the POST request
                HttpResponseMessage response = client.PostAsync("https://hkclubs.samsung.com/ClubsAPI/api/Email/SendEmailByGems", content).Result;

                // Read the response
                string responseContent = response.Content.ReadAsStringAsync().Result;

                // Display the response
                Console.WriteLine(responseContent);
            }
        }
    }
}