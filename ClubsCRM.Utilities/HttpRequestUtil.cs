using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ClubsCRM.Utilities
{
    class HttpRequestUtil
    {
        public string GetResponse(string url)
        {
            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "GET";
            request.ContentType = "text/html;charset=UTF-8";
            request.UserAgent = null;


            HttpWebResponse response = (HttpWebResponse)request.GetResponse();
            Stream myResponseStream = response.GetResponseStream();
            StreamReader myStreamReader = new StreamReader(myResponseStream, Encoding.GetEncoding("utf-8"));
            string retString = myStreamReader.ReadToEnd();
            myStreamReader.Close();
            myResponseStream.Close();

            return retString;
            //using (WebClient wc = new WebClient())
            //{
            //    ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
            //    ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls;
            //    ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;
            //    var data = wc.DownloadData(url);
            //    string html = Encoding.GetEncoding("UTF-8").GetString(data);
            //    return html;
            //}

        }



        public string posturl(string url, string post_string)
        {
            const string contentType = "application/x-www-form-urlencoded";
            System.Net.ServicePointManager.Expect100Continue = false;
            CookieContainer cookies = new CookieContainer();

            //StreamReader stream_in;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            HttpWebRequest webRequest = WebRequest.Create(url) as HttpWebRequest;
            webRequest.Method = "POST";
            webRequest.ContentType = contentType;
            webRequest.CookieContainer = cookies;
            webRequest.ContentLength = System.Text.Encoding.UTF8.GetByteCount(post_string);
            webRequest.UserAgent = "Mozilla/5.0 (Windows; U; Windows NT 5.1; en-US; rv:1.9.0.1) Gecko/2008070208 Firefox/3.0.1";
            webRequest.Accept = "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8";

            using (StreamWriter requestWriter = new StreamWriter(webRequest.GetRequestStream()))
            {
                requestWriter.Write(post_string);
                //requestWriter.Close();
            }

            try
            {
                using (HttpWebResponse response = (HttpWebResponse)webRequest.GetResponse())
                {
                    using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                    {
                        return reader.ReadToEnd();
                    }
                }
            }
            catch (WebException webEx)
            {
                // Handle exceptions
                using (StreamReader reader = new StreamReader(webEx.Response.GetResponseStream()))
                {
                    string errorResponse = reader.ReadToEnd();
                    Console.WriteLine("Error: " + errorResponse);
                    return null;
                }
            }


            //StreamWriter requestWriter = new StreamWriter(webRequest.GetRequestStream());
            //requestWriter.Write(post_string);
            //requestWriter.Close();

            /*
            string response = "";
            try
            {
                stream_in = new StreamReader(webRequest.GetResponse().GetResponseStream());
                response = stream_in.ReadToEnd();
                stream_in.Close();
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
            return response;
             */
        }


        public string GetCurrentDomain()
        {
            try
            {
                // Check if the HttpContext is available
                if (HttpContext.Current != null)
                {
                    // Get the current request URL and return the host (domain)
                    return HttpContext.Current.Request.Url.Host;
                }
                else
                {
                    // If the HttpContext is not available, return an empty string
                    return string.Empty;
                }
            }
            catch (Exception ex)
            {
                // Handle any exceptions that may occur
                Console.WriteLine($"Error getting current domain: {ex.Message}");
                return string.Empty;
            }
        }

        public string posturl_with_response(string url, string post_string)
        {
            const string contentType = "application/json";
            System.Net.ServicePointManager.Expect100Continue = false;
            CookieContainer cookies = new CookieContainer();

            StreamReader stream_in;
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            HttpWebRequest webRequest = WebRequest.Create(url) as HttpWebRequest;
            webRequest.Method = "POST";
            webRequest.ContentType = contentType;
            webRequest.CookieContainer = cookies;
            webRequest.ContentLength = System.Text.Encoding.UTF8.GetByteCount(post_string);
            webRequest.UserAgent = "Mozilla/5.0 (Windows; U; Windows NT 5.1; en-US; rv:1.9.0.1) Gecko/2008070208 Firefox/3.0.1";
            webRequest.Accept = "*/*";

            StreamWriter requestWriter = new StreamWriter(webRequest.GetRequestStream());
            requestWriter.Write(post_string);
            requestWriter.Close();


            string response = "";
            try
            {
                stream_in = new StreamReader(webRequest.GetResponse().GetResponseStream());
                response = stream_in.ReadToEnd();
                stream_in.Close();
            }
            catch (Exception ex)
            {
                return ex.ToString();
            }
            return response;

        }

        //public ResultMsg PostUrlWithResponse(string url, string post_string)
        //{

        //    ResultMsg result = new ResultMsg();
        //    //string url = "https://api.example.com/endpoint";

        //    // Create the HTTP web request
        //    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
        //    HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
        //    request.Method = "POST";
        //    string responseContent = "";
        //    try
        //    {
        //        // Send the request and get the response
        //        using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
        //        {
        //            // Check the status code of the response
        //            if (response.StatusCode == HttpStatusCode.OK)
        //            {
        //                // Read the response content
        //                using (StreamReader reader = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
        //                {
        //                    responseContent = reader.ReadToEnd();
        //                    Console.WriteLine(responseContent);
        //                }
        //            }
        //            else
        //            {
        //                // Handle the error
        //                Console.WriteLine($"Error: {response.StatusCode} - {response.StatusDescription}");
        //            }

        //            result.StatusCode = Convert.ToInt32(response.StatusCode);
        //            result.Data = responseContent;
        //            return result;
        //        }
        //    }
        //    catch (WebException ex)
        //    {
        //        // Handle any other exceptions
        //        Console.WriteLine($"Error: {ex.Message}");
        //        result.StatusCode = 500;
        //        result.Message = ex.Message;
        //        return result;
        //    }

        //}
    }
}
